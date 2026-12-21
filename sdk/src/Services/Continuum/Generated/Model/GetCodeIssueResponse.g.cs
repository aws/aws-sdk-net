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

namespace Amazon.Continuum.Model
{
    /// <summary>
    /// This is the response object from the GetCodeIssue operation.
    /// </summary>
    public partial class GetCodeIssueResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property Confidence. 
        /// <para>
        /// The confidence.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 100)]
        public int? Confidence { get; set; }

        /// <summary>
        /// Checks to see if the Confidence property is set.
        /// </summary>
        internal bool IsSetConfidence() => this.Confidence.HasValue;

        /// <summary>
        /// Gets and sets the property CreatedAt. 
        /// <para>
        /// The timestamp when the resource was created.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Checks to see if the CreatedAt property is set.
        /// </summary>
        internal bool IsSetCreatedAt() => this.CreatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property EvidenceAvailability. 
        /// <para>
        /// The evidence Availability.
        /// </para>
        /// </summary>
        public IssueEvidenceAvailability EvidenceAvailability { get; set; }

        /// <summary>
        /// Checks to see if the EvidenceAvailability property is set.
        /// </summary>
        internal bool IsSetEvidenceAvailability() => this.EvidenceAvailability != null;

        /// <summary>
        /// Gets and sets the property FindingIds. 
        /// <para>
        /// The finding Ids.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 50)]
        public List<string> FindingIds { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the FindingIds property is set.
        /// </summary>
        internal bool IsSetFindingIds() => this.FindingIds != null && (this.FindingIds.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property IssueArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the issue.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 1011)]
        public string IssueArn { get; set; }

        /// <summary>
        /// Checks to see if the IssueArn property is set.
        /// </summary>
        internal bool IsSetIssueArn() => this.IssueArn != null;

        /// <summary>
        /// Gets and sets the property IssueId. 
        /// <para>
        /// The identifier of the issue.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string IssueId { get; set; }

        /// <summary>
        /// Checks to see if the IssueId property is set.
        /// </summary>
        internal bool IsSetIssueId() => this.IssueId != null;

        /// <summary>
        /// Gets and sets the property Name. 
        /// <para>
        /// The name of the resource.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 255)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property PatchDelivery. 
        /// <para>
        /// The patch Delivery.
        /// </para>
        /// </summary>
        public IssuePatchDelivery PatchDelivery { get; set; }

        /// <summary>
        /// Checks to see if the PatchDelivery property is set.
        /// </summary>
        internal bool IsSetPatchDelivery() => this.PatchDelivery != null;

        /// <summary>
        /// Gets and sets the property Phase. 
        /// <para>
        /// The phase.
        /// </para>
        /// </summary>
        public IssuePhase Phase { get; set; }

        /// <summary>
        /// Checks to see if the Phase property is set.
        /// </summary>
        internal bool IsSetPhase() => this.Phase != null;

        /// <summary>
        /// Gets and sets the property Severity. 
        /// <para>
        /// The severity.
        /// </para>
        /// </summary>
        public IssueSeverity Severity { get; set; }

        /// <summary>
        /// Checks to see if the Severity property is set.
        /// </summary>
        internal bool IsSetSeverity() => this.Severity != null;

        /// <summary>
        /// Gets and sets the property SeverityReasoning. 
        /// <para>
        /// The severity Reasoning.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 4096)]
        public string SeverityReasoning { get; set; }

        /// <summary>
        /// Checks to see if the SeverityReasoning property is set.
        /// </summary>
        internal bool IsSetSeverityReasoning() => this.SeverityReasoning != null;

        /// <summary>
        /// Gets and sets the property SourceRepository. The historical repository or archive
        /// this item came from. Absent when source lineage is not yet pinned, or when older records
        /// cannot be resolved. Absence means unknown, not the currently configured repository.
        /// An issue carries its primary finding's source; all sourced members must have compatible
        /// repository provenance.
        /// </summary>
        public CodeSourceRepository SourceRepository { get; set; }

        /// <summary>
        /// Checks to see if the SourceRepository property is set.
        /// </summary>
        internal bool IsSetSourceRepository() => this.SourceRepository != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The current status of the resource.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public IssueStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property StatusMessage. 
        /// <para>
        /// The status Message.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 1024)]
        public string StatusMessage { get; set; }

        /// <summary>
        /// Checks to see if the StatusMessage property is set.
        /// </summary>
        internal bool IsSetStatusMessage() => this.StatusMessage != null;

        /// <summary>
        /// Gets and sets the property StatusReason. 
        /// <para>
        /// The status Reason.
        /// </para>
        /// </summary>
        public IssueStatusReason StatusReason { get; set; }

        /// <summary>
        /// Checks to see if the StatusReason property is set.
        /// </summary>
        internal bool IsSetStatusReason() => this.StatusReason != null;

        /// <summary>
        /// Gets and sets the property StatusUpdatedAt. 
        /// <para>
        /// The status Updated At.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? StatusUpdatedAt { get; set; }

        /// <summary>
        /// Checks to see if the StatusUpdatedAt property is set.
        /// </summary>
        internal bool IsSetStatusUpdatedAt() => this.StatusUpdatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property Summary. 
        /// <para>
        /// The summary.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 2048)]
        public string Summary { get; set; }

        /// <summary>
        /// Checks to see if the Summary property is set.
        /// </summary>
        internal bool IsSetSummary() => this.Summary != null;

        /// <summary>
        /// Gets and sets the property Synopsis. 
        /// <para>
        /// The synopsis.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 4096)]
        public string Synopsis { get; set; }

        /// <summary>
        /// Checks to see if the Synopsis property is set.
        /// </summary>
        internal bool IsSetSynopsis() => this.Synopsis != null;

        /// <summary>
        /// Gets and sets the property UpdatedAt. 
        /// <para>
        /// The timestamp when the resource was last updated.
        /// </para>
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Checks to see if the UpdatedAt property is set.
        /// </summary>
        internal bool IsSetUpdatedAt() => this.UpdatedAt.HasValue;
    }
}
