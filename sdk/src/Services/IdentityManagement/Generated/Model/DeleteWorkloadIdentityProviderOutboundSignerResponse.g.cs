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

namespace Amazon.IdentityManagement.Model
{
    /// <summary>
    /// This is the response object from the DeleteWorkloadIdentityProviderOutboundSigner
    /// operation.
    /// </summary>
    public partial class DeleteWorkloadIdentityProviderOutboundSignerResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property OutboundSigner. 
        /// <para>
        /// The certificate authority whose signer was removed, exactly as specified in the request.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public WorkloadIdentityOutboundSignerConfiguration OutboundSigner { get; set; }

        /// <summary>
        /// Checks to see if the OutboundSigner property is set.
        /// </summary>
        internal bool IsSetOutboundSigner() => this.OutboundSigner != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The status of the deletion. The value is <c>SUCCEEDED</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public WorkloadIdentityOutboundSignerDeletionStatusType Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property WorkloadIdentityProviderArn. 
        /// <para>
        /// The provider's Amazon Resource Name (ARN), exactly as specified in the request.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 20, Max = 2048)]
        public string WorkloadIdentityProviderArn { get; set; }

        /// <summary>
        /// Checks to see if the WorkloadIdentityProviderArn property is set.
        /// </summary>
        internal bool IsSetWorkloadIdentityProviderArn() => this.WorkloadIdentityProviderArn != null;
    }
}
