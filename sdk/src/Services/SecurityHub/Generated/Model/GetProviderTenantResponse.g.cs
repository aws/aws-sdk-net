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
    /// This is the response object from the GetProviderTenant operation.
    /// </summary>
    public partial class GetProviderTenantResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property CreatedAt. 
        /// <para>
        /// The date and time when the tenant was created.
        /// </para>
        ///  
        /// <para>
        /// For more information about the validation and formatting of timestamp fields in Security
        /// Hub, see <a href="https://docs.aws.amazon.com/securityhub/1.0/APIReference/Welcome.html#timestamps">Timestamps</a>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Checks to see if the CreatedAt property is set.
        /// </summary>
        internal bool IsSetCreatedAt() => this.CreatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property EncryptionKeyType. 
        /// <para>
        /// The type of key that Security Hub uses to encrypt the tenant data.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public EncryptionKeyType EncryptionKeyType { get; set; }

        /// <summary>
        /// Checks to see if the EncryptionKeyType property is set.
        /// </summary>
        internal bool IsSetEncryptionKeyType() => this.EncryptionKeyType != null;

        /// <summary>
        /// Gets and sets the property KmsEncryptionKeyArn. 
        /// <para>
        /// The ARN of the customer managed key that encrypts your tenant data. The response includes
        /// this parameter only if <c>EncryptionKeyType</c> is <c>CUSTOMER_MANAGED_KEY</c> and
        /// you call the operation from the delegated administrator account. The response to the
        /// provider doesn't include this parameter.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 20, Max = 2048)]
        public string KmsEncryptionKeyArn { get; set; }

        /// <summary>
        /// Checks to see if the KmsEncryptionKeyArn property is set.
        /// </summary>
        internal bool IsSetKmsEncryptionKeyArn() => this.KmsEncryptionKeyArn != null;

        /// <summary>
        /// Gets and sets the property ProductId. 
        /// <para>
        /// The identifier of the Extended plan product that the tenant is for.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 255)]
        public string ProductId { get; set; }

        /// <summary>
        /// Checks to see if the ProductId property is set.
        /// </summary>
        internal bool IsSetProductId() => this.ProductId != null;

        /// <summary>
        /// Gets and sets the property TenantArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the provider tenant.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 20, Max = 2048)]
        public string TenantArn { get; set; }

        /// <summary>
        /// Checks to see if the TenantArn property is set.
        /// </summary>
        internal bool IsSetTenantArn() => this.TenantArn != null;

        /// <summary>
        /// Gets and sets the property TenantData. 
        /// <para>
        /// The tenant data, as a list of key-value pairs. The provider uses this information
        /// to provision your tenant.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 0, Max = 20)]
        public List<TenantDataItem> TenantData { get; set; } = AWSConfigs.InitializeCollections ? new List<TenantDataItem>() : null;

        /// <summary>
        /// Checks to see if the TenantData property is set.
        /// </summary>
        internal bool IsSetTenantData() => this.TenantData != null && (this.TenantData.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property TenantId. 
        /// <para>
        /// The unique identifier of the provider tenant.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string TenantId { get; set; }

        /// <summary>
        /// Checks to see if the TenantId property is set.
        /// </summary>
        internal bool IsSetTenantId() => this.TenantId != null;

        /// <summary>
        /// Gets and sets the property TenantStatus. 
        /// <para>
        /// The status of the tenant. For the meaning of each status, see <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/securityhub-v2-extended-plan-deployment-monitor.html#securityhub-v2-extended-plan-deployment-tenant-status">Tenant
        /// statuses</a> in the <i>Security Hub User Guide</i>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public TenantStatus TenantStatus { get; set; }

        /// <summary>
        /// Checks to see if the TenantStatus property is set.
        /// </summary>
        internal bool IsSetTenantStatus() => this.TenantStatus != null;

        /// <summary>
        /// Gets and sets the property TenantStatusReason. 
        /// <para>
        /// Describes why the tenant is in a failed status. This parameter is present when <c>TenantStatus</c>
        /// is <c>PROVIDER_PROVISIONING_FAILED</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 1024)]
        public string TenantStatusReason { get; set; }

        /// <summary>
        /// Checks to see if the TenantStatusReason property is set.
        /// </summary>
        internal bool IsSetTenantStatusReason() => this.TenantStatusReason != null;

        /// <summary>
        /// Gets and sets the property UpdatedAt. 
        /// <para>
        /// The date and time when the tenant was last updated.
        /// </para>
        ///  
        /// <para>
        /// For more information about the validation and formatting of timestamp fields in Security
        /// Hub, see <a href="https://docs.aws.amazon.com/securityhub/1.0/APIReference/Welcome.html#timestamps">Timestamps</a>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Checks to see if the UpdatedAt property is set.
        /// </summary>
        internal bool IsSetUpdatedAt() => this.UpdatedAt.HasValue;
    }
}
