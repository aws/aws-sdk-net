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
    /// Contains a workload identity provider's outbound signing material. An outbound signer
    /// is the signing authority a provider uses to issue credentials of one format.
    /// 
    ///  
    /// <para>
    /// This data type is used as a response element in the <a href="https://docs.aws.amazon.com/IAM/latest/APIReference/API_CreateWorkloadIdentityProvider.html">CreateWorkloadIdentityProvider</a>
    /// and <a href="https://docs.aws.amazon.com/IAM/latest/APIReference/API_GetWorkloadIdentityProvider.html">GetWorkloadIdentityProvider</a>
    /// operations. None of the outbound signer operations returns it.
    /// </para>
    ///  
    /// <para>
    /// The two format members are named <c>X509</c> and <c>Jwt</c>, after the credential
    /// the signers under them issue, and they are spelled the way the <c>SignerType</c> enumeration
    /// spells them. A format with no signer reports an empty list, a format in the middle
    /// of a rotation reports both entries, and retired entries are omitted. There is one
    /// <c>OidcIssuerUri</c> and one <c>BundleEndpointUrl</c> per provider, covering every
    /// signer reported here.
    /// </para>
    /// </summary>
    public partial class WorkloadIdentityOutboundSigners
    {
        /// <summary>
        /// Gets and sets the property BundleEndpointUrl. 
        /// <para>
        /// The SPIFFE trust bundle endpoint for the provider's trust domain.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 255)]
        public string BundleEndpointUrl { get; set; }

        /// <summary>
        /// Checks to see if the BundleEndpointUrl property is set.
        /// </summary>
        internal bool IsSetBundleEndpointUrl() => this.BundleEndpointUrl != null;

        /// <summary>
        /// Gets and sets the property Jwt. 
        /// <para>
        /// The provider's JSON Web Token (JWT) outbound signers, one for each supported signing
        /// algorithm, created with the provider.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 10)]
        public List<WorkloadIdentityJwtOutboundSignerDetail> Jwt { get; set; } = AWSConfigs.InitializeCollections ? new List<WorkloadIdentityJwtOutboundSignerDetail>() : null;

        /// <summary>
        /// Checks to see if the Jwt property is set.
        /// </summary>
        internal bool IsSetJwt() => this.Jwt != null && (this.Jwt.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property OidcIssuerUri. 
        /// <para>
        /// The issuer URI of the provider. It matches the <c>iss</c> claim of the JWT SPIFFE
        /// Verifiable Identity Document (SVID) credentials that the provider issues, and it is
        /// the OpenID Connect (OIDC) discovery root for the provider's JSON Web Key Set (JWKS).
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 255)]
        public string OidcIssuerUri { get; set; }

        /// <summary>
        /// Checks to see if the OidcIssuerUri property is set.
        /// </summary>
        internal bool IsSetOidcIssuerUri() => this.OidcIssuerUri != null;

        /// <summary>
        /// Gets and sets the property X509. 
        /// <para>
        /// The provider's X.509 outbound signers. The list is empty until a certificate authority
        /// is attached.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 10)]
        public List<WorkloadIdentityX509OutboundSignerDetail> X509 { get; set; } = AWSConfigs.InitializeCollections ? new List<WorkloadIdentityX509OutboundSignerDetail>() : null;

        /// <summary>
        /// Checks to see if the X509 property is set.
        /// </summary>
        internal bool IsSetX509() => this.X509 != null && (this.X509.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
