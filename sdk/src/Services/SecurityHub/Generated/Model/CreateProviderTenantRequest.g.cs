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

namespace Amazon.SecurityHub.Model
{
    /// <summary>
    /// Container for the parameters to the CreateProviderTenant operation. Creates a provider
    /// tenant for an Extended plan product. A provider tenant registers your organization
    /// with the provider of the product. Security Hub sends the tenant data to the provider,
    /// and the provider provisions your tenant. <para> Only the Security Hub delegated administrator
    /// account can call this operation. Your organization can have only one tenant for each
    /// product. For more information, see <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/securityhub-v2-extended-plan-deployment.html">Deploying
    /// Extended plan products with auto deployment</a> in the <i>Security Hub User Guide</i>.
    /// </para>
    /// </summary>
    public partial class CreateProviderTenantRequest : AmazonSecurityHubRequest
    {
        /// <summary>
        /// Gets and sets the property ClientToken. 
        /// <para>
        /// A unique, case-sensitive identifier that you provide to make sure that the operation
        /// completes no more than one time. If this token matches a previous request, Security
        /// Hub returns the result of the first request and doesn't perform the operation again.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 63)]
        public string ClientToken { get; set; }

        /// <summary>
        /// Checks to see if the ClientToken property is set.
        /// </summary>
        internal bool IsSetClientToken() => this.ClientToken != null;

        /// <summary>
        /// Gets and sets the property EncryptionKeyType. 
        /// <para>
        /// The type of key that Security Hub uses to encrypt the tenant data. If you specify
        /// <c>CUSTOMER_MANAGED_KEY</c>, you must also specify <c>KmsEncryptionKeyId</c>. If you
        /// specify <c>AWS_OWNED_KEY</c>, don't specify <c>KmsEncryptionKeyId</c>.
        /// </para>
        ///  
        /// <para>
        /// If you don't specify this parameter and you specify <c>KmsEncryptionKeyId</c>, Security
        /// Hub uses <c>CUSTOMER_MANAGED_KEY</c>. If you specify neither parameter, Security Hub
        /// uses <c>AWS_OWNED_KEY</c>.
        /// </para>
        /// </summary>
        public EncryptionKeyType EncryptionKeyType { get; set; }

        /// <summary>
        /// Checks to see if the EncryptionKeyType property is set.
        /// </summary>
        internal bool IsSetEncryptionKeyType() => this.EncryptionKeyType != null;

        /// <summary>
        /// Gets and sets the property KmsEncryptionKeyId. 
        /// <para>
        /// The customer managed key in Key Management Service (KMS) that Security Hub uses to
        /// encrypt the tenant data. Specify one of the following:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// The key ID, for example <c>1234abcd-12ab-34cd-56ef-1234567890ab</c> 
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The key ARN, for example <c>arn:aws:kms:aa-example-1:111122223333:key/1234abcd-12ab-34cd-56ef-1234567890ab</c>
        /// 
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The alias name, for example <c>alias/ExampleAlias</c> 
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The alias ARN, for example <c>arn:aws:kms:aa-example-1:111122223333:alias/ExampleAlias</c>
        /// 
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// The key must be in the same Amazon Web Services Region where you call the operation.
        /// It must be an enabled symmetric encryption key (<c>SYMMETRIC_DEFAULT</c>) with the
        /// key usage <c>ENCRYPT_DECRYPT</c>. If you specify this parameter, you must also specify
        /// <c>TenantData</c>. For more information, see <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/securityhub-v2-extended-plan-deployment-key-policy.html#securityhub-v2-extended-plan-deployment-key-policy-requirements">Key
        /// requirements</a> in the <i>Security Hub User Guide</i>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 2048)]
        public string KmsEncryptionKeyId { get; set; }

        /// <summary>
        /// Checks to see if the KmsEncryptionKeyId property is set.
        /// </summary>
        internal bool IsSetKmsEncryptionKeyId() => this.KmsEncryptionKeyId != null;

        /// <summary>
        /// Gets and sets the property ProductId. 
        /// <para>
        /// The identifier of the Extended plan product. Your account must be subscribed to the
        /// product.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 255)]
        public string ProductId { get; set; }

        /// <summary>
        /// Checks to see if the ProductId property is set.
        /// </summary>
        internal bool IsSetProductId() => this.ProductId != null;

        /// <summary>
        /// Gets and sets the property Tags. 
        /// <para>
        /// The tags to add to the provider tenant.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 50)]
        public Dictionary<string, string> Tags { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, string>() : null;

        /// <summary>
        /// Checks to see if the Tags property is set.
        /// </summary>
        internal bool IsSetTags() => this.Tags != null && (this.Tags.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property TenantData. 
        /// <para>
        /// The provider sign-up information, as a list of key-value pairs. The product sets the
        /// keys that it requires and the format of each value. You can specify up to 20 items.
        /// You can't change the tenant data after you create the tenant. For the keys that each
        /// product requires, see <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/securityhub-v2-extended-plan-deployment-setup.html#securityhub-v2-extended-plan-deployment-prereqs-provider-keys">Tenant
        /// data and deployment parameters</a> in the <i>Security Hub User Guide</i>.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 20)]
        public List<TenantDataItem> TenantData { get; set; } = AWSConfigs.InitializeCollections ? new List<TenantDataItem>() : null;

        /// <summary>
        /// Checks to see if the TenantData property is set.
        /// </summary>
        internal bool IsSetTenantData() => this.TenantData != null && (this.TenantData.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
