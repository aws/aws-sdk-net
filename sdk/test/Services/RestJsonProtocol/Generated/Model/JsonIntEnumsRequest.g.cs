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
    /// Container for the parameters to the JsonIntEnums operation. This example serializes
    /// intEnums as top level properties, in lists, sets, and maps.
    /// </summary>
    public partial class JsonIntEnumsRequest : AmazonRestJsonProtocolRequest, Amazon.Runtime.Serde.ISerializableStruct
    {
        /// <summary>
        /// Gets and sets the property IntegerEnum1.
        /// </summary>
        public int? IntegerEnum1 { get; set; }

        /// <summary>
        /// Checks to see if the IntegerEnum1 property is set.
        /// </summary>
        internal bool IsSetIntegerEnum1() => this.IntegerEnum1.HasValue;

        /// <summary>
        /// Gets and sets the property IntegerEnum2.
        /// </summary>
        public int? IntegerEnum2 { get; set; }

        /// <summary>
        /// Checks to see if the IntegerEnum2 property is set.
        /// </summary>
        internal bool IsSetIntegerEnum2() => this.IntegerEnum2.HasValue;

        /// <summary>
        /// Gets and sets the property IntegerEnum3.
        /// </summary>
        public int? IntegerEnum3 { get; set; }

        /// <summary>
        /// Checks to see if the IntegerEnum3 property is set.
        /// </summary>
        internal bool IsSetIntegerEnum3() => this.IntegerEnum3.HasValue;

        /// <summary>
        /// Gets and sets the property IntegerEnumList.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<int> IntegerEnumList { get; set; } = AWSConfigs.InitializeCollections ? new List<int>() : null;

        /// <summary>
        /// Checks to see if the IntegerEnumList property is set.
        /// </summary>
        internal bool IsSetIntegerEnumList() => this.IntegerEnumList != null && (this.IntegerEnumList.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property IntegerEnumMap.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public Dictionary<string, int> IntegerEnumMap { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, int>() : null;

        /// <summary>
        /// Checks to see if the IntegerEnumMap property is set.
        /// </summary>
        internal bool IsSetIntegerEnumMap() => this.IntegerEnumMap != null && (this.IntegerEnumMap.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property IntegerEnumSet.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<int> IntegerEnumSet { get; set; } = AWSConfigs.InitializeCollections ? new List<int>() : null;

        /// <summary>
        /// Checks to see if the IntegerEnumSet property is set.
        /// </summary>
        internal bool IsSetIntegerEnumSet() => this.IntegerEnumSet != null && (this.IntegerEnumSet.Count > 0 || !AWSConfigs.InitializeCollections);

        internal static readonly Amazon.Runtime.Serde.Internal.StructureSchema ShapeSchema = new Amazon.Runtime.Serde.Internal.StructureSchema("JsonIntEnumsInputOutput")
        {
            Create = static () => new JsonIntEnumsRequest(),
            Members =
            [
                new("integerEnum1", Amazon.Runtime.Serde.Internal.Prelude.Integer),
                new("integerEnum2", Amazon.Runtime.Serde.Internal.Prelude.Integer),
                new("integerEnum3", Amazon.Runtime.Serde.Internal.Prelude.Integer),
                new("integerEnumList", new Amazon.Runtime.Serde.Internal.ListSchema<int>("IntegerEnumList", Amazon.Runtime.Serde.Internal.Prelude.Integer)),
                new("integerEnumMap", new Amazon.Runtime.Serde.Internal.MapSchema<int>("IntegerEnumMap", Amazon.Runtime.Serde.Internal.Prelude.Integer)),
                new("integerEnumSet", new Amazon.Runtime.Serde.Internal.ListSchema<int>("IntegerEnumSet", Amazon.Runtime.Serde.Internal.Prelude.Integer)),
            ],
        };

        Amazon.Runtime.Serde.Internal.StructureSchema Amazon.Runtime.Serde.ISerializableStruct.Schema => ShapeSchema;

        void Amazon.Runtime.Serde.ISerializableStruct.Write(Amazon.Runtime.Serde.ShapeWriter writer)
        {
            if (IsSetIntegerEnum1())
            {
                writer.WriteInteger(ShapeSchema.Member(0), IntegerEnum1.Value);
            }
            if (IsSetIntegerEnum2())
            {
                writer.WriteInteger(ShapeSchema.Member(1), IntegerEnum2.Value);
            }
            if (IsSetIntegerEnum3())
            {
                writer.WriteInteger(ShapeSchema.Member(2), IntegerEnum3.Value);
            }
            if (IsSetIntegerEnumList())
            {
                var element0 = ShapeSchema.Member(3).ListMember;
                writer.WriteStartList(ShapeSchema.Member(3), IntegerEnumList.Count);
                foreach (var item0 in IntegerEnumList)
                {
                    writer.WriteInteger(element0, item0);
                }
                writer.WriteEndList();
            }
            if (IsSetIntegerEnumMap())
            {
                var value0 = ShapeSchema.Member(4).MapValue;
                writer.WriteStartMap(ShapeSchema.Member(4), IntegerEnumMap.Count);
                foreach (var entry0 in IntegerEnumMap)
                {
                    writer.WriteKey(entry0.Key);
                    writer.WriteInteger(value0, entry0.Value);
                }
                writer.WriteEndMap();
            }
            if (IsSetIntegerEnumSet())
            {
                var element0 = ShapeSchema.Member(5).ListMember;
                writer.WriteStartList(ShapeSchema.Member(5), IntegerEnumSet.Count);
                foreach (var item0 in IntegerEnumSet)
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
                case 0: IntegerEnum1 = reader.ReadInteger(ShapeSchema.Member(0)); break;
                case 1: IntegerEnum2 = reader.ReadInteger(ShapeSchema.Member(1)); break;
                case 2: IntegerEnum3 = reader.ReadInteger(ShapeSchema.Member(2)); break;
                case 3: IntegerEnumList = reader.ReadList<int>(ShapeSchema.Member(3)); break;
                case 4: IntegerEnumMap = reader.ReadMap<int>(ShapeSchema.Member(4)); break;
                case 5: IntegerEnumSet = reader.ReadList<int>(ShapeSchema.Member(5)); break;
            }
        }

        internal static readonly Amazon.Runtime.Serde.Internal.OperationSchema OperationSchema = new("JsonIntEnums")
        {
            Service = Amazon.RestJsonProtocol.Internal.AmazonRestJsonProtocolServiceSchema.Service,
            Input = ShapeSchema,
            Output = Amazon.RestJsonProtocol.Model.JsonIntEnumsResponse.ShapeSchema,
            Http = new("PUT", "/JsonIntEnums"),
        };
    }
}
