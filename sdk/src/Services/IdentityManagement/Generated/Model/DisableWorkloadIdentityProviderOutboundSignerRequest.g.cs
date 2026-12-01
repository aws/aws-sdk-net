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
    /// Container for the parameters to the DisableWorkloadIdentityProviderOutboundSigner
    /// operation. Immediately stops a workload identity provider from issuing X.509 credentials.
    /// <para> For an organization-scoped provider, only the organization's management account
    /// or a delegated administrator can call this operation. </para> <ul> <li> <para> <b>It
    /// stops every X.509 signer that is signing or waiting to sign</b> – That includes both
    /// halves of a rotation in progress, across all slots. A signing entry gets an <c>EndSigningTime</c>
    /// of now, and an entry still in <c>IN_TRANSITION</c> stops before it ever signs. </para>
    /// </li> <li> <para> <b>It keeps trust material published for 12 hours</b> – Every stopped
    /// entry gets a <c>DiscoveryExpirationTime</c> of now plus 12 hours, so credentials it
    /// already issued keep verifying. Stopped entries become <c>VALIDATING</c>, then <c>INACTIVE</c>
    /// after 12 hours. </para> </li> <li> <para> <b>It removes nothing</b> – IAM keeps the
    /// certificate authority associations and the signer configuration, so <a href="https://docs.aws.amazon.com/IAM/latest/APIReference/API_EnableWorkloadIdentityProviderOutboundSigner.html">EnableWorkloadIdentityProviderOutboundSigner</a>
    /// can resume signing. </para> </li> <li> <para> <b>It is idempotent</b> – Calling it
    /// again while a signer is still <c>VALIDATING</c> succeeds and changes nothing. </para>
    /// </li> </ul>
    /// </summary>
    public partial class DisableWorkloadIdentityProviderOutboundSignerRequest : AmazonIdentityManagementServiceRequest
    {
        /// <summary>
        /// Gets and sets the property SignerType. 
        /// <para>
        /// The credential format to disable. The value must be <c>X509</c>. IAM rejects <c>JWT</c>,
        /// because IAM manages the outbound signers for JWT credentials, and you cannot disable,
        /// enable or delete them.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public WorkloadIdentityOutboundSignerTypeType SignerType { get; set; }

        /// <summary>
        /// Checks to see if the SignerType property is set.
        /// </summary>
        internal bool IsSetSignerType() => this.SignerType != null;

        /// <summary>
        /// Gets and sets the property WorkloadIdentityProviderArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the workload identity provider.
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
