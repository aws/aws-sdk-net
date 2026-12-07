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
    /// The metrics for one evaluation criterion from a candidate's most recent evaluation
    /// run, as returned by <c>ListCandidates</c>.
    /// </summary>
    public partial class LeaderboardCandidateEvaluationResult
    {
        /// <summary>
        /// Gets and sets the property CriterionName. 
        /// <para>
        /// The name of the evaluation criterion.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string CriterionName { get; set; }

        /// <summary>
        /// Checks to see if the CriterionName property is set.
        /// </summary>
        internal bool IsSetCriterionName() => this.CriterionName != null;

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
        [AWSProperty(Min = 1, Max = 100)]
        public Dictionary<string, double> Metrics { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, double>() : null;

        /// <summary>
        /// Checks to see if the Metrics property is set.
        /// </summary>
        internal bool IsSetMetrics() => this.Metrics != null && (this.Metrics.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property RecordedAt. 
        /// <para>
        /// When the evaluation result was produced.
        /// </para>
        /// </summary>
        public DateTime? RecordedAt { get; set; }

        /// <summary>
        /// Checks to see if the RecordedAt property is set.
        /// </summary>
        internal bool IsSetRecordedAt() => this.RecordedAt.HasValue;

        /// <summary>
        /// Gets and sets the property SourceId. 
        /// <para>
        /// The identifier of the source run that produced the result, such as an MLflow run ID.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 256)]
        public string SourceId { get; set; }

        /// <summary>
        /// Checks to see if the SourceId property is set.
        /// </summary>
        internal bool IsSetSourceId() => this.SourceId != null;
    }
}
