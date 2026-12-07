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
    /// Container for the parameters to the EnableWorkloadIdentityProviderOutboundSigner operation.
    /// Resumes X.509 signing that was stopped with <a href="https://docs.aws.amazon.com/IAM/latest/APIReference/API_DisableWorkloadIdentityProviderOutboundSigner.html">DisableWorkloadIdentityProviderOutboundSigner</a>.
    /// <para> For an organization-scoped provider, only the organization's management account
    /// or a delegated administrator can call this operation. </para> <para> In each slot,
    /// IAM resumes the entry that stopped signing most recently, even if that entry has already
    /// become <c>INACTIVE</c>. Each resumed entry returns to <c>IN_TRANSITION</c> and IAM
    /// clears its end and expiration times. The entry starts signing after <c>SigningDelayInHours</c>,
    /// so its trust material reaches verifiers again first. Other entries keep retiring on
    /// their own schedule. </para> <para> Two rules govern which entries IAM can resume.
    /// IAM never resumes an entry that a cancelled rotation stopped before it ever signed,
    /// and it does resume an entry that you disabled during its <c>IN_TRANSITION</c> period.
    /// </para> <important> <para> IAM does not recheck the certificate authority when it
    /// resumes a signer. Confirm that the certificate authority is still active in Amazon
    /// Web Services Private CA before you enable the signer. Otherwise, credentials issued
    /// after signing resumes fail. </para> </important>
    /// </summary>
    public partial class EnableWorkloadIdentityProviderOutboundSignerRequest : AmazonIdentityManagementServiceRequest
    {
        /// <summary>
        /// Gets and sets the property SignerType. 
        /// <para>
        /// The credential format to resume. The value must be <c>X509</c>. IAM rejects <c>JWT</c>,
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
        /// Gets and sets the property SigningDelayInHours. 
        /// <para>
        /// The number of hours before each resumed signer starts signing.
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
