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
    /// Container for the parameters to the CreateWorkloadIdentityProviderOutboundSigner operation.
    /// Attaches an Amazon Web Services Private CA certificate authority to a workload identity
    /// provider as an X.509 outbound signer, in a slot that is empty. An outbound signer
    /// is the signing authority a provider uses to issue credentials of one format. It belongs
    /// to its provider and has no ARN of its own. IAM groups X.509 signers into slots by
    /// key algorithm. <para> For an organization-scoped provider, only the organization's
    /// management account or a delegated administrator can call this operation. </para> <para>
    /// The new signer starts in <c>IN_TRANSITION</c> and begins signing after <c>SigningDelayInHours</c>.
    /// Until then, the provider issues no X.509 credentials from it. To see the new signer
    /// and its <c>StartSigningTime</c>, call <a href="https://docs.aws.amazon.com/IAM/latest/APIReference/API_GetWorkloadIdentityProvider.html">GetWorkloadIdentityProvider</a>
    /// or <a href="https://docs.aws.amazon.com/IAM/latest/APIReference/API_ListWorkloadIdentityProviderOutboundSigners.html">ListWorkloadIdentityProviderOutboundSigners</a>.
    /// </para> <para> If the slot for the certificate authority's key algorithm already holds
    /// any signer, the request fails with <c>EntityAlreadyExistsException</c>. That includes
    /// a signer that is disabled, <c>VALIDATING</c> or <c>INACTIVE</c>. To replace the authority
    /// in a slot, use <a href="https://docs.aws.amazon.com/IAM/latest/APIReference/API_UpdateWorkloadIdentityProviderOutboundSigner.html">UpdateWorkloadIdentityProviderOutboundSigner</a>.
    /// To free the slot, use <a href="https://docs.aws.amazon.com/IAM/latest/APIReference/API_DeleteWorkloadIdentityProviderOutboundSigner.html">DeleteWorkloadIdentityProviderOutboundSigner</a>.
    /// </para> <para> The certificate authority must meet all of the following requirements,
    /// and a certificate authority that fails any of them returns <c>InvalidInputException</c>:
    /// </para> <ul> <li> <para> It is in the US East (N. Virginia) Amazon Web Services Region,
    /// <c>us-east-1</c>. </para> </li> <li> <para> Its status is <c>ACTIVE</c>. </para> </li>
    /// <li> <para> Its type is <c>ROOT</c> or <c>SUBORDINATE</c>. A subordinate certificate
    /// authority must chain up to a root certificate authority, which is the certificate
    /// IAM publishes as the trust anchor. </para> </li> <li> <para> Its key algorithm is
    /// one of <c>EC_prime256v1</c>, <c>EC_secp384r1</c>, <c>EC_secp521r1</c>, <c>RSA_2048</c>,
    /// <c>RSA_3072</c> or <c>RSA_4096</c>. ML-DSA and SM2 keys are not supported. </para>
    /// </li> <li> <para> It is a service-affiliated certificate authority created for use
    /// with IAM Workload Identity, with a <c>UsageMode</c> of <c>SERVICE_AFFILIATED</c> and
    /// a service affiliation code of <c>IAM_WORKLOAD_IDENTITY</c>. </para> </li> </ul> <para>
    /// IAM chooses the signature algorithm from the certificate authority's key algorithm
    /// rather than from the certificate authority's configured signing algorithm: </para>
    /// <ul> <li> <para> <c>EC_prime256v1</c> signs with <c>ECDSA_SHA_256</c>. </para> </li>
    /// <li> <para> <c>EC_secp384r1</c> signs with <c>ECDSA_SHA_384</c>. </para> </li> <li>
    /// <para> <c>EC_secp521r1</c> signs with <c>ECDSA_SHA_512</c>. </para> </li> <li> <para>
    /// <c>RSA_2048</c> signs with <c>RSASSA_PKCS1_V1_5_SHA_256</c>. </para> </li> <li> <para>
    /// <c>RSA_3072</c> and <c>RSA_4096</c> sign with <c>RSASSA_PKCS1_V1_5_SHA_384</c>. </para>
    /// </li> </ul> <note> <para> IAM calls Amazon Web Services Private CA with your credentials,
    /// so you need the <c>acm-pca</c> permissions on the certificate authority. If the certificate
    /// authority is in another account, that certificate authority's resource policy must
    /// grant them too. </para> </note>
    /// </summary>
    public partial class CreateWorkloadIdentityProviderOutboundSignerRequest : AmazonIdentityManagementServiceRequest
    {
        /// <summary>
        /// Gets and sets the property OutboundSigner. 
        /// <para>
        /// The certificate authority to attach. Specify the <c>X509</c> member.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public WorkloadIdentityOutboundSignerConfiguration OutboundSigner { get; set; }

        /// <summary>
        /// Checks to see if the OutboundSigner property is set.
        /// </summary>
        internal bool IsSetOutboundSigner() => this.OutboundSigner != null;

        /// <summary>
        /// Gets and sets the property SigningDelayInHours. 
        /// <para>
        /// The number of hours before the new signer starts signing. During that time IAM publishes
        /// the signer's trust material, so verifiers can obtain it before the signer starts signing.
        /// </para>
        ///  
        /// <para>
        /// Default: 1.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 48)]
        public int? SigningDelayInHours { get; set; }

        /// <summary>
        /// Checks to see if the SigningDelayInHours property is set.
        /// </summary>
        internal bool IsSetSigningDelayInHours() => this.SigningDelayInHours.HasValue;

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
