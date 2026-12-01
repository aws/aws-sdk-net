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
    /// Container for the parameters to the DeleteWorkloadIdentityProviderOutboundSigner operation.
    /// Permanently removes one X.509 outbound signer entry from a workload identity provider.
    /// The provider stops signing with that entry's certificate authority, and IAM stops
    /// publishing the entry's trust material. The certificate authority itself is not deleted.
    /// <para> For an organization-scoped provider, only the organization's management account
    /// or a delegated administrator can call this operation. </para> <important> <para> Credentials
    /// issued by a deleted signer can no longer be verified. To stop signing while keeping
    /// existing credentials verifiable, use <a href="https://docs.aws.amazon.com/IAM/latest/APIReference/API_DisableWorkloadIdentityProviderOutboundSigner.html">DisableWorkloadIdentityProviderOutboundSigner</a>
    /// and wait until the signer is <c>INACTIVE</c> before you delete it. </para> </important>
    /// <para> You can delete a <c>VALIDATING</c> or an <c>INACTIVE</c> entry. IAM rejects
    /// an <c>ACTIVE</c> or an <c>IN_TRANSITION</c> entry with <c>InvalidInputException</c>,
    /// so disable the signer first. </para> <para> You identify the entry by its certificate
    /// authority, through the identifier and the account. IAM removes only that entry, even
    /// if the slot holds others. After you delete the last entry in a slot, <a href="https://docs.aws.amazon.com/IAM/latest/APIReference/API_CreateWorkloadIdentityProviderOutboundSigner.html">CreateWorkloadIdentityProviderOutboundSigner</a>
    /// can fill the slot again. </para> <para> IAM releases the association in Amazon Web
    /// Services Private CA using your credentials. If Amazon Web Services Private CA refuses
    /// to release the association, IAM removes nothing. If Amazon Web Services Private CA
    /// reports that the association is already gone, the deletion goes ahead. In neither
    /// case is the certificate authority or its certificate deleted. The certificate authority
    /// remains in Amazon Web Services Private CA in your account, and deleting it there is
    /// a separate action that you take yourself. </para> <para> Delete every X.509 outbound
    /// signer on a provider before you delete the provider itself. </para>
    /// </summary>
    public partial class DeleteWorkloadIdentityProviderOutboundSignerRequest : AmazonIdentityManagementServiceRequest
    {
        /// <summary>
        /// Gets and sets the property OutboundSigner. 
        /// <para>
        /// The certificate authority of the signer to delete. Specify the <c>X509</c> member.
        /// <c>AccountId</c> must match the account recorded for the signer.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public WorkloadIdentityOutboundSignerConfiguration OutboundSigner { get; set; }

        /// <summary>
        /// Checks to see if the OutboundSigner property is set.
        /// </summary>
        internal bool IsSetOutboundSigner() => this.OutboundSigner != null;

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
