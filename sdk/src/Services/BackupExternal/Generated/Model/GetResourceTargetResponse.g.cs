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

namespace Amazon.BackupExternal.Model
{
    /// <summary>
    /// This is the response object from the GetResourceTarget operation.
    /// </summary>
    public partial class GetResourceTargetResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property Arn. The Amazon Resource Name (ARN) of the resource target.
        /// </summary>
        [AWSProperty(Required = true, Max = 256)]
        public string Arn { get; set; }

        /// <summary>
        /// Checks to see if the Arn property is set.
        /// </summary>
        internal bool IsSetArn() => this.Arn != null;

        /// <summary>
        /// Gets and sets the property CreatedAt. The date and time that the resource target was
        /// created.
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Checks to see if the CreatedAt property is set.
        /// </summary>
        internal bool IsSetCreatedAt() => this.CreatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property ExternalIdentifier. The identifier of the resource target
        /// in the external system.
        /// </summary>
        public string ExternalIdentifier { get; set; }

        /// <summary>
        /// Checks to see if the ExternalIdentifier property is set.
        /// </summary>
        internal bool IsSetExternalIdentifier() => this.ExternalIdentifier != null;

        /// <summary>
        /// Gets and sets the property ExternalName. The name of the resource target in the external
        /// system.
        /// </summary>
        public string ExternalName { get; set; }

        /// <summary>
        /// Checks to see if the ExternalName property is set.
        /// </summary>
        internal bool IsSetExternalName() => this.ExternalName != null;

        /// <summary>
        /// Gets and sets the property LastSyncedAt. The date and time that the resource target
        /// was last synchronized with its resource provider.
        /// </summary>
        public DateTime? LastSyncedAt { get; set; }

        /// <summary>
        /// Checks to see if the LastSyncedAt property is set.
        /// </summary>
        internal bool IsSetLastSyncedAt() => this.LastSyncedAt.HasValue;

        /// <summary>
        /// Gets and sets the property Name. The name of the resource target.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property ProviderArn. The Amazon Resource Name (ARN) of the resource
        /// target's provider.
        /// </summary>
        [AWSProperty(Required = true, Max = 256)]
        public string ProviderArn { get; set; }

        /// <summary>
        /// Checks to see if the ProviderArn property is set.
        /// </summary>
        internal bool IsSetProviderArn() => this.ProviderArn != null;

        /// <summary>
        /// Gets and sets the property ProviderType. The type of resource provider.
        /// </summary>
        [AWSProperty(Required = true)]
        public ResourceProviderType ProviderType { get; set; }

        /// <summary>
        /// Checks to see if the ProviderType property is set.
        /// </summary>
        internal bool IsSetProviderType() => this.ProviderType != null;

        /// <summary>
        /// Gets and sets the property Status. The status of the resource target.
        /// </summary>
        [AWSProperty(Required = true)]
        public ResourceTargetStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property StatusMessage. The message describing the status of the
        /// resource target.
        /// </summary>
        public string StatusMessage { get; set; }

        /// <summary>
        /// Checks to see if the StatusMessage property is set.
        /// </summary>
        internal bool IsSetStatusMessage() => this.StatusMessage != null;

        /// <summary>
        /// Gets and sets the property TargetConfiguration. The backup configuration for the resource
        /// target.
        /// </summary>
        public ResourceTargetConfiguration TargetConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the TargetConfiguration property is set.
        /// </summary>
        internal bool IsSetTargetConfiguration() => this.TargetConfiguration != null;

        /// <summary>
        /// Gets and sets the property TargetConfigurationSource. The source of the resource target's
        /// backup configuration.
        /// </summary>
        [AWSProperty(Required = true)]
        public ResourceTargetConfigurationSource TargetConfigurationSource { get; set; }

        /// <summary>
        /// Checks to see if the TargetConfigurationSource property is set.
        /// </summary>
        internal bool IsSetTargetConfigurationSource() => this.TargetConfigurationSource != null;

        /// <summary>
        /// Gets and sets the property TargetMetadata. The metadata describing the resource target.
        /// </summary>
        public ResourceTargetMetadata TargetMetadata { get; set; }

        /// <summary>
        /// Checks to see if the TargetMetadata property is set.
        /// </summary>
        internal bool IsSetTargetMetadata() => this.TargetMetadata != null;

        /// <summary>
        /// Gets and sets the property TargetType. The type of resource target.
        /// </summary>
        [AWSProperty(Required = true)]
        public ResourceTargetType TargetType { get; set; }

        /// <summary>
        /// Checks to see if the TargetType property is set.
        /// </summary>
        internal bool IsSetTargetType() => this.TargetType != null;

        /// <summary>
        /// Gets and sets the property UpdatedAt. The date and time that the resource target was
        /// last updated.
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Checks to see if the UpdatedAt property is set.
        /// </summary>
        internal bool IsSetUpdatedAt() => this.UpdatedAt.HasValue;
    }
}
