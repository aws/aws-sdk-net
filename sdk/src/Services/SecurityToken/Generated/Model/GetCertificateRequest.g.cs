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

namespace Amazon.SecurityToken.Model
{
    /// <summary>
    /// Container for the parameters to the GetCertificate operation. Returns an X.509 SPIFFE
    /// Verifiable Identity Document (X509-SVID) for the workload identity of the calling
    /// session. Your workload can use the certificate to prove its identity to peers, for
    /// example in mutual TLS (mTLS). The X.509 signer of the workload identity provider that
    /// issued the workload identity of the session signs the certificate in the Amazon Web
    /// Services Region that you send the request to. <para> You can call <c>GetCertificate</c>
    /// only with temporary credentials for a role session that has a workload identity, and
    /// the workload identity provider must use the SPIFFE naming scheme. You can't call it
    /// with long-term IAM user credentials or with federated user credentials from <a>GetFederationToken</a>.
    /// Amazon Web Services STS denies the request if the calling session doesn't have a workload
    /// identity. Amazon Web Services STS also denies the request if the workload identity
    /// template or provider of the session no longer exists. </para> <para> Amazon Web Services
    /// STS takes the identity in the certificate from the calling session, not from the request.
    /// Amazon Web Services STS uses only the public key from the certificate signing request
    /// (CSR) that you provide. The certificate chain in the response can include the root
    /// certificate authority (CA) certificate, so don't use it as a source of trust anchors.
    /// To verify certificates that Amazon Web Services STS issues, get trust anchors only
    /// from <a>GetTrustBundles</a>. </para> <para> To call <c>GetCertificate</c>, you must
    /// have permission for the <c>sts:GetCertificate</c> action. Because Amazon Web Services
    /// STS issues the certificate on your behalf, you must also have permission for the <c>acm-pca:IssueCertificate</c>
    /// and <c>acm-pca:GetCertificate</c> actions on the certificate authority (CA) that the
    /// signer of the workload identity provider uses. </para> <para> Amazon Web Services
    /// STS returns some errors from Amazon Web Services Private CA to you. If Amazon Web
    /// Services Private CA denies the request, the request fails with an access denied error.
    /// Check your permissions on the CA. If the account that owns the CA has exceeded its
    /// Amazon Web Services Private CA quota for issuing certificates, the request fails with
    /// a throttling error. Check the quotas for Amazon Web Services Private CA in that account.
    /// </para> <note> <para> The <c>GetCertificate</c> API is not available on the STS global
    /// endpoint. Send requests to an STS endpoint in an Amazon Web Services Region. </para>
    /// </note>
    /// </summary>
    public partial class GetCertificateRequest : AmazonSecurityTokenServiceRequest
    {
        /// <summary>
        /// Gets and sets the property CertificateSigningRequest. 
        /// <para>
        /// A PEM-encoded PKCS #10 certificate signing request (CSR) that contains the public
        /// key for the certificate. The CSR must be signed with the matching private key.
        /// </para>
        ///  
        /// <para>
        /// Amazon Web Services STS uses only the public key from the CSR. Amazon Web Services
        /// STS ignores the subject, subject alternative names (SANs), and requested extensions
        /// in the CSR. The signing algorithm of the certificate is set by the signer of the workload
        /// identity provider, not by the CSR.
        /// </para>
        ///  
        /// <para>
        /// The CSR can be up to 32,768 characters long. If the CSR is blank, can't be parsed,
        /// has a signature that doesn't verify, or uses a key type or key size that the signer
        /// doesn't support, the request fails with <c>MalformedCertificateSigningRequestException</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 32768)]
        public string CertificateSigningRequest { get; set; }

        /// <summary>
        /// Checks to see if the CertificateSigningRequest property is set.
        /// </summary>
        internal bool IsSetCertificateSigningRequest() => this.CertificateSigningRequest != null;

        /// <summary>
        /// Gets and sets the property MaxDurationSeconds. 
        /// <para>
        /// The time, in seconds, that the certificate is valid. The value can range from 3,600
        /// seconds (1 hour) to 43,200 seconds (12 hours). If you don't specify a value, the certificate
        /// is valid for 43,200 seconds (12 hours).
        /// </para>
        ///  
        /// <para>
        /// The expiration of the calling session doesn't limit this value. The certificate can
        /// remain valid after the session that requested it expires. This differs from <c>GetWebIdentityToken</c>,
        /// which rejects a token duration that ends after the calling session expires.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 3600, Max = 43200)]
        public int? MaxDurationSeconds { get; set; }

        /// <summary>
        /// Checks to see if the MaxDurationSeconds property is set.
        /// </summary>
        internal bool IsSetMaxDurationSeconds() => this.MaxDurationSeconds.HasValue;
    }
}
