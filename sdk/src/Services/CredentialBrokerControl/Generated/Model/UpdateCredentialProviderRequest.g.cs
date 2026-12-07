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
    /// Container for the parameters to the UpdateCredentialProvider operation. Updates a
    /// CredentialProvider asynchronously. Supply only the fields to change; omitted fields
    /// are left unchanged (partial update). The configuration member you set must match the
    /// provider's existing type — an update cannot change the provider type. <para> The operation
    /// is idempotent. It returns the provider with a transitional <c>status</c>; poll <c>GetCredentialProvider</c>
    /// to observe the transition. </para> <para> <b>Required permissions:</b> in addition
    /// to permission for this operation, the service performs these actions on your behalf,
    /// each only when the request calls for it: <c>secretsmanager:GetSecretValue</c> and
    /// <c>secretsmanager:DescribeSecret</c> when the provider references a secret you own;
    /// <c>secretsmanager:CreateSecret</c> and <c>secretsmanager:PutSecretValue</c> when you
    /// supply the credential value instead, so that the service stores it in a secret it
    /// creates or updates; <c>secretsmanager:DeleteSecret</c> when an update leaves a service-created
    /// secret no longer needed; and <c>kms:CreateGrant</c>, <c>kms:DescribeKey</c>, <c>kms:GenerateDataKeyWithoutPlaintext</c>,
    /// <c>kms:ReEncryptFrom</c>, <c>kms:ReEncryptTo</c>, <c>kms:Encrypt</c>, and <c>kms:Decrypt</c>
    /// when a customer managed KMS key is in use. </para>
    /// </summary>
    public partial class UpdateCredentialProviderRequest : AmazonCredentialBrokerControlRequest
    {
        /// <summary>
        /// Gets and sets the property CredentialProviderIdentifier. 
        /// <para>
        /// Identifies a credential provider. Accepts either the provider's ARN or its service-generated
        /// ID; both refer to the same provider.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 256)]
        public string CredentialProviderIdentifier { get; set; }

        /// <summary>
        /// Checks to see if the CredentialProviderIdentifier property is set.
        /// </summary>
        internal bool IsSetCredentialProviderIdentifier() => this.CredentialProviderIdentifier != null;

        /// <summary>
        /// Gets and sets the property CredentialProviderPoolIdentifier. 
        /// <para>
        /// Identifies a credential provider pool. Accepts either the pool's ARN or its service-generated
        /// ID; both refer to the same pool.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 256)]
        public string CredentialProviderPoolIdentifier { get; set; }

        /// <summary>
        /// Checks to see if the CredentialProviderPoolIdentifier property is set.
        /// </summary>
        internal bool IsSetCredentialProviderPoolIdentifier() => this.CredentialProviderPoolIdentifier != null;

        /// <summary>
        /// Gets and sets the property Name. 
        /// <para>
        /// Rename the provider. If provided, MUST be unique within the pool; omitting leaves
        /// the name unchanged.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 128)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property ProviderConfigurationInput. 
        /// <para>
        /// Type-specific fields to update. Omit to change only the name; within that member,
        /// omit any field to leave it unchanged. The member must match the provider's existing
        /// type.
        /// </para>
        /// </summary>
        public CredentialProviderConfigurationInput ProviderConfigurationInput { get; set; }

        /// <summary>
        /// Checks to see if the ProviderConfigurationInput property is set.
        /// </summary>
        internal bool IsSetProviderConfigurationInput() => this.ProviderConfigurationInput != null;
    }
}
