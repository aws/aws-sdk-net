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
    /// One entity in the context that AgenticRetrieveStream returns: a graph node, a graph
    /// edge, or a document.
    /// </summary>
    public partial class RetrievedContext
    {
        /// <summary>
        /// Gets and sets the property Content. 
        /// <para>
        /// The retrieved content of the entity.
        /// </para>
        /// </summary>
        public RetrievedContextContent Content { get; set; }

        /// <summary>
        /// Checks to see if the Content property is set.
        /// </summary>
        internal bool IsSetContent() => this.Content != null;

        /// <summary>
        /// Gets and sets the property DocumentId. 
        /// <para>
        /// Identifier of the document. Set when this result is a document (one of nodeId, edgeId,
        /// or documentId).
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
        /// Identifier of the edge. Set when this result is an edge (one of nodeId, edgeId, or
        /// documentId).
        /// </para>
        /// </summary>
        public EdgeIdentifier EdgeId { get; set; }

        /// <summary>
        /// Checks to see if the EdgeId property is set.
        /// </summary>
        internal bool IsSetEdgeId() => this.EdgeId != null;

        /// <summary>
        /// Gets and sets the property EntityType. 
        /// <para>
        /// Specifies whether this result is a node, an edge, or a document. Valid values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>NODE</c> - The result is a node.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>EDGE</c> - The result is an edge.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>DOCUMENT</c> - The result is a document.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true)]
        public RetrievedContextEntityType EntityType { get; set; }

        /// <summary>
        /// Checks to see if the EntityType property is set.
        /// </summary>
        internal bool IsSetEntityType() => this.EntityType != null;

        /// <summary>
        /// Gets and sets the property NodeId. 
        /// <para>
        /// Identifier of the node. Set when this result is a node (one of nodeId, edgeId, or
        /// documentId).
        /// </para>
        /// </summary>
        [AWSProperty(Max = 2048)]
        public string NodeId { get; set; }

        /// <summary>
        /// Checks to see if the NodeId property is set.
        /// </summary>
        internal bool IsSetNodeId() => this.NodeId != null;

        /// <summary>
        /// Gets and sets the property Properties. 
        /// <para>
        /// Arbitrary key-value properties stored on the entity.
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

        /// <summary>
        /// Gets and sets the property Summary. 
        /// <para>
        /// Human-readable description or summary of the entity.
        /// </para>
        /// </summary>
        [AWSProperty(Sensitive = true, Max = 1024)]
        public string Summary { get; set; }

        /// <summary>
        /// Checks to see if the Summary property is set.
        /// </summary>
        internal bool IsSetSummary() => this.Summary != null;
    }
}
