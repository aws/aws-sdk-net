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
    /// This is the response object from the CreateCredentialProvider operation.
    /// </summary>
    public partial class CreateCredentialProviderResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property CreatedAt. 
        /// <para>
        /// When the credential provider was created.
        /// </para>
        /// </summary>
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Checks to see if the CreatedAt property is set.
        /// </summary>
        internal bool IsSetCreatedAt() => this.CreatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property CredentialProviderArn. 
        /// <para>
        /// Amazon Resource Name of a credential provider. Service-generated and stable for the
        /// life of the provider. The ARN embeds the parent pool, so it identifies the provider
        /// on its own without a separate pool identifier. Use it in IAM policies and anywhere
        /// an operation accepts a credential provider identifier.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string CredentialProviderArn { get; set; }

        /// <summary>
        /// Checks to see if the CredentialProviderArn property is set.
        /// </summary>
        internal bool IsSetCredentialProviderArn() => this.CredentialProviderArn != null;

        /// <summary>
        /// Gets and sets the property CredentialProviderId. 
        /// <para>
        /// Service-generated identifier of a credential provider. Opaque and stable for the life
        /// of the provider, and unique within its parent pool. Accepted anywhere an operation
        /// takes a provider identifier, in place of the provider's ARN.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string CredentialProviderId { get; set; }

        /// <summary>
        /// Checks to see if the CredentialProviderId property is set.
        /// </summary>
        internal bool IsSetCredentialProviderId() => this.CredentialProviderId != null;

        /// <summary>
        /// Gets and sets the property CredentialProviderPoolId. 
        /// <para>
        /// Service-generated identifier of a credential provider pool. Opaque and stable for
        /// the life of the pool. Accepted anywhere an operation takes a pool identifier, in place
        /// of the pool's ARN.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string CredentialProviderPoolId { get; set; }

        /// <summary>
        /// Checks to see if the CredentialProviderPoolId property is set.
        /// </summary>
        internal bool IsSetCredentialProviderPoolId() => this.CredentialProviderPoolId != null;

        /// <summary>
        /// Gets and sets the property Name. 
        /// <para>
        /// The name of a credential provider. Must be unique among the providers that currently
        /// exist in the same pool, and can be changed after creation with UpdateCredentialProvider.
        /// A deleted provider's name becomes available for reuse.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 128)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property ProviderConfiguration. 
        /// <para>
        /// Type-specific resolved configuration with redacted secrets.
        /// </para>
        /// </summary>
        public CredentialProviderConfigurationOutput ProviderConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the ProviderConfiguration property is set.
        /// </summary>
        internal bool IsSetProviderConfiguration() => this.ProviderConfiguration != null;

        /// <summary>
        /// Gets and sets the property ProviderType. 
        /// <para>
        /// The kind of credential a provider obtains and the configuration it requires. Fixed
        /// when the provider is created and cannot be changed by a later update. New values may
        /// be added over time.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public ProviderType ProviderType { get; set; }

        /// <summary>
        /// Checks to see if the ProviderType property is set.
        /// </summary>
        internal bool IsSetProviderType() => this.ProviderType != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// Lifecycle status of a credential provider. Create, update, and delete are asynchronous:
        /// the operation returns immediately with a transitional status, and the provider reaches
        /// <c>READY</c> or <c>FAILED</c> on its own. Poll <c>GetCredentialProvider</c> to observe
        /// the transition. New values may be added over time, so treat an unrecognized value
        /// as "still settling" rather than an error.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public ProviderStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property StatusReason. 
        /// <para>
        /// Explains why a resource is in a non-terminal status (e.g., FAILED, DELETING).
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 1024)]
        public string StatusReason { get; set; }

        /// <summary>
        /// Checks to see if the StatusReason property is set.
        /// </summary>
        internal bool IsSetStatusReason() => this.StatusReason != null;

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

        /// <summary>
        /// Gets and sets the property UpdatedAt. 
        /// <para>
        /// When the credential provider was last modified. Equal to <c>createdAt</c> until the
        /// first successful update.
        /// </para>
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Checks to see if the UpdatedAt property is set.
        /// </summary>
        internal bool IsSetUpdatedAt() => this.UpdatedAt.HasValue;
    }
}
