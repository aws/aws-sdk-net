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
    /// Container for the parameters to the RevokeMemberIssuedCertificate operation. Revokes
    /// a certificate that a private certificate authority (CA) in a member account of the
    /// caller's organization issued. AWS Private Certificate Authority (AWS Private CA) applies
    /// the rules of its RevokeCertificate operation, including which certificates it can
    /// revoke. For details, see RevokeCertificate in the AWS Private CA API Reference. The
    /// caller must be the organization's management account or its delegated administrator,
    /// Certificate actions for organizations must be on, and the call must be made in the
    /// organization's home Region. For every check and error, see UpdateMemberCertificateAuthority.
    /// </summary>
    public partial class RevokeMemberIssuedCertificateRequest : AmazonCertificateManagerRequest
    {
        /// <summary>
        /// Gets and sets the property CertificateAuthorityArn. The ARN of the certificate authority
        /// that issued the certificate.
        /// </summary>
        [AWSProperty(Required = true, Min = 5, Max = 200)]
        public string CertificateAuthorityArn { get; set; }

        /// <summary>
        /// Checks to see if the CertificateAuthorityArn property is set.
        /// </summary>
        internal bool IsSetCertificateAuthorityArn() => this.CertificateAuthorityArn != null;

        /// <summary>
        /// Gets and sets the property CertificateSerial. The serial number of the certificate
        /// to revoke.
        /// </summary>
        [AWSProperty(Required = true, Min = 0, Max = 128)]
        public string CertificateSerial { get; set; }

        /// <summary>
        /// Checks to see if the CertificateSerial property is set.
        /// </summary>
        internal bool IsSetCertificateSerial() => this.CertificateSerial != null;

        /// <summary>
        /// Gets and sets the property RevocationReason. Why the certificate is revoked.
        /// </summary>
        [AWSProperty(Required = true)]
        public PrivateCaRevocationReason RevocationReason { get; set; }

        /// <summary>
        /// Checks to see if the RevocationReason property is set.
        /// </summary>
        internal bool IsSetRevocationReason() => this.RevocationReason != null;
    }
}
