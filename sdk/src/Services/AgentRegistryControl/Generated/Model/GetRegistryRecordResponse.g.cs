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
    /// This is the response object from the GetRegistryRecord operation.
    /// </summary>
    public partial class GetRegistryRecordResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property Artifact. 
        /// <para>
        /// The skill package of the record's latest revision, including a revision in <c>DRAFT</c>
        /// or <c>PENDING_APPROVAL</c> status, as a download URL and a SHA-256 checksum. While
        /// an update of the record is in progress or after it fails, this is the last package
        /// that passed validation, unless the update switches between an uploaded package and
        /// a synchronized one: then it is absent until the update succeeds. Absent while the
        /// record is being created or after its creation fails, and when the record has no package,
        /// for example when its content is inline or it synchronizes only SKILL.md.
        /// </para>
        /// </summary>
        public RegistryRecordArtifactDownload Artifact { get; set; }

        /// <summary>
        /// Checks to see if the Artifact property is set.
        /// </summary>
        internal bool IsSetArtifact() => this.Artifact != null;

        /// <summary>
        /// Gets and sets the property CreatedAt. 
        /// <para>
        /// The timestamp when the registry record was created.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Checks to see if the CreatedAt property is set.
        /// </summary>
        internal bool IsSetCreatedAt() => this.CreatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property CreatedBy. 
        /// <para>
        /// The ID of the Amazon Web Services account that created the registry record.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 12, Max = 12)]
        public string CreatedBy { get; set; }

        /// <summary>
        /// Checks to see if the CreatedBy property is set.
        /// </summary>
        internal bool IsSetCreatedBy() => this.CreatedBy != null;

        /// <summary>
        /// Gets and sets the property CreatedByAutoDetection. 
        /// <para>
        /// Specifies whether the registry record was created by auto-detection. <c>true</c> indicates
        /// the record was automatically created by the service based on the registry's auto-detection
        /// configuration; <c>false</c> indicates the record was created through a control-plane
        /// API call.
        /// </para>
        /// </summary>
        public bool? CreatedByAutoDetection { get; set; }

        /// <summary>
        /// Checks to see if the CreatedByAutoDetection property is set.
        /// </summary>
        internal bool IsSetCreatedByAutoDetection() => this.CreatedByAutoDetection.HasValue;

        /// <summary>
        /// Gets and sets the property CustomMetadata. 
        /// <para>
        /// The custom metadata attached to this registry record. Values are strings (maximum
        /// 128 characters) or booleans.
        /// </para>
        /// </summary>
        [AWSProperty(Sensitive = true)]
        public Amazon.Runtime.Documents.Document CustomMetadata { get; set; }

        /// <summary>
        /// Checks to see if the CustomMetadata property is set.
        /// </summary>
        internal bool IsSetCustomMetadata() => !this.CustomMetadata.IsNull();

        /// <summary>
        /// Gets and sets the property CustomMetadataSchemaComplianceStatus. 
        /// <para>
        /// Indicates whether this record's custom metadata conforms to the registry's current
        /// schema. This status is computed at read time against the latest schema.
        /// </para>
        /// </summary>
        public CustomMetadataSchemaComplianceStatus CustomMetadataSchemaComplianceStatus { get; set; }

        /// <summary>
        /// Checks to see if the CustomMetadataSchemaComplianceStatus property is set.
        /// </summary>
        internal bool IsSetCustomMetadataSchemaComplianceStatus() => this.CustomMetadataSchemaComplianceStatus != null;

        /// <summary>
        /// Gets and sets the property Description. 
        /// <para>
        /// A description of the registry record.
        /// </para>
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 1, Max = 4096)]
        public string Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

        /// <summary>
        /// Gets and sets the property Descriptors. 
        /// <para>
        /// The typed descriptors that define the content of the registry record. For a skill
        /// record with a skill package or a synchronized source, <c>skillMd.data</c> contains
        /// the SKILL.md that the registry took from the package or the source.
        /// </para>
        /// </summary>
        public Descriptors Descriptors { get; set; }

        /// <summary>
        /// Checks to see if the Descriptors property is set.
        /// </summary>
        internal bool IsSetDescriptors() => this.Descriptors != null;

        /// <summary>
        /// Gets and sets the property DisplayName. 
        /// <para>
        /// The human-readable display name of the registry record.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 255)]
        public string DisplayName { get; set; }

        /// <summary>
        /// Checks to see if the DisplayName property is set.
        /// </summary>
        internal bool IsSetDisplayName() => this.DisplayName != null;

        /// <summary>
        /// Gets and sets the property Name. 
        /// <para>
        /// The name of the registry record. Names are unique within a registry.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 255)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property Provenance. 
        /// <para>
        /// The provenance lineage entries for the registry record. Populated for records created
        /// by auto-detection; each entry identifies the upstream source that the record was detected
        /// from.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 1)]
        public List<Provenance> Provenance { get; set; } = AWSConfigs.InitializeCollections ? new List<Provenance>() : null;

        /// <summary>
        /// Checks to see if the Provenance property is set.
        /// </summary>
        internal bool IsSetProvenance() => this.Provenance != null && (this.Provenance.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property PublisherAssociation. 
        /// <para>
        /// The association between the registry record and a publisher. Present only when the
        /// registry record is associated with a publisher.
        /// </para>
        /// </summary>
        public RegistryRecordPublisherAssociation PublisherAssociation { get; set; }

        /// <summary>
        /// Checks to see if the PublisherAssociation property is set.
        /// </summary>
        internal bool IsSetPublisherAssociation() => this.PublisherAssociation != null;

        /// <summary>
        /// Gets and sets the property QuarantineReason. 
        /// <para>
        /// The reason that the account in <c>quarantinedBy</c> gave for the quarantine.
        /// </para>
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 1, Max = 255)]
        public string QuarantineReason { get; set; }

        /// <summary>
        /// Checks to see if the QuarantineReason property is set.
        /// </summary>
        internal bool IsSetQuarantineReason() => this.QuarantineReason != null;

        /// <summary>
        /// Gets and sets the property QuarantineStatus. 
        /// <para>
        /// The quarantine status of the workload that the record describes. Absent when the workload
        /// is not quarantined.
        /// </para>
        /// </summary>
        public QuarantineStatus QuarantineStatus { get; set; }

        /// <summary>
        /// Checks to see if the QuarantineStatus property is set.
        /// </summary>
        internal bool IsSetQuarantineStatus() => this.QuarantineStatus != null;

        /// <summary>
        /// Gets and sets the property QuarantinedAt. 
        /// <para>
        /// The timestamp when the workload was quarantined.
        /// </para>
        /// </summary>
        public DateTime? QuarantinedAt { get; set; }

        /// <summary>
        /// Checks to see if the QuarantinedAt property is set.
        /// </summary>
        internal bool IsSetQuarantinedAt() => this.QuarantinedAt.HasValue;

        /// <summary>
        /// Gets and sets the property QuarantinedBy. 
        /// <para>
        /// The Amazon Web Services account ID that quarantined the workload.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 12, Max = 12)]
        public string QuarantinedBy { get; set; }

        /// <summary>
        /// Checks to see if the QuarantinedBy property is set.
        /// </summary>
        internal bool IsSetQuarantinedBy() => this.QuarantinedBy != null;

        /// <summary>
        /// Gets and sets the property RecordArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the registry record.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 2048)]
        public string RecordArn { get; set; }

        /// <summary>
        /// Checks to see if the RecordArn property is set.
        /// </summary>
        internal bool IsSetRecordArn() => this.RecordArn != null;

        /// <summary>
        /// Gets and sets the property RecordId. 
        /// <para>
        /// The unique identifier of the registry record.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 12, Max = 12)]
        public string RecordId { get; set; }

        /// <summary>
        /// Checks to see if the RecordId property is set.
        /// </summary>
        internal bool IsSetRecordId() => this.RecordId != null;

        /// <summary>
        /// Gets and sets the property RecordType. 
        /// <para>
        /// The type of the registry record, such as MCP, AGENT, SKILL, or CUSTOM.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public RecordType RecordType { get; set; }

        /// <summary>
        /// Checks to see if the RecordType property is set.
        /// </summary>
        internal bool IsSetRecordType() => this.RecordType != null;

        /// <summary>
        /// Gets and sets the property RecordVersion. 
        /// <para>
        /// The version identifier of the registry record.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 255)]
        public string RecordVersion { get; set; }

        /// <summary>
        /// Checks to see if the RecordVersion property is set.
        /// </summary>
        internal bool IsSetRecordVersion() => this.RecordVersion != null;

        /// <summary>
        /// Gets and sets the property RegistryArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the parent registry that owns the record.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 46, Max = 2048)]
        public string RegistryArn { get; set; }

        /// <summary>
        /// Checks to see if the RegistryArn property is set.
        /// </summary>
        internal bool IsSetRegistryArn() => this.RegistryArn != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The lifecycle status of the registry record.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public RegistryRecordStatus Status { get; set; }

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
        /// Gets and sets the property SynchronizedSource. 
        /// <para>
        /// The source that the registry last synchronized the record's skill content from, including
        /// when the registry read the source and which version it read. Absent until the first
        /// successful synchronization, and after an update replaces the synchronized content,
        /// for example with an uploaded package. A failed synchronization leaves this member
        /// unchanged. After you change the source, this member shows the previous source until
        /// the registry successfully synchronizes from the new source.
        /// </para>
        /// </summary>
        public RegistryRecordSynchronizedSource SynchronizedSource { get; set; }

        /// <summary>
        /// Checks to see if the SynchronizedSource property is set.
        /// </summary>
        internal bool IsSetSynchronizedSource() => this.SynchronizedSource != null;

        /// <summary>
        /// Gets and sets the property UpdatedAt. 
        /// <para>
        /// The timestamp when the registry record was last updated.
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
