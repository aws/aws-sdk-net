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
    /// Container for the parameters to the RevokeMemberCertificate operation. Revokes an
    /// AWS Certificate Manager (ACM) certificate in a member account of the caller's organization,
    /// and returns the ARN of the revoked certificate. ACM applies the rules of its RevokeCertificate
    /// operation, including which certificates it can revoke. For details, see RevokeCertificate
    /// in the AWS Certificate Manager API Reference. The caller must be the organization's
    /// management account or its delegated administrator, Certificate actions for organizations
    /// must be on, and the call must be made in the organization's home Region. For every
    /// check and error, see RenewMemberCertificate.
    /// </summary>
    public partial class RevokeMemberCertificateRequest : AmazonCertificateManagerRequest
    {
        /// <summary>
        /// Gets and sets the property CertificateArn. The ARN of the certificate to revoke.
        /// </summary>
        [AWSProperty(Required = true, Min = 20, Max = 2048)]
        public string CertificateArn { get; set; }

        /// <summary>
        /// Checks to see if the CertificateArn property is set.
        /// </summary>
        internal bool IsSetCertificateArn() => this.CertificateArn != null;

        /// <summary>
        /// Gets and sets the property RevocationReason. Why the certificate is revoked.
        /// </summary>
        [AWSProperty(Required = true)]
        public AcmRevocationReason RevocationReason { get; set; }

        /// <summary>
        /// Checks to see if the RevocationReason property is set.
        /// </summary>
        internal bool IsSetRevocationReason() => this.RevocationReason != null;
    }
}
