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
    /// The operation <c>update</c> of a <c>ChangeSetOperation</c>. Its <c>properties</c>
    /// keys mean what they mean on <c>PutOperation</c>. An update of a node merges into the
    /// stored node: only the properties that you include change, and the others are kept.
    /// </summary>
    public partial class UpdateOperation
    {
        /// <summary>
        /// Gets and sets the property Entity. 
        /// <para>
        /// The node or edge to change. A node's ID is built from its <c>nodeType</c> and identity
        /// properties, so <c>entity.nodeId</c> is a placeholder that must differ for each node
        /// in one write.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public Entity Entity { get; set; }

        /// <summary>
        /// Checks to see if the Entity property is set.
        /// </summary>
        internal bool IsSetEntity() => this.Entity != null;

        /// <summary>
        /// Gets and sets the property Properties. 
        /// <para>
        /// The properties to set, up to 50. <c>{}</c> when there are none. <c>ListChangeSetOperations</c>
        /// lists them as it lists those of <c>PutOperation</c>.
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
