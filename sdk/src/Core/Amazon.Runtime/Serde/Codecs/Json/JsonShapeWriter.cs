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
using System.Buffers;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Numerics;
using System.Text.Json;
using Amazon.Extensions.Numerics;
using Amazon.Runtime.Documents;
using Amazon.Runtime.Documents.Internal.Transform;
using Amazon.Runtime.Internal.Util;
using Amazon.Runtime.Serde.Internal;
using Amazon.Util;

namespace Amazon.Runtime.Serde.Codecs.Json
{
    /// <summary>
    /// <see cref="ShapeWriter"/> over the <see cref="Utf8JsonWriter"/> the generated marshallers use, so the bytes are
    /// the same. A member's name and value go out in one call, with the name encoded once per schema.
    /// </summary>
    internal sealed class JsonShapeWriter : ShapeWriter
    {
        // The schema fixes the token order, so validation is skipped.
        private static readonly JsonWriterOptions Options = new JsonWriterOptions { SkipValidation = true };

        private readonly Utf8JsonWriter _writer;
        private readonly TimestampFormat _defaultTimestampFormat;
        private readonly bool _useJsonName;

        public JsonShapeWriter(IBufferWriter<byte> output, TimestampFormat defaultTimestampFormat, bool useJsonName = false)
        {
            _writer = new Utf8JsonWriter(output, Options);
            _defaultTimestampFormat = defaultTimestampFormat;
            _useJsonName = useJsonName;
        }

        public JsonShapeWriter(Stream output, TimestampFormat defaultTimestampFormat, bool useJsonName = false)
        {
            _writer = new Utf8JsonWriter(output, Options);
            _defaultTimestampFormat = defaultTimestampFormat;
            _useJsonName = useJsonName;
        }

        public override void Flush() => _writer.Flush();

        protected override void Dispose(bool disposing) => _writer.Dispose();

        // The name on the wire: the jsonName when the codec uses it and the member has one.
        private JsonEncodedText Name(MemberSchema member) => _useJsonName ? member.EncodedJsonName : member.EncodedName;

        // Only structure members have a name; list elements and map values have Index -1, the root has no member.
        private static bool HasName(MemberSchema member) => member != null && member.Index >= 0;

        // A null element or map value is {}, as the generated marshallers write it.
        public override void WriteStruct(MemberSchema member, ISerializableStruct value)
        {
            WriteStartObject(member);
            value?.Write(this);
            _writer.WriteEndObject();
        }

        public override void WriteStartList(MemberSchema member, int count)
        {
            if (HasName(member))
                _writer.WriteStartArray(Name(member));
            else
                _writer.WriteStartArray();
        }

        public override void WriteEndList() => _writer.WriteEndArray();

        public override void WriteStartMap(MemberSchema member, int count) => WriteStartObject(member);

        private void WriteStartObject(MemberSchema member)
        {
            if (HasName(member))
                _writer.WriteStartObject(Name(member));
            else
                _writer.WriteStartObject();
        }

        public override void WriteKey(string key) => _writer.WritePropertyName(key);

        public override void WriteEndMap() => _writer.WriteEndObject();

        public override void WriteStringMap(MemberSchema member, Dictionary<string, string> values)
        {
            WriteStartMap(member, values.Count);
            foreach (var entry in values)
            {
                _writer.WriteString(entry.Key, entry.Value);
            }
            WriteEndMap();
        }

        public override void WriteStructMap<T>(MemberSchema member, Dictionary<string, T> values)
        {
            WriteStartMap(member, values.Count);
            foreach (var entry in values)
            {
                _writer.WriteStartObject(entry.Key);
                entry.Value?.Write(this);
                _writer.WriteEndObject();
            }
            WriteEndMap();
        }

        public override void WriteBoolean(MemberSchema member, bool value)
        {
            if (HasName(member))
                _writer.WriteBoolean(Name(member), value);
            else
                _writer.WriteBooleanValue(value);
        }

        public override void WriteInteger(MemberSchema member, int value)
        {
            if (HasName(member))
                _writer.WriteNumber(Name(member), value);
            else
                _writer.WriteNumberValue(value);
        }

        public override void WriteLong(MemberSchema member, long value) => WriteNumber(member, value);

        // NaN and the infinities are not JSON numbers; the generated marshallers write them as strings.
        public override void WriteFloat(MemberSchema member, float value)
        {
            if (StringUtils.IsSpecialFloatValue(value))
                WriteText(member, StringUtils.FromSpecialFloatValue(value));
            else if (HasName(member))
                _writer.WriteNumber(Name(member), value);
            else
                _writer.WriteNumberValue(value);
        }

        public override void WriteDouble(MemberSchema member, double value)
        {
            if (StringUtils.IsSpecialDoubleValue(value))
                WriteText(member, StringUtils.FromSpecialDoubleValue(value));
            else if (HasName(member))
                _writer.WriteNumber(Name(member), value);
            else
                _writer.WriteNumberValue(value);
        }

        public override void WriteString(MemberSchema member, string value)
        {
            if (value == null && member.IdempotencyToken)
                value = Guid.NewGuid().ToString();
            WriteText(member, value);
        }

        private void WriteText(MemberSchema member, string value)
        {
            if (HasName(member))
                _writer.WriteString(Name(member), value);
            else
                _writer.WriteStringValue(value);
        }

        private void WriteNumber(MemberSchema member, decimal value)
        {
            if (HasName(member))
                _writer.WriteNumber(Name(member), value);
            else
                _writer.WriteNumberValue(value);
        }

        private void WriteNumber(MemberSchema member, long value)
        {
            if (HasName(member))
                _writer.WriteNumber(Name(member), value);
            else
                _writer.WriteNumberValue(value);
        }

        public override void WriteBlob(MemberSchema member, ReadOnlySpan<byte> value)
        {
            if (HasName(member))
                _writer.WriteBase64String(Name(member), value);
            else
                _writer.WriteBase64StringValue(value);
        }

        public override void WriteTimestamp(MemberSchema member, DateTime value)
        {
            var format = member.TimestampFormat ?? _defaultTimestampFormat;
            switch (format)
            {
                case TimestampFormat.EpochSeconds:
                    WriteNumber(member, AWSSDKUtils.ConvertToUnixEpochSecondsDecimal(value));
                    break;
                case TimestampFormat.EpochMilliseconds:
                    WriteNumber(member, AWSSDKUtils.ConvertToUnixEpochMilliseconds(value));
                    break;
                case TimestampFormat.DateTime:
                    WriteText(member, StringUtils.FromDateTimeToISO8601WithOptionalMs(value));
                    break;
                case TimestampFormat.HttpDate:
                    WriteText(member, value.ToUniversalTime().ToString(AWSSDKUtils.RFC822DateFormat, CultureInfo.InvariantCulture));
                    break;
                case TimestampFormat.DateTimeNoMilliseconds:
                    WriteText(member, StringUtils.FromDateTimeToISO8601NoMs(value));
                    break;
                default:
                    throw new NotSupportedException($"A timestamp in the format {format} cannot be written as JSON (member '{member.Name}').");
            }
        }

        public override void WriteByte(MemberSchema member, sbyte value) => WriteNumber(member, value);

        public override void WriteShort(MemberSchema member, short value) => WriteNumber(member, value);

        // Raw JSON numbers with every digit, as the generated marshallers write them: Utf8JsonWriter has no overload
        // for either, and double or decimal would lose digits.
        public override void WriteBigInteger(MemberSchema member, BigInteger value)
        {
            WriteName(member);
            StringUtils.WriteBigIntegerValue(_writer, value);
        }

        public override void WriteBigDecimal(MemberSchema member, BigDecimal value)
        {
            WriteName(member);
            StringUtils.WriteBigDecimalValue(_writer, value);
        }

        public override void WriteDocument(MemberSchema member, Document value)
        {
            WriteName(member);
            DocumentMarshaller.Instance.Write(_writer, value);
        }

        public override void WriteNull(MemberSchema member)
        {
            if (HasName(member))
                _writer.WriteNull(Name(member));
            else
                _writer.WriteNullValue();
        }

        private void WriteName(MemberSchema member)
        {
            if (HasName(member))
                _writer.WritePropertyName(Name(member));
        }
    }
}
