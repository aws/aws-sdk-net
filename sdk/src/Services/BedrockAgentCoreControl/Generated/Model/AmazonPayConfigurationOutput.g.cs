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
    /// Amazon Pay configuration output with secret ARNs. No SP key pair (service-owned) and
    /// no raw token value.
    /// </summary>
    public partial class AmazonPayConfigurationOutput
    {
        /// <summary>
        /// Gets and sets the property AmazonPayRegion. The Amazon Pay region the merchant's authorization
        /// token belongs to (NA or EU).
        /// </summary>
        public AmazonPayRegionType AmazonPayRegion { get; set; }

        /// <summary>
        /// Checks to see if the AmazonPayRegion property is set.
        /// </summary>
        internal bool IsSetAmazonPayRegion() => this.AmazonPayRegion != null;

        /// <summary>
        /// Gets and sets the property AuthorizationTokenArn. ARN of the secret that holds the
        /// authorization token.
        /// </summary>
        [AWSProperty(Required = true)]
        public Secret AuthorizationTokenArn { get; set; }

        /// <summary>
        /// Checks to see if the AuthorizationTokenArn property is set.
        /// </summary>
        internal bool IsSetAuthorizationTokenArn() => this.AuthorizationTokenArn != null;

        /// <summary>
        /// Gets and sets the property AuthorizationTokenJsonKey. JSON key of the authorization
        /// token inside the secret value, for an EXTERNAL secret.
        /// </summary>
        [AWSProperty(Min = 1, Max = 128)]
        public string AuthorizationTokenJsonKey { get; set; }

        /// <summary>
        /// Checks to see if the AuthorizationTokenJsonKey property is set.
        /// </summary>
        internal bool IsSetAuthorizationTokenJsonKey() => this.AuthorizationTokenJsonKey != null;

        /// <summary>
        /// Gets and sets the property AuthorizationTokenSource. Where the authorization token
        /// is stored: MANAGED by AgentCore or EXTERNAL in your Secrets Manager secret.
        /// </summary>
        public SecretSourceType AuthorizationTokenSource { get; set; }

        /// <summary>
        /// Checks to see if the AuthorizationTokenSource property is set.
        /// </summary>
        internal bool IsSetAuthorizationTokenSource() => this.AuthorizationTokenSource != null;

        /// <summary>
        /// Gets and sets the property Environment. Amazon Pay environment: LIVE or SANDBOX.
        /// </summary>
        [AWSProperty(Required = true)]
        public AmazonPayEnvironmentType Environment { get; set; }

        /// <summary>
        /// Checks to see if the Environment property is set.
        /// </summary>
        internal bool IsSetEnvironment() => this.Environment != null;

        /// <summary>
        /// Gets and sets the property MerchantId. Amazon Pay merchant ID (Seller ID) of the merchant
        /// account.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string MerchantId { get; set; }

        /// <summary>
        /// Checks to see if the MerchantId property is set.
        /// </summary>
        internal bool IsSetMerchantId() => this.MerchantId != null;

        /// <summary>
        /// Gets and sets the property StoreId. Amazon Pay client store ID of the merchant's store.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 128)]
        public string StoreId { get; set; }

        /// <summary>
        /// Checks to see if the StoreId property is set.
        /// </summary>
        internal bool IsSetStoreId() => this.StoreId != null;
    }
}
