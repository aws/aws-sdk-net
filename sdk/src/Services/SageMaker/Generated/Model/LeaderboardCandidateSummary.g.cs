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

namespace Amazon.SageMaker.Model
{
    /// <summary>
    /// A candidate in a <c>ListCandidates</c> response.
    /// </summary>
    public partial class LeaderboardCandidateSummary
    {
        /// <summary>
        /// Gets and sets the property CandidateConfig. 
        /// <para>
        /// The configuration that identifies the candidate.
        /// </para>
        /// </summary>
        public LeaderboardCandidateConfig CandidateConfig { get; set; }

        /// <summary>
        /// Checks to see if the CandidateConfig property is set.
        /// </summary>
        internal bool IsSetCandidateConfig() => this.CandidateConfig != null;

        /// <summary>
        /// Gets and sets the property CandidateId. 
        /// <para>
        /// The ID of the candidate.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string CandidateId { get; set; }

        /// <summary>
        /// Checks to see if the CandidateId property is set.
        /// </summary>
        internal bool IsSetCandidateId() => this.CandidateId != null;

        /// <summary>
        /// Gets and sets the property DisplayName. 
        /// <para>
        /// The display name of the candidate.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 256)]
        public string DisplayName { get; set; }

        /// <summary>
        /// Checks to see if the DisplayName property is set.
        /// </summary>
        internal bool IsSetDisplayName() => this.DisplayName != null;

        /// <summary>
        /// Gets and sets the property EvaluationResults. 
        /// <para>
        /// For each evaluation criterion, the metrics from the candidate's most recent evaluation
        /// run.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 100)]
        public List<LeaderboardCandidateEvaluationResult> EvaluationResults { get; set; } = AWSConfigs.InitializeCollections ? new List<LeaderboardCandidateEvaluationResult>() : null;

        /// <summary>
        /// Checks to see if the EvaluationResults property is set.
        /// </summary>
        internal bool IsSetEvaluationResults() => this.EvaluationResults != null && (this.EvaluationResults.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Labels. 
        /// <para>
        /// The labels of the candidate.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 50)]
        public Dictionary<string, string> Labels { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, string>() : null;

        /// <summary>
        /// Checks to see if the Labels property is set.
        /// </summary>
        internal bool IsSetLabels() => this.Labels != null && (this.Labels.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
