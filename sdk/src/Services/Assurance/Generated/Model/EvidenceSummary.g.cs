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

namespace Amazon.Assurance.Model
{
    /// <summary>
    /// Summary view of an evidence item in list results.
    /// </summary>
    public partial class EvidenceSummary
    {
        /// <summary>
        /// Gets and sets the property ConnectionType. 
        /// <para>
        /// The environment connection type used to read this reference evidence. Absent for direct
        /// uploads.
        /// </para>
        /// </summary>
        public ConnectionType ConnectionType { get; set; }

        /// <summary>
        /// Checks to see if the ConnectionType property is set.
        /// </summary>
        internal bool IsSetConnectionType() => this.ConnectionType != null;

        /// <summary>
        /// Gets and sets the property CreatedAt. 
        /// <para>
        /// The timestamp when the evidence was created.
        /// </para>
        /// </summary>
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Checks to see if the CreatedAt property is set.
        /// </summary>
        internal bool IsSetCreatedAt() => this.CreatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property EvidenceId. 
        /// <para>
        /// The unique identifier of the evidence item.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string EvidenceId { get; set; }

        /// <summary>
        /// Checks to see if the EvidenceId property is set.
        /// </summary>
        internal bool IsSetEvidenceId() => this.EvidenceId != null;

        /// <summary>
        /// Gets and sets the property LastAutoAnalysisStartedAt. 
        /// <para>
        /// The time when the most recent automatic linking analysis of this evidence version
        /// started. For the result, see <c>status</c>. This field is absent if no analysis of
        /// this version has started.
        /// </para>
        /// </summary>
        public DateTime? LastAutoAnalysisStartedAt { get; set; }

        /// <summary>
        /// Checks to see if the LastAutoAnalysisStartedAt property is set.
        /// </summary>
        internal bool IsSetLastAutoAnalysisStartedAt() => this.LastAutoAnalysisStartedAt.HasValue;

        /// <summary>
        /// Gets and sets the property LinkMode. 
        /// <para>
        /// The auto-linking mode in effect for the evidence. AWS Assurance sets it when you add
        /// the evidence, or sets it to <c>AUTO</c> when you start a new analysis with <c>UpdateEvidence</c>.
        /// </para>
        /// </summary>
        public LinkMode LinkMode { get; set; }

        /// <summary>
        /// Checks to see if the LinkMode property is set.
        /// </summary>
        internal bool IsSetLinkMode() => this.LinkMode != null;

        /// <summary>
        /// Gets and sets the property LinkedControls. 
        /// <para>
        /// The controls this evidence is linked to.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 100)]
        public List<ControlReferenceDetail> LinkedControls { get; set; } = AWSConfigs.InitializeCollections ? new List<ControlReferenceDetail>() : null;

        /// <summary>
        /// Checks to see if the LinkedControls property is set.
        /// </summary>
        internal bool IsSetLinkedControls() => this.LinkedControls != null && (this.LinkedControls.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Project. 
        /// <para>
        /// The name of the project.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 256)]
        public string Project { get; set; }

        /// <summary>
        /// Checks to see if the Project property is set.
        /// </summary>
        internal bool IsSetProject() => this.Project != null;

        /// <summary>
        /// Gets and sets the property Purpose. 
        /// <para>
        /// What the evidence is for. AWS Assurance sets the purpose when you add the evidence.
        /// </para>
        /// </summary>
        public EvidencePurpose Purpose { get; set; }

        /// <summary>
        /// Checks to see if the Purpose property is set.
        /// </summary>
        internal bool IsSetPurpose() => this.Purpose != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The current status of the evidence item.
        /// </para>
        /// </summary>
        public EvidenceStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property Title. 
        /// <para>
        /// The human-readable title of the evidence.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true, Min = 1, Max = 1024)]
        public string Title { get; set; }

        /// <summary>
        /// Checks to see if the Title property is set.
        /// </summary>
        internal bool IsSetTitle() => this.Title != null;

        /// <summary>
        /// Gets and sets the property UpdatedAt. 
        /// <para>
        /// The timestamp when the evidence was last updated.
        /// </para>
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Checks to see if the UpdatedAt property is set.
        /// </summary>
        internal bool IsSetUpdatedAt() => this.UpdatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property UploadedBy. 
        /// <para>
        /// The principal that supplied this evidence.
        /// </para>
        /// </summary>
        public string UploadedBy { get; set; }

        /// <summary>
        /// Checks to see if the UploadedBy property is set.
        /// </summary>
        internal bool IsSetUploadedBy() => this.UploadedBy != null;

        /// <summary>
        /// Gets and sets the property Version. 
        /// <para>
        /// The version number of the evidence.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public int? Version { get; set; }

        /// <summary>
        /// Checks to see if the Version property is set.
        /// </summary>
        internal bool IsSetVersion() => this.Version.HasValue;
    }
}
