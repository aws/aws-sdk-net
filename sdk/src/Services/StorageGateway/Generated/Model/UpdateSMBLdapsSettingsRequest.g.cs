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

namespace Amazon.StorageGateway.Model
{
    /// <summary>
    /// Container for the parameters to the UpdateSMBLdapsSettings operation. Sets the transport
    /// that an Amazon S3 file gateway uses to communicate with your Active Directory domain
    /// controllers, and optionally sets the certificate authority (CA) certificates that
    /// the gateway trusts for LDAPS. With <c>LDAPS</c>, the gateway sends LDAP traffic to
    /// the domain controller over TCP port 636 and no longer needs port 389. It checks that
    /// each domain controller's certificate chains to a CA certificate in the bundle and
    /// contains the domain controller's fully qualified domain name (FQDN). It doesn't check
    /// whether a certificate has been revoked. To stop trusting a CA, replace the bundle
    /// with one that doesn't contain it. This action is only supported for Amazon S3 file
    /// gateways. <para> You can call this operation before or after the gateway joins the
    /// domain. If your network blocks port 389, set <c>LDAPS</c> before you join the gateway
    /// to the domain. A join over LDAP needs port 389. Applying a change doesn't require
    /// you to join the gateway to the domain again. </para> <para> On a joined gateway, setting
    /// <c>LDAPS</c> or switching from <c>LDAPS</c> to <c>LDAP</c> briefly restarts the gateway
    /// service that looks up Active Directory users and groups. Existing SMB connections
    /// stay open. </para> <para> <c>UpdateSMBLdapsSettings</c> doesn't test the connection
    /// to your domain controllers. If the bundle doesn't contain the CA that issued their
    /// certificates, the call succeeds, but the gateway can't look up Active Directory users
    /// and groups over LDAPS, and a later <c>JoinDomain</c> fails. </para> <para> The CA
    /// certificate bundle is replace-only. If you specify <c>LdapsCaCertificateBundle</c>,
    /// it replaces the bundle that the gateway stores. If you omit it, the gateway keeps
    /// the stored bundle. Switching the transport to <c>LDAP</c> keeps the stored bundle,
    /// so you can switch back to <c>LDAPS</c> later without supplying it again. The gateway
    /// reuses the stored bundle as it is and doesn't check whether its certificates have
    /// expired. To rotate CA certificates, first specify a bundle that contains both the
    /// old and the new CA certificates. After all your domain controllers use certificates
    /// from the new CA, specify a bundle that contains only the new CA certificates. </para>
    /// <note> <para> Supply the certificates of the root CA and of every intermediate CA
    /// that issued your domain controllers' certificates, not a domain controller's own certificate.
    /// If a domain controller uses a self-signed certificate, supply that certificate. If
    /// your domain controller certificates were issued by AWS Private CA, use the <c>Certificate</c>
    /// value and, if it is present, the <c>CertificateChain</c> value that the <c>GetCertificateAuthorityCertificate</c>
    /// operation returns. Don't use a domain controller certificate that <c>GetCertificate</c>
    /// returns. LDAPS stops working when that certificate is renewed. </para> </note> <para>
    /// This operation can return the following <c>errorCode</c> values in a <a>StorageGatewayError</a>:
    /// </para> <ul> <li> <para> <c>LdapsCertificateInvalid</c>: The bundle isn't in PEM format,
    /// contains no certificate or more than 10 certificates, contains a certificate that
    /// can't be parsed, or contains a private key or another block that isn't a certificate.
    /// Nothing is changed. </para> </li> <li> <para> <c>LdapsCertificateExpired</c>: At least
    /// one certificate in the bundle has expired. Nothing is changed. </para> </li> <li>
    /// <para> <c>LdapsCertificateNotFound</c>: You specified <c>LDAPS</c>, but the request
    /// has no bundle and the gateway has none stored. Nothing is changed. </para> </li> <li>
    /// <para> <c>OutdatedGateway</c> or <c>NotSupported</c>: The gateway software version
    /// doesn't support LDAPS. Update the gateway software. Nothing is changed. </para> </li>
    /// </ul> <para> If the call fails with an <c>InternalServerError</c>, the change might
    /// be partly applied. Call <c>UpdateSMBLdapsSettings</c> again with the same parameters.
    /// </para> <note> <para> For information about the network ports that LDAPS requires,
    /// see <a href="https://docs.aws.amazon.com/filegateway/latest/files3/smb-ldaps.html">Use
    /// LDAPS with Active Directory</a> in the <i>Amazon S3 File Gateway User Guide</i>. </para>
    /// </note>
    /// </summary>
    public partial class UpdateSMBLdapsSettingsRequest : AmazonStorageGatewayRequest
    {
        /// <summary>
        /// Gets and sets the property GatewayARN. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the gateway. Use the <a>ListGateways</a> operation
        /// to return a list of gateways for your account and Amazon Web Services Region.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 50, Max = 500)]
        public string GatewayARN { get; set; }

        /// <summary>
        /// Checks to see if the GatewayARN property is set.
        /// </summary>
        internal bool IsSetGatewayARN() => this.GatewayARN != null;

        /// <summary>
        /// Gets and sets the property LdapsCaCertificateBundle. 
        /// <para>
        /// The CA certificates that the gateway trusts when it connects to your domain controllers
        /// over LDAPS. If you omit this parameter, the gateway keeps the bundle that it stores.
        /// Specify 1 to 10 X.509 certificates in one string of up to 32,768 characters, each
        /// as its own PEM certificate block starting on a new line. If the certificate bundle
        /// has more than 10 certificates, the request fails with <c>LdapsCertificateInvalid</c>.
        /// </para>
        ///  
        /// <para>
        /// If you specify this parameter, it replaces the stored bundle. If you specify it with
        /// <c>LDAP</c>, the gateway validates and stores it for a later switch to <c>LDAPS</c>.
        /// You can't delete a stored bundle. The gateway ignores it while the transport is <c>LDAP</c>.
        /// </para>
        ///  
        /// <para>
        /// Specify CA certificates, not a domain controller's own certificate, unless the domain
        /// controller uses a self-signed certificate. Don't include a private key.
        /// </para>
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 1, Max = 32768)]
        public string LdapsCaCertificateBundle { get; set; }

        /// <summary>
        /// Checks to see if the LdapsCaCertificateBundle property is set.
        /// </summary>
        internal bool IsSetLdapsCaCertificateBundle() => this.LdapsCaCertificateBundle != null;

        /// <summary>
        /// Gets and sets the property Transport. 
        /// <para>
        /// The transport that the gateway uses to communicate with your Active Directory domain
        /// controllers. This parameter has no default, so specify it in every call, including
        /// a call that only replaces the bundle.
        /// </para>
        ///  
        /// <para>
        /// Valid values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>LDAP</c>: The gateway uses LDAP on TCP and UDP port 389.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>LDAPS</c>: The gateway uses LDAP over TLS on TCP port 636 and validates the domain
        /// controller certificate against the CA certificates in the stored bundle and the domain
        /// controller's FQDN. A bundle must be included in the request or already stored on the
        /// gateway.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true)]
        public LdapTransport Transport { get; set; }

        /// <summary>
        /// Checks to see if the Transport property is set.
        /// </summary>
        internal bool IsSetTransport() => this.Transport != null;
    }
}
