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

namespace Amazon.Assurance.Model
{
    /// <summary>
    /// Container for the parameters to the DeleteEnvironmentConnection operation. Deletes
    /// a connection from a governance environment. Specify the connection in <c>providerConfig</c>.
    /// Deleting a connection doesn't delete any evidence. <para> If the connection doesn't
    /// exist, the operation succeeds without returning an error. </para>
    /// </summary>
    public partial class DeleteEnvironmentConnectionRequest : AmazonAssuranceRequest
    {
        /// <summary>
        /// Gets and sets the property ConnectionId. 
        /// <para>
        /// The ID of the GitHub or SharePoint connection to delete, as returned by <c>ListEnvironmentConnections</c>.
        /// An Amazon S3 connection has no ID. To delete one, use <c>providerConfig</c>.
        /// </para>
        ///  
        /// <para>
        /// Specify either <c>connectionId</c> or <c>providerConfig</c>, but not both.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 36, Max = 36)]
        public string ConnectionId { get; set; }

        /// <summary>
        /// Checks to see if the ConnectionId property is set.
        /// </summary>
        internal bool IsSetConnectionId() => this.ConnectionId != null;

        /// <summary>
        /// Gets and sets the property EnvironmentArn. 
        /// <para>
        /// The ARN of this governance environment.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 3, Max = 2048)]
        public string EnvironmentArn { get; set; }

        /// <summary>
        /// Checks to see if the EnvironmentArn property is set.
        /// </summary>
        internal bool IsSetEnvironmentArn() => this.EnvironmentArn != null;

        /// <summary>
        /// Gets and sets the property ProviderConfig. 
        /// <para>
        /// The connection to delete, identified by the source that it connects to.
        /// </para>
        /// </summary>
        public ConnectionProviderKey ProviderConfig { get; set; }

        /// <summary>
        /// Checks to see if the ProviderConfig property is set.
        /// </summary>
        internal bool IsSetProviderConfig() => this.ProviderConfig != null;
    }
}
