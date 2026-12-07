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
    /// Encryption with a KMS key that you own and manage, rather than one owned by the service.
    /// </summary>
    public partial class CustomerManagedEncryption
    {
        /// <summary>
        /// Gets and sets the property KmsKeyIdentifier. 
        /// <para>
        /// Identifier of the customer-managed KMS key used to encrypt cached tokens. Accepts
        /// a key ARN (<c>...:key/&lt;id&gt;</c>), an alias ARN (<c>...:alias/&lt;name&gt;</c>),
        /// or a bare alias name (<c>alias/&lt;name&gt;</c>). Any alias is dereferenced to its
        /// underlying key ARN via <c>kms:DescribeKey</c> at create/update time, and only the
        /// resolved key ARN is persisted and returned, a KMS alias is a mutable pointer, so pinning
        /// the key ARN keeps the configuration stable. A bare alias name resolves in the caller's
        /// own account and Region; to reference a key in a different account (cross-account),
        /// supply a full key ARN or alias ARN so the account is explicit.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 2048)]
        public string KmsKeyIdentifier { get; set; }

        /// <summary>
        /// Checks to see if the KmsKeyIdentifier property is set.
        /// </summary>
        internal bool IsSetKmsKeyIdentifier() => this.KmsKeyIdentifier != null;
    }
}
