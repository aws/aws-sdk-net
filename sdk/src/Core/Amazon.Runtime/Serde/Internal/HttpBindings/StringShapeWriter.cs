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
using System.Numerics;
using System.Text;
using Amazon.Extensions.Numerics;
using Amazon.Runtime.Documents;
using Amazon.Runtime.Internal.Util;
using Amazon.Runtime.Serde;
using Amazon.Runtime.Serde.Internal;
using Amazon.Util;

namespace Amazon.Runtime.Serde.Internal.HttpBindings
{
    /// <summary>
    /// Writes one value to its text form, for the parts of an HTTP message that are not the body: a header, a query
    /// string parameter or a URI label. The HTTP binding writer owns an instance, calls the write method for a
    /// member's type, and takes the text from <see cref="Value"/> or <see cref="Values"/>.
    /// </summary>
    /// <remarks>
    /// The text uses the invariant culture, lower-case booleans and base64 blobs (see <see cref="StringUtils"/>). A timestamp uses the member's <c>timestampFormat</c>, else the default the
    /// writer was created with: <see cref="TimestampFormat.HttpDate"/> for headers, <see cref="TimestampFormat.DateTime"/>
    /// for query strings and labels. A list is written as a start, its elements and an end, without a nested list.
    /// Structures, maps and documents have no text form; the binding writer handles the maps of
    /// <c>httpPrefixHeaders</c> and <c>httpQueryParams</c> itself.
    /// </remarks>
    internal sealed class StringShapeWriter : ShapeWriter
    {
        private readonly TimestampFormat _defaultTimestampFormat;
        private readonly bool _base64MediaType;
        private readonly List<string> _values = new List<string>();
        private string _value;
        private bool _inList;
        private bool _timestampList;

        /// <param name="defaultTimestampFormat">Used by a timestamp member without a <c>timestampFormat</c> of its own.</param>
        /// <param name="base64MediaType">
        /// A string member with a <c>mediaType</c> is written as base64 of its UTF-8 bytes, which is how a header carries JSON.
        /// True for headers only: a query string or label with a media type is plain text.
        /// </param>
        public StringShapeWriter(TimestampFormat defaultTimestampFormat, bool base64MediaType = false)
        {
            _defaultTimestampFormat = defaultTimestampFormat;
            _base64MediaType = base64MediaType;
        }

        /// <summary>
        /// The text of the last value written: a scalar as is, null for a null; a list as one header value, its
        /// non-empty elements comma-separated and quoted where RFC 7230 requires (<see cref="StringUtils.FromList(IEnumerable{string})"/>);
        /// a list of timestamps is joined as it is, unquoted.
        /// </summary>
        public string Value => _value;

        /// <summary>
        /// The elements of the last list written, for a query string that repeats the parameter; a scalar is one
        /// element, a null scalar none. A null list element is kept as null. Valid until the next write or <see cref="Reset"/>.
        /// </summary>
        public IReadOnlyList<string> Values => _values;

        /// <summary>Forgets what was written, so the writer can be reused for the next member.</summary>
        public void Reset()
        {
            _values.Clear();
            _value = null;
            _inList = false;
            _timestampList = false;
        }

        public override void Flush() { }

        protected override void Dispose(bool disposing) { }

        private void Set(string text)
        {
            if (_inList)
            {
                _values.Add(text);
                return;
            }

            _values.Clear();
            if (text != null)
            {
                _values.Add(text);
            }
            _value = text;
        }

        #region Aggregates

        public override void WriteStartList(MemberSchema member, int count)
        {
            if (_inList)
            {
                throw new NotSupportedException("A header, query string parameter or label cannot hold a nested list.");
            }

            _values.Clear();
            _value = null;
            _inList = true;
            _timestampList = false;
        }

        public override void WriteEndList()
        {
            _inList = false;

            // A list of timestamps is joined as it is: an http-date contains a comma, which the quoting of a header
            // list would wrap in quotes, so the list is joined without quoting.
            _value = _timestampList ? string.Join(",", _values) : StringUtils.FromList(_values);
        }

        public override void WriteStruct(MemberSchema member, ISerializableStruct value) => throw new NotSupportedException($"A structure cannot be written to a header, query string parameter or label (member '{member?.Name}').");

        public override void WriteStartMap(MemberSchema member, int count) => throw new NotSupportedException($"A map cannot be written to a header, query string parameter or label (member '{member?.Name}').");

        public override void WriteKey(string key) => throw new NotSupportedException("A map cannot be written to a header, query string parameter or label.");

        public override void WriteEndMap() => throw new NotSupportedException("A map cannot be written to a header, query string parameter or label.");

        public override void WriteStringMap(MemberSchema member, Dictionary<string, string> values) => throw new NotSupportedException($"A map cannot be written to a header, query string parameter or label (member '{member?.Name}').");

        public override void WriteStructMap<T>(MemberSchema member, Dictionary<string, T> values) => throw new NotSupportedException($"A map cannot be written to a header, query string parameter or label (member '{member?.Name}').");

        public override void WriteDocument(MemberSchema member, Document value) => throw new NotSupportedException($"A document cannot be written to a header, query string parameter or label (member '{member?.Name}').");

        #endregion

        #region Simple types

        public override void WriteBoolean(MemberSchema member, bool value) => Set(StringUtils.FromBool(value));

        public override void WriteByte(MemberSchema member, sbyte value) => Set(StringUtils.FromSByte(value));

        public override void WriteShort(MemberSchema member, short value) => Set(StringUtils.FromShort(value));

        public override void WriteInteger(MemberSchema member, int value) => Set(StringUtils.FromInt(value));

        public override void WriteLong(MemberSchema member, long value) => Set(StringUtils.FromLong(value));

        public override void WriteFloat(MemberSchema member, float value) => Set(StringUtils.FromFloat(value));

        public override void WriteDouble(MemberSchema member, double value) => Set(StringUtils.FromDouble(value));

        public override void WriteBigInteger(MemberSchema member, BigInteger value) => Set(StringUtils.FromBigInteger(value));

        public override void WriteBigDecimal(MemberSchema member, BigDecimal value) => Set(StringUtils.FromBigDecimal(value));

        public override void WriteString(MemberSchema member, string value)
        {
            if (value != null && _base64MediaType && member?.MediaType != null)
            {
                value = Convert.ToBase64String(Encoding.UTF8.GetBytes(value));
            }

            Set(value);
        }

        public override void WriteBlob(MemberSchema member, ReadOnlySpan<byte> value)
        {
#if NET8_0_OR_GREATER
            Set(Convert.ToBase64String(value));
#else
            Set(Convert.ToBase64String(value.ToArray()));
#endif
        }

        public override void WriteTimestamp(MemberSchema member, DateTime value)
        {
            _timestampList |= _inList;
            var format = member?.TimestampFormat ?? _defaultTimestampFormat;
            switch (format)
            {
                case TimestampFormat.EpochSeconds:
                    Set(StringUtils.FromDateTimeToUnixTimestamp(value));
                    break;
                case TimestampFormat.EpochMilliseconds:
                    Set(StringUtils.FromLong(AWSSDKUtils.ConvertToUnixEpochMilliseconds(value)));
                    break;
                case TimestampFormat.DateTime:
                    Set(StringUtils.FromDateTimeToISO8601WithOptionalMs(value));
                    break;
                case TimestampFormat.HttpDate:
                    Set(StringUtils.FromDateTimeToRFC822(value));
                    break;
                case TimestampFormat.DateTimeNoMilliseconds:
                    Set(StringUtils.FromDateTimeToISO8601NoMs(value));
                    break;
                default:
                    // An unknown format is an error: falling through would leave Value holding the previous member's text.
                    throw new NotSupportedException($"A timestamp in the format {format} cannot be written to a header, query string parameter or label (member '{member?.Name}').");
            }
        }

        /// <summary>A null element of a sparse list.</summary>
        public override void WriteNull(MemberSchema member) => Set(null);

        #endregion
    }
}
