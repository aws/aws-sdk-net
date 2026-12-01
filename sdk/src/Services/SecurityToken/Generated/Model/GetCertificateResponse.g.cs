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
    /// This is the response object from the GetCertificate operation.
    /// </summary>
    public partial class GetCertificateResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property Certificate. 
        /// <para>
        /// The issued X.509 certificate (X509-SVID), PEM-encoded. The certificate has an empty
        /// subject distinguished name (DN) and one URI subject alternative name (SAN) that contains
        /// the SPIFFE ID of the workload. You can use the certificate for both client and server
        /// authentication.
        /// </para>
        /// </summary>
        public string Certificate { get; set; }

        /// <summary>
        /// Checks to see if the Certificate property is set.
        /// </summary>
        internal bool IsSetCertificate() => this.Certificate != null;

        /// <summary>
        /// Gets and sets the property CertificateChain. 
        /// <para>
        /// The PEM-encoded certificate chain that links the certificate to the root certificate
        /// authority (CA), in the same format that Amazon Web Services Private CA returns. The
        /// chain can include the root CA certificate. Don't use the chain as a source of trust
        /// anchors. To get the trust anchors for the provider, call <a>GetTrustBundles</a>.
        /// </para>
        /// </summary>
        public string CertificateChain { get; set; }

        /// <summary>
        /// Checks to see if the CertificateChain property is set.
        /// </summary>
        internal bool IsSetCertificateChain() => this.CertificateChain != null;

        /// <summary>
        /// Gets and sets the property NotAfter. 
        /// <para>
        /// The date and time, in UTC, when the certificate expires. This is <c>MaxDurationSeconds</c>
        /// after Amazon Web Services STS issued the certificate, or 12 hours if you didn't specify
        /// <c>MaxDurationSeconds</c>.
        /// </para>
        /// </summary>
        public DateTime? NotAfter { get; set; }

        /// <summary>
        /// Checks to see if the NotAfter property is set.
        /// </summary>
        internal bool IsSetNotAfter() => this.NotAfter.HasValue;

        /// <summary>
        /// Gets and sets the property NotBefore. 
        /// <para>
        /// The date and time, in UTC, when the certificate becomes valid. To allow for differences
        /// between clocks, Amazon Web Services STS sets this to five minutes before it issues
        /// the certificate.
        /// </para>
        /// </summary>
        public DateTime? NotBefore { get; set; }

        /// <summary>
        /// Checks to see if the NotBefore property is set.
        /// </summary>
        internal bool IsSetNotBefore() => this.NotBefore.HasValue;

        /// <summary>
        /// Gets and sets the property Subject. 
        /// <para>
        /// The SPIFFE ID of the workload, for example <c>spiffe://example.org/payments/checkout</c>.
        /// This is the same value as the URI subject alternative name (SAN) of the certificate,
        /// and comes from the calling session.
        /// </para>
        /// </summary>
        public string Subject { get; set; }

        /// <summary>
        /// Checks to see if the Subject property is set.
        /// </summary>
        internal bool IsSetSubject() => this.Subject != null;
    }
}
