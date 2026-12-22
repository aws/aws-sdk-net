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
    /// Container for the parameters to the SparseJsonMaps operation. This example tests sparse
    /// map serialization.
    /// </summary>
    public partial class SparseJsonMapsRequest : AmazonRestJsonProtocolRequest, Amazon.Runtime.Serde.ISerializableStruct
    {
        /// <summary>
        /// Gets and sets the property SparseBooleanMap.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public Dictionary<string, bool?> SparseBooleanMap { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, bool?>() : null;

        /// <summary>
        /// Checks to see if the SparseBooleanMap property is set.
        /// </summary>
        internal bool IsSetSparseBooleanMap() => this.SparseBooleanMap != null && (this.SparseBooleanMap.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property SparseNumberMap.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public Dictionary<string, int?> SparseNumberMap { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, int?>() : null;

        /// <summary>
        /// Checks to see if the SparseNumberMap property is set.
        /// </summary>
        internal bool IsSetSparseNumberMap() => this.SparseNumberMap != null && (this.SparseNumberMap.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property SparseSetMap.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public Dictionary<string, List<string>> SparseSetMap { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, List<string>>() : null;

        /// <summary>
        /// Checks to see if the SparseSetMap property is set.
        /// </summary>
        internal bool IsSetSparseSetMap() => this.SparseSetMap != null && (this.SparseSetMap.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property SparseStringMap.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public Dictionary<string, string> SparseStringMap { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, string>() : null;

        /// <summary>
        /// Checks to see if the SparseStringMap property is set.
        /// </summary>
        internal bool IsSetSparseStringMap() => this.SparseStringMap != null && (this.SparseStringMap.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property SparseStructMap.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public Dictionary<string, GreetingStruct> SparseStructMap { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, GreetingStruct>() : null;

        /// <summary>
        /// Checks to see if the SparseStructMap property is set.
        /// </summary>
        internal bool IsSetSparseStructMap() => this.SparseStructMap != null && (this.SparseStructMap.Count > 0 || !AWSConfigs.InitializeCollections);

        internal static readonly Amazon.Runtime.Serde.Internal.StructureSchema ShapeSchema = new Amazon.Runtime.Serde.Internal.StructureSchema("SparseJsonMapsInputOutput")
        {
            Create = static () => new SparseJsonMapsRequest(),
            Members =
            [
                new("sparseBooleanMap", new Amazon.Runtime.Serde.Internal.MapSchema<bool?>("SparseBooleanMap", Amazon.Runtime.Serde.Internal.Prelude.Boolean) { Sparse = true }),
                new("sparseNumberMap", new Amazon.Runtime.Serde.Internal.MapSchema<int?>("SparseNumberMap", Amazon.Runtime.Serde.Internal.Prelude.Integer) { Sparse = true }),
                new("sparseSetMap", new Amazon.Runtime.Serde.Internal.MapSchema<List<string>>("SparseSetMap", new Amazon.Runtime.Serde.Internal.ListSchema<string>("StringSet", Amazon.Runtime.Serde.Internal.Prelude.String)) { Sparse = true }),
                new("sparseStringMap", new Amazon.Runtime.Serde.Internal.MapSchema<string>("SparseStringMap", Amazon.Runtime.Serde.Internal.Prelude.String) { Sparse = true }),
                new("sparseStructMap", new Amazon.Runtime.Serde.Internal.MapSchema<GreetingStruct>("SparseStructMap", Amazon.RestJsonProtocol.Model.GreetingStruct.ShapeSchema) { Sparse = true }),
            ],
        };

        Amazon.Runtime.Serde.Internal.StructureSchema Amazon.Runtime.Serde.ISerializableStruct.Schema => ShapeSchema;

        void Amazon.Runtime.Serde.ISerializableStruct.Write(Amazon.Runtime.Serde.ShapeWriter writer)
        {
            if (IsSetSparseBooleanMap())
            {
                var value0 = ShapeSchema.Member(0).MapValue;
                writer.WriteStartMap(ShapeSchema.Member(0), SparseBooleanMap.Count);
                foreach (var entry0 in SparseBooleanMap)
                {
                    writer.WriteKey(entry0.Key);
                    if (entry0.Value.HasValue)
                    {
                        writer.WriteBoolean(value0, entry0.Value.Value);
                    }
                    else
                    {
                        writer.WriteNull(value0);
                    }
                }
                writer.WriteEndMap();
            }
            if (IsSetSparseNumberMap())
            {
                var value0 = ShapeSchema.Member(1).MapValue;
                writer.WriteStartMap(ShapeSchema.Member(1), SparseNumberMap.Count);
                foreach (var entry0 in SparseNumberMap)
                {
                    writer.WriteKey(entry0.Key);
                    if (entry0.Value.HasValue)
                    {
                        writer.WriteInteger(value0, entry0.Value.Value);
                    }
                    else
                    {
                        writer.WriteNull(value0);
                    }
                }
                writer.WriteEndMap();
            }
            if (IsSetSparseSetMap())
            {
                var value0 = ShapeSchema.Member(2).MapValue;
                writer.WriteStartMap(ShapeSchema.Member(2), SparseSetMap.Count);
                foreach (var entry0 in SparseSetMap)
                {
                    writer.WriteKey(entry0.Key);
                    if (entry0.Value != null)
                    {
                        writer.WriteStringList(value0, entry0.Value);
                    }
                    else
                    {
                        writer.WriteNull(value0);
                    }
                }
                writer.WriteEndMap();
            }
            if (IsSetSparseStringMap())
            {
                var value0 = ShapeSchema.Member(3).MapValue;
                writer.WriteStartMap(ShapeSchema.Member(3), SparseStringMap.Count);
                foreach (var entry0 in SparseStringMap)
                {
                    writer.WriteKey(entry0.Key);
                    if (entry0.Value != null)
                    {
                        writer.WriteString(value0, entry0.Value);
                    }
                    else
                    {
                        writer.WriteNull(value0);
                    }
                }
                writer.WriteEndMap();
            }
            if (IsSetSparseStructMap())
            {
                var value0 = ShapeSchema.Member(4).MapValue;
                writer.WriteStartMap(ShapeSchema.Member(4), SparseStructMap.Count);
                foreach (var entry0 in SparseStructMap)
                {
                    writer.WriteKey(entry0.Key);
                    if (entry0.Value != null)
                    {
                        writer.WriteStruct(value0, entry0.Value);
                    }
                    else
                    {
                        writer.WriteNull(value0);
                    }
                }
                writer.WriteEndMap();
            }
        }

        void Amazon.Runtime.Serde.ISerializableStruct.ReadMember(int index, Amazon.Runtime.Serde.ShapeReader reader)
        {
            switch (index)
            {
                case 0: SparseBooleanMap = reader.ReadMap<bool?>(ShapeSchema.Member(0)); break;
                case 1: SparseNumberMap = reader.ReadMap<int?>(ShapeSchema.Member(1)); break;
                case 2: SparseSetMap = reader.ReadMap<List<string>>(ShapeSchema.Member(2)); break;
                case 3: SparseStringMap = reader.ReadMap<string>(ShapeSchema.Member(3)); break;
                case 4: SparseStructMap = reader.ReadMap<GreetingStruct>(ShapeSchema.Member(4)); break;
            }
        }

        internal static readonly Amazon.Runtime.Serde.Internal.OperationSchema OperationSchema = new("SparseJsonMaps")
        {
            Service = Amazon.RestJsonProtocol.Internal.AmazonRestJsonProtocolServiceSchema.Service,
            Input = ShapeSchema,
            Output = Amazon.RestJsonProtocol.Model.SparseJsonMapsResponse.ShapeSchema,
            Http = new("POST", "/SparseJsonMaps"),
        };
    }
}
