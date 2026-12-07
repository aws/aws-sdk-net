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
    /// Container for the parameters to the AddCandidate operation. Adds a candidate and its
    /// evaluation metrics to a leaderboard, or adds evaluation metrics to an existing candidate.
    /// <para> The candidate configuration (<c>CandidateConfig</c>) identifies the candidate.
    /// SageMaker derives the <c>CandidateId</c> from the configuration, so the same configuration
    /// always produces the same <c>CandidateId</c> on a leaderboard. The display name and
    /// labels aren't part of the identity. </para> <para> If a candidate with the same configuration
    /// already exists on the leaderboard, <c>AddCandidate</c> updates it as follows: </para>
    /// <ul> <li> <para> Adds the evaluation metrics in the request to the candidate's existing
    /// metrics. </para> </li> <li> <para> Replaces the candidate's labels if you specify
    /// <c>Labels</c>. If you don't specify <c>Labels</c>, the existing labels are kept. </para>
    /// </li> <li> <para> Keeps the existing display name. <c>DisplayName</c> takes effect
    /// only when the candidate is created. </para> </li> </ul>
    /// </summary>
    public partial class AddCandidateRequest : AmazonSageMakerRequest
    {
        /// <summary>
        /// Gets and sets the property CandidateConfig. 
        /// <para>
        /// The configuration that identifies the candidate. Candidates with the same configuration
        /// have the same <c>CandidateId</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public LeaderboardCandidateConfig CandidateConfig { get; set; }

        /// <summary>
        /// Checks to see if the CandidateConfig property is set.
        /// </summary>
        internal bool IsSetCandidateConfig() => this.CandidateConfig != null;

        /// <summary>
        /// Gets and sets the property ClientToken. 
        /// <para>
        /// A unique, case-sensitive identifier for the request. If you don't specify a client
        /// token, the Amazon Web Services SDKs and the Amazon Web Services CLI generate one for
        /// you.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string ClientToken { get; set; }

        /// <summary>
        /// Checks to see if the ClientToken property is set.
        /// </summary>
        internal bool IsSetClientToken() => this.ClientToken != null;

        /// <summary>
        /// Gets and sets the property DisplayName. 
        /// <para>
        /// A display name for the candidate. SageMaker uses this value only when it creates the
        /// candidate. If the candidate already exists, SageMaker keeps its existing display name.
        /// The display name can't contain control characters or format characters.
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
        /// The evaluation metrics to add to the candidate, grouped by evaluation criterion.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 100)]
        public List<LeaderboardEvaluationResult> EvaluationResults { get; set; } = AWSConfigs.InitializeCollections ? new List<LeaderboardEvaluationResult>() : null;

        /// <summary>
        /// Checks to see if the EvaluationResults property is set.
        /// </summary>
        internal bool IsSetEvaluationResults() => this.EvaluationResults != null && (this.EvaluationResults.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Labels. 
        /// <para>
        /// Key-value pairs that describe the candidate. Labels aren't part of the candidate's
        /// identity. If the candidate already exists, these labels replace its existing labels.
        /// To remove all labels, specify an empty map. If you don't specify labels, the existing
        /// labels are kept. Label keys and values can contain only Unicode letters, numbers,
        /// spaces, and the following characters: <c>_ . : / = + - @</c>.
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
        /// Gets and sets the property LeaderboardArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the leaderboard to add the candidate to.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 20, Max = 2048)]
        public string LeaderboardArn { get; set; }

        /// <summary>
        /// Checks to see if the LeaderboardArn property is set.
        /// </summary>
        internal bool IsSetLeaderboardArn() => this.LeaderboardArn != null;
    }
}
