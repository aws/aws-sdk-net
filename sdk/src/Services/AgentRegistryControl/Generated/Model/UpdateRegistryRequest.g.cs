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
    /// Container for the parameters to the UpdateRegistry operation. Updates an existing
    /// registry. This operation uses PATCH semantics: specify only the fields you want to
    /// change, and omit the rest to leave them unchanged. Updates are applied asynchronously
    /// and the registry transitions to the UPDATING status while they are processed.
    /// </summary>
    public partial class UpdateRegistryRequest : AmazonAgentRegistryControlRequest
    {
        /// <summary>
        /// Gets and sets the property ApprovalConfiguration. 
        /// <para>
        /// The updated approval configuration. The change applies only to records that move to
        /// PENDING_APPROVAL after the update; records already in PENDING_APPROVAL are unaffected.
        /// </para>
        /// </summary>
        public UpdatedApprovalConfiguration ApprovalConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the ApprovalConfiguration property is set.
        /// </summary>
        internal bool IsSetApprovalConfiguration() => this.ApprovalConfiguration != null;

        /// <summary>
        /// Gets and sets the property AutoDetectionConfiguration. 
        /// <para>
        /// The updated auto-detection configuration for the registry, with PATCH semantics. Omit
        /// this field to leave the current configuration unchanged. Supply an empty wrapper to
        /// unset it. Supply <c>optionalValue</c> to replace it.
        /// </para>
        /// </summary>
        public UpdatedAutoDetectionConfiguration AutoDetectionConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the AutoDetectionConfiguration property is set.
        /// </summary>
        internal bool IsSetAutoDetectionConfiguration() => this.AutoDetectionConfiguration != null;

        /// <summary>
        /// Gets and sets the property CustomMetadataSchemaConfiguration. 
        /// <para>
        /// The new custom metadata schema configuration, which replaces the current one. You
        /// can add fields and allowed values, but you can't remove a field or an allowed value,
        /// or change a field's type.
        /// </para>
        /// </summary>
        public UpdatedCustomMetadataSchemaConfiguration CustomMetadataSchemaConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the CustomMetadataSchemaConfiguration property is set.
        /// </summary>
        internal bool IsSetCustomMetadataSchemaConfiguration() => this.CustomMetadataSchemaConfiguration != null;

        /// <summary>
        /// Gets and sets the property Description. 
        /// <para>
        /// The updated description of the registry
        /// </para>
        /// </summary>
        public UpdatedDescription Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

        /// <summary>
        /// Gets and sets the property DiscoveryConfiguration. 
        /// <para>
        /// The updated discovery configuration. Changing the discovery authorization can break
        /// existing consumers that rely on the previous authorization type.
        /// </para>
        /// </summary>
        public UpdatedDiscoveryConfiguration DiscoveryConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the DiscoveryConfiguration property is set.
        /// </summary>
        internal bool IsSetDiscoveryConfiguration() => this.DiscoveryConfiguration != null;

        /// <summary>
        /// Gets and sets the property Name. 
        /// <para>
        /// The updated name of the registry
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property RecordVisibilityConfiguration. 
        /// <para>
        /// The change to the registry's record visibility configuration. Omit this field to leave
        /// the configuration unchanged, unless a failed update left a <c>pending</c> change.
        /// To use this field, you must also have the <c>agent-registry:PutRecordVisibilityConfiguration</c>
        /// permission on the registry.
        /// </para>
        /// </summary>
        public RecordVisibilityConfigurationUpdate RecordVisibilityConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the RecordVisibilityConfiguration property is set.
        /// </summary>
        internal bool IsSetRecordVisibilityConfiguration() => this.RecordVisibilityConfiguration != null;

        /// <summary>
        /// Gets and sets the property RegistryId. 
        /// <para>
        /// The identifier of the registry to update (ARN or ID)
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 2048)]
        public string RegistryId { get; set; }

        /// <summary>
        /// Checks to see if the RegistryId property is set.
        /// </summary>
        internal bool IsSetRegistryId() => this.RegistryId != null;
    }
}
