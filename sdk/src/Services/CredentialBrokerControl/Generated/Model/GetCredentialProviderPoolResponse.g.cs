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
    /// This is the response object from the GetCredentialProviderPool operation.
    /// </summary>
    public partial class GetCredentialProviderPoolResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property CreatedAt. 
        /// <para>
        /// When the pool was created.
        /// </para>
        /// </summary>
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Checks to see if the CreatedAt property is set.
        /// </summary>
        internal bool IsSetCreatedAt() => this.CreatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property CredentialProviderPoolArn. 
        /// <para>
        /// Amazon Resource Name of a credential provider pool. Service-generated and stable for
        /// the life of the pool. Use it in IAM policies and anywhere an operation accepts a pool
        /// identifier.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string CredentialProviderPoolArn { get; set; }

        /// <summary>
        /// Checks to see if the CredentialProviderPoolArn property is set.
        /// </summary>
        internal bool IsSetCredentialProviderPoolArn() => this.CredentialProviderPoolArn != null;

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
        /// Gets and sets the property IdentityCenterApplicationArn. 
        /// <para>
        /// Amazon Resource Name of the IAM Identity Center application created for a pool. Service-generated
        /// and read-only. It is created when an Identity Center instance is associated with the
        /// pool and deleted when the association is removed. Because the application belongs
        /// to the pool, every credential provider in that pool reports the same value.
        /// </para>
        /// </summary>
        public string IdentityCenterApplicationArn { get; set; }

        /// <summary>
        /// Checks to see if the IdentityCenterApplicationArn property is set.
        /// </summary>
        internal bool IsSetIdentityCenterApplicationArn() => this.IdentityCenterApplicationArn != null;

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
        /// The name of a credential provider pool. Must be unique among the pools that currently
        /// exist in your account, and can be changed after creation with UpdateCredentialProviderPool.
        /// A deleted pool's name becomes available for reuse.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 128)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// Lifecycle status of a resource. Create, update, and delete are asynchronous: the operation
        /// returns immediately with a transitional status, and the resource reaches <c>READY</c>
        /// or <c>FAILED</c> on its own. Poll with the matching <c>Get</c> operation to observe
        /// the transition. New values may be added over time, so treat an unrecognized value
        /// as "still settling" rather than an error.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public Status Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property StatusReason. 
        /// <para>
        /// Present when status = FAILED.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 1024)]
        public string StatusReason { get; set; }

        /// <summary>
        /// Checks to see if the StatusReason property is set.
        /// </summary>
        internal bool IsSetStatusReason() => this.StatusReason != null;

        /// <summary>
        /// Gets and sets the property UpdatedAt. 
        /// <para>
        /// When the pool was last modified. Equal to <c>createdAt</c> until the first successful
        /// update.
        /// </para>
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Checks to see if the UpdatedAt property is set.
        /// </summary>
        internal bool IsSetUpdatedAt() => this.UpdatedAt.HasValue;
    }
}
