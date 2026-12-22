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
    /// Container for the parameters to the OmitsSerializingEmptyLists operation. Omits serializing
    /// empty lists. Because empty strings are serilized as `Foo=`, empty lists cannot also
    /// be serialized as `Foo=` and instead must be omitted.
    /// </summary>
    public partial class OmitsSerializingEmptyListsRequest : AmazonRestJsonProtocolRequest, Amazon.Runtime.Serde.ISerializableStruct
    {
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

        internal static readonly Amazon.Runtime.Serde.Internal.StructureSchema ShapeSchema = new Amazon.Runtime.Serde.Internal.StructureSchema("OmitsSerializingEmptyListsInput")
        {
            Create = static () => new OmitsSerializingEmptyListsRequest(),
            Members =
            [
                new("queryBooleanList", new Amazon.Runtime.Serde.Internal.ListSchema<bool>("BooleanList", Amazon.Runtime.Serde.Internal.Prelude.Boolean)) { Http = new() { Query = "BooleanList" } },
                new("queryDoubleList", new Amazon.Runtime.Serde.Internal.ListSchema<double>("DoubleList", Amazon.Runtime.Serde.Internal.Prelude.Double)) { Http = new() { Query = "DoubleList" } },
                new("queryEnumList", new Amazon.Runtime.Serde.Internal.ListSchema<string>("FooEnumList", Amazon.Runtime.Serde.Internal.Prelude.String)) { Http = new() { Query = "EnumList" } },
                new("queryIntegerEnumList", new Amazon.Runtime.Serde.Internal.ListSchema<int>("IntegerEnumList", Amazon.Runtime.Serde.Internal.Prelude.Integer)) { Http = new() { Query = "IntegerEnumList" } },
                new("queryIntegerList", new Amazon.Runtime.Serde.Internal.ListSchema<int>("IntegerList", Amazon.Runtime.Serde.Internal.Prelude.Integer)) { Http = new() { Query = "IntegerList" } },
                new("queryStringList", new Amazon.Runtime.Serde.Internal.ListSchema<string>("StringList", Amazon.Runtime.Serde.Internal.Prelude.String)) { Http = new() { Query = "StringList" } },
                new("queryTimestampList", new Amazon.Runtime.Serde.Internal.ListSchema<DateTime>("TimestampList", Amazon.Runtime.Serde.Internal.Prelude.Timestamp)) { Http = new() { Query = "TimestampList" } },
            ],
        };

        Amazon.Runtime.Serde.Internal.StructureSchema Amazon.Runtime.Serde.ISerializableStruct.Schema => ShapeSchema;

        void Amazon.Runtime.Serde.ISerializableStruct.Write(Amazon.Runtime.Serde.ShapeWriter writer)
        {
            if (IsSetQueryBooleanList())
            {
                var element0 = ShapeSchema.Member(0).ListMember;
                writer.WriteStartList(ShapeSchema.Member(0), QueryBooleanList.Count);
                foreach (var item0 in QueryBooleanList)
                {
                    writer.WriteBoolean(element0, item0);
                }
                writer.WriteEndList();
            }
            if (IsSetQueryDoubleList())
            {
                writer.WriteDoubleList(ShapeSchema.Member(1), QueryDoubleList);
            }
            if (IsSetQueryEnumList())
            {
                writer.WriteStringList(ShapeSchema.Member(2), QueryEnumList);
            }
            if (IsSetQueryIntegerEnumList())
            {
                var element0 = ShapeSchema.Member(3).ListMember;
                writer.WriteStartList(ShapeSchema.Member(3), QueryIntegerEnumList.Count);
                foreach (var item0 in QueryIntegerEnumList)
                {
                    writer.WriteInteger(element0, item0);
                }
                writer.WriteEndList();
            }
            if (IsSetQueryIntegerList())
            {
                var element0 = ShapeSchema.Member(4).ListMember;
                writer.WriteStartList(ShapeSchema.Member(4), QueryIntegerList.Count);
                foreach (var item0 in QueryIntegerList)
                {
                    writer.WriteInteger(element0, item0);
                }
                writer.WriteEndList();
            }
            if (IsSetQueryStringList())
            {
                writer.WriteStringList(ShapeSchema.Member(5), QueryStringList);
            }
            if (IsSetQueryTimestampList())
            {
                var element0 = ShapeSchema.Member(6).ListMember;
                writer.WriteStartList(ShapeSchema.Member(6), QueryTimestampList.Count);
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
                case 0: QueryBooleanList = reader.ReadList<bool>(ShapeSchema.Member(0)); break;
                case 1: QueryDoubleList = reader.ReadList<double>(ShapeSchema.Member(1)); break;
                case 2: QueryEnumList = reader.ReadList<string>(ShapeSchema.Member(2)); break;
                case 3: QueryIntegerEnumList = reader.ReadList<int>(ShapeSchema.Member(3)); break;
                case 4: QueryIntegerList = reader.ReadList<int>(ShapeSchema.Member(4)); break;
                case 5: QueryStringList = reader.ReadList<string>(ShapeSchema.Member(5)); break;
                case 6: QueryTimestampList = reader.ReadList<DateTime>(ShapeSchema.Member(6)); break;
            }
        }

        internal static readonly Amazon.Runtime.Serde.Internal.OperationSchema OperationSchema = new("OmitsSerializingEmptyLists")
        {
            Service = Amazon.RestJsonProtocol.Internal.AmazonRestJsonProtocolServiceSchema.Service,
            Input = ShapeSchema,
            Output = Amazon.RestJsonProtocol.Model.OmitsSerializingEmptyListsResponse.ShapeSchema,
            Http = new("POST", "/OmitsSerializingEmptyLists"),
        };
    }
}
