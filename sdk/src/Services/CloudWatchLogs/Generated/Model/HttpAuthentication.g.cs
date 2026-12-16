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

namespace Amazon.CloudWatchLogs.Model
{
    /// <summary>
    /// The credential that CloudWatch Logs sends to an OTLP endpoint. Specify exactly one
    /// of <c>apiKey</c>, <c>bearerToken</c>, and <c>httpBasic</c>.
    /// 
    ///  
    /// <para>
    /// Each method references a secret in Secrets Manager in the same account and Region
    /// as the subscription filter. The entire secret string is sent as the credential, so
    /// store it as plain text, not as a JSON key-value pair.
    /// </para>
    ///  
    /// <para>
    /// You must have <c>secretsmanager:GetSecretValue</c> permission on the secret and <c>kms:Decrypt</c>
    /// permission on its key. The secret's resource policy must allow the <c>logs.amazonaws.com</c>
    /// service principal to call <c>secretsmanager:GetSecretValue</c>. The key policy of
    /// the customer managed KMS key that encrypts the secret must allow the same principal
    /// to call <c>kms:Decrypt</c>. You can't use the Amazon Web Services managed key <c>aws/secretsmanager</c>.
    /// When you update the secret value, CloudWatch Logs uses the new value without any change
    /// to the subscription filter.
    /// </para>
    /// </summary>
    public partial class HttpAuthentication
    {
        /// <summary>
        /// Gets and sets the property ApiKey. 
        /// <para>
        /// Sends the secret value in a header that you name.
        /// </para>
        /// </summary>
        public ApiKeyAuthentication ApiKey { get; set; }

        /// <summary>
        /// Checks to see if the ApiKey property is set.
        /// </summary>
        internal bool IsSetApiKey() => this.ApiKey != null;

        /// <summary>
        /// Gets and sets the property BearerToken. 
        /// <para>
        /// Sends the secret value as a bearer token in the <c>Authorization</c> header.
        /// </para>
        /// </summary>
        public BearerTokenAuthentication BearerToken { get; set; }

        /// <summary>
        /// Checks to see if the BearerToken property is set.
        /// </summary>
        internal bool IsSetBearerToken() => this.BearerToken != null;

        /// <summary>
        /// Gets and sets the property HttpBasic. 
        /// <para>
        /// Sends HTTP Basic authentication, with a user name that you specify and the secret
        /// value as the password.
        /// </para>
        /// </summary>
        public HttpBasicAuthentication HttpBasic { get; set; }

        /// <summary>
        /// Checks to see if the HttpBasic property is set.
        /// </summary>
        internal bool IsSetHttpBasic() => this.HttpBasic != null;
    }
}
