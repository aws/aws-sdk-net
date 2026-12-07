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
    /// The traversal settings for TraverseAgentContext: which edge types to follow, in which
    /// direction, and how deep.
    /// </summary>
    public partial class TraversalStrategy
    {
        /// <summary>
        /// Gets and sets the property Direction. 
        /// <para>
        /// Direction of edge traversal.
        /// </para>
        ///  
        /// <para>
        /// Valid values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>OUTGOING</c> - Follow edges pointing away from the current node (source -&gt;
        /// target).
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>INCOMING</c> - Follow edges pointing toward the current node (target -&gt; source).
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>BOTH</c> - Follow edges in both directions.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true)]
        public TraversalDirection Direction { get; set; }

        /// <summary>
        /// Checks to see if the Direction property is set.
        /// </summary>
        internal bool IsSetDirection() => this.Direction != null;

        /// <summary>
        /// Gets and sets the property EdgeTypes. 
        /// <para>
        /// Edge types to follow. When omitted, all edge types are traversed.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 500)]
        public List<string> EdgeTypes { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the EdgeTypes property is set.
        /// </summary>
        internal bool IsSetEdgeTypes() => this.EdgeTypes != null && (this.EdgeTypes.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property MaxDepth. 
        /// <para>
        /// The maximum traversal depth from the seed node, from 1 to 3.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 3)]
        public int? MaxDepth { get; set; }

        /// <summary>
        /// Checks to see if the MaxDepth property is set.
        /// </summary>
        internal bool IsSetMaxDepth() => this.MaxDepth.HasValue;
    }
}
