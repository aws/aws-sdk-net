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

namespace Amazon.CloudWatchOmni.Model
{
    /// <summary>
    /// Statistics for one of the run's evaluators across the run's cases.
    /// </summary>
    public partial class EvaluatorMetric
    {
        /// <summary>
        /// Gets and sets the property Average. The average score across the scored cases, for
        /// a numeric evaluator.
        /// </summary>
        public double? Average { get; set; }

        /// <summary>
        /// Checks to see if the Average property is set.
        /// </summary>
        internal bool IsSetAverage() => this.Average.HasValue;

        /// <summary>
        /// Gets and sets the property EvaluatorId. The ID of the evaluator.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 256)]
        public string EvaluatorId { get; set; }

        /// <summary>
        /// Checks to see if the EvaluatorId property is set.
        /// </summary>
        internal bool IsSetEvaluatorId() => this.EvaluatorId != null;

        /// <summary>
        /// Gets and sets the property LabelCounts. The number of cases with each label, for a
        /// categorical evaluator.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 17)]
        public Dictionary<string, int> LabelCounts { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, int>() : null;

        /// <summary>
        /// Checks to see if the LabelCounts property is set.
        /// </summary>
        internal bool IsSetLabelCounts() => this.LabelCounts != null && (this.LabelCounts.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Max. The highest score across the scored cases, for a numeric
        /// evaluator.
        /// </summary>
        public double? Max { get; set; }

        /// <summary>
        /// Checks to see if the Max property is set.
        /// </summary>
        internal bool IsSetMax() => this.Max.HasValue;

        /// <summary>
        /// Gets and sets the property Min. The lowest score across the scored cases, for a numeric
        /// evaluator.
        /// </summary>
        public double? Min { get; set; }

        /// <summary>
        /// Checks to see if the Min property is set.
        /// </summary>
        internal bool IsSetMin() => this.Min.HasValue;

        /// <summary>
        /// Gets and sets the property PassedCount. The number of cases that met the rule's criterion
        /// for this evaluator. Runs with a rule only.
        /// </summary>
        public int? PassedCount { get; set; }

        /// <summary>
        /// Checks to see if the PassedCount property is set.
        /// </summary>
        internal bool IsSetPassedCount() => this.PassedCount.HasValue;

        /// <summary>
        /// Gets and sets the property ScoredCount. The number of cases the evaluator scored.
        /// </summary>
        public int? ScoredCount { get; set; }

        /// <summary>
        /// Checks to see if the ScoredCount property is set.
        /// </summary>
        internal bool IsSetScoredCount() => this.ScoredCount.HasValue;
    }
}
