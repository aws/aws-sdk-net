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

namespace Amazon.NetworkManager.Model
{
    /// <summary>
    /// Container for the parameters to the DeleteNetworkScope operation. Deletes a network
    /// scope. You can delete a network scope that is in the <c>AVAILABLE</c>, <c>UPDATING</c>,
    /// or <c>FAILED</c> state. The response returns the network scope in the <c>DELETING</c>
    /// state. <c>GetNetworkScope</c> and <c>ListNetworkScopes</c> return the network scope
    /// while it's being deleted and for 2 hours after it's deleted. This operation is idempotent:
    /// if the network scope is already <c>DELETING</c>, or it became <c>DELETED</c> less
    /// than 2 hours ago, the operation returns it unchanged. After that, the operation returns
    /// <c>ResourceNotFoundException</c>.
    /// </summary>
    public partial class DeleteNetworkScopeRequest : AmazonNetworkManagerRequest
    {
        /// <summary>
        /// Gets and sets the property NetworkScopeId. 
        /// <para>
        /// The ID of the network scope to delete.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 50)]
        public string NetworkScopeId { get; set; }

        /// <summary>
        /// Checks to see if the NetworkScopeId property is set.
        /// </summary>
        internal bool IsSetNetworkScopeId() => this.NetworkScopeId != null;
    }
}
