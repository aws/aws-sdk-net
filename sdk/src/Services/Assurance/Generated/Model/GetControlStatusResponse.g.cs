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
    /// This is the response object from the GetControlStatus operation.
    /// </summary>
    public partial class GetControlStatusResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property ApplicableRequirementCount. 
        /// <para>
        /// The number of the control's requirements that apply to the project.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public int? ApplicableRequirementCount { get; set; }

        /// <summary>
        /// Checks to see if the ApplicableRequirementCount property is set.
        /// </summary>
        internal bool IsSetApplicableRequirementCount() => this.ApplicableRequirementCount.HasValue;

        /// <summary>
        /// Gets and sets the property ControlGroupId. 
        /// <para>
        /// The identifier of the control group that contains the control. Absent when the control
        /// isn't in a control group.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 256)]
        public string ControlGroupId { get; set; }

        /// <summary>
        /// Checks to see if the ControlGroupId property is set.
        /// </summary>
        internal bool IsSetControlGroupId() => this.ControlGroupId != null;

        /// <summary>
        /// Gets and sets the property ControlId. 
        /// <para>
        /// The identifier of the control.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 256)]
        public string ControlId { get; set; }

        /// <summary>
        /// Checks to see if the ControlId property is set.
        /// </summary>
        internal bool IsSetControlId() => this.ControlId != null;

        /// <summary>
        /// Gets and sets the property ExcludedRequirementCount. 
        /// <para>
        /// The number of the control's requirements whose status is <c>not_applicable</c>. The
        /// count includes requirements that you declare not applicable, directly or through the
        /// control. It also includes requirements that the assessment determines don't apply.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public int? ExcludedRequirementCount { get; set; }

        /// <summary>
        /// Checks to see if the ExcludedRequirementCount property is set.
        /// </summary>
        internal bool IsSetExcludedRequirementCount() => this.ExcludedRequirementCount.HasValue;

        /// <summary>
        /// Gets and sets the property LastAssessedAt. 
        /// <para>
        /// The time when the most recent assessment of the control was last updated.
        /// </para>
        /// </summary>
        public DateTime? LastAssessedAt { get; set; }

        /// <summary>
        /// Checks to see if the LastAssessedAt property is set.
        /// </summary>
        internal bool IsSetLastAssessedAt() => this.LastAssessedAt.HasValue;

        /// <summary>
        /// Gets and sets the property LastAssessmentId. 
        /// <para>
        /// The identifier of the most recent assessment of the control in the project. Absent
        /// if no assessment has run for the control.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 128)]
        public string LastAssessmentId { get; set; }

        /// <summary>
        /// Checks to see if the LastAssessmentId property is set.
        /// </summary>
        internal bool IsSetLastAssessmentId() => this.LastAssessmentId != null;

        /// <summary>
        /// Gets and sets the property LastAssessmentStatus. 
        /// <para>
        /// The state of the most recent assessment of the control.
        /// </para>
        /// </summary>
        public AssessmentStatus LastAssessmentStatus { get; set; }

        /// <summary>
        /// Checks to see if the LastAssessmentStatus property is set.
        /// </summary>
        internal bool IsSetLastAssessmentStatus() => this.LastAssessmentStatus != null;

        /// <summary>
        /// Gets and sets the property OutcomePercentage. 
        /// <para>
        /// The compliance percentage that the most recent assessment of the control calculated.
        /// A decision that you declare after that assessment doesn't change this value. The next
        /// assessment calculates a new percentage. Absent when <c>status</c> is <c>NOT_ASSESSED</c>
        /// or <c>NOT_APPLICABLE</c>.
        /// </para>
        /// </summary>
        public double? OutcomePercentage { get; set; }

        /// <summary>
        /// Checks to see if the OutcomePercentage property is set.
        /// </summary>
        internal bool IsSetOutcomePercentage() => this.OutcomePercentage.HasValue;

        /// <summary>
        /// Gets and sets the property RequirementStatuses. 
        /// <para>
        /// The effective status of each of the control's requirements, including requirements
        /// that are not applicable.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Max = 100)]
        public List<RequirementStatus> RequirementStatuses { get; set; } = AWSConfigs.InitializeCollections ? new List<RequirementStatus>() : null;

        /// <summary>
        /// Checks to see if the RequirementStatuses property is set.
        /// </summary>
        internal bool IsSetRequirementStatuses() => this.RequirementStatuses != null && (this.RequirementStatuses.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The effective compliance status of the control. Valid values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>COMPLIANT</c> or <c>NEEDS_ATTENTION</c> – Based on the compliance percentage that
        /// the most recent assessment calculated.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>NOT_APPLICABLE</c> – The control, or every one of its requirements, is not applicable
        /// to the project.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>NOT_ASSESSED</c> – The most recent assessment hasn't finished, ended in an error,
        /// or found no outcome for any applicable requirement.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true)]
        public ComplianceStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property StatusOverride. 
        /// <para>
        /// The decision declared on the control itself. Absent when no decision is declared on
        /// the control. Decisions on individual requirements are returned in <c>requirementStatuses</c>.
        /// </para>
        /// </summary>
        public StatusOverride StatusOverride { get; set; }

        /// <summary>
        /// Checks to see if the StatusOverride property is set.
        /// </summary>
        internal bool IsSetStatusOverride() => this.StatusOverride != null;
    }
}
