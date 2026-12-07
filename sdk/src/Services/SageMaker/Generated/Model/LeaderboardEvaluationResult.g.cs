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
    /// The result of evaluating a candidate against one evaluation criterion.
    /// </summary>
    public partial class LeaderboardEvaluationResult
    {
        /// <summary>
        /// Gets and sets the property CriterionName. 
        /// <para>
        /// The name of the evaluation criterion.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string CriterionName { get; set; }

        /// <summary>
        /// Checks to see if the CriterionName property is set.
        /// </summary>
        internal bool IsSetCriterionName() => this.CriterionName != null;

        /// <summary>
        /// Gets and sets the property IngestedAt. 
        /// <para>
        /// When SageMaker added the result to the leaderboard. SageMaker sets this value. If
        /// you specify it in <c>AddCandidate</c>, SageMaker ignores it.
        /// </para>
        /// </summary>
        public DateTime? IngestedAt { get; set; }

        /// <summary>
        /// Checks to see if the IngestedAt property is set.
        /// </summary>
        internal bool IsSetIngestedAt() => this.IngestedAt.HasValue;

        /// <summary>
        /// Gets and sets the property Metrics. 
        /// <para>
        /// The metric values for the criterion, as a map of metric name to value.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 100)]
        public Dictionary<string, double> Metrics { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, double>() : null;

        /// <summary>
        /// Checks to see if the Metrics property is set.
        /// </summary>
        internal bool IsSetMetrics() => this.Metrics != null && (this.Metrics.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Producer. 
        /// <para>
        /// The source that produced the evaluation result.
        /// </para>
        /// </summary>
        public LeaderboardCandidateProducer Producer { get; set; }

        /// <summary>
        /// Checks to see if the Producer property is set.
        /// </summary>
        internal bool IsSetProducer() => this.Producer != null;

        /// <summary>
        /// Gets and sets the property RecordedAt. 
        /// <para>
        /// When the evaluation result was produced. <c>ListCandidates</c> uses this value to
        /// find the candidate's most recent evaluation run.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? RecordedAt { get; set; }

        /// <summary>
        /// Checks to see if the RecordedAt property is set.
        /// </summary>
        internal bool IsSetRecordedAt() => this.RecordedAt.HasValue;

        /// <summary>
        /// Gets and sets the property References. 
        /// <para>
        /// Key-value pairs that link the result to related resources. Keys can contain only Unicode
        /// letters, numbers, spaces, and the following characters: <c>_ . : / = + - @</c>. Values
        /// can't contain control characters or format characters.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 20)]
        public Dictionary<string, string> References { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, string>() : null;

        /// <summary>
        /// Checks to see if the References property is set.
        /// </summary>
        internal bool IsSetReferences() => this.References != null && (this.References.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property SourceId. 
        /// <para>
        /// The ID that the producer's system, such as MLflow, assigns to the evaluation run that
        /// produced the result. The ID must begin with a letter or number and can contain only
        /// letters, numbers, hyphens (-), and underscores (_).
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 256)]
        public string SourceId { get; set; }

        /// <summary>
        /// Checks to see if the SourceId property is set.
        /// </summary>
        internal bool IsSetSourceId() => this.SourceId != null;

        /// <summary>
        /// Gets and sets the property SourceUrl. 
        /// <para>
        /// A URL where you can view the evaluation run that produced the result. The URL must
        /// begin with <c>https://</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 2048)]
        public string SourceUrl { get; set; }

        /// <summary>
        /// Checks to see if the SourceUrl property is set.
        /// </summary>
        internal bool IsSetSourceUrl() => this.SourceUrl != null;
    }
}
