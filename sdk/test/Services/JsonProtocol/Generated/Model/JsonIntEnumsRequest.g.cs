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
    /// Container for the parameters to the JsonIntEnums operation. This example serializes
    /// intEnums as top level properties, in lists, sets, and maps.
    /// </summary>
    public partial class JsonIntEnumsRequest : AmazonJsonProtocolRequest, Amazon.Runtime.Serde.ISerializableStruct
    {
        /// <summary>
        /// Gets and sets the property IntEnum1.
        /// </summary>
        public int? IntEnum1 { get; set; }

        /// <summary>
        /// Checks to see if the IntEnum1 property is set.
        /// </summary>
        internal bool IsSetIntEnum1() => this.IntEnum1.HasValue;

        /// <summary>
        /// Gets and sets the property IntEnum2.
        /// </summary>
        public int? IntEnum2 { get; set; }

        /// <summary>
        /// Checks to see if the IntEnum2 property is set.
        /// </summary>
        internal bool IsSetIntEnum2() => this.IntEnum2.HasValue;

        /// <summary>
        /// Gets and sets the property IntEnum3.
        /// </summary>
        public int? IntEnum3 { get; set; }

        /// <summary>
        /// Checks to see if the IntEnum3 property is set.
        /// </summary>
        internal bool IsSetIntEnum3() => this.IntEnum3.HasValue;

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
        /// Gets and sets the property IntEnumMap.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public Dictionary<string, int> IntEnumMap { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, int>() : null;

        /// <summary>
        /// Checks to see if the IntEnumMap property is set.
        /// </summary>
        internal bool IsSetIntEnumMap() => this.IntEnumMap != null && (this.IntEnumMap.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property IntEnumSet.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<int> IntEnumSet { get; set; } = AWSConfigs.InitializeCollections ? new List<int>() : null;

        /// <summary>
        /// Checks to see if the IntEnumSet property is set.
        /// </summary>
        internal bool IsSetIntEnumSet() => this.IntEnumSet != null && (this.IntEnumSet.Count > 0 || !AWSConfigs.InitializeCollections);

        internal static readonly Amazon.Runtime.Serde.Internal.StructureSchema ShapeSchema = new Amazon.Runtime.Serde.Internal.StructureSchema("JsonIntEnumsInputOutput")
        {
            Create = static () => new JsonIntEnumsRequest(),
            Members =
            [
                new("intEnum1", Amazon.Runtime.Serde.Internal.Prelude.Integer),
                new("intEnum2", Amazon.Runtime.Serde.Internal.Prelude.Integer),
                new("intEnum3", Amazon.Runtime.Serde.Internal.Prelude.Integer),
                new("intEnumList", new Amazon.Runtime.Serde.Internal.ListSchema<int>("IntegerEnumList", Amazon.Runtime.Serde.Internal.Prelude.Integer)),
                new("intEnumMap", new Amazon.Runtime.Serde.Internal.MapSchema<int>("IntegerEnumMap", Amazon.Runtime.Serde.Internal.Prelude.Integer)),
                new("intEnumSet", new Amazon.Runtime.Serde.Internal.ListSchema<int>("IntegerEnumSet", Amazon.Runtime.Serde.Internal.Prelude.Integer)),
            ],
        };

        Amazon.Runtime.Serde.Internal.StructureSchema Amazon.Runtime.Serde.ISerializableStruct.Schema => ShapeSchema;

        void Amazon.Runtime.Serde.ISerializableStruct.Write(Amazon.Runtime.Serde.ShapeWriter writer)
        {
            if (IsSetIntEnum1())
            {
                writer.WriteInteger(ShapeSchema.Member(0), IntEnum1.Value);
            }
            if (IsSetIntEnum2())
            {
                writer.WriteInteger(ShapeSchema.Member(1), IntEnum2.Value);
            }
            if (IsSetIntEnum3())
            {
                writer.WriteInteger(ShapeSchema.Member(2), IntEnum3.Value);
            }
            if (IsSetIntEnumList())
            {
                var element0 = ShapeSchema.Member(3).ListMember;
                writer.WriteStartList(ShapeSchema.Member(3), IntEnumList.Count);
                foreach (var item0 in IntEnumList)
                {
                    writer.WriteInteger(element0, item0);
                }
                writer.WriteEndList();
            }
            if (IsSetIntEnumMap())
            {
                var value0 = ShapeSchema.Member(4).MapValue;
                writer.WriteStartMap(ShapeSchema.Member(4), IntEnumMap.Count);
                foreach (var entry0 in IntEnumMap)
                {
                    writer.WriteKey(entry0.Key);
                    writer.WriteInteger(value0, entry0.Value);
                }
                writer.WriteEndMap();
            }
            if (IsSetIntEnumSet())
            {
                var element0 = ShapeSchema.Member(5).ListMember;
                writer.WriteStartList(ShapeSchema.Member(5), IntEnumSet.Count);
                foreach (var item0 in IntEnumSet)
                {
                    writer.WriteInteger(element0, item0);
                }
                writer.WriteEndList();
            }
        }

        void Amazon.Runtime.Serde.ISerializableStruct.ReadMember(int index, Amazon.Runtime.Serde.ShapeReader reader)
        {
            switch (index)
            {
                case 0: IntEnum1 = reader.ReadInteger(ShapeSchema.Member(0)); break;
                case 1: IntEnum2 = reader.ReadInteger(ShapeSchema.Member(1)); break;
                case 2: IntEnum3 = reader.ReadInteger(ShapeSchema.Member(2)); break;
                case 3: IntEnumList = reader.ReadList<int>(ShapeSchema.Member(3)); break;
                case 4: IntEnumMap = reader.ReadMap<int>(ShapeSchema.Member(4)); break;
                case 5: IntEnumSet = reader.ReadList<int>(ShapeSchema.Member(5)); break;
            }
        }

        internal static readonly Amazon.Runtime.Serde.Internal.OperationSchema OperationSchema = new("JsonIntEnums")
        {
            Service = Amazon.JsonProtocol.Internal.AmazonJsonProtocolServiceSchema.Service,
            Input = ShapeSchema,
            Output = Amazon.JsonProtocol.Model.JsonIntEnumsResponse.ShapeSchema,
        };
    }
}
