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
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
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
    /// Reads one value from its text form, the counterpart of <see cref="StringShapeWriter"/> for a response header.
    /// The HTTP binding reader calls <see cref="Set"/> with the header's value, then the model reads it with the
    /// method for the member's type.
    /// </summary>
    /// <remarks>
    /// Values are converted with the invariant culture: <c>bool.Parse</c>, and <c>DateTime.Parse</c> as UTC for
    /// <see cref="TimestampFormat.DateTime"/> and <see cref="TimestampFormat.HttpDate"/>. A value that doesn't parse throws a
    /// <see cref="FormatException"/> or <see cref="OverflowException"/>, which the pipeline wraps.
    /// A list is read through <see cref="MultiValueHeaderParser"/>, so quoted elements and RFC 822 timestamps with their
    /// comma work. A structure or document has no text form, and a map only as the headers of <see cref="SetMap"/>.
    /// </remarks>
    internal sealed class StringShapeReader : ShapeReader
    {
        private readonly TimestampFormat _defaultTimestampFormat;
        private readonly bool _base64MediaType;
        private string _value;
        private IEnumerable<KeyValuePair<string, string>> _headers;

        /// <param name="defaultTimestampFormat">Used by a timestamp member without a <c>timestampFormat</c> of its own; <see cref="TimestampFormat.HttpDate"/> for headers.</param>
        /// <param name="base64MediaType">A string member with a <c>mediaType</c> is base64 of its UTF-8 bytes; see <see cref="StringShapeWriter"/>.</param>
        public StringShapeReader(TimestampFormat defaultTimestampFormat, bool base64MediaType = false)
        {
            _defaultTimestampFormat = defaultTimestampFormat;
            _base64MediaType = base64MediaType;
        }

        /// <summary>The text the next read converts. Null reads as no value.</summary>
        public void Set(string value)
        {
            _value = value;
            _headers = null;
        }

        /// <summary>
        /// The headers an <c>httpPrefixHeaders</c> member collects, as pairs of name (without the prefix) and value. The
        /// next <see cref="ReadMap{TValue}"/> builds a new dictionary from them.
        /// </summary>
        public void SetMap(IEnumerable<KeyValuePair<string, string>> headers)
        {
            _value = null;
            _headers = headers;
        }

        public override void ReadInto(ISerializableStruct target)
        {
            throw new NotSupportedException("A header cannot hold a structure; the HTTP binding reader reads the body.");
        }

        #region Simple types

        public override bool? ReadBoolean(MemberSchema member) => _value == null ? default(bool?) : bool.Parse(_value);

        public override sbyte? ReadByte(MemberSchema member) => _value == null ? default(sbyte?) : ParseByte(_value);

        public override short? ReadShort(MemberSchema member) => _value == null ? default(short?) : ParseShort(_value);

        public override int? ReadInteger(MemberSchema member) => _value == null ? default(int?) : ParseInteger(_value);

        public override long? ReadLong(MemberSchema member) => _value == null ? default(long?) : ParseLong(_value);

        public override float? ReadFloat(MemberSchema member) => _value == null ? default(float?) : ParseFloat(_value);

        public override double? ReadDouble(MemberSchema member) => _value == null ? default(double?) : ParseDouble(_value);

        public override BigInteger? ReadBigInteger(MemberSchema member) => _value == null ? default(BigInteger?) : ParseBigInteger(_value);

        public override BigDecimal? ReadBigDecimal(MemberSchema member) => _value == null ? default(BigDecimal?) : ParseBigDecimal(_value);

        public override string ReadString(MemberSchema member)
        {
            if (_value != null && _base64MediaType && member?.MediaType != null)
            {
                return DecodeBase64Text(_value);
            }

            return _value;
        }

        private static string DecodeBase64Text(string value)
        {
            var bytes = Convert.FromBase64String(value);
            return Encoding.UTF8.GetString(bytes, 0, bytes.Length);
        }

        public override MemoryStream ReadBlob(MemberSchema member) => _value == null ? null : new MemoryStream(Convert.FromBase64String(_value));

        public override DateTime? ReadTimestamp(MemberSchema member)
        {
            return _value == null ? default(DateTime?) : ParseTimestamp(_value, member?.TimestampFormat ?? _defaultTimestampFormat);
        }

        public override Document ReadDocument(MemberSchema member) => throw new NotSupportedException($"A document cannot be read from a header (member '{member?.Name}').");

        #endregion

        #region Aggregates

        public override T ReadStruct<T>(MemberSchema member) => throw new NotSupportedException($"A structure cannot be read from a header (member '{member?.Name}').");

        public override Dictionary<string, TValue> ReadMap<TValue>(MemberSchema member)
        {
            if (_headers == null)
            {
                throw new NotSupportedException($"A map cannot be read from a header, except the headers of httpPrefixHeaders (member '{member?.Name}').");
            }

            // The only map a header holds is the prefix headers, by name to value: TValue is string.
            Dictionary<string, TValue> map = null;
            foreach (var header in _headers)
            {
                (map ?? (map = new Dictionary<string, TValue>()))[header.Key] = (TValue)(object)header.Value;
            }
            return map;
        }

        /// <summary>
        /// A header list: comma-separated, with quoting for strings. A plain <see cref="List{T}"/> as
        /// <see cref="MultiValueHeaderParser"/> returns, not the schema's <c>AlwaysSendList</c>, so an empty header
        /// stays unset under <see cref="AWSConfigs.InitializeCollections"/>. Element types are the
        /// ones the generator accepts for a header list: strings, the value types and timestamps.
        /// </summary>
        public override List<T> ReadList<T>(MemberSchema member) => (List<T>)ReadHeaderList(member);

        private IList ReadHeaderList(MemberSchema member)
        {
            if (_value == null)
            {
                return null;
            }

            var element = member?.ListMember;
            if (element == null)
            {
                throw new ArgumentException($"Member '{member?.Name}' is not a list.", nameof(member));
            }

            switch (element.Target.Type)
            {
                case ShapeType.String:
                    var strings = MultiValueHeaderParser.ToStringList(_value);
                    if (_base64MediaType && element.MediaType != null)
                    {
                        for (var i = 0; i < strings.Count; i++)
                        {
                            strings[i] = DecodeBase64Text(strings[i]);
                        }
                    }
                    return strings;
                case ShapeType.Boolean:
                    return ParseList(_value, s => bool.Parse(s));
                case ShapeType.Byte:
                    return ParseList(_value, ParseByte);
                case ShapeType.Short:
                    return ParseList(_value, ParseShort);
                case ShapeType.Integer:
                    return ParseList(_value, ParseInteger);
                case ShapeType.Long:
                    return ParseList(_value, ParseLong);
                case ShapeType.Float:
                    return ParseList(_value, ParseFloat);
                case ShapeType.Double:
                    return ParseList(_value, ParseDouble);
                case ShapeType.BigInteger:
                    return ParseList(_value, ParseBigInteger);
                case ShapeType.BigDecimal:
                    return ParseList(_value, ParseBigDecimal);
                case ShapeType.Timestamp:
                    return ParseTimestampList(_value, element.TimestampFormat ?? member.TimestampFormat ?? _defaultTimestampFormat);
                default:
                    throw new NotSupportedException($"A list of {element.Target.Type} cannot be read from a header (member '{member.Name}').");
            }
        }

        #endregion

        #region Parsing

        private static sbyte ParseByte(string s) => sbyte.Parse(s, CultureInfo.InvariantCulture);

        private static short ParseShort(string s) => short.Parse(s, CultureInfo.InvariantCulture);

        private static int ParseInteger(string s) => int.Parse(s, CultureInfo.InvariantCulture);

        private static long ParseLong(string s) => long.Parse(s, CultureInfo.InvariantCulture);

        private static float ParseFloat(string s) => float.Parse(s, CultureInfo.InvariantCulture);

        private static double ParseDouble(string s) => double.Parse(s, CultureInfo.InvariantCulture);

        private static BigInteger ParseBigInteger(string s) => BigInteger.Parse(s, NumberStyles.Integer, CultureInfo.InvariantCulture);

        private static BigDecimal ParseBigDecimal(string s) => BigDecimal.Parse(s, CultureInfo.InvariantCulture);

        // A header with no elements is an empty list; the elements are separated by commas and padded with spaces.
        private static List<T> ParseList<T>(string header, Func<string, T> parse)
        {
            var value = header.Trim();
            if (value.Length == 0)
            {
                return new List<T>();
            }

            return value.Split(',').Select(item => parse(item.Trim())).ToList();
        }

        private static DateTime ParseTimestamp(string value, TimestampFormat format)
        {
            switch (format)
            {
                case TimestampFormat.EpochSeconds:
                    // Whole seconds first; the format also allows a fraction.
                    return int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var seconds)
                        ? AWSSDKUtils.ConvertFromUnixEpochSeconds(seconds)
                        : AWSSDKUtils.ConvertFromUnixDecimalEpochSeconds(decimal.Parse(value, NumberStyles.Float, CultureInfo.InvariantCulture));
                case TimestampFormat.EpochMilliseconds:
                    return AWSSDKUtils.ConvertFromUnixEpochMilliseconds(long.Parse(value, CultureInfo.InvariantCulture));
                default:
                    return DateTime.Parse(value, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal);
            }
        }

        private static List<DateTime> ParseTimestampList(string header, TimestampFormat format)
        {
            switch (format)
            {
                case TimestampFormat.HttpDate:
                    return MultiValueHeaderParser.ToDateTimeList(header, "RFC822");
                case TimestampFormat.DateTime:
                    return MultiValueHeaderParser.ToDateTimeList(header, "ISO8601");
                case TimestampFormat.EpochSeconds:
                    return MultiValueHeaderParser.ToDateTimeList(header, "UnixTimestamp");
                default:
                    throw new NotSupportedException($"A header list of timestamps cannot use {format}.");
            }
        }

        #endregion
    }
}
