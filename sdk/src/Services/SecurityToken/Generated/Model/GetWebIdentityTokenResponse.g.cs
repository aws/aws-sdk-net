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
    /// This is the response object from the GetWebIdentityToken operation.
    /// </summary>
    public partial class GetWebIdentityTokenResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property Expiration. 
        /// <para>
        /// The date and time when the web identity token expires, in UTC. The expiration is determined
        /// by adding the <c>DurationSeconds</c> value to the time the token was issued. After
        /// this time, the token should no longer be considered valid.
        /// </para>
        /// </summary>
        public DateTime? Expiration { get; set; }

        /// <summary>
        /// Checks to see if the Expiration property is set.
        /// </summary>
        internal bool IsSetExpiration() => this.Expiration.HasValue;

        /// <summary>
        /// Gets and sets the property WebIdentityToken. 
        /// <para>
        /// A signed JSON Web Token (JWT) that represents the caller's Amazon Web Services identity
        /// or, if you set <c>SubjectMode</c> to <c>OriginIdentity</c>, the human user or workload
        /// on whose behalf the calling session acts. The token contains standard JWT claims such
        /// as subject, audience, expiration time, and additional identity attributes added by
        /// STS as custom claims. These can include the <c>principal_id</c> claim, which contains
        /// the ARN of the principal that requested the token, whichever subject mode you use.
        /// You can also add your own custom claims to the token by passing tags as request parameters
        /// to the <c>GetWebIdentityToken</c> API. The token is signed using the specified signing
        /// algorithm and can be verified using the verification keys available at the issuer's
        /// JWKS endpoint.
        /// </para>
        ///  
        /// <para>
        /// If you set <c>TokenType</c> to <c>JWT_SVID</c>, the token is a SPIFFE JWT-SVID instead.
        /// A JWT-SVID contains only the <c>sub</c> (the SPIFFE ID of the workload), <c>aud</c>,
        /// <c>iss</c>, <c>iat</c>, <c>exp</c>, and <c>jti</c> claims. You can verify it through
        /// OIDC discovery from its <c>iss</c> claim, or with the trust bundle that <c>GetTrustBundles</c>
        /// returns.
        /// </para>
        /// </summary>
        [AWSProperty(Sensitive = true)]
        public string WebIdentityToken { get; set; }

        /// <summary>
        /// Checks to see if the WebIdentityToken property is set.
        /// </summary>
        internal bool IsSetWebIdentityToken() => this.WebIdentityToken != null;
    }
}
