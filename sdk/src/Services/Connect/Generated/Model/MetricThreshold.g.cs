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

namespace Amazon.Connect.Model
{
    /// <summary>
    /// A threshold on a metric.
    /// </summary>
    public partial class MetricThreshold
    {
        /// <summary>
        /// Gets and sets the property Comparison. 
        /// <para>
        /// The comparison operator. Valid values: <c>LESSER</c> | <c>LESSER_OR_EQUAL</c> | <c>GREATER</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public MetricThresholdComparison Comparison { get; set; }

        /// <summary>
        /// Checks to see if the Comparison property is set.
        /// </summary>
        internal bool IsSetComparison() => this.Comparison != null;

        /// <summary>
        /// Gets and sets the property ThresholdValue. 
        /// <para>
        /// The threshold value.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public double? ThresholdValue { get; set; }

        /// <summary>
        /// Checks to see if the ThresholdValue property is set.
        /// </summary>
        internal bool IsSetThresholdValue() => this.ThresholdValue.HasValue;

        /// <summary>
        /// Gets and sets the property Unit. 
        /// <para>
        /// The unit of the threshold value. Valid values: <c>SECONDS</c> | <c>MINUTES</c> | <c>HOURS</c>
        /// | <c>DAYS</c>.
        /// </para>
        /// </summary>
        public AnalyticsWidgetUnit Unit { get; set; }

        /// <summary>
        /// Checks to see if the Unit property is set.
        /// </summary>
        internal bool IsSetUnit() => this.Unit != null;
    }
}
