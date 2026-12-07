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
    /// The node or edge a change set operation acts on: exactly one of <c>nodeId</c> or <c>edgeId</c>.
    /// </summary>
    public partial class Entity
    {
        /// <summary>
        /// Gets and sets the property EdgeId. 
        /// <para>
        /// The edge, identified by the IDs of its start and end nodes. The edge type is in <c>properties.edgeType</c>.
        /// </para>
        /// </summary>
        public EdgeIdentifier EdgeId { get; set; }

        /// <summary>
        /// Checks to see if the EdgeId property is set.
        /// </summary>
        internal bool IsSetEdgeId() => this.EdgeId != null;

        /// <summary>
        /// Gets and sets the property NodeId. 
        /// <para>
        /// The ID of the node. For an ontology schema node, use its <c>iri:</c> reference, which
        /// every write accepts.
        /// </para>
        /// </summary>
        [AWSProperty(Max = 2048)]
        public string NodeId { get; set; }

        /// <summary>
        /// Checks to see if the NodeId property is set.
        /// </summary>
        internal bool IsSetNodeId() => this.NodeId != null;
    }
}
