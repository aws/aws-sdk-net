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
    /// A reference by entity identity into retrievedContext (one of nodeId, edgeId, or documentId).
    /// </summary>
    public partial class Reference
    {
        /// <summary>
        /// Gets and sets the property DocumentId. 
        /// <para>
        /// Identifier of the referenced document. Set when the reference is a document.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1)]
        public string DocumentId { get; set; }

        /// <summary>
        /// Checks to see if the DocumentId property is set.
        /// </summary>
        internal bool IsSetDocumentId() => this.DocumentId != null;

        /// <summary>
        /// Gets and sets the property EdgeId. 
        /// <para>
        /// Identifier of the referenced edge. Set when the reference is an edge.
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
        /// Identifier of the referenced node. Set when the reference is a node.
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
