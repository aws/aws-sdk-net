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
    /// Container for the parameters to the SparseJsonLists operation.
    /// </summary>
    public partial class SparseJsonListsRequest : AmazonRestJsonProtocolRequest, Amazon.Runtime.Serde.ISerializableStruct
    {
        /// <summary>
        /// Gets and sets the property SparseShortList.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<short?> SparseShortList { get; set; } = AWSConfigs.InitializeCollections ? new List<short?>() : null;

        /// <summary>
        /// Checks to see if the SparseShortList property is set.
        /// </summary>
        internal bool IsSetSparseShortList() => this.SparseShortList != null && (this.SparseShortList.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property SparseStringList.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<string> SparseStringList { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the SparseStringList property is set.
        /// </summary>
        internal bool IsSetSparseStringList() => this.SparseStringList != null && (this.SparseStringList.Count > 0 || !AWSConfigs.InitializeCollections);

        internal static readonly Amazon.Runtime.Serde.Internal.StructureSchema ShapeSchema = new Amazon.Runtime.Serde.Internal.StructureSchema("SparseJsonListsInputOutput")
        {
            Create = static () => new SparseJsonListsRequest(),
            Members =
            [
                new("sparseShortList", new Amazon.Runtime.Serde.Internal.ListSchema<short?>("SparseShortList", Amazon.Runtime.Serde.Internal.Prelude.Short) { Sparse = true }),
                new("sparseStringList", new Amazon.Runtime.Serde.Internal.ListSchema<string>("SparseStringList", Amazon.Runtime.Serde.Internal.Prelude.String) { Sparse = true }),
            ],
        };

        Amazon.Runtime.Serde.Internal.StructureSchema Amazon.Runtime.Serde.ISerializableStruct.Schema => ShapeSchema;

        void Amazon.Runtime.Serde.ISerializableStruct.Write(Amazon.Runtime.Serde.ShapeWriter writer)
        {
            if (IsSetSparseShortList())
            {
                var element0 = ShapeSchema.Member(0).ListMember;
                writer.WriteStartList(ShapeSchema.Member(0), SparseShortList.Count);
                foreach (var item0 in SparseShortList)
                {
                    if (item0.HasValue)
                    {
                        writer.WriteShort(element0, item0.Value);
                    }
                    else
                    {
                        writer.WriteNull(element0);
                    }
                }
                writer.WriteEndList();
            }
            if (IsSetSparseStringList())
            {
                var element0 = ShapeSchema.Member(1).ListMember;
                writer.WriteStartList(ShapeSchema.Member(1), SparseStringList.Count);
                foreach (var item0 in SparseStringList)
                {
                    if (item0 != null)
                    {
                        writer.WriteString(element0, item0);
                    }
                    else
                    {
                        writer.WriteNull(element0);
                    }
                }
                writer.WriteEndList();
            }
        }

        void Amazon.Runtime.Serde.ISerializableStruct.ReadMember(int index, Amazon.Runtime.Serde.ShapeReader reader)
        {
            switch (index)
            {
                case 0: SparseShortList = reader.ReadList<short?>(ShapeSchema.Member(0)); break;
                case 1: SparseStringList = reader.ReadList<string>(ShapeSchema.Member(1)); break;
            }
        }

        internal static readonly Amazon.Runtime.Serde.Internal.OperationSchema OperationSchema = new("SparseJsonLists")
        {
            Service = Amazon.RestJsonProtocol.Internal.AmazonRestJsonProtocolServiceSchema.Service,
            Input = ShapeSchema,
            Output = Amazon.RestJsonProtocol.Model.SparseJsonListsResponse.ShapeSchema,
            Http = new("PUT", "/SparseJsonLists"),
        };
    }
}
