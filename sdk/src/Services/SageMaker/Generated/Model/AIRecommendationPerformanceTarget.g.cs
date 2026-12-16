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
    /// The performance targets for an AI recommendation job.
    /// </summary>
    public partial class AIRecommendationPerformanceTarget
    {
        /// <summary>
        /// Gets and sets the property Constraints. 
        /// <para>
        /// An array with one performance constraint: the metric recommendations are ranked by
        /// or, where numeric performance targets are enabled, a <c>Target</c> they must meet.
        /// A job with a numeric performance target can use up to 3 instance types, including
        /// the instance types from your capacity reservations. With <c>AdapterSource</c>, a <c>Target</c>
        /// on <c>ttft-ms</c>, <c>throughput</c>, or <c>cost</c> isn't applied, and a <c>Target</c>
        /// on any other metric is rejected.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true)]
        public List<AIRecommendationConstraint> Constraints { get; set; } = AWSConfigs.InitializeCollections ? new List<AIRecommendationConstraint>() : null;

        /// <summary>
        /// Checks to see if the Constraints property is set.
        /// </summary>
        internal bool IsSetConstraints() => this.Constraints != null && (this.Constraints.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
