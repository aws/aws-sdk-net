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

namespace Amazon.BedrockAgentCoreControl.Model
{
    /// <summary>
    /// A credential provider for gateway authentication. This structure contains the configuration
    /// for authenticating with the target endpoint.
    /// </summary>
    public partial class CredentialProvider
    {
        /// <summary>
        /// Gets and sets the property ApiKeyCredentialProvider. 
        /// <para>
        /// The API key credential provider. This provider uses an API key to authenticate with
        /// the target endpoint.
        /// </para>
        /// </summary>
        public ApiKeyCredentialProvider ApiKeyCredentialProvider { get; set; }

        /// <summary>
        /// Checks to see if the ApiKeyCredentialProvider property is set.
        /// </summary>
        internal bool IsSetApiKeyCredentialProvider() => this.ApiKeyCredentialProvider != null;

        /// <summary>
        /// Gets and sets the property IamCredentialProvider. 
        /// <para>
        /// The IAM credential provider. This provider uses IAM authentication with SigV4 signing
        /// to access the target endpoint.
        /// </para>
        /// </summary>
        public IamCredentialProvider IamCredentialProvider { get; set; }

        /// <summary>
        /// Checks to see if the IamCredentialProvider property is set.
        /// </summary>
        internal bool IsSetIamCredentialProvider() => this.IamCredentialProvider != null;

        /// <summary>
        /// Gets and sets the property OauthCredentialProvider. 
        /// <para>
        /// The OAuth credential provider. This provider uses OAuth authentication to access the
        /// target endpoint.
        /// </para>
        /// </summary>
        public OAuthCredentialProvider OauthCredentialProvider { get; set; }

        /// <summary>
        /// Checks to see if the OauthCredentialProvider property is set.
        /// </summary>
        internal bool IsSetOauthCredentialProvider() => this.OauthCredentialProvider != null;

        /// <summary>
        /// Gets and sets the property SvidCredentialProvider. 
        /// <para>
        /// The JSON Web Token SVID (JWT-SVID) credential provider. This provider uses a JWT-SVID
        /// to authenticate with the target endpoint.
        /// </para>
        /// </summary>
        public SvidCredentialProvider SvidCredentialProvider { get; set; }

        /// <summary>
        /// Checks to see if the SvidCredentialProvider property is set.
        /// </summary>
        internal bool IsSetSvidCredentialProvider() => this.SvidCredentialProvider != null;
    }
}
