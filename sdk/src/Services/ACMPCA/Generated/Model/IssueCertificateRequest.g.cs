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

namespace Amazon.ACMPCA.Model
{
    /// <summary>
    /// Container for the parameters to the IssueCertificate operation. Uses your private
    /// certificate authority (CA), or one that has been shared with you, to issue a client
    /// certificate. This action returns the Amazon Resource Name (ARN) of the certificate.
    /// You can retrieve the certificate by calling the <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_GetCertificate.html">GetCertificate</a>
    /// action and specifying the ARN. <note> <para> You cannot use the ACM <b>ListCertificateAuthorities</b>
    /// action to retrieve the ARNs of the certificates that you issue by using Amazon Web
    /// Services Private CA. </para> </note>
    /// </summary>
    public partial class IssueCertificateRequest : AmazonACMPCARequest
    {
        /// <summary>
        /// Gets and sets the property ApiPassthrough. 
        /// <para>
        /// Specifies X.509 certificate information to be included in the issued certificate.
        /// An <c>APIPassthrough</c> or <c>APICSRPassthrough</c> template variant must be selected,
        /// or else this parameter is ignored. For more information about using these templates,
        /// see <a href="https://docs.aws.amazon.com/privateca/latest/userguide/UsingTemplates.html">Understanding
        /// Certificate Templates</a>.
        /// </para>
        ///  
        /// <para>
        /// If conflicting or duplicate certificate information is supplied during certificate
        /// issuance, Amazon Web Services Private CA applies <a href="https://docs.aws.amazon.com/privateca/latest/userguide/UsingTemplates.html#template-order-of-operations">order
        /// of operation rules</a> to determine what information is used.
        /// </para>
        /// </summary>
        public ApiPassthrough ApiPassthrough { get; set; }

        /// <summary>
        /// Checks to see if the ApiPassthrough property is set.
        /// </summary>
        internal bool IsSetApiPassthrough() => this.ApiPassthrough != null;

        /// <summary>
        /// Gets and sets the property CertificateAuthorityArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) that was returned when you called <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_CreateCertificateAuthority.html">CreateCertificateAuthority</a>.
        /// This must be of the form:
        /// </para>
        ///  
        /// <para>
        ///  <c>arn:aws:acm-pca:<i>region</i>:<i>account</i>:certificate-authority/<i>12345678-1234-1234-1234-123456789012</i>
        /// </c> 
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 5, Max = 200)]
        public string CertificateAuthorityArn { get; set; }

        /// <summary>
        /// Checks to see if the CertificateAuthorityArn property is set.
        /// </summary>
        internal bool IsSetCertificateAuthorityArn() => this.CertificateAuthorityArn != null;

        /// <summary>
        /// Gets and sets the property Csr. 
        /// <para>
        /// The certificate signing request (CSR) for the certificate you want to issue. As an
        /// example, you can use the following OpenSSL command to create the CSR and a 2048 bit
        /// RSA private key. 
        /// </para>
        ///  
        /// <para>
        ///  <c>openssl req -new -newkey rsa:2048 -days 365 -keyout private/test_cert_priv_key.pem
        /// -out csr/test_cert_.csr</c> 
        /// </para>
        ///  
        /// <para>
        /// If you have a configuration file, you can then use the following OpenSSL command.
        /// The <c>usr_cert</c> block in the configuration file contains your X509 version 3 extensions.
        /// 
        /// </para>
        ///  
        /// <para>
        ///  <c>openssl req -new -config openssl_rsa.cnf -extensions usr_cert -newkey rsa:2048
        /// -days 365 -keyout private/test_cert_priv_key.pem -out csr/test_cert_.csr</c> 
        /// </para>
        ///  
        /// <para>
        /// Note: A CSR must provide either a <i>subject name</i> or a <i>subject alternative
        /// name</i> or the request will be rejected. 
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 32768)]
        public MemoryStream Csr { get; set; }

        /// <summary>
        /// Checks to see if the Csr property is set.
        /// </summary>
        internal bool IsSetCsr() => this.Csr != null;

        /// <summary>
        /// Gets and sets the property IdempotencyToken. 
        /// <para>
        /// Alphanumeric string that can be used to distinguish between calls to the <b>IssueCertificate</b>
        /// action. Idempotency tokens for <b>IssueCertificate</b> time out after five minutes.
        /// Therefore, if you call <b>IssueCertificate</b> multiple times with the same idempotency
        /// token within five minutes, Amazon Web Services Private CA recognizes that you are
        /// requesting only one certificate and will issue only one. If you change the idempotency
        /// token for each call, Amazon Web Services Private CA recognizes that you are requesting
        /// multiple certificates.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 36)]
        public string IdempotencyToken { get; set; }

        /// <summary>
        /// Checks to see if the IdempotencyToken property is set.
        /// </summary>
        internal bool IsSetIdempotencyToken() => this.IdempotencyToken != null;

        /// <summary>
        /// Gets and sets the property ReturnValues. 
        /// <para>
        /// Specifies what the response contains. With <c>ARN</c>, the default, the response contains
        /// only the ARN of the issued certificate. With <c>CERTIFICATE</c>, the response also
        /// contains the issued certificate and its certificate chain. To use <c>CERTIFICATE</c>,
        /// you must have the <c>acm-pca:GetCertificate</c> permission on the private CA.
        /// </para>
        /// </summary>
        public IssueCertificateReturnValue ReturnValues { get; set; }

        /// <summary>
        /// Checks to see if the ReturnValues property is set.
        /// </summary>
        internal bool IsSetReturnValues() => this.ReturnValues != null;

        /// <summary>
        /// Gets and sets the property SigningAlgorithm. 
        /// <para>
        /// The name of the algorithm that will be used to sign the certificate to be issued.
        /// 
        /// </para>
        ///  
        /// <para>
        /// This parameter should not be confused with the <c>SigningAlgorithm</c> parameter used
        /// to sign a CSR in the <c>CreateCertificateAuthority</c> action.
        /// </para>
        ///  <note> 
        /// <para>
        /// The specified signing algorithm family (RSA or ECDSA) must match the algorithm family
        /// of the CA's secret key.
        /// </para>
        ///  </note>
        /// </summary>
        [AWSProperty(Required = true)]
        public SigningAlgorithm SigningAlgorithm { get; set; }

        /// <summary>
        /// Checks to see if the SigningAlgorithm property is set.
        /// </summary>
        internal bool IsSetSigningAlgorithm() => this.SigningAlgorithm != null;

        /// <summary>
        /// Gets and sets the property TemplateArn. 
        /// <para>
        /// Specifies a custom configuration template to use when issuing a certificate. If this
        /// parameter is not provided, Amazon Web Services Private CA defaults to the <c>EndEntityCertificate/V1</c>
        /// template. For CA certificates, you should choose the shortest path length that meets
        /// your needs. The path length is indicated by the PathLen<i>N</i> portion of the ARN,
        /// where <i>N</i> is the <a href="https://docs.aws.amazon.com/privateca/latest/userguide/PcaTerms.html#terms-cadepth">CA
        /// depth</a>.
        /// </para>
        ///  
        /// <para>
        /// Note: The CA depth configured on a subordinate CA certificate must not exceed the
        /// limit set by its parents in the CA hierarchy.
        /// </para>
        ///  
        /// <para>
        /// For a list of <c>TemplateArn</c> values supported by Amazon Web Services Private CA,
        /// see <a href="https://docs.aws.amazon.com/privateca/latest/userguide/UsingTemplates.html">Understanding
        /// Certificate Templates</a>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 5, Max = 200)]
        public string TemplateArn { get; set; }

        /// <summary>
        /// Checks to see if the TemplateArn property is set.
        /// </summary>
        internal bool IsSetTemplateArn() => this.TemplateArn != null;

        /// <summary>
        /// Gets and sets the property Validity. 
        /// <para>
        /// Information describing the end of the validity period of the certificate. This parameter
        /// sets the “Not After” date for the certificate.
        /// </para>
        ///  
        /// <para>
        /// Certificate validity is the period of time during which a certificate is valid. Validity
        /// can be expressed as an explicit date and time when the certificate expires, or as
        /// a span of time after issuance, stated in days, months, or years. For more information,
        /// see <a href="https://datatracker.ietf.org/doc/html/rfc5280#section-4.1.2.5">Validity</a>
        /// in RFC 5280. 
        /// </para>
        ///  
        /// <para>
        /// This value is unaffected when <c>ValidityNotBefore</c> is also specified. For example,
        /// if <c>Validity</c> is set to 20 days in the future, the certificate will expire 20
        /// days from issuance time regardless of the <c>ValidityNotBefore</c> value.
        /// </para>
        ///  
        /// <para>
        /// The end of the validity period configured on a certificate must not exceed the limit
        /// set on its parents in the CA hierarchy.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public Validity Validity { get; set; }

        /// <summary>
        /// Checks to see if the Validity property is set.
        /// </summary>
        internal bool IsSetValidity() => this.Validity != null;

        /// <summary>
        /// Gets and sets the property ValidityNotBefore. 
        /// <para>
        /// Information describing the start of the validity period of the certificate. This parameter
        /// sets the “Not Before" date for the certificate.
        /// </para>
        ///  
        /// <para>
        /// By default, when issuing a certificate, Amazon Web Services Private CA sets the "Not
        /// Before" date to the issuance time minus 60 minutes. This compensates for clock inconsistencies
        /// across computer systems. The <c>ValidityNotBefore</c> parameter can be used to customize
        /// the “Not Before” value. 
        /// </para>
        ///  
        /// <para>
        /// Unlike the <c>Validity</c> parameter, the <c>ValidityNotBefore</c> parameter is optional.
        /// </para>
        ///  
        /// <para>
        /// The <c>ValidityNotBefore</c> value is expressed as an explicit date and time, using
        /// the <c>Validity</c> type value <c>ABSOLUTE</c>. For more information, see <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_Validity.html">Validity</a>
        /// in this API reference and <a href="https://datatracker.ietf.org/doc/html/rfc5280#section-4.1.2.5">Validity</a>
        /// in RFC 5280.
        /// </para>
        /// </summary>
        public Validity ValidityNotBefore { get; set; }

        /// <summary>
        /// Checks to see if the ValidityNotBefore property is set.
        /// </summary>
        internal bool IsSetValidityNotBefore() => this.ValidityNotBefore != null;
    }
}
