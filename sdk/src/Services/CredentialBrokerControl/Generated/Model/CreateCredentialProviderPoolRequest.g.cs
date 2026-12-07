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

namespace Amazon.CredentialBrokerControl.Model
{
    /// <summary>
    /// Container for the parameters to the CreateCredentialProviderPool operation. Creates
    /// a CredentialProviderPool. The customer provides the pool name; the service generates
    /// the pool id and ARN. <para> Creation is asynchronous. The operation returns the pool
    /// with a transitional <c>status</c>, and the pool reaches <c>READY</c> or <c>FAILED</c>
    /// on its own; poll <c>GetCredentialProviderPool</c> to observe the transition. </para>
    /// <para> The encryption configuration you set here governs every credential provider
    /// in the pool: a provider encrypts the credentials it caches under the pool's configuration
    /// unless it overrides that with a customer managed key of its own. A provider that inherits
    /// follows the pool, so setting or changing the pool's key later moves those providers
    /// onto the new key, while a provider that set its own key is unaffected. </para> <para>
    /// <b>Required permissions:</b> this operation needs additional permissions depending
    /// on how you configure the pool. If you associate an IAM Identity Center instance, you
    /// also need <c>sso:CreateApplication</c>, <c>sso:PutApplicationAuthenticationMethod</c>,
    /// <c>sso:PutApplicationGrant</c>, and <c>sso:PutApplicationAssignmentConfiguration</c>.
    /// If you encrypt with a customer managed KMS key, you also need <c>kms:CreateGrant</c>
    /// and <c>kms:DescribeKey</c> on that key. </para>
    /// </summary>
    public partial class CreateCredentialProviderPoolRequest : AmazonCredentialBrokerControlRequest
    {
        /// <summary>
        /// Gets and sets the property ClientToken. 
        /// <para>
        /// SDK auto-populates; enables safe retries.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 128)]
        public string ClientToken { get; set; }

        /// <summary>
        /// Checks to see if the ClientToken property is set.
        /// </summary>
        internal bool IsSetClientToken() => this.ClientToken != null;

        /// <summary>
        /// Gets and sets the property EncryptionConfiguration. 
        /// <para>
        /// How cached tokens are encrypted at rest for the providers in this pool. Omit to encrypt
        /// with a service-owned key. Each provider in the pool uses this configuration unless
        /// it overrides it with a customer managed key of its own.
        /// </para>
        /// </summary>
        public EncryptionConfiguration EncryptionConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the EncryptionConfiguration property is set.
        /// </summary>
        internal bool IsSetEncryptionConfiguration() => this.EncryptionConfiguration != null;

        /// <summary>
        /// Gets and sets the property IdentityCenterConfiguration. 
        /// <para>
        /// Links a credential provider pool to an IAM Identity Center instance, so that providers
        /// in the pool can issue credentials for the identity in the caller's Identity Center
        /// session. A pool can be associated with at most one instance. Associating an instance
        /// creates an Identity Center application that the pool owns; every provider in the pool
        /// reports that same application.
        /// </para>
        /// </summary>
        public IdentityCenterConfiguration IdentityCenterConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the IdentityCenterConfiguration property is set.
        /// </summary>
        internal bool IsSetIdentityCenterConfiguration() => this.IdentityCenterConfiguration != null;

        /// <summary>
        /// Gets and sets the property Name. 
        /// <para>
        /// The name for the credential provider pool. Must be unique among the pools that currently
        /// exist in your account. You can change it later with UpdateCredentialProviderPool.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 128)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property Tags. 
        /// <para>
        /// Tags attached to a resource, as key-value pairs. Keys are unique within a resource
        /// and are case-sensitive. Use tags to categorize resources and to control access with
        /// tag-based IAM policies.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 50)]
        public Dictionary<string, string> Tags { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, string>() : null;

        /// <summary>
        /// Checks to see if the Tags property is set.
        /// </summary>
        internal bool IsSetTags() => this.Tags != null && (this.Tags.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
