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
using System.Text;
using System.Text.Json;
using Amazon.Runtime.Serde.Internal.HttpBindings;

namespace Amazon.Runtime.Serde.Internal
{
    /// <summary>
    /// A structure member, list element, or map key or value: its name, its target shape, and the traits the codecs
    /// and protocols read. Traits are plain properties, so reading one is a field load with no lookup.
    /// </summary>
    /// <remarks>
    /// Traits are effective: the generator copies <c>timestampFormat</c>, <c>mediaType</c>, <c>sensitive</c>,
    /// <c>streaming</c> and <c>requiresLength</c> from the target shape onto a member that doesn't declare its own,
    /// so codecs read the member and never consult <see cref="Target"/> for them. <c>xmlName</c> and
    /// <c>xmlNamespace</c> stay where they were declared, because the XML rules treat a shape's and a member's
    /// differently. Constraint traits (<c>length</c>, <c>range</c>, <c>pattern</c>) are not carried; the SDK
    /// doesn't enforce them.
    /// </remarks>
    public sealed class MemberSchema
    {
        private readonly Func<Schema> _lazyTarget;
        private byte[] _utf8Name;
        private JsonEncodedName _encodedName;
        private Schema _target;

        public MemberSchema(string name, Schema target) : this(name)
        {
            _target = target ?? throw new ArgumentNullException(nameof(target));
        }

        /// <summary>
        /// The target is resolved on first use. For a member on a cycle in the shape graph (DynamoDB
        /// <c>AttributeValue</c>): the target's static schema field may still be null when this member is built.
        /// </summary>
        public MemberSchema(string name, Func<Schema> target) : this(name)
        {
            _lazyTarget = target ?? throw new ArgumentNullException(nameof(target));
        }

        private MemberSchema(string name)
        {
            Name = name ?? throw new ArgumentNullException(nameof(name));
        }

        /// <summary>The modeled member name, for example <c>TableName</c>; <c>member</c>, <c>key</c> or <c>value</c> in a collection.</summary>
        public string Name { get; }

        /// <summary>The name as UTF-8, matched against property names without decoding them. Built on first use.</summary>
        public ReadOnlySpan<byte> Utf8Name => _utf8Name ?? (_utf8Name = Encoding.UTF8.GetBytes(Name));

        /// <summary>The name encoded for the JSON writer. Built on first use.</summary>
        public JsonEncodedText EncodedName => (_encodedName ?? (_encodedName = new JsonEncodedName(JsonEncodedText.Encode(Name)))).Value;

        /// <summary>Position in the parent structure, or -1 for a collection member.</summary>
        public int Index { get; internal set; } = -1;

        public Schema Target => _target ??= _lazyTarget();

        /// <summary>The element member when this member targets a list, else null.</summary>
        public MemberSchema ListMember => Target is ListSchema list ? list.Member : null;

        /// <summary>The key member when this member targets a map, else null.</summary>
        public MemberSchema MapKey => Target is MapSchema map ? map.Key : null;

        /// <summary>The value member when this member targets a map, else null.</summary>
        public MemberSchema MapValue => Target is MapSchema map ? map.Value : null;

        // Type refinement and behavior

        /// <summary>The <c>required</c> trait. Enforced only for HTTP labels and query strings.</summary>
        public bool Required { get; init; }

        // TODO: a legacy generator customization, not a Smithy trait. Remove it with the legacy marshallers; the member is public, so mark it [Obsolete] for a release first.
        /// <summary>
        /// The .NET property name, when it differs from <see cref="Name"/> (a camelCase model member). The generator sets it
        /// only on the members a protocol can fail a request over, labels and required query members, so the failure
        /// names the property the caller sets.
        /// </summary>
        public string PropertyName { get; init; }

        /// <summary>The <c>idempotencyToken</c> trait: a null value is written as a new GUID.</summary>
        public bool IdempotencyToken { get; init; }

        /// <summary>The <c>sensitive</c> trait, for redaction in logs.</summary>
        public bool Sensitive { get; init; }

        // Serialization

        /// <summary>The <c>timestampFormat</c> trait, or null for the default of the protocol and binding location.</summary>
        public TimestampFormat? TimestampFormat { get; init; }

        /// <summary>The <c>mediaType</c> trait: the content type of a payload; a header string with one is base64-encoded.</summary>
        public string MediaType { get; init; }

        // The traits only some members have are grouped, one reference each, so a member that has none of a group (most
        // members) pays one pointer for it and not a field for each trait. An unset group reads as an empty one, so a
        // reader can write member.Http.Header without a null check.

        private JsonMemberTraits _json;
        private XmlMemberTraits _xml;
        private QueryMemberTraits _query;
        private HttpMemberBinding _http;
        private StreamingTraits _streaming;

        /// <summary>The JSON traits (<c>jsonName</c>).</summary>
        public JsonMemberTraits Json { get => _json ?? JsonMemberTraits.None; init => _json = value; }

        /// <summary>The XML traits (<c>xmlName</c>, <c>xmlAttribute</c>, <c>xmlFlattened</c>, <c>xmlNamespace</c>).</summary>
        public XmlMemberTraits Xml { get => _xml ?? XmlMemberTraits.None; init => _xml = value; }

        /// <summary>The ec2Query traits.</summary>
        public QueryMemberTraits Query { get => _query ?? QueryMemberTraits.None; init => _query = value; }

        /// <summary>The HTTP bindings: where the HTTP protocols put the member.</summary>
        public HttpMemberBinding Http
        {
            get => _http ?? HttpMemberBinding.None;
            init
            {
                _http = value;
                RequestRoute = value == null ? HttpRoute.Body : HttpBindingInfo.GetRequestRoute(value);
            }
        }

        /// <summary>The request route computed from the member's HTTP traits when the schema is built.</summary>
        internal HttpRoute RequestRoute { get; private init; }

        /// <summary>The streaming and event stream traits.</summary>
        public StreamingTraits Streaming { get => _streaming ?? StreamingTraits.None; init => _streaming = value; }

        /// <summary>
        /// The <c>jsonName</c> as UTF-8, or the member name when there is none. Read for every member on every JSON read, so it
        /// is kept here and does not go through <see cref="Json"/>.
        /// </summary>
        public ReadOnlySpan<byte> Utf8JsonName => _json != null && _json.Name != null ? _json.Utf8Name : Utf8Name;

        /// <summary>The <c>jsonName</c> encoded once for the JSON writer, or the encoded member name when there is none.</summary>
        public JsonEncodedText EncodedJsonName => _json != null && _json.Name != null ? _json.EncodedName : EncodedName;

        // TODO: an Extra dictionary for traits without a property, null for almost every member (the SEP's handling
        // of unknown traits; needed once customers build schemas for models the SDK doesn't know).
    }
}
