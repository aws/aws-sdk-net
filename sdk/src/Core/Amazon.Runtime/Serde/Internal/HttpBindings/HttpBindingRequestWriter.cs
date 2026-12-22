/*
 * Copyright Amazon.com, Inc. or its affiliates. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License").
 * You may not use this file except in compliance with the License.
 * A copy of the License is located at
 *
 *  http://aws.amazon.com/apache2.0
 *
 * or in the "license" file accompanying this file. This file is distributed
 * on an "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either
 * express or implied. See the License for the specific language governing
 * permissions and limitations under the License.
 */

using System;
using System.Collections.Generic;
using System.IO;
using System.Numerics;
using System.Text;
using Amazon.Extensions.Numerics;
using Amazon.Runtime.Documents;
using Amazon.Runtime.Internal;
using Amazon.Runtime.Internal.Util;
using Amazon.Util;

namespace Amazon.Runtime.Serde.Internal.HttpBindings
{
    /// <summary>
    /// The writer an operation input is written to: it sends each top-level member where its HTTP binding traits say.
    /// A label becomes a path resource, a query member a query string parameter, a header member a header, the
    /// <c>httpPayload</c> member the body, and every other member goes to the body writer. One instance per request.
    /// </summary>
    /// <remarks>
    /// The input's generated <see cref="ISerializableStruct.Write"/> calls the writer for each set member with its own
    /// member schema, so a member's route is its index in <see cref="HttpBindingInfo.Routes"/>. A list or map starts at
    /// the top level and may hold further collections; until it ends, every call has the route of the member that
    /// started it. This class is itself the <see cref="ISerializableStruct"/> the body writer writes as the body object:
    /// the body writer opens the object, calls <see cref="ISerializableStruct.Write"/>, which runs the input against this
    /// writer with the body writer to forward body members to, then closes the object.
    /// <para />
    /// A bound value is text: the invariant culture, lower-case booleans, base64 blobs, a header string with a
    /// <c>mediaType</c> as base64 of its UTF-8 bytes, and a timestamp in its member's format, else an HTTP date in a header
    /// and ISO 8601 in a query string or label. A header list is one value, its elements joined (<see cref="StringUtils.FromList(IEnumerable{string})"/>,
    /// timestamps unquoted).
    /// <para />
    /// An explicit query member or header wins a name collision with an entry of the query parameters map or the prefix
    /// headers map. The generated Write goes in member order, so the two maps are kept until the input has been written
    /// and then added where the name is free.
    /// </remarks>
    internal sealed class HttpBindingRequestWriter : ShapeWriter, ISerializableStruct
    {
        private readonly OperationSchema _operation;
        private readonly ISerializableStruct _input;
        private readonly IRequest _request;
        private readonly HttpRoute[] _routes;
        private readonly string[] _names;

        private ShapeWriter _body;
        private bool _payloadWritten;

        // How many of the labels and required query members were set; only a short count looks for the missing one.
        private int _requiredSet;

        // The collection being written: its depth and the route of its top-level member.
        private int _depth;
        private HttpRoute _route;

        // What only some requests need, created on first use so the others don't allocate it.
        private Collections _collections;

        private sealed class Collections
        {
            // The bound list being written: its top-level member and the text of its elements.
            public MemberSchema Member;
            public List<string> ListValues;
            public bool TimestampList;
            public string QueryParamKey;

            // Kept until the input is written; see the class remarks.
            public IDictionary<string, string> PrefixHeaders;
            public string Prefix;
            public IDictionary<string, string> QueryParams;
            public List<KeyValuePair<string, List<string>>> QueryParamLists;
        }

        public HttpBindingRequestWriter(OperationSchema operation, ISerializableStruct input, IRequest request)
        {
            _operation = operation;
            _input = input;
            _request = request;
            var info = operation.Input.HttpRequestBindings;
            _routes = info.Routes;
            _names = info.Names;
        }

        private HttpBindingInfo Info => _operation.Input.HttpRequestBindings;

        private Collections Deferred => _collections ??= new Collections();

        public override void Flush() { }

        protected override void Dispose(bool disposing) { }

        // ISerializableStruct: the body object. The body writer calls Write with itself.

        StructureSchema ISerializableStruct.Schema => _operation.Input;

        void ISerializableStruct.Write(ShapeWriter writer)
        {
            _body = writer;
            _input.Write(this);
        }

        void ISerializableStruct.ReadMember(int index, ShapeReader reader) => throw new NotSupportedException();

        /// <summary>Writes the input with no body: every member is bound to a label, query, header or the text or stream payload.</summary>
        public void WriteWithoutBody() => _input.Write(this);

        /// <summary>
        /// Writes the input through the body writer: the body members as an object, or the structure or document payload
        /// as the whole body.
        /// </summary>
        public void WriteBody(ShapeWriter body)
        {
            if (Info.Payload == null)
            {
                body.WriteStruct(null, this);
                return;
            }

            _body = body;
            _input.Write(this);
            if (!_payloadWritten)
            {
                // An unset payload is still sent: an empty object, or the document's null.
                if (Info.PayloadKind == PayloadKind.Structure)
                    body.WriteRoot(Info.Payload, null);
                else
                    body.WriteDocument(null, default);
            }
        }

        #region Routing

        // The route of what is being written: a top-level member's own, else that of the collection it is in.
        private HttpRoute RouteOf(MemberSchema member) => _depth == 0 ? _routes[member.Index] : _route;

        private bool IsPayload(MemberSchema member) => _depth == 0 && _routes[member.Index] == HttpRoute.Payload;

        // The body writer a body member goes to; an operation that sends no body has none.
        private ShapeWriter Body(MemberSchema member) =>
            _body ?? throw new AmazonClientException($"'{member.Name}' has no HTTP binding but {_operation.Name} sends no body.");

        // A bound value: an element of a bound list, or a label, query or header member, on the route the caller looked up.
        private void Bind(HttpRoute route, MemberSchema member, string text)
        {
            if (_depth > 0)
            {
                _collections.ListValues.Add(text);
                return;
            }
            if (text == null)
                return;

            switch (route)
            {
                case HttpRoute.Label:
                    // A greedy label spans segments and keeps its slashes, but not a leading one.
                    var label = _operation.RequestLabels[member.Index];
                    _request.AddPathResource(label.PathResourceKey, label.Greedy ? text.TrimStart('/') : text);
                    _requiredSet++;
                    break;
                case HttpRoute.Query:
                    _request.ParameterCollection.Add(_names[member.Index], text);
                    // An empty string counts as missing for a required member.
                    if (!(text.Length == 0 && member.Target.Type == ShapeType.String))
                        CountRequiredQuery(member);
                    break;
                case HttpRoute.Header:
                    var headers = _request.Headers;
#if NET8_0_OR_GREATER
                    if (headers.Count == GrowHeadersAt)
                        GrowHeaders(headers, member);
#endif
                    headers[_names[member.Index]] = text;
                    break;
                default:
                    throw new NotSupportedException($"Member '{member.Name}' is bound as {route}, which this value type can't be.");
            }
        }

#if NET8_0_OR_GREATER
        // A request with more headers than this grows the dictionary once, to hold every header member still to come,
        // rather than doubling it as they are added. One with fewer never allocates for members it doesn't set.
        private const int GrowHeadersAt = 3;

        private void GrowHeaders(IDictionary<string, string> headers, MemberSchema member)
        {
            if (headers is Dictionary<string, string> dictionary)
                dictionary.EnsureCapacity(headers.Count + Info.HeadersFrom[member.Index]);
        }
#endif

        private void CountRequiredQuery(MemberSchema member)
        {
            // An idempotency token is filled in when unset, so it is never required from the caller.
            if (member.Required && !member.IdempotencyToken)
                _requiredSet++;
        }

        private static string TimestampText(MemberSchema member, DateTime value, HttpRoute route)
        {
            var format = member.TimestampFormat ?? (route == HttpRoute.Header ? TimestampFormat.HttpDate : TimestampFormat.DateTime);
            switch (format)
            {
                case TimestampFormat.EpochSeconds:
                    return StringUtils.FromDateTimeToUnixTimestamp(value);
                case TimestampFormat.EpochMilliseconds:
                    return StringUtils.FromLong(AWSSDKUtils.ConvertToUnixEpochMilliseconds(value));
                case TimestampFormat.DateTime:
                    return StringUtils.FromDateTimeToISO8601WithOptionalMs(value);
                case TimestampFormat.HttpDate:
                    return StringUtils.FromDateTimeToRFC822(value);
                case TimestampFormat.DateTimeNoMilliseconds:
                    return StringUtils.FromDateTimeToISO8601NoMs(value);
                default:
                    throw new NotSupportedException($"A timestamp in the format {format} cannot be written to a header, query string parameter or label (member '{member.Name}').");
            }
        }

        private NotSupportedException NotBindable(MemberSchema member, string kind) =>
            new NotSupportedException($"Member '{member.Name}' of {_operation.Name} is bound as {RouteOf(member)}, which a {kind} can't be.");

        #endregion

        #region Completing the request

        /// <summary>
        /// Once the input is written: checks that the labels and required query members were set, adds the entries
        /// of the query parameters and prefix headers maps where an explicit member didn't take the name, and sets
        /// the path and the query string flag.
        /// </summary>
        public void Complete()
        {
            var allRequiredSet = _requiredSet == Info.Labels.Length + Info.RequiredQuery.Length;
            if (!allRequiredSet)
            {
                foreach (var member in Info.RequiredQuery)
                {
                    if (!IsQuerySet(member))
                        throw MissingField(member);
                }
            }

            var collections = _collections;
            if (collections != null)
                AddMapEntries(collections);

            if (!allRequiredSet)
            {
                foreach (var member in Info.Labels)
                {
                    var label = _operation.RequestLabels[member.Index];
                    if (_request.PathResources.ContainsKey(label.PathResourceKey))
                        continue;
                    if (!member.Http.SkipLabelValidation)
                        throw MissingField(member);
                    // A label the customization exempts from validation is sent empty.
                    _request.AddPathResource(label.PathResourceKey, string.Empty);
                }
            }

            foreach (var literal in _operation.Http.QueryLiterals)
            {
                if (literal.Value == null)
                    _request.AddSubResource(literal.Key);
                else
                    _request.AddSubResource(literal.Key, literal.Value);
            }
            _request.ResourcePath = _operation.Http.PathPattern;
            if (Info.HasQuery)
                _request.UseQueryString = true;
        }

        // The query parameters and prefix headers map entries whose names no explicit member took.
        private void AddMapEntries(Collections collections)
        {
            if (collections.QueryParams != null)
            {
                foreach (var entry in collections.QueryParams)
                {
                    if (!_request.ParameterCollection.ContainsKey(entry.Key))
                        _request.ParameterCollection.Add(entry.Key, entry.Value);
                }
            }
            if (collections.QueryParamLists != null)
            {
                foreach (var entry in collections.QueryParamLists)
                {
                    if (!_request.ParameterCollection.ContainsKey(entry.Key))
                        _request.ParameterCollection.Add(entry.Key, entry.Value);
                }
            }
            if (collections.PrefixHeaders != null)
            {
                foreach (var entry in collections.PrefixHeaders)
                {
                    var name = collections.Prefix + entry.Key;
                    if (!_request.Headers.ContainsKey(name))
                        _request.Headers[name] = entry.Value;
                }
            }
        }

        // Set, and for a string not empty.
        private bool IsQuerySet(MemberSchema member) =>
            _request.ParameterCollection.TryGetValue(_names[member.Index], out var value)
            && !(member.Target.Type == ShapeType.String && value is StringParameterValue text && text.Value.Length == 0);

        private Exception MissingField(MemberSchema member)
        {
            return _operation.Service.CreateServiceException(new ErrorResponse { Message = $"Request object does not have required field {member.PropertyName ?? member.Name} set" });
        }

        #endregion

        #region Aggregates

        public override void WriteStruct(MemberSchema member, ISerializableStruct value)
        {
            if (IsPayload(member))
            {
                _payloadWritten = true;
                _body.WriteRoot(member, value);
                return;
            }
            if (RouteOf(member) != HttpRoute.Body)
                throw NotBindable(member, "structure");
            Body(member).WriteStruct(member, value);
        }

        public override void WriteStringList(MemberSchema member, List<string> values)
        {
            // A query list is the caller's list, not a copy.
            if (_depth == 0 && _routes[member.Index] == HttpRoute.Query)
            {
                _request.ParameterCollection.Add(_names[member.Index], values);
                CountRequiredQuery(member);
                return;
            }
            base.WriteStringList(member, values);
        }

        public override void WriteStartList(MemberSchema member, int count)
        {
            if (_depth == 0)
            {
                _route = _routes[member.Index];
                switch (_route)
                {
                    case HttpRoute.Body:
                        Body(member).WriteStartList(member, count);
                        break;
                    case HttpRoute.Query:
                    case HttpRoute.Header:
                        StartBoundList(count).Member = member;
                        break;
                    default:
                        throw NotBindable(member, "list");
                }
            }
            else if (_route == HttpRoute.Body)
            {
                _body.WriteStartList(member, count);
            }
            else if (_depth == 1 && _route == HttpRoute.QueryParams)
            {
                // One entry of a map of lists: its elements are strings.
                StartBoundList(count);
            }
            else
            {
                throw new NotSupportedException("A header, query string parameter or label cannot hold a nested list.");
            }
            _depth++;
        }

        private Collections StartBoundList(int count)
        {
            var collections = Deferred;
            collections.ListValues = new List<string>(count);
            collections.TimestampList = false;
            return collections;
        }

        public override void WriteEndList()
        {
            _depth--;
            if (_route == HttpRoute.Body)
            {
                _body.WriteEndList();
            }
            else if (_depth == 0 && _route == HttpRoute.Query)
            {
                _request.ParameterCollection.Add(_names[_collections.Member.Index], _collections.ListValues);
                CountRequiredQuery(_collections.Member);
            }
            else if (_depth == 0)
            {
                // An http-date contains a comma, which the quoting of a header list would wrap in quotes.
                _request.Headers[_names[_collections.Member.Index]] = _collections.TimestampList ? string.Join(",", _collections.ListValues) : StringUtils.FromList(_collections.ListValues);
            }
            else
            {
                (_collections.QueryParamLists ??= new List<KeyValuePair<string, List<string>>>()).Add(
                    new KeyValuePair<string, List<string>>(_collections.QueryParamKey, _collections.ListValues));
            }
        }

        public override void WriteStartMap(MemberSchema member, int count)
        {
            if (_depth == 0)
            {
                _route = _routes[member.Index];
                if (_route == HttpRoute.Body)
                    Body(member).WriteStartMap(member, count);
                else if (_route != HttpRoute.QueryParams)
                    throw NotBindable(member, "map written this way");
            }
            else if (_route == HttpRoute.Body)
            {
                _body.WriteStartMap(member, count);
            }
            else
            {
                throw NotBindable(member, "map");
            }
            _depth++;
        }

        public override void WriteKey(string key)
        {
            if (_route == HttpRoute.QueryParams)
                Deferred.QueryParamKey = key;
            else
                _body.WriteKey(key);
        }

        public override void WriteEndMap()
        {
            _depth--;
            if (_route == HttpRoute.Body)
                _body.WriteEndMap();
        }

        public override void WriteStringMap(MemberSchema member, Dictionary<string, string> values)
        {
            switch (RouteOf(member))
            {
                case HttpRoute.Body:
                    Body(member).WriteStringMap(member, values);
                    break;
                case HttpRoute.PrefixHeaders:
                    Deferred.PrefixHeaders = values;
                    Deferred.Prefix = member.Http.PrefixHeaders;
                    break;
                case HttpRoute.QueryParams:
                    Deferred.QueryParams = values;
                    break;
                default:
                    throw NotBindable(member, "map");
            }
        }

        public override void WriteStructMap<T>(MemberSchema member, Dictionary<string, T> values)
        {
            if (RouteOf(member) != HttpRoute.Body)
                throw NotBindable(member, "map");
            Body(member).WriteStructMap(member, values);
        }

        #endregion

        #region Simple types

        public override void WriteBoolean(MemberSchema member, bool value)
        {
            var route = RouteOf(member);
            if (route == HttpRoute.Body)
                Body(member).WriteBoolean(member, value);
            else
                Bind(route, member, StringUtils.FromBool(value));
        }

        public override void WriteByte(MemberSchema member, sbyte value)
        {
            var route = RouteOf(member);
            if (route == HttpRoute.Body)
                Body(member).WriteByte(member, value);
            else
                Bind(route, member, StringUtils.FromSByte(value));
        }

        public override void WriteShort(MemberSchema member, short value)
        {
            var route = RouteOf(member);
            if (route == HttpRoute.Body)
                Body(member).WriteShort(member, value);
            else
                Bind(route, member, StringUtils.FromShort(value));
        }

        public override void WriteInteger(MemberSchema member, int value)
        {
            var route = RouteOf(member);
            if (route == HttpRoute.Body)
                Body(member).WriteInteger(member, value);
            else
                Bind(route, member, StringUtils.FromInt(value));
        }

        public override void WriteLong(MemberSchema member, long value)
        {
            var route = RouteOf(member);
            if (route == HttpRoute.Body)
                Body(member).WriteLong(member, value);
            else
                Bind(route, member, StringUtils.FromLong(value));
        }

        public override void WriteFloat(MemberSchema member, float value)
        {
            var route = RouteOf(member);
            if (route == HttpRoute.Body)
                Body(member).WriteFloat(member, value);
            else
                Bind(route, member, StringUtils.FromFloat(value));
        }

        public override void WriteDouble(MemberSchema member, double value)
        {
            var route = RouteOf(member);
            if (route == HttpRoute.Body)
                Body(member).WriteDouble(member, value);
            else
                Bind(route, member, StringUtils.FromDouble(value));
        }

        public override void WriteBigInteger(MemberSchema member, BigInteger value)
        {
            var route = RouteOf(member);
            if (route == HttpRoute.Body)
                Body(member).WriteBigInteger(member, value);
            else
                Bind(route, member, StringUtils.FromBigInteger(value));
        }

        public override void WriteBigDecimal(MemberSchema member, BigDecimal value)
        {
            var route = RouteOf(member);
            if (route == HttpRoute.Body)
                Body(member).WriteBigDecimal(member, value);
            else
                Bind(route, member, StringUtils.FromBigDecimal(value));
        }

        public override void WriteString(MemberSchema member, string value)
        {
            var route = RouteOf(member);
            switch (route)
            {
                case HttpRoute.Body:
                    Body(member).WriteString(member, value);
                    return;
                case HttpRoute.Payload:
                    _payloadWritten = true;
                    if (value != null)
                        _request.Content = Encoding.UTF8.GetBytes(value);
                    return;
                case HttpRoute.Query when value == null && member.IdempotencyToken:
                    // A query idempotency token is filled in when unset. A body one is the body writer's.
                    value = Guid.NewGuid().ToString();
                    break;
                case HttpRoute.Header when value != null && member.MediaType != null:
                    value = Convert.ToBase64String(Encoding.UTF8.GetBytes(value));
                    break;
            }
            Bind(route, member, value);
        }

        public override void WriteBlob(MemberSchema member, ReadOnlySpan<byte> value)
        {
            var route = RouteOf(member);
            if (route == HttpRoute.Payload)
            {
                SetPayloadStream(new MemoryStream(value.ToArray()));
            }
            else if (route == HttpRoute.Body)
            {
                Body(member).WriteBlob(member, value);
            }
            else
            {
#if NET8_0_OR_GREATER
                Bind(route, member, Convert.ToBase64String(value));
#else
                Bind(route, member, Convert.ToBase64String(value.ToArray()));
#endif
            }
        }

        public override void WriteBlob(MemberSchema member, MemoryStream value)
        {
            if (IsPayload(member))
                SetPayloadStream(value);
            else if (RouteOf(member) == HttpRoute.Body)
                Body(member).WriteBlob(member, value);
            else
                base.WriteBlob(member, value);
        }

        public override void WriteStream(MemberSchema member, Stream value)
        {
            if (IsPayload(member))
                SetPayloadStream(value);
            else if (RouteOf(member) == HttpRoute.Body)
                Body(member).WriteStream(member, value);
            else
                throw NotBindable(member, "stream");
        }

        // The caller's stream itself is the body.
        private void SetPayloadStream(Stream stream)
        {
            _payloadWritten = true;
            _request.ContentStream = stream;
        }

        public override void WriteTimestamp(MemberSchema member, DateTime value)
        {
            var route = RouteOf(member);
            if (route == HttpRoute.Body)
            {
                Body(member).WriteTimestamp(member, value);
                return;
            }
            if (_depth > 0)
                _collections.TimestampList = true;
            Bind(route, member, TimestampText(member, value, route));
        }

        public override void WriteDocument(MemberSchema member, Document value)
        {
            if (IsPayload(member))
            {
                _payloadWritten = true;
                _body.WriteDocument(null, value);
                return;
            }
            if (RouteOf(member) != HttpRoute.Body)
                throw NotBindable(member, "document");
            Body(member).WriteDocument(member, value);
        }

        public override void WriteNull(MemberSchema member)
        {
            // A null element of a sparse collection; a top-level member is never written as null.
            if (_depth == 0)
                return;
            if (_route == HttpRoute.Body)
                _body.WriteNull(member);
            else
                _collections.ListValues.Add(null);
        }

        #endregion
    }
}
