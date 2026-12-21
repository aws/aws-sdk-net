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
    /// This is the response object from the GetCodeFinding operation.
    /// </summary>
    public partial class GetCodeFindingResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property AffectedPackages. 
        /// <para>
        /// The affected Packages.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 256)]
        public List<AffectedPackage> AffectedPackages { get; set; } = AWSConfigs.InitializeCollections ? new List<AffectedPackage>() : null;

        /// <summary>
        /// Checks to see if the AffectedPackages property is set.
        /// </summary>
        internal bool IsSetAffectedPackages() => this.AffectedPackages != null && (this.AffectedPackages.Count > 0 || !AWSConfigs.InitializeCollections);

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
        /// Gets and sets the property CveId. 
        /// <para>
        /// The identifier of the cve.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string CveId { get; set; }

        /// <summary>
        /// Checks to see if the CveId property is set.
        /// </summary>
        internal bool IsSetCveId() => this.CveId != null;

        /// <summary>
        /// Gets and sets the property CvssBaseScore. 
        /// <para>
        /// The cvss Base Score.
        /// </para>
        /// </summary>
        public double? CvssBaseScore { get; set; }

        /// <summary>
        /// Checks to see if the CvssBaseScore property is set.
        /// </summary>
        internal bool IsSetCvssBaseScore() => this.CvssBaseScore.HasValue;

        /// <summary>
        /// Gets and sets the property CweIds. 
        /// <para>
        /// The cwe Ids.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 64)]
        public List<string> CweIds { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the CweIds property is set.
        /// </summary>
        internal bool IsSetCweIds() => this.CweIds != null && (this.CweIds.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property DetailedDescription. 
        /// <para>
        /// The detailed Description.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 65536)]
        public string DetailedDescription { get; set; }

        /// <summary>
        /// Checks to see if the DetailedDescription property is set.
        /// </summary>
        internal bool IsSetDetailedDescription() => this.DetailedDescription != null;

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
        /// Gets and sets the property EndLine. 
        /// <para>
        /// The end Line.
        /// </para>
        /// </summary>
        public int? EndLine { get; set; }

        /// <summary>
        /// Checks to see if the EndLine property is set.
        /// </summary>
        internal bool IsSetEndLine() => this.EndLine.HasValue;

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
        /// Gets and sets the property FindingTypes. 
        /// <para>
        /// The finding Types.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 256)]
        public List<string> FindingTypes { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the FindingTypes property is set.
        /// </summary>
        internal bool IsSetFindingTypes() => this.FindingTypes != null && (this.FindingTypes.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property FirstSeenAt. 
        /// <para>
        /// The first Seen At.
        /// </para>
        /// </summary>
        public DateTime? FirstSeenAt { get; set; }

        /// <summary>
        /// Checks to see if the FirstSeenAt property is set.
        /// </summary>
        internal bool IsSetFirstSeenAt() => this.FirstSeenAt.HasValue;

        /// <summary>
        /// Gets and sets the property LineNumber. 
        /// <para>
        /// The line Number.
        /// </para>
        /// </summary>
        public int? LineNumber { get; set; }

        /// <summary>
        /// Checks to see if the LineNumber property is set.
        /// </summary>
        internal bool IsSetLineNumber() => this.LineNumber.HasValue;

        /// <summary>
        /// Gets and sets the property Mitigation. 
        /// <para>
        /// The mitigation.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 65536)]
        public string Mitigation { get; set; }

        /// <summary>
        /// Checks to see if the Mitigation property is set.
        /// </summary>
        internal bool IsSetMitigation() => this.Mitigation != null;

        /// <summary>
        /// Gets and sets the property MitreTechniques. 
        /// <para>
        /// The mitre Techniques.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 256)]
        public List<string> MitreTechniques { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the MitreTechniques property is set.
        /// </summary>
        internal bool IsSetMitreTechniques() => this.MitreTechniques != null && (this.MitreTechniques.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property NotPursuedReason. 
        /// <para>
        /// May be present when status is NOT_PURSUED: why Continuum did not pursue it. Only findings
        /// submitted with CreateCodeFinding are returned when not pursued, so in practice FOCUS_MODE.
        /// </para>
        /// </summary>
        public NotPursuedReason NotPursuedReason { get; set; }

        /// <summary>
        /// Checks to see if the NotPursuedReason property is set.
        /// </summary>
        internal bool IsSetNotPursuedReason() => this.NotPursuedReason != null;

        /// <summary>
        /// Gets and sets the property OcsfClass. 
        /// <para>
        /// The ocsf Class.
        /// </para>
        /// </summary>
        public FindingOcsfClass OcsfClass { get; set; }

        /// <summary>
        /// Checks to see if the OcsfClass property is set.
        /// </summary>
        internal bool IsSetOcsfClass() => this.OcsfClass != null;

        /// <summary>
        /// Gets and sets the property OcsfSchemaVersion. 
        /// <para>
        /// The ocsf Schema Version.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 512)]
        public string OcsfSchemaVersion { get; set; }

        /// <summary>
        /// Checks to see if the OcsfSchemaVersion property is set.
        /// </summary>
        internal bool IsSetOcsfSchemaVersion() => this.OcsfSchemaVersion != null;

        /// <summary>
        /// Gets and sets the property OwaspCategory. 
        /// <para>
        /// The owasp Category.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 512)]
        public string OwaspCategory { get; set; }

        /// <summary>
        /// Checks to see if the OwaspCategory property is set.
        /// </summary>
        internal bool IsSetOwaspCategory() => this.OwaspCategory != null;

        /// <summary>
        /// Gets and sets the property Posture. The compliance posture, for an Application Security
        /// Posture Finding. Absent for a vulnerability finding.
        /// </summary>
        public FindingPosture Posture { get; set; }

        /// <summary>
        /// Checks to see if the Posture property is set.
        /// </summary>
        internal bool IsSetPosture() => this.Posture != null;

        /// <summary>
        /// Gets and sets the property ProductName. 
        /// <para>
        /// The product Name.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 512)]
        public string ProductName { get; set; }

        /// <summary>
        /// Checks to see if the ProductName property is set.
        /// </summary>
        internal bool IsSetProductName() => this.ProductName != null;

        /// <summary>
        /// Gets and sets the property ProductVendorName. 
        /// <para>
        /// The product Vendor Name.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 512)]
        public string ProductVendorName { get; set; }

        /// <summary>
        /// Checks to see if the ProductVendorName property is set.
        /// </summary>
        internal bool IsSetProductVendorName() => this.ProductVendorName != null;

        /// <summary>
        /// Gets and sets the property ProductVersion. 
        /// <para>
        /// The product Version.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 512)]
        public string ProductVersion { get; set; }

        /// <summary>
        /// Checks to see if the ProductVersion property is set.
        /// </summary>
        internal bool IsSetProductVersion() => this.ProductVersion != null;

        /// <summary>
        /// Gets and sets the property RelevantInputs. 
        /// <para>
        /// The relevant Inputs.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 256)]
        public List<string> RelevantInputs { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the RelevantInputs property is set.
        /// </summary>
        internal bool IsSetRelevantInputs() => this.RelevantInputs != null && (this.RelevantInputs.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property RemediationReferences. 
        /// <para>
        /// The remediation References.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 256)]
        public List<string> RemediationReferences { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the RemediationReferences property is set.
        /// </summary>
        internal bool IsSetRemediationReferences() => this.RemediationReferences != null && (this.RemediationReferences.Count > 0 || !AWSConfigs.InitializeCollections);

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
        /// Gets and sets the property Resources. 
        /// <para>
        /// The resources.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 256)]
        public List<FindingResource> Resources { get; set; } = AWSConfigs.InitializeCollections ? new List<FindingResource>() : null;

        /// <summary>
        /// Checks to see if the Resources property is set.
        /// </summary>
        internal bool IsSetResources() => this.Resources != null && (this.Resources.Count > 0 || !AWSConfigs.InitializeCollections);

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
        /// Gets and sets the property SourceStatus. 
        /// <para>
        /// The source Status.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 512)]
        public string SourceStatus { get; set; }

        /// <summary>
        /// Checks to see if the SourceStatus property is set.
        /// </summary>
        internal bool IsSetSourceStatus() => this.SourceStatus != null;

        /// <summary>
        /// Gets and sets the property SourceStatusId. 
        /// <para>
        /// The identifier of the source Status.
        /// </para>
        /// </summary>
        public int? SourceStatusId { get; set; }

        /// <summary>
        /// Checks to see if the SourceStatusId property is set.
        /// </summary>
        internal bool IsSetSourceStatusId() => this.SourceStatusId.HasValue;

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
        /// Gets and sets the property StepsToReproduce. 
        /// <para>
        /// The steps To Reproduce.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 256)]
        public List<string> StepsToReproduce { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the StepsToReproduce property is set.
        /// </summary>
        internal bool IsSetStepsToReproduce() => this.StepsToReproduce != null && (this.StepsToReproduce.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property SubCategory. 
        /// <para>
        /// The sub Category.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 512)]
        public string SubCategory { get; set; }

        /// <summary>
        /// Checks to see if the SubCategory property is set.
        /// </summary>
        internal bool IsSetSubCategory() => this.SubCategory != null;

        /// <summary>
        /// Gets and sets the property Summary. 
        /// <para>
        /// The summary.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 65536)]
        public string Summary { get; set; }

        /// <summary>
        /// Checks to see if the Summary property is set.
        /// </summary>
        internal bool IsSetSummary() => this.Summary != null;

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

        /// <summary>
        /// Gets and sets the property Validation. The validator's assessment. Absent when no
        /// validation ran.
        /// </summary>
        public FindingValidation Validation { get; set; }

        /// <summary>
        /// Checks to see if the Validation property is set.
        /// </summary>
        internal bool IsSetValidation() => this.Validation != null;

        /// <summary>
        /// Gets and sets the property Vulnerabilities. 
        /// <para>
        /// The vulnerabilities.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 256)]
        public List<FindingVulnerability> Vulnerabilities { get; set; } = AWSConfigs.InitializeCollections ? new List<FindingVulnerability>() : null;

        /// <summary>
        /// Checks to see if the Vulnerabilities property is set.
        /// </summary>
        internal bool IsSetVulnerabilities() => this.Vulnerabilities != null && (this.Vulnerabilities.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property VulnerableCode. 
        /// <para>
        /// The vulnerable Code.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 32768)]
        public string VulnerableCode { get; set; }

        /// <summary>
        /// Checks to see if the VulnerableCode property is set.
        /// </summary>
        internal bool IsSetVulnerableCode() => this.VulnerableCode != null;
    }
}
