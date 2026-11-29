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

namespace Amazon.CertificateManager.Model
{
    /// <summary>
    /// Container for the parameters to the UpdateMemberCertificateAuthority operation. Updates
    /// the status or the revocation configuration of a private certificate authority (CA)
    /// in a member account of the caller's organization. AWS Private Certificate Authority
    /// (AWS Private CA) applies the rules of its UpdateCertificateAuthority operation, including
    /// which status changes and revocation settings it accepts. For details, see UpdateCertificateAuthority
    /// in the AWS Private CA API Reference. A parameter you omit is not sent to AWS Private
    /// CA, so that setting is unchanged. AWS Private CA writes CRLs to the Amazon S3 bucket
    /// named by S3BucketName in its own CrlConfiguration, which you set with AWS Private
    /// CA in the member account. The caller must be the organization's management account
    /// or its delegated administrator. The operation acts in the member account and Region
    /// that the certificate authority ARN names. It returns AccessDeniedException in these
    /// cases, and, except where noted, the message names the unmet condition: - The caller's
    /// account is not in an organization, or the organization is not active in AWS Certificate
    /// Manager. - The caller is neither the management account nor the delegated administrator.
    /// - The certificate authority is in the caller's own account. Call the AWS Private CA
    /// operation in that account instead. - The organization has no certificate inventory
    /// configuration. - Certificate actions for organizations are turned off. Certificate
    /// actions are the operations that act on certificates and certificate authorities in
    /// member accounts. Turn them on with LifecycleManagement in PutInventoryConfiguration.
    /// - The certificate authority's Region is outside the RegionalScope of the configuration.
    /// - The certificate authority's account is not an active member of the organization,
    /// or is outside the AccountScope of the configuration. - The Regions enabled for the
    /// certificate authority's account are not recorded yet. - AWS Certificate Manager is
    /// not authorized to act in the certificate authority's account, because the account
    /// is not in the organization or access setup there has not finished. If member operations
    /// are not available in the Region you call, the operation returns AccessDeniedException
    /// with the message Unauthorized, before any of the checks above. An ARN that is malformed,
    /// does not name an AWS Private CA certificate authority, is in another partition, or
    /// names an unknown Region also returns AccessDeniedException with the message Unauthorized.
    /// A call outside the organization's home Region returns ResourceNotFoundException, and
    /// the message names the home Region. A certificate authority ARN whose Region is not
    /// enabled for its account, or where AWS Private CA is not available, returns ValidationException.
    /// A certificate authority ARN that is too long for the operation to act on, even within
    /// the length limit of CertificateAuthorityArn, also returns ValidationException. Errors
    /// that AWS Private CA returns in the member account are returned as these errors: -
    /// ResourceNotFoundException: AWS Private CA did not find the certificate authority.
    /// - ConflictException: AWS Private CA reports a conflict, such as a certificate authority
    /// state that does not allow the change. - ValidationException: AWS Private CA rejects
    /// the request, or reports that a quota is reached. - ThrottlingException: AWS Private
    /// CA throttles the call. Any other error returns InternalServerException.
    /// </summary>
    public partial class UpdateMemberCertificateAuthorityRequest : AmazonCertificateManagerRequest
    {
        /// <summary>
        /// Gets and sets the property CertificateAuthorityArn. The ARN of the certificate authority
        /// to update.
        /// </summary>
        [AWSProperty(Required = true, Min = 5, Max = 200)]
        public string CertificateAuthorityArn { get; set; }

        /// <summary>
        /// Checks to see if the CertificateAuthorityArn property is set.
        /// </summary>
        internal bool IsSetCertificateAuthorityArn() => this.CertificateAuthorityArn != null;

        /// <summary>
        /// Gets and sets the property RevocationConfiguration. The revocation configuration to
        /// set. If you omit it, the configuration is unchanged.
        /// </summary>
        public PrivateCaRevocationConfiguration RevocationConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the RevocationConfiguration property is set.
        /// </summary>
        internal bool IsSetRevocationConfiguration() => this.RevocationConfiguration != null;

        /// <summary>
        /// Gets and sets the property Status. The status to set. If you omit it, the status is
        /// unchanged. AWS Private Certificate Authority (AWS Private CA) decides which values
        /// it accepts; see UpdateCertificateAuthority in the AWS Private CA API Reference.
        /// </summary>
        public PrivateCaCertificateAuthorityStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;
    }
}
