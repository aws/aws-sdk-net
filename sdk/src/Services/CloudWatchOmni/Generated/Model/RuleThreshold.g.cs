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
    /// The pass threshold for an evaluator. Specify exactly one of minScore, for a numeric
    /// evaluator whose scoreDirection is HIGHER_IS_BETTER, maxScore, for a numeric evaluator
    /// whose scoreDirection is LOWER_IS_BETTER, or passLabels, for a categorical evaluator.
    /// </summary>
    public partial class RuleThreshold
    {
        /// <summary>
        /// Gets and sets the property MaxScore. The maximum passing score, for a numeric evaluator
        /// whose scoreDirection is LOWER_IS_BETTER. A finite number from -1e9 to 1e9.
        /// </summary>
        public double? MaxScore { get; set; }

        /// <summary>
        /// Checks to see if the MaxScore property is set.
        /// </summary>
        internal bool IsSetMaxScore() => this.MaxScore.HasValue;

        /// <summary>
        /// Gets and sets the property MinScore. The minimum passing score, for a numeric evaluator.
        /// A finite number from -1e9 to 1e9.
        /// </summary>
        public double? MinScore { get; set; }

        /// <summary>
        /// Checks to see if the MinScore property is set.
        /// </summary>
        internal bool IsSetMinScore() => this.MinScore.HasValue;

        /// <summary>
        /// Gets and sets the property PassLabels. The labels that pass, for a categorical evaluator.
        /// From 1 to 16 labels, each up to 256 characters.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 16)]
        public List<string> PassLabels { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the PassLabels property is set.
        /// </summary>
        internal bool IsSetPassLabels() => this.PassLabels != null && (this.PassLabels.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
