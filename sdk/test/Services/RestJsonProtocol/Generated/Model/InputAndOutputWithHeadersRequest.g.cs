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
    /// Container for the parameters to the InputAndOutputWithHeaders operation. The example
    /// tests how requests and responses are serialized when there is no input or output payload
    /// but there are HTTP header bindings.
    /// </summary>
    public partial class InputAndOutputWithHeadersRequest : AmazonRestJsonProtocolRequest, Amazon.Runtime.Serde.ISerializableStruct
    {
        /// <summary>
        /// Gets and sets the property HeaderBooleanList.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<bool> HeaderBooleanList { get; set; } = AWSConfigs.InitializeCollections ? new List<bool>() : null;

        /// <summary>
        /// Checks to see if the HeaderBooleanList property is set.
        /// </summary>
        internal bool IsSetHeaderBooleanList() => this.HeaderBooleanList != null && (this.HeaderBooleanList.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property HeaderByte.
        /// </summary>
        public sbyte? HeaderByte { get; set; }

        /// <summary>
        /// Checks to see if the HeaderByte property is set.
        /// </summary>
        internal bool IsSetHeaderByte() => this.HeaderByte.HasValue;

        /// <summary>
        /// Gets and sets the property HeaderDouble.
        /// </summary>
        public double? HeaderDouble { get; set; }

        /// <summary>
        /// Checks to see if the HeaderDouble property is set.
        /// </summary>
        internal bool IsSetHeaderDouble() => this.HeaderDouble.HasValue;

        /// <summary>
        /// Gets and sets the property HeaderEnum.
        /// </summary>
        public FooEnum HeaderEnum { get; set; }

        /// <summary>
        /// Checks to see if the HeaderEnum property is set.
        /// </summary>
        internal bool IsSetHeaderEnum() => this.HeaderEnum != null;

        /// <summary>
        /// Gets and sets the property HeaderEnumList.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<string> HeaderEnumList { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the HeaderEnumList property is set.
        /// </summary>
        internal bool IsSetHeaderEnumList() => this.HeaderEnumList != null && (this.HeaderEnumList.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property HeaderFalseBool.
        /// </summary>
        public bool? HeaderFalseBool { get; set; }

        /// <summary>
        /// Checks to see if the HeaderFalseBool property is set.
        /// </summary>
        internal bool IsSetHeaderFalseBool() => this.HeaderFalseBool.HasValue;

        /// <summary>
        /// Gets and sets the property HeaderFloat.
        /// </summary>
        public float? HeaderFloat { get; set; }

        /// <summary>
        /// Checks to see if the HeaderFloat property is set.
        /// </summary>
        internal bool IsSetHeaderFloat() => this.HeaderFloat.HasValue;

        /// <summary>
        /// Gets and sets the property HeaderInteger.
        /// </summary>
        public int? HeaderInteger { get; set; }

        /// <summary>
        /// Checks to see if the HeaderInteger property is set.
        /// </summary>
        internal bool IsSetHeaderInteger() => this.HeaderInteger.HasValue;

        /// <summary>
        /// Gets and sets the property HeaderIntegerEnum.
        /// </summary>
        public int? HeaderIntegerEnum { get; set; }

        /// <summary>
        /// Checks to see if the HeaderIntegerEnum property is set.
        /// </summary>
        internal bool IsSetHeaderIntegerEnum() => this.HeaderIntegerEnum.HasValue;

        /// <summary>
        /// Gets and sets the property HeaderIntegerEnumList.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<int> HeaderIntegerEnumList { get; set; } = AWSConfigs.InitializeCollections ? new List<int>() : null;

        /// <summary>
        /// Checks to see if the HeaderIntegerEnumList property is set.
        /// </summary>
        internal bool IsSetHeaderIntegerEnumList() => this.HeaderIntegerEnumList != null && (this.HeaderIntegerEnumList.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property HeaderIntegerList.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<int> HeaderIntegerList { get; set; } = AWSConfigs.InitializeCollections ? new List<int>() : null;

        /// <summary>
        /// Checks to see if the HeaderIntegerList property is set.
        /// </summary>
        internal bool IsSetHeaderIntegerList() => this.HeaderIntegerList != null && (this.HeaderIntegerList.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property HeaderLong.
        /// </summary>
        public long? HeaderLong { get; set; }

        /// <summary>
        /// Checks to see if the HeaderLong property is set.
        /// </summary>
        internal bool IsSetHeaderLong() => this.HeaderLong.HasValue;

        /// <summary>
        /// Gets and sets the property HeaderShort.
        /// </summary>
        public short? HeaderShort { get; set; }

        /// <summary>
        /// Checks to see if the HeaderShort property is set.
        /// </summary>
        internal bool IsSetHeaderShort() => this.HeaderShort.HasValue;

        /// <summary>
        /// Gets and sets the property HeaderString.
        /// </summary>
        public string HeaderString { get; set; }

        /// <summary>
        /// Checks to see if the HeaderString property is set.
        /// </summary>
        internal bool IsSetHeaderString() => this.HeaderString != null;

        /// <summary>
        /// Gets and sets the property HeaderStringList.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<string> HeaderStringList { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the HeaderStringList property is set.
        /// </summary>
        internal bool IsSetHeaderStringList() => this.HeaderStringList != null && (this.HeaderStringList.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property HeaderStringSet.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<string> HeaderStringSet { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the HeaderStringSet property is set.
        /// </summary>
        internal bool IsSetHeaderStringSet() => this.HeaderStringSet != null && (this.HeaderStringSet.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property HeaderTimestampList.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<DateTime> HeaderTimestampList { get; set; } = AWSConfigs.InitializeCollections ? new List<DateTime>() : null;

        /// <summary>
        /// Checks to see if the HeaderTimestampList property is set.
        /// </summary>
        internal bool IsSetHeaderTimestampList() => this.HeaderTimestampList != null && (this.HeaderTimestampList.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property HeaderTrueBool.
        /// </summary>
        public bool? HeaderTrueBool { get; set; }

        /// <summary>
        /// Checks to see if the HeaderTrueBool property is set.
        /// </summary>
        internal bool IsSetHeaderTrueBool() => this.HeaderTrueBool.HasValue;

        internal static readonly Amazon.Runtime.Serde.Internal.StructureSchema ShapeSchema = new Amazon.Runtime.Serde.Internal.StructureSchema("InputAndOutputWithHeadersIO")
        {
            Create = static () => new InputAndOutputWithHeadersRequest(),
            Members =
            [
                new("headerBooleanList", new Amazon.Runtime.Serde.Internal.ListSchema<bool>("BooleanList", Amazon.Runtime.Serde.Internal.Prelude.Boolean)) { Http = new() { Header = "X-BooleanList" } },
                new("headerByte", Amazon.Runtime.Serde.Internal.Prelude.Byte) { Http = new() { Header = "X-Byte" } },
                new("headerDouble", Amazon.Runtime.Serde.Internal.Prelude.Double) { Http = new() { Header = "X-Double" } },
                new("headerEnum", Amazon.Runtime.Serde.Internal.Prelude.String) { Http = new() { Header = "X-Enum" } },
                new("headerEnumList", new Amazon.Runtime.Serde.Internal.ListSchema<string>("FooEnumList", Amazon.Runtime.Serde.Internal.Prelude.String)) { Http = new() { Header = "X-EnumList" } },
                new("headerFalseBool", Amazon.Runtime.Serde.Internal.Prelude.Boolean) { Http = new() { Header = "X-Boolean2" } },
                new("headerFloat", Amazon.Runtime.Serde.Internal.Prelude.Float) { Http = new() { Header = "X-Float" } },
                new("headerInteger", Amazon.Runtime.Serde.Internal.Prelude.Integer) { Http = new() { Header = "X-Integer" } },
                new("headerIntegerEnum", Amazon.Runtime.Serde.Internal.Prelude.Integer) { Http = new() { Header = "X-IntegerEnum" } },
                new("headerIntegerEnumList", new Amazon.Runtime.Serde.Internal.ListSchema<int>("IntegerEnumList", Amazon.Runtime.Serde.Internal.Prelude.Integer)) { Http = new() { Header = "X-IntegerEnumList" } },
                new("headerIntegerList", new Amazon.Runtime.Serde.Internal.ListSchema<int>("IntegerList", Amazon.Runtime.Serde.Internal.Prelude.Integer)) { Http = new() { Header = "X-IntegerList" } },
                new("headerLong", Amazon.Runtime.Serde.Internal.Prelude.Long) { Http = new() { Header = "X-Long" } },
                new("headerShort", Amazon.Runtime.Serde.Internal.Prelude.Short) { Http = new() { Header = "X-Short" } },
                new("headerString", Amazon.Runtime.Serde.Internal.Prelude.String) { Http = new() { Header = "X-String" } },
                new("headerStringList", new Amazon.Runtime.Serde.Internal.ListSchema<string>("StringList", Amazon.Runtime.Serde.Internal.Prelude.String)) { Http = new() { Header = "X-StringList" } },
                new("headerStringSet", new Amazon.Runtime.Serde.Internal.ListSchema<string>("StringSet", Amazon.Runtime.Serde.Internal.Prelude.String)) { Http = new() { Header = "X-StringSet" } },
                new("headerTimestampList", new Amazon.Runtime.Serde.Internal.ListSchema<DateTime>("TimestampList", Amazon.Runtime.Serde.Internal.Prelude.Timestamp)) { Http = new() { Header = "X-TimestampList" } },
                new("headerTrueBool", Amazon.Runtime.Serde.Internal.Prelude.Boolean) { Http = new() { Header = "X-Boolean1" } },
            ],
        };

        Amazon.Runtime.Serde.Internal.StructureSchema Amazon.Runtime.Serde.ISerializableStruct.Schema => ShapeSchema;

        void Amazon.Runtime.Serde.ISerializableStruct.Write(Amazon.Runtime.Serde.ShapeWriter writer)
        {
            if (IsSetHeaderBooleanList())
            {
                var element0 = ShapeSchema.Member(0).ListMember;
                writer.WriteStartList(ShapeSchema.Member(0), HeaderBooleanList.Count);
                foreach (var item0 in HeaderBooleanList)
                {
                    writer.WriteBoolean(element0, item0);
                }
                writer.WriteEndList();
            }
            if (IsSetHeaderByte())
            {
                writer.WriteByte(ShapeSchema.Member(1), HeaderByte.Value);
            }
            if (IsSetHeaderDouble())
            {
                writer.WriteDouble(ShapeSchema.Member(2), HeaderDouble.Value);
            }
            if (IsSetHeaderEnum())
            {
                writer.WriteString(ShapeSchema.Member(3), HeaderEnum);
            }
            if (IsSetHeaderEnumList())
            {
                writer.WriteStringList(ShapeSchema.Member(4), HeaderEnumList);
            }
            if (IsSetHeaderFalseBool())
            {
                writer.WriteBoolean(ShapeSchema.Member(5), HeaderFalseBool.Value);
            }
            if (IsSetHeaderFloat())
            {
                writer.WriteFloat(ShapeSchema.Member(6), HeaderFloat.Value);
            }
            if (IsSetHeaderInteger())
            {
                writer.WriteInteger(ShapeSchema.Member(7), HeaderInteger.Value);
            }
            if (IsSetHeaderIntegerEnum())
            {
                writer.WriteInteger(ShapeSchema.Member(8), HeaderIntegerEnum.Value);
            }
            if (IsSetHeaderIntegerEnumList())
            {
                var element0 = ShapeSchema.Member(9).ListMember;
                writer.WriteStartList(ShapeSchema.Member(9), HeaderIntegerEnumList.Count);
                foreach (var item0 in HeaderIntegerEnumList)
                {
                    writer.WriteInteger(element0, item0);
                }
                writer.WriteEndList();
            }
            if (IsSetHeaderIntegerList())
            {
                var element0 = ShapeSchema.Member(10).ListMember;
                writer.WriteStartList(ShapeSchema.Member(10), HeaderIntegerList.Count);
                foreach (var item0 in HeaderIntegerList)
                {
                    writer.WriteInteger(element0, item0);
                }
                writer.WriteEndList();
            }
            if (IsSetHeaderLong())
            {
                writer.WriteLong(ShapeSchema.Member(11), HeaderLong.Value);
            }
            if (IsSetHeaderShort())
            {
                writer.WriteShort(ShapeSchema.Member(12), HeaderShort.Value);
            }
            if (IsSetHeaderString())
            {
                writer.WriteString(ShapeSchema.Member(13), HeaderString);
            }
            if (IsSetHeaderStringList())
            {
                writer.WriteStringList(ShapeSchema.Member(14), HeaderStringList);
            }
            if (IsSetHeaderStringSet())
            {
                writer.WriteStringList(ShapeSchema.Member(15), HeaderStringSet);
            }
            if (IsSetHeaderTimestampList())
            {
                var element0 = ShapeSchema.Member(16).ListMember;
                writer.WriteStartList(ShapeSchema.Member(16), HeaderTimestampList.Count);
                foreach (var item0 in HeaderTimestampList)
                {
                    writer.WriteTimestamp(element0, item0);
                }
                writer.WriteEndList();
            }
            if (IsSetHeaderTrueBool())
            {
                writer.WriteBoolean(ShapeSchema.Member(17), HeaderTrueBool.Value);
            }
        }

        void Amazon.Runtime.Serde.ISerializableStruct.ReadMember(int index, Amazon.Runtime.Serde.ShapeReader reader)
        {
            switch (index)
            {
                case 0: HeaderBooleanList = reader.ReadList<bool>(ShapeSchema.Member(0)); break;
                case 1: HeaderByte = reader.ReadByte(ShapeSchema.Member(1)); break;
                case 2: HeaderDouble = reader.ReadDouble(ShapeSchema.Member(2)); break;
                case 3: HeaderEnum = reader.ReadString(ShapeSchema.Member(3)); break;
                case 4: HeaderEnumList = reader.ReadList<string>(ShapeSchema.Member(4)); break;
                case 5: HeaderFalseBool = reader.ReadBoolean(ShapeSchema.Member(5)); break;
                case 6: HeaderFloat = reader.ReadFloat(ShapeSchema.Member(6)); break;
                case 7: HeaderInteger = reader.ReadInteger(ShapeSchema.Member(7)); break;
                case 8: HeaderIntegerEnum = reader.ReadInteger(ShapeSchema.Member(8)); break;
                case 9: HeaderIntegerEnumList = reader.ReadList<int>(ShapeSchema.Member(9)); break;
                case 10: HeaderIntegerList = reader.ReadList<int>(ShapeSchema.Member(10)); break;
                case 11: HeaderLong = reader.ReadLong(ShapeSchema.Member(11)); break;
                case 12: HeaderShort = reader.ReadShort(ShapeSchema.Member(12)); break;
                case 13: HeaderString = reader.ReadString(ShapeSchema.Member(13)); break;
                case 14: HeaderStringList = reader.ReadList<string>(ShapeSchema.Member(14)); break;
                case 15: HeaderStringSet = reader.ReadList<string>(ShapeSchema.Member(15)); break;
                case 16: HeaderTimestampList = reader.ReadList<DateTime>(ShapeSchema.Member(16)); break;
                case 17: HeaderTrueBool = reader.ReadBoolean(ShapeSchema.Member(17)); break;
            }
        }

        internal static readonly Amazon.Runtime.Serde.Internal.OperationSchema OperationSchema = new("InputAndOutputWithHeaders")
        {
            Service = Amazon.RestJsonProtocol.Internal.AmazonRestJsonProtocolServiceSchema.Service,
            Input = ShapeSchema,
            Output = Amazon.RestJsonProtocol.Model.InputAndOutputWithHeadersResponse.ShapeSchema,
            Http = new("POST", "/InputAndOutputWithHeaders"),
        };
    }
}
