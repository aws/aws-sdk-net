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

namespace Amazon.CredentialBrokerControl.Model
{
    /// <summary>
    /// This is the response object from the DeleteCredentialProviderPool operation.
    /// </summary>
    public partial class DeleteCredentialProviderPoolResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property CredentialProviderPoolArn. 
        /// <para>
        /// Amazon Resource Name of a credential provider pool. Service-generated and stable for
        /// the life of the pool. Use it in IAM policies and anywhere an operation accepts a pool
        /// identifier.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string CredentialProviderPoolArn { get; set; }

        /// <summary>
        /// Checks to see if the CredentialProviderPoolArn property is set.
        /// </summary>
        internal bool IsSetCredentialProviderPoolArn() => this.CredentialProviderPoolArn != null;

        /// <summary>
        /// Gets and sets the property CredentialProviderPoolId. 
        /// <para>
        /// Service-generated identifier of a credential provider pool. Opaque and stable for
        /// the life of the pool. Accepted anywhere an operation takes a pool identifier, in place
        /// of the pool's ARN.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string CredentialProviderPoolId { get; set; }

        /// <summary>
        /// Checks to see if the CredentialProviderPoolId property is set.
        /// </summary>
        internal bool IsSetCredentialProviderPoolId() => this.CredentialProviderPoolId != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// Delete is asynchronous; the pool transitions to DELETING.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public Status Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;
    }
}
