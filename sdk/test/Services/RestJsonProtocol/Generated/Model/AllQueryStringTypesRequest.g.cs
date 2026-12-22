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
    /// Container for the parameters to the AllQueryStringTypes operation. This example uses
    /// all query string types.
    /// </summary>
    public partial class AllQueryStringTypesRequest : AmazonRestJsonProtocolRequest, Amazon.Runtime.Serde.ISerializableStruct
    {
        /// <summary>
        /// Gets and sets the property QueryBoolean.
        /// </summary>
        public bool? QueryBoolean { get; set; }

        /// <summary>
        /// Checks to see if the QueryBoolean property is set.
        /// </summary>
        internal bool IsSetQueryBoolean() => this.QueryBoolean.HasValue;

        /// <summary>
        /// Gets and sets the property QueryBooleanList.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<bool> QueryBooleanList { get; set; } = AWSConfigs.InitializeCollections ? new List<bool>() : null;

        /// <summary>
        /// Checks to see if the QueryBooleanList property is set.
        /// </summary>
        internal bool IsSetQueryBooleanList() => this.QueryBooleanList != null && (this.QueryBooleanList.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property QueryByte.
        /// </summary>
        public sbyte? QueryByte { get; set; }

        /// <summary>
        /// Checks to see if the QueryByte property is set.
        /// </summary>
        internal bool IsSetQueryByte() => this.QueryByte.HasValue;

        /// <summary>
        /// Gets and sets the property QueryDouble.
        /// </summary>
        public double? QueryDouble { get; set; }

        /// <summary>
        /// Checks to see if the QueryDouble property is set.
        /// </summary>
        internal bool IsSetQueryDouble() => this.QueryDouble.HasValue;

        /// <summary>
        /// Gets and sets the property QueryDoubleList.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<double> QueryDoubleList { get; set; } = AWSConfigs.InitializeCollections ? new List<double>() : null;

        /// <summary>
        /// Checks to see if the QueryDoubleList property is set.
        /// </summary>
        internal bool IsSetQueryDoubleList() => this.QueryDoubleList != null && (this.QueryDoubleList.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property QueryEnum.
        /// </summary>
        public FooEnum QueryEnum { get; set; }

        /// <summary>
        /// Checks to see if the QueryEnum property is set.
        /// </summary>
        internal bool IsSetQueryEnum() => this.QueryEnum != null;

        /// <summary>
        /// Gets and sets the property QueryEnumList.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<string> QueryEnumList { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the QueryEnumList property is set.
        /// </summary>
        internal bool IsSetQueryEnumList() => this.QueryEnumList != null && (this.QueryEnumList.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property QueryFloat.
        /// </summary>
        public float? QueryFloat { get; set; }

        /// <summary>
        /// Checks to see if the QueryFloat property is set.
        /// </summary>
        internal bool IsSetQueryFloat() => this.QueryFloat.HasValue;

        /// <summary>
        /// Gets and sets the property QueryInteger.
        /// </summary>
        public int? QueryInteger { get; set; }

        /// <summary>
        /// Checks to see if the QueryInteger property is set.
        /// </summary>
        internal bool IsSetQueryInteger() => this.QueryInteger.HasValue;

        /// <summary>
        /// Gets and sets the property QueryIntegerEnum.
        /// </summary>
        public int? QueryIntegerEnum { get; set; }

        /// <summary>
        /// Checks to see if the QueryIntegerEnum property is set.
        /// </summary>
        internal bool IsSetQueryIntegerEnum() => this.QueryIntegerEnum.HasValue;

        /// <summary>
        /// Gets and sets the property QueryIntegerEnumList.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<int> QueryIntegerEnumList { get; set; } = AWSConfigs.InitializeCollections ? new List<int>() : null;

        /// <summary>
        /// Checks to see if the QueryIntegerEnumList property is set.
        /// </summary>
        internal bool IsSetQueryIntegerEnumList() => this.QueryIntegerEnumList != null && (this.QueryIntegerEnumList.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property QueryIntegerList.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<int> QueryIntegerList { get; set; } = AWSConfigs.InitializeCollections ? new List<int>() : null;

        /// <summary>
        /// Checks to see if the QueryIntegerList property is set.
        /// </summary>
        internal bool IsSetQueryIntegerList() => this.QueryIntegerList != null && (this.QueryIntegerList.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property QueryIntegerSet.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<int> QueryIntegerSet { get; set; } = AWSConfigs.InitializeCollections ? new List<int>() : null;

        /// <summary>
        /// Checks to see if the QueryIntegerSet property is set.
        /// </summary>
        internal bool IsSetQueryIntegerSet() => this.QueryIntegerSet != null && (this.QueryIntegerSet.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property QueryLong.
        /// </summary>
        public long? QueryLong { get; set; }

        /// <summary>
        /// Checks to see if the QueryLong property is set.
        /// </summary>
        internal bool IsSetQueryLong() => this.QueryLong.HasValue;

        /// <summary>
        /// Gets and sets the property QueryParamsMapOfStringList.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public Dictionary<string, List<string>> QueryParamsMapOfStringList { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, List<string>>() : null;

        /// <summary>
        /// Checks to see if the QueryParamsMapOfStringList property is set.
        /// </summary>
        internal bool IsSetQueryParamsMapOfStringList() => this.QueryParamsMapOfStringList != null && (this.QueryParamsMapOfStringList.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property QueryShort.
        /// </summary>
        public short? QueryShort { get; set; }

        /// <summary>
        /// Checks to see if the QueryShort property is set.
        /// </summary>
        internal bool IsSetQueryShort() => this.QueryShort.HasValue;

        /// <summary>
        /// Gets and sets the property QueryString.
        /// </summary>
        public string QueryString { get; set; }

        /// <summary>
        /// Checks to see if the QueryString property is set.
        /// </summary>
        internal bool IsSetQueryString() => this.QueryString != null;

        /// <summary>
        /// Gets and sets the property QueryStringList.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<string> QueryStringList { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the QueryStringList property is set.
        /// </summary>
        internal bool IsSetQueryStringList() => this.QueryStringList != null && (this.QueryStringList.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property QueryStringSet.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<string> QueryStringSet { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the QueryStringSet property is set.
        /// </summary>
        internal bool IsSetQueryStringSet() => this.QueryStringSet != null && (this.QueryStringSet.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property QueryTimestamp.
        /// </summary>
        public DateTime? QueryTimestamp { get; set; }

        /// <summary>
        /// Checks to see if the QueryTimestamp property is set.
        /// </summary>
        internal bool IsSetQueryTimestamp() => this.QueryTimestamp.HasValue;

        /// <summary>
        /// Gets and sets the property QueryTimestampList.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<DateTime> QueryTimestampList { get; set; } = AWSConfigs.InitializeCollections ? new List<DateTime>() : null;

        /// <summary>
        /// Checks to see if the QueryTimestampList property is set.
        /// </summary>
        internal bool IsSetQueryTimestampList() => this.QueryTimestampList != null && (this.QueryTimestampList.Count > 0 || !AWSConfigs.InitializeCollections);

        internal static readonly Amazon.Runtime.Serde.Internal.StructureSchema ShapeSchema = new Amazon.Runtime.Serde.Internal.StructureSchema("AllQueryStringTypesInput")
        {
            Create = static () => new AllQueryStringTypesRequest(),
            Members =
            [
                new("queryBoolean", Amazon.Runtime.Serde.Internal.Prelude.Boolean) { Http = new() { Query = "Boolean" } },
                new("queryBooleanList", new Amazon.Runtime.Serde.Internal.ListSchema<bool>("BooleanList", Amazon.Runtime.Serde.Internal.Prelude.Boolean)) { Http = new() { Query = "BooleanList" } },
                new("queryByte", Amazon.Runtime.Serde.Internal.Prelude.Byte) { Http = new() { Query = "Byte" } },
                new("queryDouble", Amazon.Runtime.Serde.Internal.Prelude.Double) { Http = new() { Query = "Double" } },
                new("queryDoubleList", new Amazon.Runtime.Serde.Internal.ListSchema<double>("DoubleList", Amazon.Runtime.Serde.Internal.Prelude.Double)) { Http = new() { Query = "DoubleList" } },
                new("queryEnum", Amazon.Runtime.Serde.Internal.Prelude.String) { Http = new() { Query = "Enum" } },
                new("queryEnumList", new Amazon.Runtime.Serde.Internal.ListSchema<string>("FooEnumList", Amazon.Runtime.Serde.Internal.Prelude.String)) { Http = new() { Query = "EnumList" } },
                new("queryFloat", Amazon.Runtime.Serde.Internal.Prelude.Float) { Http = new() { Query = "Float" } },
                new("queryInteger", Amazon.Runtime.Serde.Internal.Prelude.Integer) { Http = new() { Query = "Integer" } },
                new("queryIntegerEnum", Amazon.Runtime.Serde.Internal.Prelude.Integer) { Http = new() { Query = "IntegerEnum" } },
                new("queryIntegerEnumList", new Amazon.Runtime.Serde.Internal.ListSchema<int>("IntegerEnumList", Amazon.Runtime.Serde.Internal.Prelude.Integer)) { Http = new() { Query = "IntegerEnumList" } },
                new("queryIntegerList", new Amazon.Runtime.Serde.Internal.ListSchema<int>("IntegerList", Amazon.Runtime.Serde.Internal.Prelude.Integer)) { Http = new() { Query = "IntegerList" } },
                new("queryIntegerSet", new Amazon.Runtime.Serde.Internal.ListSchema<int>("IntegerSet", Amazon.Runtime.Serde.Internal.Prelude.Integer)) { Http = new() { Query = "IntegerSet" } },
                new("queryLong", Amazon.Runtime.Serde.Internal.Prelude.Long) { Http = new() { Query = "Long" } },
                new("queryParamsMapOfStringList", new Amazon.Runtime.Serde.Internal.MapSchema<List<string>>("StringListMap", new Amazon.Runtime.Serde.Internal.ListSchema<string>("StringList", Amazon.Runtime.Serde.Internal.Prelude.String))) { Http = new() { QueryParams = true } },
                new("queryShort", Amazon.Runtime.Serde.Internal.Prelude.Short) { Http = new() { Query = "Short" } },
                new("queryString", Amazon.Runtime.Serde.Internal.Prelude.String) { Http = new() { Query = "String" } },
                new("queryStringList", new Amazon.Runtime.Serde.Internal.ListSchema<string>("StringList", Amazon.Runtime.Serde.Internal.Prelude.String)) { Http = new() { Query = "StringList" } },
                new("queryStringSet", new Amazon.Runtime.Serde.Internal.ListSchema<string>("StringSet", Amazon.Runtime.Serde.Internal.Prelude.String)) { Http = new() { Query = "StringSet" } },
                new("queryTimestamp", Amazon.Runtime.Serde.Internal.Prelude.Timestamp) { Http = new() { Query = "Timestamp" } },
                new("queryTimestampList", new Amazon.Runtime.Serde.Internal.ListSchema<DateTime>("TimestampList", Amazon.Runtime.Serde.Internal.Prelude.Timestamp)) { Http = new() { Query = "TimestampList" } },
            ],
        };

        Amazon.Runtime.Serde.Internal.StructureSchema Amazon.Runtime.Serde.ISerializableStruct.Schema => ShapeSchema;

        void Amazon.Runtime.Serde.ISerializableStruct.Write(Amazon.Runtime.Serde.ShapeWriter writer)
        {
            if (IsSetQueryBoolean())
            {
                writer.WriteBoolean(ShapeSchema.Member(0), QueryBoolean.Value);
            }
            if (IsSetQueryBooleanList())
            {
                var element0 = ShapeSchema.Member(1).ListMember;
                writer.WriteStartList(ShapeSchema.Member(1), QueryBooleanList.Count);
                foreach (var item0 in QueryBooleanList)
                {
                    writer.WriteBoolean(element0, item0);
                }
                writer.WriteEndList();
            }
            if (IsSetQueryByte())
            {
                writer.WriteByte(ShapeSchema.Member(2), QueryByte.Value);
            }
            if (IsSetQueryDouble())
            {
                writer.WriteDouble(ShapeSchema.Member(3), QueryDouble.Value);
            }
            if (IsSetQueryDoubleList())
            {
                writer.WriteDoubleList(ShapeSchema.Member(4), QueryDoubleList);
            }
            if (IsSetQueryEnum())
            {
                writer.WriteString(ShapeSchema.Member(5), QueryEnum);
            }
            if (IsSetQueryEnumList())
            {
                writer.WriteStringList(ShapeSchema.Member(6), QueryEnumList);
            }
            if (IsSetQueryFloat())
            {
                writer.WriteFloat(ShapeSchema.Member(7), QueryFloat.Value);
            }
            if (IsSetQueryInteger())
            {
                writer.WriteInteger(ShapeSchema.Member(8), QueryInteger.Value);
            }
            if (IsSetQueryIntegerEnum())
            {
                writer.WriteInteger(ShapeSchema.Member(9), QueryIntegerEnum.Value);
            }
            if (IsSetQueryIntegerEnumList())
            {
                var element0 = ShapeSchema.Member(10).ListMember;
                writer.WriteStartList(ShapeSchema.Member(10), QueryIntegerEnumList.Count);
                foreach (var item0 in QueryIntegerEnumList)
                {
                    writer.WriteInteger(element0, item0);
                }
                writer.WriteEndList();
            }
            if (IsSetQueryIntegerList())
            {
                var element0 = ShapeSchema.Member(11).ListMember;
                writer.WriteStartList(ShapeSchema.Member(11), QueryIntegerList.Count);
                foreach (var item0 in QueryIntegerList)
                {
                    writer.WriteInteger(element0, item0);
                }
                writer.WriteEndList();
            }
            if (IsSetQueryIntegerSet())
            {
                var element0 = ShapeSchema.Member(12).ListMember;
                writer.WriteStartList(ShapeSchema.Member(12), QueryIntegerSet.Count);
                foreach (var item0 in QueryIntegerSet)
                {
                    writer.WriteInteger(element0, item0);
                }
                writer.WriteEndList();
            }
            if (IsSetQueryLong())
            {
                writer.WriteLong(ShapeSchema.Member(13), QueryLong.Value);
            }
            if (IsSetQueryParamsMapOfStringList())
            {
                var value0 = ShapeSchema.Member(14).MapValue;
                writer.WriteStartMap(ShapeSchema.Member(14), QueryParamsMapOfStringList.Count);
                foreach (var entry0 in QueryParamsMapOfStringList)
                {
                    writer.WriteKey(entry0.Key);
                    writer.WriteStringList(value0, entry0.Value);
                }
                writer.WriteEndMap();
            }
            if (IsSetQueryShort())
            {
                writer.WriteShort(ShapeSchema.Member(15), QueryShort.Value);
            }
            if (IsSetQueryString())
            {
                writer.WriteString(ShapeSchema.Member(16), QueryString);
            }
            if (IsSetQueryStringList())
            {
                writer.WriteStringList(ShapeSchema.Member(17), QueryStringList);
            }
            if (IsSetQueryStringSet())
            {
                writer.WriteStringList(ShapeSchema.Member(18), QueryStringSet);
            }
            if (IsSetQueryTimestamp())
            {
                writer.WriteTimestamp(ShapeSchema.Member(19), QueryTimestamp.Value);
            }
            if (IsSetQueryTimestampList())
            {
                var element0 = ShapeSchema.Member(20).ListMember;
                writer.WriteStartList(ShapeSchema.Member(20), QueryTimestampList.Count);
                foreach (var item0 in QueryTimestampList)
                {
                    writer.WriteTimestamp(element0, item0);
                }
                writer.WriteEndList();
            }
        }

        void Amazon.Runtime.Serde.ISerializableStruct.ReadMember(int index, Amazon.Runtime.Serde.ShapeReader reader)
        {
            switch (index)
            {
                case 0: QueryBoolean = reader.ReadBoolean(ShapeSchema.Member(0)); break;
                case 1: QueryBooleanList = reader.ReadList<bool>(ShapeSchema.Member(1)); break;
                case 2: QueryByte = reader.ReadByte(ShapeSchema.Member(2)); break;
                case 3: QueryDouble = reader.ReadDouble(ShapeSchema.Member(3)); break;
                case 4: QueryDoubleList = reader.ReadList<double>(ShapeSchema.Member(4)); break;
                case 5: QueryEnum = reader.ReadString(ShapeSchema.Member(5)); break;
                case 6: QueryEnumList = reader.ReadList<string>(ShapeSchema.Member(6)); break;
                case 7: QueryFloat = reader.ReadFloat(ShapeSchema.Member(7)); break;
                case 8: QueryInteger = reader.ReadInteger(ShapeSchema.Member(8)); break;
                case 9: QueryIntegerEnum = reader.ReadInteger(ShapeSchema.Member(9)); break;
                case 10: QueryIntegerEnumList = reader.ReadList<int>(ShapeSchema.Member(10)); break;
                case 11: QueryIntegerList = reader.ReadList<int>(ShapeSchema.Member(11)); break;
                case 12: QueryIntegerSet = reader.ReadList<int>(ShapeSchema.Member(12)); break;
                case 13: QueryLong = reader.ReadLong(ShapeSchema.Member(13)); break;
                case 14: QueryParamsMapOfStringList = reader.ReadMap<List<string>>(ShapeSchema.Member(14)); break;
                case 15: QueryShort = reader.ReadShort(ShapeSchema.Member(15)); break;
                case 16: QueryString = reader.ReadString(ShapeSchema.Member(16)); break;
                case 17: QueryStringList = reader.ReadList<string>(ShapeSchema.Member(17)); break;
                case 18: QueryStringSet = reader.ReadList<string>(ShapeSchema.Member(18)); break;
                case 19: QueryTimestamp = reader.ReadTimestamp(ShapeSchema.Member(19)); break;
                case 20: QueryTimestampList = reader.ReadList<DateTime>(ShapeSchema.Member(20)); break;
            }
        }

        internal static readonly Amazon.Runtime.Serde.Internal.OperationSchema OperationSchema = new("AllQueryStringTypes")
        {
            Service = Amazon.RestJsonProtocol.Internal.AmazonRestJsonProtocolServiceSchema.Service,
            Input = ShapeSchema,
            Output = Amazon.RestJsonProtocol.Model.AllQueryStringTypesResponse.ShapeSchema,
            Http = new("GET", "/AllQueryStringTypesInput"),
        };
    }
}
