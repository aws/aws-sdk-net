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
    /// Container for the parameters to the UpdateProviderTenant operation. Updates a provider
    /// tenant. Use this operation to change the key that Security Hub uses to encrypt your
    /// tenant data, or to try again after the tenant status is <c>PROVIDER_PROVISIONING_FAILED</c>.
    /// You can't change the tenant data. <para> Only the Security Hub delegated administrator
    /// account can call this operation. You can update a tenant only if its status is <c>PROVIDER_PROVISIONING_COMPLETED</c>
    /// or <c>PROVIDER_PROVISIONING_FAILED</c>. For more information, see <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/securityhub-v2-extended-plan-deployment-key-policy.html">Encryption
    /// at rest for Extended plan tenant data</a> in the <i>Security Hub User Guide</i>. </para>
    /// <para> If the customer managed key that currently encrypts the tenant data is disabled,
    /// scheduled for deletion, or deleted, this operation returns a <c>ConflictException</c>.
    /// For how to restore access, see <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/securityhub-v2-extended-plan-deployment-key-policy.html#securityhub-v2-extended-plan-deployment-key-policy-availability">Key
    /// availability</a> in the <i>Security Hub User Guide</i>. </para>
    /// </summary>
    public partial class UpdateProviderTenantRequest : AmazonSecurityHubRequest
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
        /// The type of key that Security Hub uses to encrypt the tenant data. To change to an
        /// Amazon Web Services owned key, specify <c>AWS_OWNED_KEY</c> and don't specify <c>KmsEncryptionKeyId</c>.
        /// To change to a customer managed key, specify <c>CUSTOMER_MANAGED_KEY</c> and <c>KmsEncryptionKeyId</c>.
        /// If you specify neither this parameter nor <c>KmsEncryptionKeyId</c>, the encryption
        /// settings don't change.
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
        /// key usage <c>ENCRYPT_DECRYPT</c>. To change from an Amazon Web Services owned key
        /// to a customer managed key, you must also set <c>EncryptionKeyType</c> to <c>CUSTOMER_MANAGED_KEY</c>.
        /// If you specify neither this parameter nor <c>EncryptionKeyType</c>, the encryption
        /// settings don't change.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 2048)]
        public string KmsEncryptionKeyId { get; set; }

        /// <summary>
        /// Checks to see if the KmsEncryptionKeyId property is set.
        /// </summary>
        internal bool IsSetKmsEncryptionKeyId() => this.KmsEncryptionKeyId != null;

        /// <summary>
        /// Gets and sets the property TenantId. 
        /// <para>
        /// The identifier of the provider tenant to update.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string TenantId { get; set; }

        /// <summary>
        /// Checks to see if the TenantId property is set.
        /// </summary>
        internal bool IsSetTenantId() => this.TenantId != null;
    }
}
