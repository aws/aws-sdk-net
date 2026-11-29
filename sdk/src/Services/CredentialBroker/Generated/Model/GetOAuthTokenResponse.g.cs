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

namespace Amazon.CredentialBroker.Model
{
    /// <summary>
    /// This is the response object from the GetOAuthToken operation.
    /// </summary>
    public partial class GetOAuthTokenResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property AccessToken. 
        /// <para>
        /// The access token. Present it to the third-party API as a bearer credential.
        /// </para>
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 1, Max = 131072)]
        public string AccessToken { get; set; }

        /// <summary>
        /// Checks to see if the AccessToken property is set.
        /// </summary>
        internal bool IsSetAccessToken() => this.AccessToken != null;

        /// <summary>
        /// Gets and sets the property ExpiresAt. 
        /// <para>
        /// When the access token expires. Absent when the authorization server does not report
        /// an expiry, in which case the token's lifetime is whatever that server applies.
        /// </para>
        /// </summary>
        public DateTime? ExpiresAt { get; set; }

        /// <summary>
        /// Checks to see if the ExpiresAt property is set.
        /// </summary>
        internal bool IsSetExpiresAt() => this.ExpiresAt.HasValue;

        /// <summary>
        /// Gets and sets the property SessionStatus. 
        /// <para>
        /// Status of the consent session named in the request, so a repeated call can tell whether
        /// the user has finished granting consent.
        /// </para>
        /// </summary>
        public SessionStatus SessionStatus { get; set; }

        /// <summary>
        /// Checks to see if the SessionStatus property is set.
        /// </summary>
        internal bool IsSetSessionStatus() => this.SessionStatus != null;
    }
}
