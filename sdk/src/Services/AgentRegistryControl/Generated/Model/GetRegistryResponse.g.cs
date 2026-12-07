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

namespace Amazon.AgentRegistryControl.Model
{
    /// <summary>
    /// This is the response object from the GetRegistry operation.
    /// </summary>
    public partial class GetRegistryResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property ApprovalConfiguration. 
        /// <para>
        /// Approval configuration for registry records
        /// </para>
        /// </summary>
        public ApprovalConfiguration ApprovalConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the ApprovalConfiguration property is set.
        /// </summary>
        internal bool IsSetApprovalConfiguration() => this.ApprovalConfiguration != null;

        /// <summary>
        /// Gets and sets the property AutoDetection. 
        /// <para>
        /// The registry's auto-detection properties, including the requested configuration and
        /// the current detection status. Present only when auto-detection was configured for
        /// the registry.
        /// </para>
        /// </summary>
        public AutoDetection AutoDetection { get; set; }

        /// <summary>
        /// Checks to see if the AutoDetection property is set.
        /// </summary>
        internal bool IsSetAutoDetection() => this.AutoDetection != null;

        /// <summary>
        /// Gets and sets the property CreatedAt. 
        /// <para>
        /// The timestamp when the registry was created
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Checks to see if the CreatedAt property is set.
        /// </summary>
        internal bool IsSetCreatedAt() => this.CreatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property CustomMetadataSchemaConfiguration. 
        /// <para>
        /// The custom metadata schema configuration for this registry, if one has been defined.
        /// </para>
        /// </summary>
        [AWSProperty(Sensitive = true)]
        public CustomMetadataSchemaConfiguration CustomMetadataSchemaConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the CustomMetadataSchemaConfiguration property is set.
        /// </summary>
        internal bool IsSetCustomMetadataSchemaConfiguration() => this.CustomMetadataSchemaConfiguration != null;

        /// <summary>
        /// Gets and sets the property Description. 
        /// <para>
        /// The description of the registry
        /// </para>
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 1, Max = 4096)]
        public string Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

        /// <summary>
        /// Gets and sets the property DiscoveryConfiguration. 
        /// <para>
        /// Discovery configuration for the registry
        /// </para>
        /// </summary>
        public DiscoveryConfiguration DiscoveryConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the DiscoveryConfiguration property is set.
        /// </summary>
        internal bool IsSetDiscoveryConfiguration() => this.DiscoveryConfiguration != null;

        /// <summary>
        /// Gets and sets the property EncryptionConfiguration. 
        /// <para>
        /// The server-side encryption configuration for the registry. Appears only when a customer-managed
        /// Amazon Web Services KMS key encrypts the registry.
        /// </para>
        /// </summary>
        public EncryptionConfiguration EncryptionConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the EncryptionConfiguration property is set.
        /// </summary>
        internal bool IsSetEncryptionConfiguration() => this.EncryptionConfiguration != null;

        /// <summary>
        /// Gets and sets the property Name. 
        /// <para>
        /// The name of the registry
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property RecordVisibilityConfigurationState. 
        /// <para>
        /// The registry's record visibility configuration and any pending change. Only the registry
        /// owner's account receives this member. Absent when the registry has no configuration
        /// and no pending change.
        /// </para>
        /// </summary>
        public RecordVisibilityConfigurationState RecordVisibilityConfigurationState { get; set; }

        /// <summary>
        /// Checks to see if the RecordVisibilityConfigurationState property is set.
        /// </summary>
        internal bool IsSetRecordVisibilityConfigurationState() => this.RecordVisibilityConfigurationState != null;

        /// <summary>
        /// Gets and sets the property RegistryArn. 
        /// <para>
        /// The ARN of the registry
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 46, Max = 2048)]
        public string RegistryArn { get; set; }

        /// <summary>
        /// Checks to see if the RegistryArn property is set.
        /// </summary>
        internal bool IsSetRegistryArn() => this.RegistryArn != null;

        /// <summary>
        /// Gets and sets the property RegistryId. 
        /// <para>
        /// The unique identifier of the registry
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 12, Max = 16)]
        public string RegistryId { get; set; }

        /// <summary>
        /// Checks to see if the RegistryId property is set.
        /// </summary>
        internal bool IsSetRegistryId() => this.RegistryId != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// Current status of the registry
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public RegistryStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property StatusReason. 
        /// <para>
        /// The reason for the current status. Typically populated when the status indicates a
        /// failure state.
        /// </para>
        /// </summary>
        public string StatusReason { get; set; }

        /// <summary>
        /// Checks to see if the StatusReason property is set.
        /// </summary>
        internal bool IsSetStatusReason() => this.StatusReason != null;

        /// <summary>
        /// Gets and sets the property UpdatedAt. 
        /// <para>
        /// The timestamp when the registry was last updated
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
