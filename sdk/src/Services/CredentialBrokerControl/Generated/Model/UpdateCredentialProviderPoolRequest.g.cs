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
    /// Container for the parameters to the UpdateCredentialProviderPool operation. Updates
    /// a CredentialProviderPool. Partial update, only provided fields are modified; omitted
    /// fields are left unchanged. <para> The update is applied asynchronously and the operation
    /// is idempotent. The operation returns the pool with a transitional <c>status</c>; poll
    /// <c>GetCredentialProviderPool</c> to observe the transition. </para> <para> <b>Required
    /// permissions:</b> in addition to permission for this operation, the service performs
    /// these actions on your behalf, each only when the request calls for it: <c>sso:CreateApplication</c>,
    /// <c>sso:PutApplicationAuthenticationMethod</c>, <c>sso:PutApplicationGrant</c>, and
    /// <c>sso:PutApplicationAssignmentConfiguration</c> when the request associates an IAM
    /// Identity Center instance; <c>sso:DeleteApplication</c> when it disassociates one;
    /// and <c>kms:CreateGrant</c>, <c>kms:DescribeKey</c>, <c>kms:GenerateDataKeyWithoutPlaintext</c>,
    /// <c>kms:ReEncryptFrom</c>, <c>kms:ReEncryptTo</c>, <c>kms:Encrypt</c>, and <c>kms:Decrypt</c>
    /// when it sets or changes a customer managed KMS key, which re-encrypts the pool's stored
    /// credentials under that key. </para>
    /// </summary>
    public partial class UpdateCredentialProviderPoolRequest : AmazonCredentialBrokerControlRequest
    {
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
        /// Gets and sets the property EncryptionConfiguration. 
        /// <para>
        /// Changes how cached tokens are encrypted at rest for the providers in this pool. Use
        /// it to move between a customer managed key and a service-owned key, or to point at
        /// a different customer managed key. Omit to leave the current configuration unchanged.
        /// Providers that override the pool with a key of their own are unaffected.
        /// </para>
        /// </summary>
        public EncryptionConfiguration EncryptionConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the EncryptionConfiguration property is set.
        /// </summary>
        internal bool IsSetEncryptionConfiguration() => this.EncryptionConfiguration != null;

        /// <summary>
        /// Gets and sets the property IdentityCenterUpdate. 
        /// <para>
        /// Identity Center update action. Omit to preserve existing binding.
        /// </para>
        /// </summary>
        public IdentityCenterUpdate IdentityCenterUpdate { get; set; }

        /// <summary>
        /// Checks to see if the IdentityCenterUpdate property is set.
        /// </summary>
        internal bool IsSetIdentityCenterUpdate() => this.IdentityCenterUpdate != null;

        /// <summary>
        /// Gets and sets the property Name. 
        /// <para>
        /// Rename the pool. If provided, MUST be unique within the account; omitting leaves the
        /// name unchanged.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 128)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;
    }
}
