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
using Amazon.Util;

namespace Amazon.Runtime.Serde.Internal.HttpBindings
{
    /// <summary>
    /// Reads the members a response binds to its HTTP message: a header's text, the headers an <c>httpPrefixHeaders</c>
    /// member collects, the status code, and the <c>httpPayload</c> value the protocol has already read from the body.
    /// The protocol calls <see cref="Set"/> with the value, then the model reads it with the method for the member's type.
    /// One instance serves every such member of a response.
    /// </summary>
    /// <remarks>
    /// Header text is converted with the invariant culture: <c>bool.Parse</c>, and <c>DateTime.Parse</c> as UTC for
    /// <see cref="TimestampFormat.DateTime"/> and <see cref="TimestampFormat.HttpDate"/>, the default for a timestamp
    /// member without a format. A header string with a <c>mediaType</c> is base64 of its UTF-8 bytes. A value that
    /// doesn't parse throws a <see cref="FormatException"/> or <see cref="OverflowException"/>, which the protocol wraps.
    /// A list is read through <see cref="MultiValueHeaderParser"/>, so quoted elements and RFC 822 timestamps with their
    /// comma work.
    /// </remarks>
    internal sealed class HttpMessageReader : ShapeReader
    {
        // A header's text, the prefix headers by name, or the payload value: a string, MemoryStream, Stream, structure
        // or boxed document.
        private object _value;

        /// <summary>The value the next read returns or converts. Null reads as no value.</summary>
        public void Set(object value) => _value = value;

        private string Text => (string)_value;

        public override void ReadInto(ISerializableStruct target)
        {
            throw new NotSupportedException("A header cannot hold a structure; the HTTP binding reader reads the body.");
        }

        #region Simple types

        public override bool? ReadBoolean(MemberSchema member) => _value == null ? default(bool?) : bool.Parse(Text);

        public override sbyte? ReadByte(MemberSchema member) => _value == null ? default(sbyte?) : ParseByte(Text);

        public override short? ReadShort(MemberSchema member) => _value == null ? default(short?) : ParseShort(Text);

        public override int? ReadInteger(MemberSchema member) => _value == null ? default(int?) : ParseInteger(Text);

        public override long? ReadLong(MemberSchema member) => _value == null ? default(long?) : ParseLong(Text);

        public override float? ReadFloat(MemberSchema member) => _value == null ? default(float?) : ParseFloat(Text);

        public override double? ReadDouble(MemberSchema member) => _value == null ? default(double?) : ParseDouble(Text);

        public override BigInteger? ReadBigInteger(MemberSchema member) => _value == null ? default(BigInteger?) : ParseBigInteger(Text);

        public override BigDecimal? ReadBigDecimal(MemberSchema member) => _value == null ? default(BigDecimal?) : ParseBigDecimal(Text);

        public override string ReadString(MemberSchema member)
        {
            // A header string with a media type is base64; a text payload is the text itself.
            if (_value != null && member.MediaType != null && !member.Http.Payload)
            {
                return DecodeBase64Text(Text);
            }

            return Text;
        }

        private static string DecodeBase64Text(string value)
        {
            var bytes = Convert.FromBase64String(value);
            return Encoding.UTF8.GetString(bytes, 0, bytes.Length);
        }

        public override MemoryStream ReadBlob(MemberSchema member) => _value == null ? null : _value as MemoryStream ?? new MemoryStream(Convert.FromBase64String(Text));

        public override Stream ReadStream(MemberSchema member) => (Stream)_value;

        public override DateTime? ReadTimestamp(MemberSchema member)
        {
            return _value == null ? default(DateTime?) : ParseTimestamp(Text, member.TimestampFormat ?? TimestampFormat.HttpDate);
        }

        public override Document ReadDocument(MemberSchema member) => _value is Document document ? document : throw new NotSupportedException($"A document cannot be read from a header (member '{member?.Name}').");

        #endregion

        #region Aggregates

        public override T ReadStruct<T>(MemberSchema member) => _value is T value ? value : throw new NotSupportedException($"A structure cannot be read from a header (member '{member?.Name}').");

        public override Dictionary<string, TValue> ReadMap<TValue>(MemberSchema member)
        {
            if (!(_value is Dictionary<string, string> headers))
            {
                throw new NotSupportedException($"A map cannot be read from a header, except the headers of httpPrefixHeaders (member '{member?.Name}').");
            }

            // The only map a header holds is the prefix headers, by name to value: TValue is string.
            return (Dictionary<string, TValue>)(object)headers;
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
                    var strings = MultiValueHeaderParser.ToStringList(Text);
                    if (element.MediaType != null)
                    {
                        for (var i = 0; i < strings.Count; i++)
                        {
                            strings[i] = DecodeBase64Text(strings[i]);
                        }
                    }
                    return strings;
                case ShapeType.Boolean:
                    return ParseList(Text, s => bool.Parse(s));
                case ShapeType.Byte:
                    return ParseList(Text, ParseByte);
                case ShapeType.Short:
                    return ParseList(Text, ParseShort);
                case ShapeType.Integer:
                    return ParseList(Text, ParseInteger);
                case ShapeType.Long:
                    return ParseList(Text, ParseLong);
                case ShapeType.Float:
                    return ParseList(Text, ParseFloat);
                case ShapeType.Double:
                    return ParseList(Text, ParseDouble);
                case ShapeType.BigInteger:
                    return ParseList(Text, ParseBigInteger);
                case ShapeType.BigDecimal:
                    return ParseList(Text, ParseBigDecimal);
                case ShapeType.Timestamp:
                    return ParseTimestampList(Text, element.TimestampFormat ?? member.TimestampFormat ?? TimestampFormat.HttpDate);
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
                case TimestampFormat.HttpDate when DateTime.TryParseExact(value, "r", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date):
                    // The exact form of an HTTP date, which the runtime parses much faster; the GMT time it gives is UTC.
                    // Any other form takes the general parse below.
                    return DateTime.SpecifyKind(date, DateTimeKind.Utc);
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
