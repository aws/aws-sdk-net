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
    /// This is the response object from the DeleteCredentialProvider operation.
    /// </summary>
    public partial class DeleteCredentialProviderResponse : AmazonWebServiceResponse
    {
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
        /// The provider transitions to DELETING while asynchronous cleanup completes.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public ProviderStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;
    }
}
