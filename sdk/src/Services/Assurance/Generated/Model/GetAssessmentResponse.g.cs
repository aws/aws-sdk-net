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
    /// This is the response object from the GetAssessment operation.
    /// </summary>
    public partial class GetAssessmentResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property AssessmentId. 
        /// <para>
        /// The identifier of the assessment.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 128)]
        public string AssessmentId { get; set; }

        /// <summary>
        /// Checks to see if the AssessmentId property is set.
        /// </summary>
        internal bool IsSetAssessmentId() => this.AssessmentId != null;

        /// <summary>
        /// Gets and sets the property Context. 
        /// <para>
        /// The optional user-provided context or guidance for the assessment evaluation.
        /// </para>
        /// </summary>
        public string Context { get; set; }

        /// <summary>
        /// Checks to see if the Context property is set.
        /// </summary>
        internal bool IsSetContext() => this.Context != null;

        /// <summary>
        /// Gets and sets the property ControlId. 
        /// <para>
        /// The control identifier. Optional. If omitted, the operation applies to the full framework.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 256)]
        public string ControlId { get; set; }

        /// <summary>
        /// Checks to see if the ControlId property is set.
        /// </summary>
        internal bool IsSetControlId() => this.ControlId != null;

        /// <summary>
        /// Gets and sets the property CreatedAt. 
        /// <para>
        /// The timestamp when the assessment was created.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Checks to see if the CreatedAt property is set.
        /// </summary>
        internal bool IsSetCreatedAt() => this.CreatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property Environment. 
        /// <para>
        /// The name of the governance environment the assessment belongs to.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 3, Max = 36)]
        public string Environment { get; set; }

        /// <summary>
        /// Checks to see if the Environment property is set.
        /// </summary>
        internal bool IsSetEnvironment() => this.Environment != null;

        /// <summary>
        /// Gets and sets the property Framework. 
        /// <para>
        /// The name of the compliance framework.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 256)]
        public string Framework { get; set; }

        /// <summary>
        /// Checks to see if the Framework property is set.
        /// </summary>
        internal bool IsSetFramework() => this.Framework != null;

        /// <summary>
        /// Gets and sets the property FrameworkVersion. 
        /// <para>
        /// The version of the compliance framework.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string FrameworkVersion { get; set; }

        /// <summary>
        /// Checks to see if the FrameworkVersion property is set.
        /// </summary>
        internal bool IsSetFrameworkVersion() => this.FrameworkVersion != null;

        /// <summary>
        /// Gets and sets the property OrganizationSummary. 
        /// <para>
        /// A summary of the assessment across an organization. While the assessment is IN_PROGRESS,
        /// <c>totalAccounts</c> and <c>evaluatedAccounts</c> report progress; the full summary
        /// is available once the assessment finalizes. Omitted for single-account assessments.
        /// </para>
        /// </summary>
        public OrganizationSummary OrganizationSummary { get; set; }

        /// <summary>
        /// Checks to see if the OrganizationSummary property is set.
        /// </summary>
        internal bool IsSetOrganizationSummary() => this.OrganizationSummary != null;

        /// <summary>
        /// Gets and sets the property OutcomePercentage. 
        /// <para>
        /// The numeric percentage score of the assessment outcome.
        /// </para>
        /// </summary>
        public float? OutcomePercentage { get; set; }

        /// <summary>
        /// Checks to see if the OutcomePercentage property is set.
        /// </summary>
        internal bool IsSetOutcomePercentage() => this.OutcomePercentage.HasValue;

        /// <summary>
        /// Gets and sets the property Project. 
        /// <para>
        /// The name of the project.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 256)]
        public string Project { get; set; }

        /// <summary>
        /// Checks to see if the Project property is set.
        /// </summary>
        internal bool IsSetProject() => this.Project != null;

        /// <summary>
        /// Gets and sets the property Result. 
        /// <para>
        /// The detailed result of the assessment.
        /// </para>
        /// </summary>
        [AWSProperty(Sensitive = true)]
        public string Result { get; set; }

        /// <summary>
        /// Checks to see if the Result property is set.
        /// </summary>
        internal bool IsSetResult() => this.Result != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The canonical state of the assessment.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public AssessmentStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property Trigger. 
        /// <para>
        /// The event that started the assessment. The <c>trigger</c> field of the <c>StartAssessment</c>
        /// event in your AWS CloudTrail logs has the same value.
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>SCHEDULE</c> – The framework's assessment schedule.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>DETECTED_CHANGE</c> – A relevant change to your resources.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>USER_ACTION</c> – A <c>StartAssessment</c> call.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// This field is empty for assessments that ran before this value was available, or if
        /// the value isn't available for your account.
        /// </para>
        /// </summary>
        public AssessmentTrigger Trigger { get; set; }

        /// <summary>
        /// Checks to see if the Trigger property is set.
        /// </summary>
        internal bool IsSetTrigger() => this.Trigger != null;

        /// <summary>
        /// Gets and sets the property UpdatedAt. 
        /// <para>
        /// The timestamp when the assessment was last updated.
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
