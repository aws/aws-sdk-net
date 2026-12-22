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
    /// Container for the parameters to the JsonMaps operation. The example tests basic map
    /// serialization.
    /// </summary>
    public partial class JsonMapsRequest : AmazonRestJsonProtocolRequest, Amazon.Runtime.Serde.ISerializableStruct
    {
        /// <summary>
        /// Gets and sets the property DenseBooleanMap.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public Dictionary<string, bool> DenseBooleanMap { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, bool>() : null;

        /// <summary>
        /// Checks to see if the DenseBooleanMap property is set.
        /// </summary>
        internal bool IsSetDenseBooleanMap() => this.DenseBooleanMap != null && (this.DenseBooleanMap.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property DenseNumberMap.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public Dictionary<string, int> DenseNumberMap { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, int>() : null;

        /// <summary>
        /// Checks to see if the DenseNumberMap property is set.
        /// </summary>
        internal bool IsSetDenseNumberMap() => this.DenseNumberMap != null && (this.DenseNumberMap.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property DenseSetMap.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public Dictionary<string, List<string>> DenseSetMap { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, List<string>>() : null;

        /// <summary>
        /// Checks to see if the DenseSetMap property is set.
        /// </summary>
        internal bool IsSetDenseSetMap() => this.DenseSetMap != null && (this.DenseSetMap.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property DenseStringMap.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public Dictionary<string, string> DenseStringMap { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, string>() : null;

        /// <summary>
        /// Checks to see if the DenseStringMap property is set.
        /// </summary>
        internal bool IsSetDenseStringMap() => this.DenseStringMap != null && (this.DenseStringMap.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property DenseStructMap.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public Dictionary<string, GreetingStruct> DenseStructMap { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, GreetingStruct>() : null;

        /// <summary>
        /// Checks to see if the DenseStructMap property is set.
        /// </summary>
        internal bool IsSetDenseStructMap() => this.DenseStructMap != null && (this.DenseStructMap.Count > 0 || !AWSConfigs.InitializeCollections);

        internal static readonly Amazon.Runtime.Serde.Internal.StructureSchema ShapeSchema = new Amazon.Runtime.Serde.Internal.StructureSchema("JsonMapsInputOutput")
        {
            Create = static () => new JsonMapsRequest(),
            Members =
            [
                new("denseBooleanMap", new Amazon.Runtime.Serde.Internal.MapSchema<bool>("DenseBooleanMap", Amazon.Runtime.Serde.Internal.Prelude.Boolean)),
                new("denseNumberMap", new Amazon.Runtime.Serde.Internal.MapSchema<int>("DenseNumberMap", Amazon.Runtime.Serde.Internal.Prelude.Integer)),
                new("denseSetMap", new Amazon.Runtime.Serde.Internal.MapSchema<List<string>>("DenseSetMap", new Amazon.Runtime.Serde.Internal.ListSchema<string>("StringSet", Amazon.Runtime.Serde.Internal.Prelude.String))),
                new("denseStringMap", new Amazon.Runtime.Serde.Internal.MapSchema<string>("DenseStringMap", Amazon.Runtime.Serde.Internal.Prelude.String)),
                new("denseStructMap", new Amazon.Runtime.Serde.Internal.MapSchema<GreetingStruct>("DenseStructMap", Amazon.RestJsonProtocol.Model.GreetingStruct.ShapeSchema)),
            ],
        };

        Amazon.Runtime.Serde.Internal.StructureSchema Amazon.Runtime.Serde.ISerializableStruct.Schema => ShapeSchema;

        void Amazon.Runtime.Serde.ISerializableStruct.Write(Amazon.Runtime.Serde.ShapeWriter writer)
        {
            if (IsSetDenseBooleanMap())
            {
                var value0 = ShapeSchema.Member(0).MapValue;
                writer.WriteStartMap(ShapeSchema.Member(0), DenseBooleanMap.Count);
                foreach (var entry0 in DenseBooleanMap)
                {
                    writer.WriteKey(entry0.Key);
                    writer.WriteBoolean(value0, entry0.Value);
                }
                writer.WriteEndMap();
            }
            if (IsSetDenseNumberMap())
            {
                var value0 = ShapeSchema.Member(1).MapValue;
                writer.WriteStartMap(ShapeSchema.Member(1), DenseNumberMap.Count);
                foreach (var entry0 in DenseNumberMap)
                {
                    writer.WriteKey(entry0.Key);
                    writer.WriteInteger(value0, entry0.Value);
                }
                writer.WriteEndMap();
            }
            if (IsSetDenseSetMap())
            {
                var value0 = ShapeSchema.Member(2).MapValue;
                writer.WriteStartMap(ShapeSchema.Member(2), DenseSetMap.Count);
                foreach (var entry0 in DenseSetMap)
                {
                    writer.WriteKey(entry0.Key);
                    writer.WriteStringList(value0, entry0.Value);
                }
                writer.WriteEndMap();
            }
            if (IsSetDenseStringMap())
            {
                writer.WriteStringMap(ShapeSchema.Member(3), DenseStringMap);
            }
            if (IsSetDenseStructMap())
            {
                writer.WriteStructMap(ShapeSchema.Member(4), DenseStructMap);
            }
        }

        void Amazon.Runtime.Serde.ISerializableStruct.ReadMember(int index, Amazon.Runtime.Serde.ShapeReader reader)
        {
            switch (index)
            {
                case 0: DenseBooleanMap = reader.ReadMap<bool>(ShapeSchema.Member(0)); break;
                case 1: DenseNumberMap = reader.ReadMap<int>(ShapeSchema.Member(1)); break;
                case 2: DenseSetMap = reader.ReadMap<List<string>>(ShapeSchema.Member(2)); break;
                case 3: DenseStringMap = reader.ReadMap<string>(ShapeSchema.Member(3)); break;
                case 4: DenseStructMap = reader.ReadMap<GreetingStruct>(ShapeSchema.Member(4)); break;
            }
        }

        internal static readonly Amazon.Runtime.Serde.Internal.OperationSchema OperationSchema = new("JsonMaps")
        {
            Service = Amazon.RestJsonProtocol.Internal.AmazonRestJsonProtocolServiceSchema.Service,
            Input = ShapeSchema,
            Output = Amazon.RestJsonProtocol.Model.JsonMapsResponse.ShapeSchema,
            Http = new("POST", "/JsonMaps"),
        };
    }
}
