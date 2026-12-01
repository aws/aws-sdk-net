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
    /// The <c>put</c> operation of a <c>ChangeSetOperation</c>, which writes a node or an
    /// edge. A put of a node replaces the stored node: properties that you don't include
    /// are removed. To change only some properties, use <c>UpdateOperation</c>. On <c>CreateChangeSet</c>,
    /// the reserved <c>properties</c> keys work as follows:
    /// 
    ///  <ul> <li> 
    /// <para>
    /// An edge names its endpoints in <c>entity.edgeId</c> and its type in <c>properties.edgeType</c>,
    /// which is required and isn't stored as a property. The type is up to 128 characters
    /// in one or more segments separated by <c>::</c>. Each segment starts with an uppercase
    /// letter and contains only uppercase letters, digits, and underscores, for example <c>HAS_COLUMN</c>.
    /// AWS Context refuses <c>nodeType</c> and <c>nodeName</c> on an edge.
    /// </para>
    ///  </li> <li> 
    /// <para>
    /// An edge carries at most 49 customer properties, because <c>edgeType</c> counts toward
    /// the limit of 50 <c>properties</c> entries.
    /// </para>
    ///  </li> <li> 
    /// <para>
    ///  <c>edgeType</c> can't be <c>MAPPED_TO</c>, which is reserved for the ontology links
    /// that AWS Context writes. <c>CreateChangeSet</c> refuses it with <c>ValidationException</c>.
    /// </para>
    ///  </li> <li> 
    /// <para>
    /// A node needs no <c>entity</c>, and AWS Context refuses <c>edgeType</c> on a node.
    /// AWS Context builds a node's ID from its <c>nodeType</c> and identity properties, using
    /// the ID rules of the node type's ontology, and ignores any <c>entity.nodeId</c> that
    /// you send. An edge names its endpoints by these built IDs.
    /// </para>
    ///  </li> <li> 
    /// <para>
    /// An <c>authorization</c> member in the item is unknown and ignored, so no access control
    /// is applied from it.
    /// </para>
    ///  </li> </ul>
    /// </summary>
    public partial class PutOperation
    {
        /// <summary>
        /// Gets and sets the property Entity. 
        /// <para>
        /// Names the edge to write in <c>entity.edgeId</c>. Required for an edge. Omit it to
        /// write a node: a node's ID comes from its properties, so AWS Context ignores <c>entity.nodeId</c>.
        /// <c>ListChangeSetOperations</c> returns a node put's <c>entity.nodeId</c> as a placeholder
        /// of the form <c>~operations/&lt;index&gt;</c>, which isn't the node's ID in the agent
        /// context.
        /// </para>
        /// </summary>
        public Entity Entity { get; set; }

        /// <summary>
        /// Checks to see if the Entity property is set.
        /// </summary>
        internal bool IsSetEntity() => this.Entity != null;

        /// <summary>
        /// Gets and sets the property Properties. 
        /// <para>
        /// Up to 50 properties. <c>{}</c> when there are none. A node requires <c>nodeType</c>.
        /// An edge requires <c>edgeType</c>. <c>ListChangeSetOperations</c> returns the operation's
        /// properties as stored, plus <c>edgeType</c> on an edge and the recorded <c>nodeType</c>
        /// / <c>nodeName</c> on a node (a written <c>nodeType</c>, or a name under <c>nodeName</c>,
        /// <c>name</c>, <c>title</c> or <c>displayName</c>, wins), in key order after those.
        /// AWS Context doesn't list stored keys that aren't customer content (<c>aws:*</c>, <c>~*</c>,
        /// and an edge's identity keys), or a property cut by the 50-entry cap. <c>UpdateChangeSet</c>
        /// cannot remove such an item.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Max = 50)]
        public Dictionary<string, AnyValue> Properties { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, AnyValue>() : null;

        /// <summary>
        /// Checks to see if the Properties property is set.
        /// </summary>
        internal bool IsSetProperties() => this.Properties != null && (this.Properties.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
