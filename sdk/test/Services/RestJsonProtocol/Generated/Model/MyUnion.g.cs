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

namespace Amazon.RestJsonProtocol.Model
{
    /// <summary>
    /// A union with a representative set of types for members.
    /// </summary>
    public partial class MyUnion : Amazon.Runtime.Serde.ISerializableStruct
    {
        /// <summary>
        /// Gets and sets the property BlobValue.
        /// </summary>
        public MemoryStream BlobValue { get; set; }

        /// <summary>
        /// Checks to see if the BlobValue property is set.
        /// </summary>
        internal bool IsSetBlobValue() => this.BlobValue != null;

        /// <summary>
        /// Gets and sets the property BooleanValue.
        /// </summary>
        public bool? BooleanValue { get; set; }

        /// <summary>
        /// Checks to see if the BooleanValue property is set.
        /// </summary>
        internal bool IsSetBooleanValue() => this.BooleanValue.HasValue;

        /// <summary>
        /// Gets and sets the property EnumValue.
        /// </summary>
        public FooEnum EnumValue { get; set; }

        /// <summary>
        /// Checks to see if the EnumValue property is set.
        /// </summary>
        internal bool IsSetEnumValue() => this.EnumValue != null;

        /// <summary>
        /// Gets and sets the property ListValue.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<string> ListValue { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the ListValue property is set.
        /// </summary>
        internal bool IsSetListValue() => this.ListValue != null && (this.ListValue.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property MapValue.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public Dictionary<string, string> MapValue { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, string>() : null;

        /// <summary>
        /// Checks to see if the MapValue property is set.
        /// </summary>
        internal bool IsSetMapValue() => this.MapValue != null && (this.MapValue.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property NumberValue.
        /// </summary>
        public int? NumberValue { get; set; }

        /// <summary>
        /// Checks to see if the NumberValue property is set.
        /// </summary>
        internal bool IsSetNumberValue() => this.NumberValue.HasValue;

        /// <summary>
        /// Gets and sets the property RenamedStructureValue.
        /// </summary>
        public RenamedGreeting RenamedStructureValue { get; set; }

        /// <summary>
        /// Checks to see if the RenamedStructureValue property is set.
        /// </summary>
        internal bool IsSetRenamedStructureValue() => this.RenamedStructureValue != null;

        /// <summary>
        /// Gets and sets the property StringValue.
        /// </summary>
        public string StringValue { get; set; }

        /// <summary>
        /// Checks to see if the StringValue property is set.
        /// </summary>
        internal bool IsSetStringValue() => this.StringValue != null;

        /// <summary>
        /// Gets and sets the property StructureValue.
        /// </summary>
        public GreetingStruct StructureValue { get; set; }

        /// <summary>
        /// Checks to see if the StructureValue property is set.
        /// </summary>
        internal bool IsSetStructureValue() => this.StructureValue != null;

        /// <summary>
        /// Gets and sets the property TimestampValue.
        /// </summary>
        public DateTime? TimestampValue { get; set; }

        /// <summary>
        /// Checks to see if the TimestampValue property is set.
        /// </summary>
        internal bool IsSetTimestampValue() => this.TimestampValue.HasValue;

        /// <summary>
        /// Gets and sets the property UnionValue.
        /// </summary>
        public NestedUnion UnionValue { get; set; }

        /// <summary>
        /// Checks to see if the UnionValue property is set.
        /// </summary>
        internal bool IsSetUnionValue() => this.UnionValue != null;

        internal static readonly Amazon.Runtime.Serde.Internal.StructureSchema ShapeSchema = new Amazon.Runtime.Serde.Internal.UnionSchema("MyUnion")
        {
            Create = static () => new MyUnion(),
            Members =
            [
                new("blobValue", Amazon.Runtime.Serde.Internal.Prelude.Blob),
                new("booleanValue", Amazon.Runtime.Serde.Internal.Prelude.Boolean),
                new("enumValue", Amazon.Runtime.Serde.Internal.Prelude.String),
                new("listValue", new Amazon.Runtime.Serde.Internal.ListSchema<string>("StringList", Amazon.Runtime.Serde.Internal.Prelude.String)),
                new("mapValue", new Amazon.Runtime.Serde.Internal.MapSchema<string>("StringMap", Amazon.Runtime.Serde.Internal.Prelude.String)),
                new("numberValue", Amazon.Runtime.Serde.Internal.Prelude.Integer),
                new("renamedStructureValue", Amazon.RestJsonProtocol.Model.RenamedGreeting.ShapeSchema),
                new("stringValue", Amazon.Runtime.Serde.Internal.Prelude.String),
                new("structureValue", Amazon.RestJsonProtocol.Model.GreetingStruct.ShapeSchema),
                new("timestampValue", Amazon.Runtime.Serde.Internal.Prelude.Timestamp),
                new("unionValue", Amazon.RestJsonProtocol.Model.NestedUnion.ShapeSchema),
            ],
        };

        Amazon.Runtime.Serde.Internal.StructureSchema Amazon.Runtime.Serde.ISerializableStruct.Schema => ShapeSchema;

        void Amazon.Runtime.Serde.ISerializableStruct.Write(Amazon.Runtime.Serde.ShapeWriter writer)
        {
            if (IsSetBlobValue())
            {
                writer.WriteBlob(ShapeSchema.Member(0), BlobValue);
            }
            if (IsSetBooleanValue())
            {
                writer.WriteBoolean(ShapeSchema.Member(1), BooleanValue.Value);
            }
            if (IsSetEnumValue())
            {
                writer.WriteString(ShapeSchema.Member(2), EnumValue);
            }
            if (IsSetListValue())
            {
                writer.WriteStringList(ShapeSchema.Member(3), ListValue);
            }
            if (IsSetMapValue())
            {
                writer.WriteStringMap(ShapeSchema.Member(4), MapValue);
            }
            if (IsSetNumberValue())
            {
                writer.WriteInteger(ShapeSchema.Member(5), NumberValue.Value);
            }
            if (IsSetRenamedStructureValue())
            {
                writer.WriteStruct(ShapeSchema.Member(6), RenamedStructureValue);
            }
            if (IsSetStringValue())
            {
                writer.WriteString(ShapeSchema.Member(7), StringValue);
            }
            if (IsSetStructureValue())
            {
                writer.WriteStruct(ShapeSchema.Member(8), StructureValue);
            }
            if (IsSetTimestampValue())
            {
                writer.WriteTimestamp(ShapeSchema.Member(9), TimestampValue.Value);
            }
            if (IsSetUnionValue())
            {
                writer.WriteStruct(ShapeSchema.Member(10), UnionValue);
            }
        }

        void Amazon.Runtime.Serde.ISerializableStruct.ReadMember(int index, Amazon.Runtime.Serde.ShapeReader reader)
        {
            switch (index)
            {
                case 0: BlobValue = reader.ReadBlob(ShapeSchema.Member(0)); break;
                case 1: BooleanValue = reader.ReadBoolean(ShapeSchema.Member(1)); break;
                case 2: EnumValue = reader.ReadString(ShapeSchema.Member(2)); break;
                case 3: ListValue = reader.ReadList<string>(ShapeSchema.Member(3)); break;
                case 4: MapValue = reader.ReadMap<string>(ShapeSchema.Member(4)); break;
                case 5: NumberValue = reader.ReadInteger(ShapeSchema.Member(5)); break;
                case 6: RenamedStructureValue = reader.ReadStruct<RenamedGreeting>(ShapeSchema.Member(6)); break;
                case 7: StringValue = reader.ReadString(ShapeSchema.Member(7)); break;
                case 8: StructureValue = reader.ReadStruct<GreetingStruct>(ShapeSchema.Member(8)); break;
                case 9: TimestampValue = reader.ReadTimestamp(ShapeSchema.Member(9)); break;
                case 10: UnionValue = reader.ReadStruct<NestedUnion>(ShapeSchema.Member(10)); break;
            }
        }
    }
}
