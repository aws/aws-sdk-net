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
    /// An evaluator that a run is scored with.
    /// </summary>
    public partial class ExperimentEvaluator
    {
        /// <summary>
        /// Gets and sets the property EvaluatorId. The ID of the evaluator, unique among the
        /// run's evaluators. The run's rule and case results refer to the evaluator by this ID.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 256)]
        public string EvaluatorId { get; set; }

        /// <summary>
        /// Checks to see if the EvaluatorId property is set.
        /// </summary>
        internal bool IsSetEvaluatorId() => this.EvaluatorId != null;

        /// <summary>
        /// Gets and sets the property RatingScale. The kind of result the evaluator produces.
        /// Must be NUMERIC when the run's rule has an evaluatorAverage gate on this evaluator.
        /// When set, a case criterion's threshold must match it: minScore or maxScore for NUMERIC,
        /// passLabels for CATEGORICAL.
        /// </summary>
        public RatingScale RatingScale { get; set; }

        /// <summary>
        /// Checks to see if the RatingScale property is set.
        /// </summary>
        internal bool IsSetRatingScale() => this.RatingScale != null;

        /// <summary>
        /// Gets and sets the property ScoreDirection. Whether a higher or a lower score is better
        /// for the evaluator. The default is HIGHER_IS_BETTER. A case criterion and an evaluatorAverage
        /// gate on this evaluator must follow it: minScore and min for HIGHER_IS_BETTER, maxScore
        /// and max for LOWER_IS_BETTER. When the run is compared with a control, a score that
        /// moves the other way counts as a regression. Not valid when ratingScale is CATEGORICAL.
        /// </summary>
        public ScoreDirection ScoreDirection { get; set; }

        /// <summary>
        /// Checks to see if the ScoreDirection property is set.
        /// </summary>
        internal bool IsSetScoreDirection() => this.ScoreDirection != null;
    }
}
