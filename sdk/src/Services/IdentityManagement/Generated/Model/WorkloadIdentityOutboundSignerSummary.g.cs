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
    /// Contains information about one outbound signer of a workload identity provider.
    /// 
    ///  
    /// <para>
    /// This data type is used as a response element in the <a href="https://docs.aws.amazon.com/IAM/latest/APIReference/API_ListWorkloadIdentityProviderOutboundSigners.html">ListWorkloadIdentityProviderOutboundSigners</a>
    /// operation. It is the flat form of what <a href="https://docs.aws.amazon.com/IAM/latest/APIReference/API_WorkloadIdentityOutboundSigners.html">WorkloadIdentityOutboundSigners</a>
    /// reports per credential format, so <c>SignerType</c> tells you an entry's format and
    /// which member of <c>Configuration</c> is set.
    /// </para>
    /// </summary>
    public partial class WorkloadIdentityOutboundSignerSummary
    {
        /// <summary>
        /// Gets and sets the property Configuration. 
        /// <para>
        /// The signer's authority. The <c>X509</c> member is set for X.509 signers and the <c>Jwt</c>
        /// member for JWT signers.
        /// </para>
        /// </summary>
        public WorkloadIdentityOutboundSignerDetailConfiguration Configuration { get; set; }

        /// <summary>
        /// Checks to see if the Configuration property is set.
        /// </summary>
        internal bool IsSetConfiguration() => this.Configuration != null;

        /// <summary>
        /// Gets and sets the property DiscoveryExpirationTime. 
        /// <para>
        /// The date and time, in ISO 8601 date-time format, when the signer's trust material
        /// stops being published. Absent while the trust material remains published. Returned
        /// for X.509 signers only.
        /// </para>
        /// </summary>
        public DateTime? DiscoveryExpirationTime { get; set; }

        /// <summary>
        /// Checks to see if the DiscoveryExpirationTime property is set.
        /// </summary>
        internal bool IsSetDiscoveryExpirationTime() => this.DiscoveryExpirationTime.HasValue;

        /// <summary>
        /// Gets and sets the property EndSigningTime. 
        /// <para>
        /// The date and time, in ISO 8601 date-time format, when the signer stops or stopped
        /// signing. Absent while there is no end to the signing window. Returned for X.509 signers
        /// only.
        /// </para>
        /// </summary>
        public DateTime? EndSigningTime { get; set; }

        /// <summary>
        /// Checks to see if the EndSigningTime property is set.
        /// </summary>
        internal bool IsSetEndSigningTime() => this.EndSigningTime.HasValue;

        /// <summary>
        /// Gets and sets the property SignerType. 
        /// <para>
        /// The credential format of the signer. It is also the value you pass to <a href="https://docs.aws.amazon.com/IAM/latest/APIReference/API_DisableWorkloadIdentityProviderOutboundSigner.html">DisableWorkloadIdentityProviderOutboundSigner</a>
        /// or <a href="https://docs.aws.amazon.com/IAM/latest/APIReference/API_EnableWorkloadIdentityProviderOutboundSigner.html">EnableWorkloadIdentityProviderOutboundSigner</a>
        /// to act on the signers of that format.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public WorkloadIdentityOutboundSignerTypeType SignerType { get; set; }

        /// <summary>
        /// Checks to see if the SignerType property is set.
        /// </summary>
        internal bool IsSetSignerType() => this.SignerType != null;

        /// <summary>
        /// Gets and sets the property SigningAlgorithm. 
        /// <para>
        /// The JSON Web Signature (JWS) algorithm, <c>alg</c>, that the signer uses. Returned
        /// for JWT signers only.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string SigningAlgorithm { get; set; }

        /// <summary>
        /// Checks to see if the SigningAlgorithm property is set.
        /// </summary>
        internal bool IsSetSigningAlgorithm() => this.SigningAlgorithm != null;

        /// <summary>
        /// Gets and sets the property StartSigningTime. 
        /// <para>
        /// The date and time, in ISO 8601 date-time format, when the signer starts or started
        /// signing. For JWT signers, this is when the provider was created.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? StartSigningTime { get; set; }

        /// <summary>
        /// Checks to see if the StartSigningTime property is set.
        /// </summary>
        internal bool IsSetStartSigningTime() => this.StartSigningTime.HasValue;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The signer's status. IAM calculates it from the signer's times rather than storing
        /// it. The start time counts as inside the signing window and the end time as outside
        /// it. Returned for X.509 signers only.
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>IN_TRANSITION</c> – Attached, but <c>StartSigningTime</c> has not arrived. IAM
        /// publishes the signer's trust material so that verifiers can obtain it before the signer
        /// starts signing.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>ACTIVE</c> – Signing new credentials. This is the only status that issues credentials.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>VALIDATING</c> – No longer signing, but IAM still publishes the signer's trust
        /// material, so credentials it issued still verify.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>INACTIVE</c> – Retired. The signer neither signs nor verifies.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public WorkloadIdentityOutboundSignerStatusType Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;
    }
}
