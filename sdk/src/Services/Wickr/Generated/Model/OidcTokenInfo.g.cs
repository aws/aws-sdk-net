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

namespace Amazon.Wickr.Model
{
    /// <summary>
    /// Deprecated. This shape is retained only for backward compatibility. Do not use <c>GetOidcInfo</c>
    /// for OIDC token exchange. Contains OAuth token information returned from the identity
    /// provider, including access tokens, ID tokens, and PKCE parameters used for secure
    /// authentication.
    /// </summary>
    [Obsolete("Do not use GetOidcInfo for OIDC token exchange. This shape is retained only for backward compatibility.")]
    public partial class OidcTokenInfo
    {
        /// <summary>
        /// Gets and sets the property AccessToken. 
        /// <para>
        /// Deprecated as part of <c>OidcTokenInfo</c>, which is retained only for backward compatibility.
        /// Do not use <c>GetOidcInfo</c> for OIDC token exchange. The OAuth access token that
        /// can be used to access protected resources on behalf of the authenticated user.
        /// </para>
        /// </summary>
        public string AccessToken { get; set; }

        /// <summary>
        /// Checks to see if the AccessToken property is set.
        /// </summary>
        internal bool IsSetAccessToken() => this.AccessToken != null;

        /// <summary>
        /// Gets and sets the property CodeChallenge. 
        /// <para>
        /// Deprecated as part of <c>OidcTokenInfo</c>, which is retained only for backward compatibility.
        /// Do not use <c>GetOidcInfo</c> for OIDC token exchange. The PKCE code challenge, a
        /// transformed version of the code verifier sent during the authorization request for
        /// verification.
        /// </para>
        /// </summary>
        public string CodeChallenge { get; set; }

        /// <summary>
        /// Checks to see if the CodeChallenge property is set.
        /// </summary>
        internal bool IsSetCodeChallenge() => this.CodeChallenge != null;

        /// <summary>
        /// Gets and sets the property CodeVerifier. 
        /// <para>
        /// Deprecated as part of <c>OidcTokenInfo</c>, which is retained only for backward compatibility.
        /// Do not use <c>GetOidcInfo</c> for OIDC token exchange. The PKCE (Proof Key for Code
        /// Exchange) code verifier, a cryptographically random string used to enhance security
        /// in the OAuth flow.
        /// </para>
        /// </summary>
        public string CodeVerifier { get; set; }

        /// <summary>
        /// Checks to see if the CodeVerifier property is set.
        /// </summary>
        internal bool IsSetCodeVerifier() => this.CodeVerifier != null;

        /// <summary>
        /// Gets and sets the property ExpiresIn. 
        /// <para>
        /// Deprecated as part of <c>OidcTokenInfo</c>, which is retained only for backward compatibility.
        /// Do not use <c>GetOidcInfo</c> for OIDC token exchange. The lifetime of the access
        /// token in seconds, indicating when the token will expire and need to be refreshed.
        /// </para>
        /// </summary>
        public long? ExpiresIn { get; set; }

        /// <summary>
        /// Checks to see if the ExpiresIn property is set.
        /// </summary>
        internal bool IsSetExpiresIn() => this.ExpiresIn.HasValue;

        /// <summary>
        /// Gets and sets the property IdToken. 
        /// <para>
        /// Deprecated as part of <c>OidcTokenInfo</c>, which is retained only for backward compatibility.
        /// Do not use <c>GetOidcInfo</c> for OIDC token exchange. The OpenID Connect ID token
        /// containing user identity information and authentication context as a signed JWT.
        /// </para>
        /// </summary>
        public string IdToken { get; set; }

        /// <summary>
        /// Checks to see if the IdToken property is set.
        /// </summary>
        internal bool IsSetIdToken() => this.IdToken != null;

        /// <summary>
        /// Gets and sets the property RefreshToken. 
        /// <para>
        /// Deprecated as part of <c>OidcTokenInfo</c>, which is retained only for backward compatibility.
        /// Do not use <c>GetOidcInfo</c> for OIDC token exchange. The OAuth refresh token that
        /// can be used to obtain new access tokens without requiring the user to re-authenticate.
        /// </para>
        /// </summary>
        public string RefreshToken { get; set; }

        /// <summary>
        /// Checks to see if the RefreshToken property is set.
        /// </summary>
        internal bool IsSetRefreshToken() => this.RefreshToken != null;

        /// <summary>
        /// Gets and sets the property TokenType. 
        /// <para>
        /// Deprecated as part of <c>OidcTokenInfo</c>, which is retained only for backward compatibility.
        /// Do not use <c>GetOidcInfo</c> for OIDC token exchange. The type of access token issued,
        /// typically 'Bearer', which indicates how the token should be used in API requests.
        /// </para>
        /// </summary>
        public string TokenType { get; set; }

        /// <summary>
        /// Checks to see if the TokenType property is set.
        /// </summary>
        internal bool IsSetTokenType() => this.TokenType != null;
    }
}
