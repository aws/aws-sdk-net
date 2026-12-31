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
using System.Globalization;
using System.Text;
using System.IO;

using Amazon.Extensions.Numerics;
using Amazon.Util;
using System.Linq;
using System.Diagnostics.CodeAnalysis;
using System.Buffers;
using System.Numerics;
using System.Text.Json;

namespace Amazon.Runtime.Internal.Util
{
    /// <summary>
    /// Utilities for converting objects to strings or strings to objects. Used by the marshaller classes.
    /// </summary>
    public static class StringUtils
    {
        private static readonly Encoding UTF_8 = Encoding.UTF8;
        private static readonly char[] rfc7230HeaderFieldValueDelimeters = "\"(),/:;<=>?@[\\]{}".ToCharArray();

        public static string FromString(String value)
        {
            return value;
        }

        public static string FromStringWithSlashEncoding(String value)
        {
            return AWSSDKUtils.UrlEncodeSlash(FromString(value));
        }

        public static string FromString(ConstantClass value)
        {
            return value == null ? "" : value.Intern().Value;
        }

        /// <summary>
        /// Returns the contents of a MemoryStream as a Base64-encoded string.
        /// </summary>
        /// <remarks>
        /// This method always encodes the entire contents of the MemoryStream, regardless of
        /// the current <see cref="MemoryStream.Position"/>. When <see cref="MemoryStream.TryGetBuffer"/>
        /// succeeds, the underlying buffer is accessed directly without modifying the stream.
        /// When TryGetBuffer fails (e.g., for MemoryStreams wrapping a byte array), the stream's
        /// <see cref="MemoryStream.Position"/> is reset to 0 before reading. In this fallback case,
        /// the caller's stream position will be modified as a side effect.
        /// </remarks>
        /// <param name="value">The MemoryStream containing the binary data to encode.</param>
        public static string FromMemoryStream(MemoryStream value)
        {
            if (value.TryGetBuffer(out var buffer))
            {
                return Convert.ToBase64String(buffer.Array, buffer.Offset, buffer.Count);
            }
            else
            {
                var array = ArrayPool<byte>.Shared.Rent((int)value.Length);
                try
                {
                    value.Position = 0;
                    value.Read(array, 0, (int)value.Length);
                    return Convert.ToBase64String(array, 0, (int)value.Length);
                }
                finally
                {
                    ArrayPool<byte>.Shared.Return(array);
                }
            }
        }

        /// <summary>
        /// Writes the contents of a MemoryStream as a Base64-encoded JSON string value
        /// directly to a Utf8JsonWriter, avoiding the intermediate Base64 string allocation
        /// that would occur when using <see cref="FromMemoryStream"/> with WriteStringValue.
        /// </summary>
        /// <remarks>
        /// This method always encodes the entire contents of the MemoryStream, regardless of
        /// the current <see cref="MemoryStream.Position"/>. When <see cref="MemoryStream.TryGetBuffer"/>
        /// succeeds, the underlying buffer is accessed directly without modifying the stream.
        /// When TryGetBuffer fails (e.g., for MemoryStreams wrapping a byte array), the stream's
        /// <see cref="MemoryStream.Position"/> is reset to 0 before reading. In this fallback case,
        /// the caller's stream position will be modified as a side effect.
        /// </remarks>
        /// <param name="writer">The Utf8JsonWriter to write to.</param>
        /// <param name="value">The MemoryStream containing the binary data to encode.</param>
        public static void WriteBase64StringValue(Utf8JsonWriter writer, MemoryStream value)
        {
            if (value.TryGetBuffer(out var buffer))
            {
                writer.WriteBase64StringValue(new ReadOnlySpan<byte>(buffer.Array, buffer.Offset, buffer.Count));
            }
            else
            {
                var array = ArrayPool<byte>.Shared.Rent((int)value.Length);
                try
                {
                    value.Position = 0;
                    // MemoryStream.Read is backed by an in-memory byte array and always returns the full requested byte count in a single call,
                    // so there is no need to handle partial reads in a loop.
                    // See: https://github.com/dotnet/runtime/blob/960dca4391a731a20b25a92cdb500ef737bfcbbd/src/libraries/System.Private.CoreLib/src/System/IO/MemoryStream.cs#L320
                    value.Read(array, 0, (int)value.Length);
                    writer.WriteBase64StringValue(new ReadOnlySpan<byte>(array, 0, (int)value.Length));
                }
                finally
                {
                    ArrayPool<byte>.Shared.Return(array);
                }
            }
        }

        public static string FromInt(int value)
        {
            return value.ToString(CultureInfo.InvariantCulture);
        }

        public static string FromInt(int? value)
        {
            if (!value.HasValue)
            {
                return null;
            }

            return value.Value.ToString(CultureInfo.InvariantCulture);
        }

        public static string FromSByte(sbyte value)
        {
            return value.ToString(CultureInfo.InvariantCulture);
        }

        public static string FromSByte(sbyte? value)
        {
            if (!value.HasValue)
            {
                return null;
            }

            return value.Value.ToString(CultureInfo.InvariantCulture);
        }

        public static string FromShort(short value)
        {
            return value.ToString(CultureInfo.InvariantCulture);
        }

        public static string FromShort(short? value)
        {
            if (!value.HasValue)
            {
                return null;
            }

            return value.Value.ToString(CultureInfo.InvariantCulture);
        }

        public static string FromBigInteger(BigInteger value)
        {
            return FromBigInteger(value, NumericConversionLimits.DefaultMaxNumericConversionDigits);
        }

        /// <summary>
        /// Converts a <see cref="BigInteger"/> to its decimal text, enforcing the conversion digit limit configured
        /// on the client that is sending <paramref name="request"/>.
        /// </summary>
        public static string FromBigInteger(BigInteger value, IRequest request)
        {
            return FromBigInteger(value, NumericConversionLimits.For(request));
        }

        private static string FromBigInteger(BigInteger value, int maxNumericConversionDigits)
        {
            NumericConversionLimits.EnsureMagnitudeWithinLimit(value, maxNumericConversionDigits);
            return value.ToString(CultureInfo.InvariantCulture);
        }

        public static string FromBigInteger(BigInteger? value)
        {
            if (!value.HasValue)
            {
                return null;
            }

            return FromBigInteger(value.Value);
        }

        /// <summary>
        /// Writes a <see cref="BigInteger"/> as a JSON number containing all of its digits.
        /// </summary>
        /// <param name="writer">The JSON writer.</param>
        /// <param name="value">The value to write.</param>
        public static void WriteBigIntegerValue(Utf8JsonWriter writer, BigInteger value)
        {
            // Utf8JsonWriter has no BigInteger overload, and going through double or decimal would lose digits.
            writer.WriteRawValue(FromBigInteger(value));
        }

        /// <summary>
        /// Writes a <see cref="BigInteger"/> as a JSON number containing all of its digits, enforcing the
        /// conversion digit limit configured on the client that is sending <paramref name="request"/>.
        /// </summary>
        public static void WriteBigIntegerValue(Utf8JsonWriter writer, BigInteger value, IRequest request)
        {
            writer.WriteRawValue(FromBigInteger(value, request));
        }

        /// <summary>
        /// Converts a <see cref="BigDecimal"/> to the decimal text the Full Numeric Type Support specification
        /// requires, keeping every digit and the scale. Plain text is used when the scale is zero or positive and
        /// the value is not very small (1.50 stays "1.50"); otherwise scientific notation is used, because plain
        /// text would drop a negative scale on a round trip and would materialize a padding zero per place for a
        /// large scale.
        /// </summary>
        public static string FromBigDecimal(BigDecimal value)
        {
            return FromBigDecimal(value, NumericConversionLimits.DefaultMaxNumericConversionDigits);
        }

        /// <summary>
        /// Converts a <see cref="BigDecimal"/> to the decimal text the specification requires, enforcing the
        /// conversion digit limit configured on the client that is sending <paramref name="request"/>.
        /// </summary>
        public static string FromBigDecimal(BigDecimal value, IRequest request)
        {
            return FromBigDecimal(value, NumericConversionLimits.For(request));
        }

        private static string FromBigDecimal(BigDecimal value, int maxNumericConversionDigits)
        {
            NumericConversionLimits.EnsureMagnitudeWithinLimit(value.UnscaledValue, maxNumericConversionDigits);
            return value.ToString(CultureInfo.InvariantCulture);
        }

        public static string FromBigDecimal(BigDecimal? value)
        {
            if (!value.HasValue)
            {
                return null;
            }

            return FromBigDecimal(value.Value);
        }

        /// <summary>
        /// Writes a <see cref="BigDecimal"/> as a JSON number containing all of its digits.
        /// </summary>
        /// <param name="writer">The JSON writer.</param>
        /// <param name="value">The value to write.</param>
        public static void WriteBigDecimalValue(Utf8JsonWriter writer, BigDecimal value)
        {
            // Utf8JsonWriter has no BigDecimal overload, and going through double or decimal would lose digits.
            writer.WriteRawValue(FromBigDecimal(value));
        }

        /// <summary>
        /// Writes a <see cref="BigDecimal"/> as a JSON number containing all of its digits, enforcing the
        /// conversion digit limit configured on the client that is sending <paramref name="request"/>.
        /// </summary>
        public static void WriteBigDecimalValue(Utf8JsonWriter writer, BigDecimal value, IRequest request)
        {
            writer.WriteRawValue(FromBigDecimal(value, request));
        }

        /// <summary>
        /// Parses decimal text into a <see cref="BigInteger"/>, enforcing the conversion digit limit before any
        /// digits are expanded. Exponent notation is accepted when it describes a whole integer, so "12E2" reads
        /// as 1200; a value with a fractional part such as "12E-1" is rejected.
        /// </summary>
        /// <param name="text">The numeric text to parse.</param>
        /// <param name="maxNumericConversionDigits">The configured conversion digit limit.</param>
        public static BigInteger ParseBigInteger(string text, int maxNumericConversionDigits)
        {
            if (NumericConversionLimits.TryScanDecimalText(text, out var coefficientDigits, out var scale, out var isZero) && !isZero)
            {
                // A nonzero whole integer has "coefficient digits - scale" digits. A non-positive count means the
                // value has a fractional part, which the parse below rejects on its own.
                long integerDigits = coefficientDigits - scale;
                if (integerDigits > 0)
                {
                    NumericConversionLimits.EnsureDigitCountWithinLimit(integerDigits, maxNumericConversionDigits);
                }
            }

            return BigInteger.Parse(text, NumberStyles.Float, CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Parses decimal text into a <see cref="BigDecimal"/>, enforcing the conversion digit limit on the
        /// coefficient before any digits are expanded. The scale costs nothing to store, so a compact value with
        /// a large exponent such as "1E-5000" is accepted.
        /// </summary>
        /// <param name="text">The numeric text to parse.</param>
        /// <param name="maxNumericConversionDigits">The configured conversion digit limit.</param>
        public static BigDecimal ParseBigDecimal(string text, int maxNumericConversionDigits)
        {
            if (NumericConversionLimits.TryScanDecimalText(text, out var coefficientDigits, out _, out _))
            {
                NumericConversionLimits.EnsureDigitCountWithinLimit(coefficientDigits, maxNumericConversionDigits);
            }

            return BigDecimal.Parse(text, CultureInfo.InvariantCulture);
        }

        public static string FromLong(long value)
        {
            return value.ToString(CultureInfo.InvariantCulture);
        }

        public static string FromLong(long? value)
        {
            if (!value.HasValue)
            {
                return null;
            }

            return value.Value.ToString(CultureInfo.InvariantCulture);
        }

        public static string FromFloat(float value)
        {
            return value.ToString(CultureInfo.InvariantCulture);
        }

        public static string FromFloat(float? value)
        {
            if (!value.HasValue)
            {
                return null;
            }

            return value.Value.ToString(CultureInfo.InvariantCulture);
        }

        public static string FromSpecialFloatValue(float value)
        {
            if (float.IsPositiveInfinity(value))
            {
                return "Infinity";
            }
            else if (float.IsNegativeInfinity(value))
            {
                return "-Infinity";
            }
            else if (float.IsNaN(value))
            {
                return "NaN";
            }
            else
            {
                throw new ArgumentException("Only float.PositiveInfinity, float.NegativeInfinity, or float.Nan are valid");
            }
        }
        public static bool IsSpecialFloatValue(float value)
        {
            return float.IsInfinity(value) || float.IsNaN(value);
        }
        public static bool IsSpecialDoubleValue(double value)
        {
            return double.IsInfinity(value) || double.IsNaN(value);
        }

        public static string FromSpecialDoubleValue(double value)
        {
            if (double.IsPositiveInfinity(value))
            {
                return "Infinity";
            }
            else if (double.IsNegativeInfinity(value))
            {
                return "-Infinity";
            }
            else if (double.IsNaN(value))
            {
                return "NaN";
            }
            else
            {
                throw new ArgumentException("Only double.PositiveInfinity, double.NegativeInfinity, or double.Nan are valid");
            }
        }
        public static string FromBool(bool? value)
        {
            return FromBool(value.GetValueOrDefault());
        }

        public static string FromBool(bool value)
        {
            return value ? "true" : "false";
        }


        /// <summary>
        /// Converts a DateTime to ISO8601 formatted string.
        /// </summary>
        public static string FromDateTimeToISO8601(DateTime value)
        {
            return value.ToUniversalTime().ToString(AWSSDKUtils.ISO8601DateFormat, CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Converts a nullable DateTime to ISO8601 formatted string.
        /// </summary>
        public static string FromDateTimeToISO8601(DateTime? value)
        {
            if (!value.HasValue)
            {
                return null;
            }

            return value.Value.ToUniversalTime().ToString(AWSSDKUtils.ISO8601DateFormat, CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Converts a DateTime to ISO8601 formatted string without milliseconds.
        /// </summary>
        public static string FromDateTimeToISO8601NoMs(DateTime value)
        {
            return value.ToUniversalTime().ToString(AWSSDKUtils.ISO8601DateFormatNoMS, CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Converts a nullable DateTime to ISO8601 formatted string without milliseconds.
        /// </summary>
        public static string FromDateTimeToISO8601NoMs(DateTime? value)
        {
            if (!value.HasValue)
            {
                return null;
            }

            return value.Value.ToUniversalTime().ToString(AWSSDKUtils.ISO8601DateFormatNoMS, CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Converts a DateTime to ISO8601 formatted string with milliseconds
        /// if they are not zero.
        /// </summary>
        public static string FromDateTimeToISO8601WithOptionalMs(DateTime value)
        {
            var format = value.Millisecond == 0
                ? AWSSDKUtils.ISO8601DateFormatNoMS
                : AWSSDKUtils.ISO8601DateFormat;
            return value.ToUniversalTime().ToString(format, CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Converts a nullable DateTime to ISO8601 formatted string with milliseconds
        /// if they are not zero.
        /// </summary>
        public static string FromDateTimeToISO8601WithOptionalMs(DateTime? value)
        {
            if (!value.HasValue)
            {
                return null;
            }

            var format = value.Value.Millisecond == 0
                ? AWSSDKUtils.ISO8601DateFormatNoMS
                : AWSSDKUtils.ISO8601DateFormat;
            return value.Value.ToUniversalTime().ToString(format, CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Converts a DateTime to RFC822 formatted string.
        /// </summary>
        public static string FromDateTimeToRFC822(DateTime value)
        {
            return value.ToUniversalTime().ToString(
                AWSSDKUtils.RFC822DateFormat, CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Converts a nullable DateTime to RFC822 formatted string.
        /// </summary>
        public static string FromDateTimeToRFC822(DateTime? value)
        {
            if (!value.HasValue)
            {
                return null;
            }

            return value.Value.ToUniversalTime().ToString(
                AWSSDKUtils.RFC822DateFormat, CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Converts a DateTime to Unix epoch time formatted string.
        /// </summary>
        public static string FromDateTimeToUnixTimestamp(DateTime value)
        {
            return AWSSDKUtils.ConvertToUnixEpochSecondsString(value);
        }

        /// <summary>
        /// Converts a nullable DateTime to Unix epoch time formatted string.
        /// </summary>
        public static string FromDateTimeToUnixTimestamp(DateTime? value)
        {
            if (!value.HasValue)
            {
                return null;
            }

            return AWSSDKUtils.ConvertToUnixEpochSecondsString(value.Value);
        }

        public static string FromDouble(double value)
        {
            return value.ToString(CultureInfo.InvariantCulture);
        }

        public static string FromDouble(double? value)
        {
            if (!value.HasValue)
            {
                return null;
            }

            return value.Value.ToString(CultureInfo.InvariantCulture);
        }

        public static string FromDecimal(decimal value)
        {
            return value.ToString(CultureInfo.InvariantCulture);
        }

        public static string FromDecimal(decimal? value)
        {
            if (!value.HasValue)
            {
                return null;
            }

            return value.Value.ToString(CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Combines an enumerable of enums into a comma-separated string to be marshalled as a header.
        /// </summary>
        /// <param name="values">List of enums</param>
        /// <returns>Header value representing the list of enums</returns>
        public static string FromList(IEnumerable<Enum> values)
        {
            return FromList(values?.Select(x => x.ToString()));
        }

        /// <summary>
        /// Combines a list of enums into a comma-separated string to be marshalled as a header.
        /// </summary>
        /// <param name="values">List of enums</param>
        /// <returns>Header value representing the list of enums</returns>
        public static string FromList(List<Enum> values)
        {
            return FromList(values?.Select(x => x.ToString()));
        }

        /// <summary>
        /// Combines an enumerable of ConstantClass enums into a comma-separated string to be marshalled as a header
        /// </summary>
        /// <param name="values">List of enums</param>
        /// <returns>Header value representing the list of enums</returns>
        public static string FromList<T>(IEnumerable<T> values) where T : ConstantClass
        {
            return FromList(values?.Select(x => x.ToString()));
        }

        /// <summary>
        /// Combines a list of ConstantClass enums into a comma-separated string to be marshalled as a header
        /// </summary>
        /// <param name="values">List of enums</param>
        /// <returns>Header value representing the list of enums</returns>
        public static string FromList<T>(List<T> values) where T : ConstantClass
        {
            return FromList(values?.Select(x => x.ToString()));
        }

        /// <summary>
        /// Combines an enumerable of T into a comma-separated string to be marshalled as a header.
        /// </summary>
        /// <param name="values">List of T</param>
        /// <returns>Header value representing the list of T.</returns>
        public static string FromValueTypeList<T>(IEnumerable<T> values) where T : struct
        {
            return FromList(values?.Select(x => x.ToString()));
        }

        /// <summary>
        /// Combines a List of T into a comma-separated string to be marshalled as a header.
        /// </summary>
        /// <param name="values">List of T</param>
        /// <returns>Header value representing the list of T</returns>
        [SuppressMessage("Microsoft.Globalization", "CA1308", Justification = "Value is not surfaced to user. Booleans have been lowercased by SDK precedent.")]
        public static string FromValueTypeList<T>(List<T> values) where T : struct
        {
            // ToString() on boolean types automatically Pascal Cases. Xml-based protocols
            // are case sensitive and accept "true" and "false" as the valid set of booleans.
            // and we should be returning the booleans as is.
            if (typeof(T) == typeof(bool))
            {
                return FromList(values?.Select(x => x.ToString().ToLowerInvariant()));
            }
            // See https://datatracker.ietf.org/doc/html/rfc7231.html#section-7.1.1.1
            // FromDateTimeToRFC822 is compatible with IMF-fixdate
            else if (typeof(T) == typeof(DateTime))
            {
                return string.Join(",", values?.Select(x => FromDateTimeToRFC822((DateTime)(object)x)));
            }

            return FromList(values?.Select(x => x.ToString()));
        }

        /// <summary>
        /// Combines an enumerable of T into a comma-separated string to be marshalled as a header,
        /// converting each value with the given formatter, for example <see cref="FromShort(short)"/>.
        /// </summary>
        /// <param name="values">List of T</param>
        /// <param name="format">Converts a single value to its header text.</param>
        /// <returns>Header value representing the list of T.</returns>
        public static string FromValueTypeList<T>(IEnumerable<T> values, Func<T, string> format) where T : struct
        {
            if (format == null)
            {
                throw new ArgumentNullException(nameof(format));
            }

            return FromList(values?.Select(format));
        }

        /// <summary>
        /// Combines a list of strings into a comma-separated string to be marshalled as a header
        /// </summary>
        /// <param name="values">List of strings</param>
        /// <returns>Header value representing the list of strings</returns>
        public static string FromList(IEnumerable<string> values)
        {
            if (values == null || values.Count() == 0)
            {
                return "";
            }

            // Comma separate any non-null/non-empty entries with below formatting
            return string.Join(",", values.Where(x => !string.IsNullOrEmpty(x)).Select(x => EscapeHeaderListEntry(x)).ToArray());
        }

        /// <summary>
        /// Escapes a header list entry wrapping each item with quotes where a quote 
        /// or comma exists in the entry. All backslashes are encoded in the item.
        /// </summary>
        /// <param name="headerListEntry">Single item from the header's list</param>
        /// <returns>Item wrapped in double quotes if appropriate</returns>
        private static string EscapeHeaderListEntry(string headerListEntry)
        {
            //https://datatracker.ietf.org/doc/html/rfc7230#section-3.2.6

            // If it contains any of the field value delimeters double quote the string. Since
            // \" is one of the field value delimeters it is must be escaped with a \ if it exists.
            if (headerListEntry.IndexOfAny(rfc7230HeaderFieldValueDelimeters) != -1)
            {
                return $"\"{headerListEntry.Replace("\"", "\\\"")}\"";
            }

            return headerListEntry;
        }

        public static long Utf8ByteLength(string value)
        {
            if (value == null)
            {
                return 0;
            }
            return UTF_8.GetByteCount(value);
        }
    }
}
