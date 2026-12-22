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
    /// Container for the parameters to the JsonLists operation. This test case serializes
    /// JSON lists for the following cases for both input and output: 1. Normal JSON lists.
    /// 2. Normal JSON sets. 3. JSON lists of lists. 4. Lists of structures.
    /// </summary>
    public partial class JsonListsRequest : AmazonRestJsonProtocolRequest, Amazon.Runtime.Serde.ISerializableStruct
    {
        /// <summary>
        /// Gets and sets the property BooleanList.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<bool> BooleanList { get; set; } = AWSConfigs.InitializeCollections ? new List<bool>() : null;

        /// <summary>
        /// Checks to see if the BooleanList property is set.
        /// </summary>
        internal bool IsSetBooleanList() => this.BooleanList != null && (this.BooleanList.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property EnumList.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<string> EnumList { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the EnumList property is set.
        /// </summary>
        internal bool IsSetEnumList() => this.EnumList != null && (this.EnumList.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property IntEnumList.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<int> IntEnumList { get; set; } = AWSConfigs.InitializeCollections ? new List<int>() : null;

        /// <summary>
        /// Checks to see if the IntEnumList property is set.
        /// </summary>
        internal bool IsSetIntEnumList() => this.IntEnumList != null && (this.IntEnumList.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property IntegerList.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<int> IntegerList { get; set; } = AWSConfigs.InitializeCollections ? new List<int>() : null;

        /// <summary>
        /// Checks to see if the IntegerList property is set.
        /// </summary>
        internal bool IsSetIntegerList() => this.IntegerList != null && (this.IntegerList.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property NestedStringList.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<List<string>> NestedStringList { get; set; } = AWSConfigs.InitializeCollections ? new List<List<string>>() : null;

        /// <summary>
        /// Checks to see if the NestedStringList property is set.
        /// </summary>
        internal bool IsSetNestedStringList() => this.NestedStringList != null && (this.NestedStringList.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property StringList.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<string> StringList { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the StringList property is set.
        /// </summary>
        internal bool IsSetStringList() => this.StringList != null && (this.StringList.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property StringSet.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<string> StringSet { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the StringSet property is set.
        /// </summary>
        internal bool IsSetStringSet() => this.StringSet != null && (this.StringSet.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property StructureList.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<StructureListMember> StructureList { get; set; } = AWSConfigs.InitializeCollections ? new List<StructureListMember>() : null;

        /// <summary>
        /// Checks to see if the StructureList property is set.
        /// </summary>
        internal bool IsSetStructureList() => this.StructureList != null && (this.StructureList.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property TimestampList.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<DateTime> TimestampList { get; set; } = AWSConfigs.InitializeCollections ? new List<DateTime>() : null;

        /// <summary>
        /// Checks to see if the TimestampList property is set.
        /// </summary>
        internal bool IsSetTimestampList() => this.TimestampList != null && (this.TimestampList.Count > 0 || !AWSConfigs.InitializeCollections);

        internal static readonly Amazon.Runtime.Serde.Internal.StructureSchema ShapeSchema = new Amazon.Runtime.Serde.Internal.StructureSchema("JsonListsInputOutput")
        {
            Create = static () => new JsonListsRequest(),
            Members =
            [
                new("booleanList", new Amazon.Runtime.Serde.Internal.ListSchema<bool>("BooleanList", Amazon.Runtime.Serde.Internal.Prelude.Boolean)),
                new("enumList", new Amazon.Runtime.Serde.Internal.ListSchema<string>("FooEnumList", Amazon.Runtime.Serde.Internal.Prelude.String)),
                new("intEnumList", new Amazon.Runtime.Serde.Internal.ListSchema<int>("IntegerEnumList", Amazon.Runtime.Serde.Internal.Prelude.Integer)),
                new("integerList", new Amazon.Runtime.Serde.Internal.ListSchema<int>("IntegerList", Amazon.Runtime.Serde.Internal.Prelude.Integer)),
                new("nestedStringList", new Amazon.Runtime.Serde.Internal.ListSchema<List<string>>("NestedStringList", new Amazon.Runtime.Serde.Internal.ListSchema<string>("StringList", Amazon.Runtime.Serde.Internal.Prelude.String))),
                new("stringList", new Amazon.Runtime.Serde.Internal.ListSchema<string>("StringList", Amazon.Runtime.Serde.Internal.Prelude.String)),
                new("stringSet", new Amazon.Runtime.Serde.Internal.ListSchema<string>("StringSet", Amazon.Runtime.Serde.Internal.Prelude.String)),
                new("structureList", new Amazon.Runtime.Serde.Internal.ListSchema<StructureListMember>("StructureList", Amazon.RestJsonProtocol.Model.StructureListMember.ShapeSchema)) { Json = new() { Name = "myStructureList" } },
                new("timestampList", new Amazon.Runtime.Serde.Internal.ListSchema<DateTime>("TimestampList", Amazon.Runtime.Serde.Internal.Prelude.Timestamp)),
            ],
        };

        Amazon.Runtime.Serde.Internal.StructureSchema Amazon.Runtime.Serde.ISerializableStruct.Schema => ShapeSchema;

        void Amazon.Runtime.Serde.ISerializableStruct.Write(Amazon.Runtime.Serde.ShapeWriter writer)
        {
            if (IsSetBooleanList())
            {
                var element0 = ShapeSchema.Member(0).ListMember;
                writer.WriteStartList(ShapeSchema.Member(0), BooleanList.Count);
                foreach (var item0 in BooleanList)
                {
                    writer.WriteBoolean(element0, item0);
                }
                writer.WriteEndList();
            }
            if (IsSetEnumList())
            {
                writer.WriteStringList(ShapeSchema.Member(1), EnumList);
            }
            if (IsSetIntEnumList())
            {
                var element0 = ShapeSchema.Member(2).ListMember;
                writer.WriteStartList(ShapeSchema.Member(2), IntEnumList.Count);
                foreach (var item0 in IntEnumList)
                {
                    writer.WriteInteger(element0, item0);
                }
                writer.WriteEndList();
            }
            if (IsSetIntegerList())
            {
                var element0 = ShapeSchema.Member(3).ListMember;
                writer.WriteStartList(ShapeSchema.Member(3), IntegerList.Count);
                foreach (var item0 in IntegerList)
                {
                    writer.WriteInteger(element0, item0);
                }
                writer.WriteEndList();
            }
            if (IsSetNestedStringList())
            {
                var element0 = ShapeSchema.Member(4).ListMember;
                writer.WriteStartList(ShapeSchema.Member(4), NestedStringList.Count);
                foreach (var item0 in NestedStringList)
                {
                    writer.WriteStringList(element0, item0);
                }
                writer.WriteEndList();
            }
            if (IsSetStringList())
            {
                writer.WriteStringList(ShapeSchema.Member(5), StringList);
            }
            if (IsSetStringSet())
            {
                writer.WriteStringList(ShapeSchema.Member(6), StringSet);
            }
            if (IsSetStructureList())
            {
                writer.WriteStructList(ShapeSchema.Member(7), StructureList);
            }
            if (IsSetTimestampList())
            {
                var element0 = ShapeSchema.Member(8).ListMember;
                writer.WriteStartList(ShapeSchema.Member(8), TimestampList.Count);
                foreach (var item0 in TimestampList)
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
                case 0: BooleanList = reader.ReadList<bool>(ShapeSchema.Member(0)); break;
                case 1: EnumList = reader.ReadList<string>(ShapeSchema.Member(1)); break;
                case 2: IntEnumList = reader.ReadList<int>(ShapeSchema.Member(2)); break;
                case 3: IntegerList = reader.ReadList<int>(ShapeSchema.Member(3)); break;
                case 4: NestedStringList = reader.ReadList<List<string>>(ShapeSchema.Member(4)); break;
                case 5: StringList = reader.ReadList<string>(ShapeSchema.Member(5)); break;
                case 6: StringSet = reader.ReadList<string>(ShapeSchema.Member(6)); break;
                case 7: StructureList = reader.ReadList<StructureListMember>(ShapeSchema.Member(7)); break;
                case 8: TimestampList = reader.ReadList<DateTime>(ShapeSchema.Member(8)); break;
            }
        }

        internal static readonly Amazon.Runtime.Serde.Internal.OperationSchema OperationSchema = new("JsonLists")
        {
            Service = Amazon.RestJsonProtocol.Internal.AmazonRestJsonProtocolServiceSchema.Service,
            Input = ShapeSchema,
            Output = Amazon.RestJsonProtocol.Model.JsonListsResponse.ShapeSchema,
            Http = new("PUT", "/JsonLists"),
        };
    }
}
