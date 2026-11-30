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
    /// This is the response object from the GetCandidate operation.
    /// </summary>
    public partial class GetCandidateResponse : AmazonWebServiceResponse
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
        /// Gets and sets the property CreationTime. 
        /// <para>
        /// When the candidate was added to the leaderboard.
        /// </para>
        /// </summary>
        public DateTime? CreationTime { get; set; }

        /// <summary>
        /// Checks to see if the CreationTime property is set.
        /// </summary>
        internal bool IsSetCreationTime() => this.CreationTime.HasValue;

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
        /// All of the evaluation metrics that were added to the candidate, grouped by evaluation
        /// criterion.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 100)]
        public List<LeaderboardEvaluationResult> EvaluationResults { get; set; } = AWSConfigs.InitializeCollections ? new List<LeaderboardEvaluationResult>() : null;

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

        /// <summary>
        /// Gets and sets the property LastModifiedTime. 
        /// <para>
        /// When the candidate was last modified.
        /// </para>
        /// </summary>
        public DateTime? LastModifiedTime { get; set; }

        /// <summary>
        /// Checks to see if the LastModifiedTime property is set.
        /// </summary>
        internal bool IsSetLastModifiedTime() => this.LastModifiedTime.HasValue;

        /// <summary>
        /// Gets and sets the property LeaderboardArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the leaderboard that the candidate belongs to.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 20, Max = 2048)]
        public string LeaderboardArn { get; set; }

        /// <summary>
        /// Checks to see if the LeaderboardArn property is set.
        /// </summary>
        internal bool IsSetLeaderboardArn() => this.LeaderboardArn != null;
    }
}
