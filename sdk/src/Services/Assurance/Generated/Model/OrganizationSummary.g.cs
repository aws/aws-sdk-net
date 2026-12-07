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
    /// A summary of a multi-account assessment across an organization.
    /// 
    ///  
    /// <para>
    /// While the assessment is in progress, only <c>totalAccounts</c> and <c>evaluatedAccounts</c>
    /// are populated. When the assessment finishes, the remaining members are populated and
    /// <c>evaluatedAccounts</c> equals <c>totalAccounts</c>.
    /// </para>
    ///  
    /// <para>
    /// Not present for single-account assessments.
    /// </para>
    /// </summary>
    public partial class OrganizationSummary
    {
        /// <summary>
        /// Gets and sets the property EvaluatedAccounts. 
        /// <para>
        /// The number of evaluated member accounts, whether they completed or failed. Together
        /// with <c>totalAccounts</c>, this value shows assessment progress. Equals <c>totalAccounts</c>
        /// when the assessment finalizes.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0)]
        public int? EvaluatedAccounts { get; set; }

        /// <summary>
        /// Checks to see if the EvaluatedAccounts property is set.
        /// </summary>
        internal bool IsSetEvaluatedAccounts() => this.EvaluatedAccounts.HasValue;

        /// <summary>
        /// Gets and sets the property FailedCount. 
        /// <para>
        /// The accounts whose score was exactly 0.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0)]
        public int? FailedCount { get; set; }

        /// <summary>
        /// Checks to see if the FailedCount property is set.
        /// </summary>
        internal bool IsSetFailedCount() => this.FailedCount.HasValue;

        /// <summary>
        /// Gets and sets the property FailedRunCount. 
        /// <para>
        /// The accounts for which the assessment run failed before producing an outcome. These
        /// accounts are excluded from the score.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0)]
        public int? FailedRunCount { get; set; }

        /// <summary>
        /// Checks to see if the FailedRunCount property is set.
        /// </summary>
        internal bool IsSetFailedRunCount() => this.FailedRunCount.HasValue;

        /// <summary>
        /// Gets and sets the property LowestScoringAccounts. 
        /// <para>
        /// The lowest-scoring accounts, ascending by score, at most 5.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 5)]
        public List<AccountOutcome> LowestScoringAccounts { get; set; } = AWSConfigs.InitializeCollections ? new List<AccountOutcome>() : null;

        /// <summary>
        /// Checks to see if the LowestScoringAccounts property is set.
        /// </summary>
        internal bool IsSetLowestScoringAccounts() => this.LowestScoringAccounts != null && (this.LowestScoringAccounts.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property NotApplicableCount. 
        /// <para>
        /// The accounts excluded from the score because the control did not apply (no in-scope
        /// resources).
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0)]
        public int? NotApplicableCount { get; set; }

        /// <summary>
        /// Checks to see if the NotApplicableCount property is set.
        /// </summary>
        internal bool IsSetNotApplicableCount() => this.NotApplicableCount.HasValue;

        /// <summary>
        /// Gets and sets the property PartiallyPassedCount. 
        /// <para>
        /// The accounts scoring strictly between 0 and 100.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0)]
        public int? PartiallyPassedCount { get; set; }

        /// <summary>
        /// Checks to see if the PartiallyPassedCount property is set.
        /// </summary>
        internal bool IsSetPartiallyPassedCount() => this.PartiallyPassedCount.HasValue;

        /// <summary>
        /// Gets and sets the property PassedCount. 
        /// <para>
        /// The accounts whose score was exactly 100.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0)]
        public int? PassedCount { get; set; }

        /// <summary>
        /// Checks to see if the PassedCount property is set.
        /// </summary>
        internal bool IsSetPassedCount() => this.PassedCount.HasValue;

        /// <summary>
        /// Gets and sets the property TotalAccounts. 
        /// <para>
        /// The total number of member accounts included in the assessment.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0)]
        public int? TotalAccounts { get; set; }

        /// <summary>
        /// Checks to see if the TotalAccounts property is set.
        /// </summary>
        internal bool IsSetTotalAccounts() => this.TotalAccounts.HasValue;
    }
}
