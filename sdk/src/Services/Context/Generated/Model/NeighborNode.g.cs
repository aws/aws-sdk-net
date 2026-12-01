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

namespace Amazon.Context.Model
{
    /// <summary>
    /// A node that the traversal reached from the seed node, with its properties, its depth,
    /// and the edges on the path to it from the seed node.
    /// </summary>
    public partial class NeighborNode
    {
        /// <summary>
        /// Gets and sets the property Depth. 
        /// <para>
        /// The depth at which the traversal found this neighbor (1 = directly connected to seed,
        /// 2 = two edges away, and so on).
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public int? Depth { get; set; }

        /// <summary>
        /// Checks to see if the Depth property is set.
        /// </summary>
        internal bool IsSetDepth() => this.Depth.HasValue;

        /// <summary>
        /// Gets and sets the property NodeId. 
        /// <para>
        /// Unique identifier of the neighbor node.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Max = 2048)]
        public string NodeId { get; set; }

        /// <summary>
        /// Checks to see if the NodeId property is set.
        /// </summary>
        internal bool IsSetNodeId() => this.NodeId != null;

        /// <summary>
        /// Gets and sets the property PathEdges. 
        /// <para>
        /// The edges along the path from the seed node to this neighbor, preserving traversal
        /// order.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 3)]
        public List<PathEdge> PathEdges { get; set; } = AWSConfigs.InitializeCollections ? new List<PathEdge>() : null;

        /// <summary>
        /// Checks to see if the PathEdges property is set.
        /// </summary>
        internal bool IsSetPathEdges() => this.PathEdges != null && (this.PathEdges.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Properties. 
        /// <para>
        /// Arbitrary key-value properties stored on this neighbor node.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 50)]
        public Dictionary<string, AnyValue> Properties { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, AnyValue>() : null;

        /// <summary>
        /// Checks to see if the Properties property is set.
        /// </summary>
        internal bool IsSetProperties() => this.Properties != null && (this.Properties.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
