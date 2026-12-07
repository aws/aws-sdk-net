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
    /// Container for the parameters to the RenewMemberCertificate operation. Renews an AWS
    /// Certificate Manager (ACM) certificate in a member account of the caller's organization.
    /// ACM applies the rules of its RenewCertificate operation, including which certificates
    /// it can renew. For details, see RenewCertificate in the AWS Certificate Manager API
    /// Reference. The caller must be the organization's management account or its delegated
    /// administrator. The operation acts in the member account and Region that the certificate
    /// ARN names. It returns AccessDeniedException in these cases, and, except where noted,
    /// the message names the unmet condition: - The caller's account is not in an organization,
    /// or the organization is not active in AWS Certificate Manager. - The caller is neither
    /// the management account nor the delegated administrator. - The certificate is in the
    /// caller's own account. Call the ACM operation in that account instead. - The organization
    /// has no certificate inventory configuration. - Certificate actions for organizations
    /// are turned off. Certificate actions are the operations that act on certificates and
    /// certificate authorities in member accounts. Turn them on with LifecycleManagement
    /// in PutInventoryConfiguration. - The certificate's Region is outside the RegionalScope
    /// of the configuration. - The certificate's account is not an active member of the organization,
    /// or is outside the AccountScope of the configuration. - The Regions enabled for the
    /// certificate's account are not recorded yet. - AWS Certificate Manager is not authorized
    /// to act in the certificate's account, because the account is not in the organization
    /// or access setup there has not finished. If member operations are not available in
    /// the Region you call, the operation returns AccessDeniedException with the message
    /// Unauthorized, before any of the checks above. An ARN that is malformed, does not name
    /// an ACM certificate, is in another partition, or names an unknown Region also returns
    /// AccessDeniedException with the message Unauthorized. A call outside the organization's
    /// home Region returns ResourceNotFoundException, and the message names the home Region.
    /// A certificate ARN whose Region is not enabled for its account, or where ACM is not
    /// available, returns ValidationException. A certificate ARN that is too long for the
    /// operation to act on, even within the length limit of CertificateArn, also returns
    /// ValidationException. Errors that ACM returns in the member account are returned as
    /// these errors: - ResourceNotFoundException: ACM did not find the certificate. - ConflictException:
    /// ACM reports a conflict, such as a certificate state that does not allow the change.
    /// - ValidationException: ACM rejects the request, or reports that a quota is reached.
    /// - ThrottlingException: ACM throttles the call. Any other error returns InternalServerException.
    /// </summary>
    public partial class RenewMemberCertificateRequest : AmazonCertificateManagerRequest
    {
        /// <summary>
        /// Gets and sets the property CertificateArn. The ARN of the certificate to renew.
        /// </summary>
        [AWSProperty(Required = true, Min = 20, Max = 2048)]
        public string CertificateArn { get; set; }

        /// <summary>
        /// Checks to see if the CertificateArn property is set.
        /// </summary>
        internal bool IsSetCertificateArn() => this.CertificateArn != null;
    }
}
