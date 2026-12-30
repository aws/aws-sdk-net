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
using System.Numerics;
using System.Text;
using System.Text.Json;
using Amazon.Extensions.Numerics;
using Amazon.Runtime.Documents;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;
using Amazon.Runtime.Serde.Internal;
using Amazon.Util;

namespace Amazon.Runtime.Serde.Codecs.Json
{
    /// <summary>
    /// <see cref="ShapeReader"/> for JSON: one pass of the <see cref="StreamingUtf8JsonReader"/> the generated
    /// unmarshallers use. <see cref="Utf8JsonReader"/> is a ref struct: it cannot be a field, be captured, or be passed
    /// through <see cref="ISerializableStruct.ReadMember"/>, which is the same for every format. So it is passed by
    /// ref down the walk, each member value is read whole into a typed field here, and ReadMember gets it from that
    /// field. A null value is skipped like an unknown member, so the property keeps its initial value, as the generated
    /// unmarshallers leave it.
    /// </summary>
    internal sealed class JsonShapeReader : ShapeReader, IListSchemaVisitor<JsonShapeReader.ListReader>, IMapSchemaVisitor<JsonShapeReader.MapReader>
    {
        private readonly Stream _stream;
        private readonly int _maxDepth;
        // A byte, so the reader stays small; TimestampFormat has few values.
        private readonly byte _defaultTimestampFormat;
        private readonly bool _useJsonName;
        private readonly bool _skipsResponseBoundMembers;

        // The value of the member being read, in two fields so the reader stays small: an integer type, a boolean (-1 for
        // none), a timestamp (DateTime.ToBinary) or the bits of a float or double; or any other value, the rare big
        // numbers and documents boxed.
        private long _integral;
        private object _reference;

        /// <summary>A reader for one body, read once.</summary>
        public JsonShapeReader(Stream stream, int maxDepth, TimestampFormat defaultTimestampFormat, bool useJsonName = false, bool skipsResponseBoundMembers = false)
        {
            _stream = stream;
            _maxDepth = maxDepth;
            _defaultTimestampFormat = (byte)defaultTimestampFormat;
            _useJsonName = useJsonName;
            _skipsResponseBoundMembers = skipsResponseBoundMembers;
        }

        public override void ReadInto(ISerializableStruct target) => TryReadInto(target);

        // False for an empty body, which leaves the target untouched. An array or string at the root is skipped and reads
        // as an empty structure, as the generated unmarshallers read one; null, a number or a boolean throws.
        // (An empty body is detected before the first Read, which rejects an empty final block.)
        public override bool TryReadInto(ISerializableStruct target)
        {
            var reader = Open();
            try
            {
                if (reader.Reader.IsFinalBlock || !reader.Read())
                {
                    return false;
                }

                if (reader.TokenType == JsonTokenType.StartArray || reader.TokenType == JsonTokenType.String)
                {
                    Skip(ref reader);
                }
                else
                {
                    ReadMembers(ref reader, target, root: true);
                }
                return true;
            }
            finally
            {
                reader.ReturnBuffer();
            }
        }

        public override bool TryReadDocument(out Document document)
        {
            var reader = Open();
            try
            {
                if (reader.Reader.IsFinalBlock)
                {
                    document = default;
                    return false;
                }
                reader.Read();
                // As the generated unmarshallers, a null body is not a document.
                if (reader.TokenType == JsonTokenType.Null)
                {
                    throw new AmazonClientException("Expected a JSON value but found null.");
                }
                document = ReadDocument(ref reader);
                return true;
            }
            finally
            {
                reader.ReturnBuffer();
            }
        }

        // The reader every body is read with: the configured buffer size and the client's maximum depth.
        internal static StreamingUtf8JsonReader OpenReader(Stream stream, int maxDepth) =>
            new StreamingUtf8JsonReader(stream, AWSConfigs.StreamingUtf8JsonReaderBufferSize ?? 4096, maxDepth);

        private StreamingUtf8JsonReader Open() => OpenReader(_stream, _maxDepth);

        #region Walking the body

        // On the structure's start token; consumes through its end. The root is the body's own object.
        private void ReadMembers(ref StreamingUtf8JsonReader reader, ISerializableStruct target, bool root)
        {
            Expect(ref reader, JsonTokenType.StartObject);
            var schema = target.Schema;
            int index = -1;
            try
            {
                while (reader.Read() && reader.TokenType == JsonTokenType.PropertyName)
                {
                    index = IndexOf(ref reader, schema, _useJsonName);
                    reader.Read();
                    if (index < 0 || reader.TokenType == JsonTokenType.Null)
                    {
                        // TODO: a union keeps the name of an unknown member (string UnknownMember on the generated union types), skipping __type.
                        Skip(ref reader);
                        continue;
                    }
                    if (root && IsReadFromHttpMessage(schema.Member(index)))
                    {
                        Skip(ref reader);
                        continue;
                    }
                    ReadValue(ref reader, schema.Member(index));
                    target.ReadMember(index, this);
                }
            }
            catch (Exception e)
            {
                AddLocation(e, ref reader, index < 0 ? null : WireName(schema.Member(index)));
                throw;
            }
        }

        // A member of an output or error that the protocol reads from the response's headers or status code. HTTP binding
        // traits apply only to the top-level structure, so nested members are always read from the body.
        private bool IsReadFromHttpMessage(MemberSchema member) => _skipsResponseBoundMembers && member.Http.BindsToResponseMessage;

        // The index of the member the current property name matches, or -1.
        private static int IndexOf(ref StreamingUtf8JsonReader reader, StructureSchema schema, bool useJsonName)
        {
            var value = reader.ValueSpan;

            // One ulong compare per member instead of a text compare. A key holds 7 bytes plus the length, so a
            // match on a short name is the name; a longer name shares its key with other names and is confirmed.
            ulong key = Utf8Key.Of(value);
            var nameKeys = useJsonName ? schema.JsonNameKeys : schema.NameKeys;
            for (int i = 0; i < nameKeys.Length; i++)
            {
                if (nameKeys[i] != key)
                {
                    continue;
                }
                if (value.Length <= Utf8Key.ExactLength || reader.ValueTextEquals(NameOf(schema.Member(i), useJsonName)))
                {
                    return i;
                }
            }

            // The raw bytes of an escaped name ("\u0053" for "S") never key-match, so only then compare as text,
            // which unescapes.
            if (value.IndexOf((byte)'\\') < 0)
            {
                return -1;
            }

            for (int i = 0; i < nameKeys.Length; i++)
            {
                if (reader.ValueTextEquals(NameOf(schema.Member(i), useJsonName)))
                {
                    return i;
                }
            }

            return -1;
        }

        private static ReadOnlySpan<byte> NameOf(MemberSchema member, bool useJsonName) => useJsonName ? member.Utf8JsonName : member.Utf8Name;

        private static void Expect(ref StreamingUtf8JsonReader reader, JsonTokenType token)
        {
            if (reader.TokenType != token)
                throw new AmazonClientException($"Expected {token} but found {reader.TokenType}.");
        }

        // On a non-null value token; reads it into the field for the member's type and consumes it.
        private void ReadValue(ref StreamingUtf8JsonReader reader, MemberSchema member)
        {
            switch (member.Target.Type)
            {
                case ShapeType.Boolean:
                    _integral = ReadBoolean(ref reader) is bool flag ? (flag ? 1 : 0) : -1;
                    break;
                case ShapeType.Integer:
                    _integral = ReadInt32(ref reader);
                    break;
                case ShapeType.Long:
                    _integral = ReadInt64(ref reader);
                    break;
                case ShapeType.Float:
                    _integral = BitConverter.DoubleToInt64Bits(ReadSingle(ref reader));
                    break;
                case ShapeType.Double:
                    _integral = BitConverter.DoubleToInt64Bits(ReadDouble(ref reader));
                    break;
                case ShapeType.String:
                    _reference = ReadText(ref reader);
                    break;
                case ShapeType.Blob:
                    _reference = ReadBlob(ref reader);
                    break;
                case ShapeType.Timestamp:
                    _integral = ReadTimestamp(ref reader, member).ToBinary();
                    break;
                case ShapeType.Structure:
                case ShapeType.Union:
                    _reference = ReadStruct(ref reader, (StructureSchema)member.Target);
                    break;
                case ShapeType.List:
                    _reference = ReadList(ref reader, (ListSchema)member.Target);
                    break;
                case ShapeType.Map:
                    _reference = ReadMap(ref reader, (MapSchema)member.Target);
                    break;
                case ShapeType.Byte:
                    _integral = ReadSByte(ref reader);
                    break;
                case ShapeType.Short:
                    _integral = ReadInt16(ref reader);
                    break;
                case ShapeType.BigInteger:
                    _reference = ReadBigInteger(ref reader);
                    break;
                case ShapeType.BigDecimal:
                    _reference = ReadBigDecimal(ref reader);
                    break;
                case ShapeType.Document:
                    _reference = ReadDocument(ref reader);
                    break;
                default:
                    throw new NotSupportedException($"JsonShapeReader does not read {member.Target.Type} values.");
            }
        }

        // On a value token: the structure, or null. Any other value is skipped and read as an empty structure,
        // as the generated unmarshallers read one.
        private ISerializableStruct ReadStruct(ref StreamingUtf8JsonReader reader, StructureSchema schema)
        {
            if (reader.TokenType == JsonTokenType.Null)
                return null;
            var value = schema.Create();
            if (reader.TokenType != JsonTokenType.StartObject)
            {
                Skip(ref reader);
                return value;
            }
            ReadMembers(ref reader, value, root: false);
            return value;
        }

        // On a value token: the list. A null list inside a collection reads as JsonListUnmarshaller reads it: empty under
        // InitializeCollections, else null.
        private IList ReadList(ref StreamingUtf8JsonReader reader, ListSchema schema)
        {
            if (reader.TokenType == JsonTokenType.Null)
                return AWSConfigs.InitializeCollections ? schema.CreatePlain() : null;
            Expect(ref reader, JsonTokenType.StartArray);
            return schema.Accept<ListReader>(this)(this, ref reader, schema);
        }

        private IList ReadList<T>(ref StreamingUtf8JsonReader reader, ListSchema schema)
        {
            var list = (List<T>)schema.Create();
            try
            {
                while (ReadItem(ref reader))
                {
                    list.Add(ReadElement<T>(ref reader, schema.Member, schema.Sparse));
                }
            }
            catch (Exception e)
            {
                AddLocation(e, ref reader, null);
                throw;
            }
            return list;
        }

        // On a value token: the map; see ReadList.
        private IDictionary ReadMap(ref StreamingUtf8JsonReader reader, MapSchema schema)
        {
            if (reader.TokenType == JsonTokenType.Null)
                return AWSConfigs.InitializeCollections ? schema.CreatePlain() : null;
            Expect(ref reader, JsonTokenType.StartObject);
            return schema.Accept<MapReader>(this)(this, ref reader, schema);
        }

        private IDictionary ReadMap<TValue>(ref StreamingUtf8JsonReader reader, MapSchema schema)
        {
            var map = (Dictionary<string, TValue>)schema.Create();
            string key = null;
            try
            {
                while (ReadEntry(ref reader, out key))
                {
                    map.Add(key, ReadElement<TValue>(ref reader, schema.Value, schema.Sparse));
                }
            }
            catch (Exception e)
            {
                AddLocation(e, ref reader, key);
                throw;
            }
            return map;
        }

        // The list or map read for the collection's element type, so its elements are not boxed. A delegate, because it
        // takes the JSON reader by ref and an interface method can't.
        internal delegate IList ListReader(JsonShapeReader self, ref StreamingUtf8JsonReader reader, ListSchema schema);
        internal delegate IDictionary MapReader(JsonShapeReader self, ref StreamingUtf8JsonReader reader, MapSchema schema);

        private static class Typed<T>
        {
            public static readonly ListReader List = (JsonShapeReader self, ref StreamingUtf8JsonReader reader, ListSchema schema) => self.ReadList<T>(ref reader, schema);
            public static readonly MapReader Map = (JsonShapeReader self, ref StreamingUtf8JsonReader reader, MapSchema schema) => self.ReadMap<T>(ref reader, schema);
        }

        ListReader IListSchemaVisitor<ListReader>.Visit<T>(ListSchema<T> schema) => Typed<T>.List;

        MapReader IMapSchemaVisitor<MapReader>.Visit<TValue>(MapSchema<TValue> schema) => Typed<TValue>.Map;

        // A list element or map value; the default when a sparse collection has a null. Strings and value types are read
        // directly; when T is known the JIT drops the casts through object, so they are not boxed.
        private T ReadElement<T>(ref StreamingUtf8JsonReader reader, MemberSchema member, bool sparse)
        {
            if (sparse && reader.TokenType == JsonTokenType.Null)
                return default;
            if (typeof(T) == typeof(string)) return (T)(object)ReadText(ref reader);
            if (typeof(T) == typeof(int)) return (T)(object)ReadInt32(ref reader);
            if (typeof(T) == typeof(long)) return (T)(object)ReadInt64(ref reader);
            if (typeof(T) == typeof(double)) return (T)(object)ReadDouble(ref reader);
            if (typeof(T) == typeof(float)) return (T)(object)ReadSingle(ref reader);
            // A null element of a dense list is false, as BoolUnmarshaller reads it.
            if (typeof(T) == typeof(bool)) return (T)(object)(ReadBoolean(ref reader) ?? false);
            if (typeof(T) == typeof(DateTime)) return (T)(object)ReadTimestamp(ref reader, member);
            if (typeof(T) == typeof(sbyte)) return (T)(object)ReadSByte(ref reader);
            if (typeof(T) == typeof(short)) return (T)(object)ReadInt16(ref reader);
            if (typeof(T) == typeof(BigInteger)) return (T)(object)ReadBigInteger(ref reader);
            if (typeof(T) == typeof(BigDecimal)) return (T)(object)ReadBigDecimal(ref reader);
            if (typeof(T) == typeof(Document)) return (T)(object)ReadDocument(ref reader);
            ReadValue(ref reader, member);
            return (T)Value(member);
        }

        // The value ReadValue read, as an object.
        private object Value(MemberSchema member) => member.Target.Type switch
        {
            ShapeType.Boolean => _integral == 1,
            ShapeType.Integer => (int)_integral,
            ShapeType.Long => _integral,
            ShapeType.Float => (float)Floating,
            ShapeType.Double => Floating,
            ShapeType.Timestamp => DateTime.FromBinary(_integral),
            ShapeType.Byte => (sbyte)_integral,
            ShapeType.Short => (short)_integral,
            _ => _reference,
        };

        // True on the next element of a list; false after consuming its end.
        private static bool ReadItem(ref StreamingUtf8JsonReader reader)
        {
            return reader.Read() && reader.TokenType != JsonTokenType.EndArray;
        }

        // True on the value of the next entry of a map, with its key; false after consuming the end of the map.
        private static bool ReadEntry(ref StreamingUtf8JsonReader reader, out string key)
        {
            if (!reader.Read() || reader.TokenType != JsonTokenType.PropertyName)
            {
                key = null;
                return false;
            }
            key = reader.GetString();
            reader.Read();
            return true;
        }

        // Builds the location only as a failure passes up through each object and array; the generated unmarshallers track
        // it on every token.
        private static void AddLocation(Exception e, ref StreamingUtf8JsonReader reader, string name)
        {
            var inner = e.Data[LastKnownLocationKey] as string;
            if (inner == null && reader.TokenType != JsonTokenType.PropertyName)
            {
                // The value was read but didn't convert. As on the generated unmarshallers, {"Integer":"abc"} fails at
                // "/", while {"Integer": (cut off) fails at "/Integer".
                name = null;
            }
            e.Data[LastKnownLocationKey] = "/" + name + inner;
        }

        // The member's name as it is in the body.
        private string WireName(MemberSchema member) => _useJsonName ? member.Json.Name ?? member.Name : member.Name;

        // Consumes the value of an unknown member: an object or array through its end; a scalar is already consumed.
        private static void Skip(ref StreamingUtf8JsonReader reader)
        {
            if (reader.TokenType != JsonTokenType.StartObject && reader.TokenType != JsonTokenType.StartArray)
                return;
            int depth = 1;
            while (depth > 0 && reader.Read())
            {
                if (reader.TokenType == JsonTokenType.StartObject || reader.TokenType == JsonTokenType.StartArray)
                    depth++;
                else if (reader.TokenType == JsonTokenType.EndObject || reader.TokenType == JsonTokenType.EndArray)
                    depth--;
            }
        }

        #endregion

        #region Scalars, as the generated unmarshallers read them

        // The value as text, the way the generated unmarshallers' ReadText has it.
        private static string ReadText(ref StreamingUtf8JsonReader reader)
        {
            switch (reader.TokenType)
            {
                case JsonTokenType.Null:
                    return null;
                case JsonTokenType.True:
                case JsonTokenType.False:
                    return reader.GetBoolean().ToString();
                case JsonTokenType.String:
                    return reader.GetString();
                case JsonTokenType.Number:
#if NETSTANDARD2_0 || NETFRAMEWORK
                    return Encoding.UTF8.GetString(reader.ValueSpan.ToArray());
#else
                    return Encoding.UTF8.GetString(reader.ValueSpan);
#endif
                default:
                    throw new AmazonClientException($"Unexpected token: {reader.TokenType}");
            }
        }

        // A value that is not the type the model expects is converted from its text, and null is the default,
        // as SimpleTypeUnmarshaller does.
        private static T Convert<T>(ref StreamingUtf8JsonReader reader)
        {
            string text = ReadText(ref reader);
            if (text == null)
                return default;
            return (T)System.Convert.ChangeType(text, typeof(T), CultureInfo.InvariantCulture);
        }

        // An empty string is null, as NullableBoolUnmarshaller has it.
        private static bool? ReadBoolean(ref StreamingUtf8JsonReader reader)
        {
            if (reader.TokenType == JsonTokenType.True || reader.TokenType == JsonTokenType.False)
                return reader.GetBoolean();
            string text = ReadText(ref reader);
            if (string.IsNullOrEmpty(text))
                return null;
            return bool.Parse(text);
        }

        private static int ReadInt32(ref StreamingUtf8JsonReader reader)
        {
            if (reader.TokenType == JsonTokenType.Number && reader.TryGetInt32(out int value))
                return value;
            return Convert<int>(ref reader);
        }

        private static long ReadInt64(ref StreamingUtf8JsonReader reader)
        {
            if (reader.TokenType == JsonTokenType.Number && reader.TryGetInt64(out long value))
                return value;
            return Convert<long>(ref reader);
        }

        private static float ReadSingle(ref StreamingUtf8JsonReader reader)
        {
            if (reader.TokenType == JsonTokenType.Number && reader.TryGetSingle(out float value))
                return value;
            return Convert<float>(ref reader);
        }

        private static double ReadDouble(ref StreamingUtf8JsonReader reader)
        {
            if (reader.TokenType == JsonTokenType.Number && reader.TryGetDouble(out double value))
                return value;
            return Convert<double>(ref reader);
        }

        // As SByteUnmarshaller and ShortUnmarshaller: out of range throws OverflowException from the text conversion.
        private static sbyte ReadSByte(ref StreamingUtf8JsonReader reader)
        {
            if (reader.TokenType == JsonTokenType.Number && reader.TryGetSByte(out sbyte value))
                return value;
            return Convert<sbyte>(ref reader);
        }

        private static short ReadInt16(ref StreamingUtf8JsonReader reader)
        {
            if (reader.TokenType == JsonTokenType.Number && reader.TryGetInt16(out short value))
                return value;
            return Convert<short>(ref reader);
        }

        // As BigIntegerUnmarshaller and BigDecimalUnmarshaller: the raw token text, never through double, so no digit is lost.
        private static BigInteger ReadBigInteger(ref StreamingUtf8JsonReader reader)
        {
            string text = ReadText(ref reader);
            return text == null ? default : BigInteger.Parse(text, NumberStyles.Integer, CultureInfo.InvariantCulture);
        }

        private static BigDecimal ReadBigDecimal(ref StreamingUtf8JsonReader reader)
        {
            string text = ReadText(ref reader);
            return text == null ? default : BigDecimal.Parse(text, CultureInfo.InvariantCulture);
        }

        // As DocumentUnmarshaller, on the current token: a null is the null document, inside collections too.
        private static Document ReadDocument(ref StreamingUtf8JsonReader reader)
        {
            switch (reader.TokenType)
            {
                case JsonTokenType.Null:
                case JsonTokenType.None:
                    return new Document();
                case JsonTokenType.True:
                case JsonTokenType.False:
                    return new Document(reader.GetBoolean());
                case JsonTokenType.Number:
                    if (reader.TryGetInt32(out int intValue))
                        return new Document(intValue);
                    if (reader.TryGetInt64(out long longValue))
                        return new Document(longValue);
                    if (reader.TryGetDouble(out double doubleValue))
                        return new Document(doubleValue);
                    throw new JsonException("Unsupported number type.");
                case JsonTokenType.String:
                    return new Document(reader.GetString());
                case JsonTokenType.StartArray:
                    var list = new List<Document>();
                    while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
                        list.Add(ReadDocument(ref reader));
                    return new Document(list);
                case JsonTokenType.StartObject:
                    var dictionary = new Dictionary<string, Document>();
                    while (reader.Read() && reader.TokenType == JsonTokenType.PropertyName)
                    {
                        string key = reader.GetString();
                        reader.Read();
                        dictionary.Add(key, ReadDocument(ref reader));
                    }
                    return new Document(dictionary);
                default:
                    throw new ArgumentException($"Unknown JSON type: {reader.TokenType}");
            }
        }

        private static MemoryStream ReadBlob(ref StreamingUtf8JsonReader reader)
        {
            if (reader.TokenType == JsonTokenType.Null)
                return null;
            // As the generated unmarshallers do: TryGetBytesFromBase64 rejects input Convert.FromBase64String
            // tolerates (embedded whitespace), so fall back to the text.
            if (reader.TokenType != JsonTokenType.String || !reader.TryGetBytesFromBase64(out byte[] bytes))
                bytes = System.Convert.FromBase64String(ReadText(ref reader));
            return new MemoryStream(bytes, 0, bytes.Length, true, true);
        }

        // As DateTimeUnmarshaller and DateTimeEpochLongMillisecondsUnmarshaller read them.
        private DateTime ReadTimestamp(ref StreamingUtf8JsonReader reader, MemberSchema member)
        {
            var format = member.TimestampFormat ?? (TimestampFormat)_defaultTimestampFormat;
            if (format == TimestampFormat.EpochMilliseconds)
                return AWSSDKUtils.EPOCH_START.AddMilliseconds(ReadInt64(ref reader));
            if (reader.TokenType == JsonTokenType.Number && reader.TryGetDecimal(out decimal seconds))
                return AWSSDKUtils.ConvertFromUnixDecimalEpochSeconds(seconds);
            return DateTimeUnmarshaller.UnmarshallInternal(ReadText(ref reader), treatAsNullable: false).Value;
        }

        #endregion

        #region The model's Read calls

        public override bool? ReadBoolean(MemberSchema member) => _integral < 0 ? (bool?)null : _integral == 1;

        public override int? ReadInteger(MemberSchema member) => (int)_integral;

        public override long? ReadLong(MemberSchema member) => _integral;

        public override float? ReadFloat(MemberSchema member) => (float)Floating;

        public override double? ReadDouble(MemberSchema member) => Floating;

        private double Floating => BitConverter.Int64BitsToDouble(_integral);

        public override string ReadString(MemberSchema member) => (string)_reference;

        public override MemoryStream ReadBlob(MemberSchema member) => (MemoryStream)_reference;

        public override DateTime? ReadTimestamp(MemberSchema member) => DateTime.FromBinary(_integral);

        public override T ReadStruct<T>(MemberSchema member) => (T)_reference;

        public override List<T> ReadList<T>(MemberSchema member) => (List<T>)_reference;

        public override Dictionary<string, TValue> ReadMap<TValue>(MemberSchema member) => (Dictionary<string, TValue>)_reference;

        public override sbyte? ReadByte(MemberSchema member) => (sbyte)_integral;

        public override short? ReadShort(MemberSchema member) => (short)_integral;

        public override BigInteger? ReadBigInteger(MemberSchema member) => (BigInteger)_reference;

        public override BigDecimal? ReadBigDecimal(MemberSchema member) => (BigDecimal)_reference;

        public override Document ReadDocument(MemberSchema member) => (Document)_reference;

        #endregion
    }
}
