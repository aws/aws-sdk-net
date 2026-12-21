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
    /// A summary of a finding returned in list responses. Shares FindingLifecycleFields with
    /// the read operations so the list and get projections cannot drift. Carries a lean content
    /// subset — fetch the finding for its full contents.
    /// </summary>
    public partial class FindingSummary
    {
        /// <summary>
        /// Gets and sets the property Category. 
        /// <para>
        /// The category.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 512)]
        public string Category { get; set; }

        /// <summary>
        /// Checks to see if the Category property is set.
        /// </summary>
        internal bool IsSetCategory() => this.Category != null;

        /// <summary>
        /// Gets and sets the property CompletedAt. 
        /// <para>
        /// The completed At.
        /// </para>
        /// </summary>
        public DateTime? CompletedAt { get; set; }

        /// <summary>
        /// Checks to see if the CompletedAt property is set.
        /// </summary>
        internal bool IsSetCompletedAt() => this.CompletedAt.HasValue;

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
        /// Gets and sets the property CreatedIssueId. 
        /// <para>
        /// The identifier of the created Issue.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string CreatedIssueId { get; set; }

        /// <summary>
        /// Checks to see if the CreatedIssueId property is set.
        /// </summary>
        internal bool IsSetCreatedIssueId() => this.CreatedIssueId != null;

        /// <summary>
        /// Gets and sets the property DiscardReason. 
        /// <para>
        /// Why a finding was not escalated into an issue. Present only when status is DISCARDED.
        /// </para>
        /// </summary>
        public FindingDiscardReason DiscardReason { get; set; }

        /// <summary>
        /// Checks to see if the DiscardReason property is set.
        /// </summary>
        internal bool IsSetDiscardReason() => this.DiscardReason != null;

        /// <summary>
        /// Gets and sets the property DiscardReasoning. 
        /// <para>
        /// The discard Reasoning.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 1024)]
        public string DiscardReasoning { get; set; }

        /// <summary>
        /// Checks to see if the DiscardReasoning property is set.
        /// </summary>
        internal bool IsSetDiscardReasoning() => this.DiscardReasoning != null;

        /// <summary>
        /// Gets and sets the property DuplicateOfIssueId. 
        /// <para>
        /// The identifier of the duplicate Of Issue.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string DuplicateOfIssueId { get; set; }

        /// <summary>
        /// Checks to see if the DuplicateOfIssueId property is set.
        /// </summary>
        internal bool IsSetDuplicateOfIssueId() => this.DuplicateOfIssueId != null;

        /// <summary>
        /// Gets and sets the property EnvironmentId. 
        /// <para>
        /// The identifier of the environment.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string EnvironmentId { get; set; }

        /// <summary>
        /// Checks to see if the EnvironmentId property is set.
        /// </summary>
        internal bool IsSetEnvironmentId() => this.EnvironmentId != null;

        /// <summary>
        /// Gets and sets the property FilePath. 
        /// <para>
        /// The file Path.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 4096)]
        public string FilePath { get; set; }

        /// <summary>
        /// Checks to see if the FilePath property is set.
        /// </summary>
        internal bool IsSetFilePath() => this.FilePath != null;

        /// <summary>
        /// Gets and sets the property FindingArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the finding.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 1011)]
        public string FindingArn { get; set; }

        /// <summary>
        /// Checks to see if the FindingArn property is set.
        /// </summary>
        internal bool IsSetFindingArn() => this.FindingArn != null;

        /// <summary>
        /// Gets and sets the property FindingId. 
        /// <para>
        /// The identifier of the finding.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string FindingId { get; set; }

        /// <summary>
        /// Checks to see if the FindingId property is set.
        /// </summary>
        internal bool IsSetFindingId() => this.FindingId != null;

        /// <summary>
        /// Gets and sets the property NotPursuedReason. 
        /// <para>
        /// May be present when status is NOT_PURSUED: why Continuum did not pursue it. Only findings
        /// submitted with CreateCodeFinding are listed when not pursued, so in practice FOCUS_MODE.
        /// </para>
        /// </summary>
        public NotPursuedReason NotPursuedReason { get; set; }

        /// <summary>
        /// Checks to see if the NotPursuedReason property is set.
        /// </summary>
        internal bool IsSetNotPursuedReason() => this.NotPursuedReason != null;

        /// <summary>
        /// Gets and sets the property ReportedAt. 
        /// <para>
        /// The reported At.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? ReportedAt { get; set; }

        /// <summary>
        /// Checks to see if the ReportedAt property is set.
        /// </summary>
        internal bool IsSetReportedAt() => this.ReportedAt.HasValue;

        /// <summary>
        /// Gets and sets the property ScanRunId. 
        /// <para>
        /// The identifier of the scan Run.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string ScanRunId { get; set; }

        /// <summary>
        /// Checks to see if the ScanRunId property is set.
        /// </summary>
        internal bool IsSetScanRunId() => this.ScanRunId != null;

        /// <summary>
        /// Gets and sets the property Severity. 
        /// <para>
        /// The severity.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public FindingSeverityId Severity { get; set; }

        /// <summary>
        /// Checks to see if the Severity property is set.
        /// </summary>
        internal bool IsSetSeverity() => this.Severity != null;

        /// <summary>
        /// Gets and sets the property Source. 
        /// <para>
        /// The source.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 256)]
        public string Source { get; set; }

        /// <summary>
        /// Checks to see if the Source property is set.
        /// </summary>
        internal bool IsSetSource() => this.Source != null;

        /// <summary>
        /// Gets and sets the property SourceFindingId. 
        /// <para>
        /// The identifier of the source Finding.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 1024)]
        public string SourceFindingId { get; set; }

        /// <summary>
        /// Checks to see if the SourceFindingId property is set.
        /// </summary>
        internal bool IsSetSourceFindingId() => this.SourceFindingId != null;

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
        /// The lifecycle status of a finding as it moves through Continuum's processing pipeline.
        /// CONFIRMED, DISCARDED, and NOT_PURSUED are terminal states. A CONFIRMED finding is
        /// associated with an issue, which owns the subsequent remediation lifecycle. The finding's
        /// own status doesn't change after that.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public FindingStatus Status { get; set; }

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
        /// Gets and sets the property Title. 
        /// <para>
        /// The title.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 2048)]
        public string Title { get; set; }

        /// <summary>
        /// Checks to see if the Title property is set.
        /// </summary>
        internal bool IsSetTitle() => this.Title != null;

        /// <summary>
        /// Gets and sets the property Type. 
        /// <para>
        /// What kind of finding this is, and who produced it.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public FindingType Type { get; set; }

        /// <summary>
        /// Checks to see if the Type property is set.
        /// </summary>
        internal bool IsSetType() => this.Type != null;
    }
}
