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
    /// Amazon Pay configuration output, with the ARN of the secret that holds the authorization
    /// token.
    /// </summary>
    public partial class AmazonPayConfigurationOutput
    {
        /// <summary>
        /// Gets and sets the property AmazonPayRegion. 
        /// <para>
        /// The Amazon Pay region that the merchant's authorization token belongs to.
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>NA</c> - North America.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>EU</c> - Europe.
        /// </para>
        ///  </li> </ul>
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
        /// Gets and sets the property AuthorizationTokenJsonKey. 
        /// <para>
        /// The key in the secret's JSON value that holds the authorization token. Present only
        /// when the secret stores the authorization token under a named key.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 128)]
        public string AuthorizationTokenJsonKey { get; set; }

        /// <summary>
        /// Checks to see if the AuthorizationTokenJsonKey property is set.
        /// </summary>
        internal bool IsSetAuthorizationTokenJsonKey() => this.AuthorizationTokenJsonKey != null;

        /// <summary>
        /// Gets and sets the property AuthorizationTokenSource. 
        /// <para>
        /// Where the authorization token is stored.
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>MANAGED</c> - AgentCore stores the authorization token.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>EXTERNAL</c> - The authorization token is in your own Amazon Web Services Secrets
        /// Manager secret.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public SecretSourceType AuthorizationTokenSource { get; set; }

        /// <summary>
        /// Checks to see if the AuthorizationTokenSource property is set.
        /// </summary>
        internal bool IsSetAuthorizationTokenSource() => this.AuthorizationTokenSource != null;

        /// <summary>
        /// Gets and sets the property Environment. 
        /// <para>
        /// The Amazon Pay environment of the merchant account.
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>LIVE</c> - The Amazon Pay production environment.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>SANDBOX</c> - The Amazon Pay sandbox environment, for testing.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true)]
        public AmazonPayEnvironmentType Environment { get; set; }

        /// <summary>
        /// Checks to see if the Environment property is set.
        /// </summary>
        internal bool IsSetEnvironment() => this.Environment != null;

        /// <summary>
        /// Gets and sets the property MerchantId. 
        /// <para>
        /// The Amazon Pay merchant ID (Seller ID) of the merchant account.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string MerchantId { get; set; }

        /// <summary>
        /// Checks to see if the MerchantId property is set.
        /// </summary>
        internal bool IsSetMerchantId() => this.MerchantId != null;

        /// <summary>
        /// Gets and sets the property StoreId. 
        /// <para>
        /// The Amazon Pay client store ID of the merchant's store.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 128)]
        public string StoreId { get; set; }

        /// <summary>
        /// Checks to see if the StoreId property is set.
        /// </summary>
        internal bool IsSetStoreId() => this.StoreId != null;
    }
}
