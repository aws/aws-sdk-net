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

/*
 * Do not modify this file. This file is generated from the smithy.json service model.
 */
using System;
using System.Collections.Generic;
using System.Xml.Serialization;
using System.Text;
using System.IO;
using System.Net;
using Amazon.Runtime;
using Amazon.Runtime.Internal;

#pragma warning disable CS0612,CS0618,CS1570

namespace Amazon.JsonProtocol.Model
{
    /// <summary>
    /// Container for the parameters to the KitchenSinkOperation operation.
    /// </summary>
    public partial class KitchenSinkOperationRequest : AmazonJsonProtocolRequest, Amazon.Runtime.Serde.ISerializableStruct
    {
        /// <summary>
        /// Gets and sets the property Blob.
        /// </summary>
        public MemoryStream Blob { get; set; }

        /// <summary>
        /// Checks to see if the Blob property is set.
        /// </summary>
        internal bool IsSetBlob() => this.Blob != null;

        /// <summary>
        /// Gets and sets the property Boolean.
        /// </summary>
        public bool? Boolean { get; set; }

        /// <summary>
        /// Checks to see if the Boolean property is set.
        /// </summary>
        internal bool IsSetBoolean() => this.Boolean.HasValue;

        /// <summary>
        /// Gets and sets the property Double.
        /// </summary>
        public double? Double { get; set; }

        /// <summary>
        /// Checks to see if the Double property is set.
        /// </summary>
        internal bool IsSetDouble() => this.Double.HasValue;

        /// <summary>
        /// Gets and sets the property EmptyStruct.
        /// </summary>
        public EmptyStruct EmptyStruct { get; set; }

        /// <summary>
        /// Checks to see if the EmptyStruct property is set.
        /// </summary>
        internal bool IsSetEmptyStruct() => this.EmptyStruct != null;

        /// <summary>
        /// Gets and sets the property Float.
        /// </summary>
        public float? Float { get; set; }

        /// <summary>
        /// Checks to see if the Float property is set.
        /// </summary>
        internal bool IsSetFloat() => this.Float.HasValue;

        /// <summary>
        /// Gets and sets the property HttpdateTimestamp.
        /// </summary>
        public DateTime? HttpdateTimestamp { get; set; }

        /// <summary>
        /// Checks to see if the HttpdateTimestamp property is set.
        /// </summary>
        internal bool IsSetHttpdateTimestamp() => this.HttpdateTimestamp.HasValue;

        /// <summary>
        /// Gets and sets the property Integer.
        /// </summary>
        public int? Integer { get; set; }

        /// <summary>
        /// Checks to see if the Integer property is set.
        /// </summary>
        internal bool IsSetInteger() => this.Integer.HasValue;

        /// <summary>
        /// Gets and sets the property Iso8601Timestamp.
        /// </summary>
        public DateTime? Iso8601Timestamp { get; set; }

        /// <summary>
        /// Checks to see if the Iso8601Timestamp property is set.
        /// </summary>
        internal bool IsSetIso8601Timestamp() => this.Iso8601Timestamp.HasValue;

        /// <summary>
        /// Gets and sets the property JsonValue.
        /// </summary>
        public string JsonValue { get; set; }

        /// <summary>
        /// Checks to see if the JsonValue property is set.
        /// </summary>
        internal bool IsSetJsonValue() => this.JsonValue != null;

        /// <summary>
        /// Gets and sets the property ListOfLists.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<List<string>> ListOfLists { get; set; } = AWSConfigs.InitializeCollections ? new List<List<string>>() : null;

        /// <summary>
        /// Checks to see if the ListOfLists property is set.
        /// </summary>
        internal bool IsSetListOfLists() => this.ListOfLists != null && (this.ListOfLists.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property ListOfMapsOfStrings.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<Dictionary<string, string>> ListOfMapsOfStrings { get; set; } = AWSConfigs.InitializeCollections ? new List<Dictionary<string, string>>() : null;

        /// <summary>
        /// Checks to see if the ListOfMapsOfStrings property is set.
        /// </summary>
        internal bool IsSetListOfMapsOfStrings() => this.ListOfMapsOfStrings != null && (this.ListOfMapsOfStrings.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property ListOfStrings.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<string> ListOfStrings { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the ListOfStrings property is set.
        /// </summary>
        internal bool IsSetListOfStrings() => this.ListOfStrings != null && (this.ListOfStrings.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property ListOfStructs.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<SimpleStruct> ListOfStructs { get; set; } = AWSConfigs.InitializeCollections ? new List<SimpleStruct>() : null;

        /// <summary>
        /// Checks to see if the ListOfStructs property is set.
        /// </summary>
        internal bool IsSetListOfStructs() => this.ListOfStructs != null && (this.ListOfStructs.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Long.
        /// </summary>
        public long? Long { get; set; }

        /// <summary>
        /// Checks to see if the Long property is set.
        /// </summary>
        internal bool IsSetLong() => this.Long.HasValue;

        /// <summary>
        /// Gets and sets the property MapOfListsOfStrings.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public Dictionary<string, List<string>> MapOfListsOfStrings { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, List<string>>() : null;

        /// <summary>
        /// Checks to see if the MapOfListsOfStrings property is set.
        /// </summary>
        internal bool IsSetMapOfListsOfStrings() => this.MapOfListsOfStrings != null && (this.MapOfListsOfStrings.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property MapOfMaps.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public Dictionary<string, Dictionary<string, string>> MapOfMaps { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, Dictionary<string, string>>() : null;

        /// <summary>
        /// Checks to see if the MapOfMaps property is set.
        /// </summary>
        internal bool IsSetMapOfMaps() => this.MapOfMaps != null && (this.MapOfMaps.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property MapOfStrings.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public Dictionary<string, string> MapOfStrings { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, string>() : null;

        /// <summary>
        /// Checks to see if the MapOfStrings property is set.
        /// </summary>
        internal bool IsSetMapOfStrings() => this.MapOfStrings != null && (this.MapOfStrings.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property MapOfStructs.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public Dictionary<string, SimpleStruct> MapOfStructs { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, SimpleStruct>() : null;

        /// <summary>
        /// Checks to see if the MapOfStructs property is set.
        /// </summary>
        internal bool IsSetMapOfStructs() => this.MapOfStructs != null && (this.MapOfStructs.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property RecursiveList.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<KitchenSink> RecursiveList { get; set; } = AWSConfigs.InitializeCollections ? new List<KitchenSink>() : null;

        /// <summary>
        /// Checks to see if the RecursiveList property is set.
        /// </summary>
        internal bool IsSetRecursiveList() => this.RecursiveList != null && (this.RecursiveList.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property RecursiveMap.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public Dictionary<string, KitchenSink> RecursiveMap { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, KitchenSink>() : null;

        /// <summary>
        /// Checks to see if the RecursiveMap property is set.
        /// </summary>
        internal bool IsSetRecursiveMap() => this.RecursiveMap != null && (this.RecursiveMap.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property RecursiveStruct.
        /// </summary>
        public KitchenSink RecursiveStruct { get; set; }

        /// <summary>
        /// Checks to see if the RecursiveStruct property is set.
        /// </summary>
        internal bool IsSetRecursiveStruct() => this.RecursiveStruct != null;

        /// <summary>
        /// Gets and sets the property SimpleStruct.
        /// </summary>
        public SimpleStruct SimpleStruct { get; set; }

        /// <summary>
        /// Checks to see if the SimpleStruct property is set.
        /// </summary>
        internal bool IsSetSimpleStruct() => this.SimpleStruct != null;

        /// <summary>
        /// Gets and sets the property String.
        /// </summary>
        public string String { get; set; }

        /// <summary>
        /// Checks to see if the String property is set.
        /// </summary>
        internal bool IsSetString() => this.String != null;

        /// <summary>
        /// Gets and sets the property StructWithJsonName.
        /// </summary>
        public StructWithJsonName StructWithJsonName { get; set; }

        /// <summary>
        /// Checks to see if the StructWithJsonName property is set.
        /// </summary>
        internal bool IsSetStructWithJsonName() => this.StructWithJsonName != null;

        /// <summary>
        /// Gets and sets the property Timestamp.
        /// </summary>
        public DateTime? Timestamp { get; set; }

        /// <summary>
        /// Checks to see if the Timestamp property is set.
        /// </summary>
        internal bool IsSetTimestamp() => this.Timestamp.HasValue;

        /// <summary>
        /// Gets and sets the property UnixTimestamp.
        /// </summary>
        public DateTime? UnixTimestamp { get; set; }

        /// <summary>
        /// Checks to see if the UnixTimestamp property is set.
        /// </summary>
        internal bool IsSetUnixTimestamp() => this.UnixTimestamp.HasValue;

        internal static readonly Amazon.Runtime.Serde.Internal.StructureSchema ShapeSchema = new Amazon.Runtime.Serde.Internal.StructureSchema("KitchenSink")
        {
            Create = static () => new KitchenSinkOperationRequest(),
            Members =
            [
                new("Blob", Amazon.Runtime.Serde.Internal.Prelude.Blob),
                new("Boolean", Amazon.Runtime.Serde.Internal.Prelude.Boolean),
                new("Double", Amazon.Runtime.Serde.Internal.Prelude.Double),
                new("EmptyStruct", Amazon.JsonProtocol.Model.EmptyStruct.ShapeSchema),
                new("Float", Amazon.Runtime.Serde.Internal.Prelude.Float),
                new("HttpdateTimestamp", Amazon.Runtime.Serde.Internal.Prelude.Timestamp) { TimestampFormat = Amazon.Runtime.Serde.TimestampFormat.HttpDate },
                new("Integer", Amazon.Runtime.Serde.Internal.Prelude.Integer),
                new("Iso8601Timestamp", Amazon.Runtime.Serde.Internal.Prelude.Timestamp) { TimestampFormat = Amazon.Runtime.Serde.TimestampFormat.DateTime },
                new("JsonValue", Amazon.Runtime.Serde.Internal.Prelude.String) { MediaType = "application/json" },
                new("ListOfLists", new Amazon.Runtime.Serde.Internal.ListSchema<List<string>>("ListOfListOfStrings", new Amazon.Runtime.Serde.Internal.ListSchema<string>("ListOfStrings", Amazon.Runtime.Serde.Internal.Prelude.String))),
                new("ListOfMapsOfStrings", new Amazon.Runtime.Serde.Internal.ListSchema<Dictionary<string, string>>("ListOfMapsOfStrings", new Amazon.Runtime.Serde.Internal.MapSchema<string>("MapOfStrings", Amazon.Runtime.Serde.Internal.Prelude.String))),
                new("ListOfStrings", new Amazon.Runtime.Serde.Internal.ListSchema<string>("ListOfStrings", Amazon.Runtime.Serde.Internal.Prelude.String)),
                new("ListOfStructs", new Amazon.Runtime.Serde.Internal.ListSchema<SimpleStruct>("ListOfStructs", Amazon.JsonProtocol.Model.SimpleStruct.ShapeSchema)),
                new("Long", Amazon.Runtime.Serde.Internal.Prelude.Long),
                new("MapOfListsOfStrings", new Amazon.Runtime.Serde.Internal.MapSchema<List<string>>("MapOfListsOfStrings", new Amazon.Runtime.Serde.Internal.ListSchema<string>("ListOfStrings", Amazon.Runtime.Serde.Internal.Prelude.String))),
                new("MapOfMaps", new Amazon.Runtime.Serde.Internal.MapSchema<Dictionary<string, string>>("MapOfMapOfStrings", new Amazon.Runtime.Serde.Internal.MapSchema<string>("MapOfStrings", Amazon.Runtime.Serde.Internal.Prelude.String))),
                new("MapOfStrings", new Amazon.Runtime.Serde.Internal.MapSchema<string>("MapOfStrings", Amazon.Runtime.Serde.Internal.Prelude.String)),
                new("MapOfStructs", new Amazon.Runtime.Serde.Internal.MapSchema<SimpleStruct>("MapOfStructs", Amazon.JsonProtocol.Model.SimpleStruct.ShapeSchema)),
                new("RecursiveList", new Amazon.Runtime.Serde.Internal.ListSchema<KitchenSink>("ListOfKitchenSinks", () => Amazon.JsonProtocol.Model.KitchenSink.ShapeSchema)),
                new("RecursiveMap", new Amazon.Runtime.Serde.Internal.MapSchema<KitchenSink>("MapOfKitchenSinks", () => Amazon.JsonProtocol.Model.KitchenSink.ShapeSchema)),
                new("RecursiveStruct", () => Amazon.JsonProtocol.Model.KitchenSink.ShapeSchema),
                new("SimpleStruct", Amazon.JsonProtocol.Model.SimpleStruct.ShapeSchema),
                new("String", Amazon.Runtime.Serde.Internal.Prelude.String),
                new("StructWithJsonName", Amazon.JsonProtocol.Model.StructWithJsonName.ShapeSchema),
                new("Timestamp", Amazon.Runtime.Serde.Internal.Prelude.Timestamp),
                new("UnixTimestamp", Amazon.Runtime.Serde.Internal.Prelude.Timestamp) { TimestampFormat = Amazon.Runtime.Serde.TimestampFormat.EpochSeconds },
            ],
        };

        Amazon.Runtime.Serde.Internal.StructureSchema Amazon.Runtime.Serde.ISerializableStruct.Schema => ShapeSchema;

        void Amazon.Runtime.Serde.ISerializableStruct.Write(Amazon.Runtime.Serde.ShapeWriter writer)
        {
            if (IsSetBlob())
            {
                writer.WriteBlob(ShapeSchema.Member(0), Blob);
            }
            if (IsSetBoolean())
            {
                writer.WriteBoolean(ShapeSchema.Member(1), Boolean.Value);
            }
            if (IsSetDouble())
            {
                writer.WriteDouble(ShapeSchema.Member(2), Double.Value);
            }
            if (IsSetEmptyStruct())
            {
                writer.WriteStruct(ShapeSchema.Member(3), EmptyStruct);
            }
            if (IsSetFloat())
            {
                writer.WriteFloat(ShapeSchema.Member(4), Float.Value);
            }
            if (IsSetHttpdateTimestamp())
            {
                writer.WriteTimestamp(ShapeSchema.Member(5), HttpdateTimestamp.Value);
            }
            if (IsSetInteger())
            {
                writer.WriteInteger(ShapeSchema.Member(6), Integer.Value);
            }
            if (IsSetIso8601Timestamp())
            {
                writer.WriteTimestamp(ShapeSchema.Member(7), Iso8601Timestamp.Value);
            }
            if (IsSetJsonValue())
            {
                writer.WriteString(ShapeSchema.Member(8), JsonValue);
            }
            if (IsSetListOfLists())
            {
                var element0 = ShapeSchema.Member(9).ListMember;
                writer.WriteStartList(ShapeSchema.Member(9), ListOfLists.Count);
                foreach (var item0 in ListOfLists)
                {
                    writer.WriteStringList(element0, item0);
                }
                writer.WriteEndList();
            }
            if (IsSetListOfMapsOfStrings())
            {
                var element0 = ShapeSchema.Member(10).ListMember;
                writer.WriteStartList(ShapeSchema.Member(10), ListOfMapsOfStrings.Count);
                foreach (var item0 in ListOfMapsOfStrings)
                {
                    writer.WriteStringMap(element0, item0);
                }
                writer.WriteEndList();
            }
            if (IsSetListOfStrings())
            {
                writer.WriteStringList(ShapeSchema.Member(11), ListOfStrings);
            }
            if (IsSetListOfStructs())
            {
                writer.WriteStructList(ShapeSchema.Member(12), ListOfStructs);
            }
            if (IsSetLong())
            {
                writer.WriteLong(ShapeSchema.Member(13), Long.Value);
            }
            if (IsSetMapOfListsOfStrings())
            {
                var value0 = ShapeSchema.Member(14).MapValue;
                writer.WriteStartMap(ShapeSchema.Member(14), MapOfListsOfStrings.Count);
                foreach (var entry0 in MapOfListsOfStrings)
                {
                    writer.WriteKey(entry0.Key);
                    writer.WriteStringList(value0, entry0.Value);
                }
                writer.WriteEndMap();
            }
            if (IsSetMapOfMaps())
            {
                var value0 = ShapeSchema.Member(15).MapValue;
                writer.WriteStartMap(ShapeSchema.Member(15), MapOfMaps.Count);
                foreach (var entry0 in MapOfMaps)
                {
                    writer.WriteKey(entry0.Key);
                    writer.WriteStringMap(value0, entry0.Value);
                }
                writer.WriteEndMap();
            }
            if (IsSetMapOfStrings())
            {
                writer.WriteStringMap(ShapeSchema.Member(16), MapOfStrings);
            }
            if (IsSetMapOfStructs())
            {
                writer.WriteStructMap(ShapeSchema.Member(17), MapOfStructs);
            }
            if (IsSetRecursiveList())
            {
                writer.WriteStructList(ShapeSchema.Member(18), RecursiveList);
            }
            if (IsSetRecursiveMap())
            {
                writer.WriteStructMap(ShapeSchema.Member(19), RecursiveMap);
            }
            if (IsSetRecursiveStruct())
            {
                writer.WriteStruct(ShapeSchema.Member(20), RecursiveStruct);
            }
            if (IsSetSimpleStruct())
            {
                writer.WriteStruct(ShapeSchema.Member(21), SimpleStruct);
            }
            if (IsSetString())
            {
                writer.WriteString(ShapeSchema.Member(22), String);
            }
            if (IsSetStructWithJsonName())
            {
                writer.WriteStruct(ShapeSchema.Member(23), StructWithJsonName);
            }
            if (IsSetTimestamp())
            {
                writer.WriteTimestamp(ShapeSchema.Member(24), Timestamp.Value);
            }
            if (IsSetUnixTimestamp())
            {
                writer.WriteTimestamp(ShapeSchema.Member(25), UnixTimestamp.Value);
            }
        }

        void Amazon.Runtime.Serde.ISerializableStruct.ReadMember(int index, Amazon.Runtime.Serde.ShapeReader reader)
        {
            switch (index)
            {
                case 0: Blob = reader.ReadBlob(ShapeSchema.Member(0)); break;
                case 1: Boolean = reader.ReadBoolean(ShapeSchema.Member(1)); break;
                case 2: Double = reader.ReadDouble(ShapeSchema.Member(2)); break;
                case 3: EmptyStruct = reader.ReadStruct<EmptyStruct>(ShapeSchema.Member(3)); break;
                case 4: Float = reader.ReadFloat(ShapeSchema.Member(4)); break;
                case 5: HttpdateTimestamp = reader.ReadTimestamp(ShapeSchema.Member(5)); break;
                case 6: Integer = reader.ReadInteger(ShapeSchema.Member(6)); break;
                case 7: Iso8601Timestamp = reader.ReadTimestamp(ShapeSchema.Member(7)); break;
                case 8: JsonValue = reader.ReadString(ShapeSchema.Member(8)); break;
                case 9: ListOfLists = reader.ReadList<List<string>>(ShapeSchema.Member(9)); break;
                case 10: ListOfMapsOfStrings = reader.ReadList<Dictionary<string, string>>(ShapeSchema.Member(10)); break;
                case 11: ListOfStrings = reader.ReadList<string>(ShapeSchema.Member(11)); break;
                case 12: ListOfStructs = reader.ReadList<SimpleStruct>(ShapeSchema.Member(12)); break;
                case 13: Long = reader.ReadLong(ShapeSchema.Member(13)); break;
                case 14: MapOfListsOfStrings = reader.ReadMap<List<string>>(ShapeSchema.Member(14)); break;
                case 15: MapOfMaps = reader.ReadMap<Dictionary<string, string>>(ShapeSchema.Member(15)); break;
                case 16: MapOfStrings = reader.ReadMap<string>(ShapeSchema.Member(16)); break;
                case 17: MapOfStructs = reader.ReadMap<SimpleStruct>(ShapeSchema.Member(17)); break;
                case 18: RecursiveList = reader.ReadList<KitchenSink>(ShapeSchema.Member(18)); break;
                case 19: RecursiveMap = reader.ReadMap<KitchenSink>(ShapeSchema.Member(19)); break;
                case 20: RecursiveStruct = reader.ReadStruct<KitchenSink>(ShapeSchema.Member(20)); break;
                case 21: SimpleStruct = reader.ReadStruct<SimpleStruct>(ShapeSchema.Member(21)); break;
                case 22: String = reader.ReadString(ShapeSchema.Member(22)); break;
                case 23: StructWithJsonName = reader.ReadStruct<StructWithJsonName>(ShapeSchema.Member(23)); break;
                case 24: Timestamp = reader.ReadTimestamp(ShapeSchema.Member(24)); break;
                case 25: UnixTimestamp = reader.ReadTimestamp(ShapeSchema.Member(25)); break;
            }
        }

        internal static readonly Amazon.Runtime.Serde.Internal.OperationSchema OperationSchema = new("KitchenSinkOperation")
        {
            Service = Amazon.JsonProtocol.Internal.AmazonJsonProtocolServiceSchema.Service,
            Input = ShapeSchema,
            Output = Amazon.JsonProtocol.Model.KitchenSinkOperationResponse.ShapeSchema,
            Errors = [Amazon.JsonProtocol.Model.ErrorWithMembersException.ShapeSchema, Amazon.JsonProtocol.Model.ErrorWithoutMembersException.ShapeSchema],
        };
    }
}
