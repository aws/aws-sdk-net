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
    /// A metric that is used inside a metric expression.
    /// </summary>
    public partial class AnalyticsMetricExpressionComponent
    {
        /// <summary>
        /// Gets and sets the property Alias. 
        /// <para>
        /// The alias that is used for the metric in the expression.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 128)]
        public string Alias { get; set; }

        /// <summary>
        /// Checks to see if the Alias property is set.
        /// </summary>
        internal bool IsSetAlias() => this.Alias != null;

        /// <summary>
        /// Gets and sets the property DropLastGrouping. 
        /// <para>
        /// Specifies whether to drop the last grouping for this component.
        /// </para>
        /// </summary>
        public bool? DropLastGrouping { get; set; }

        /// <summary>
        /// Checks to see if the DropLastGrouping property is set.
        /// </summary>
        internal bool IsSetDropLastGrouping() => this.DropLastGrouping.HasValue;

        /// <summary>
        /// Gets and sets the property MetricFilters. 
        /// <para>
        /// The filters of the metric.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 2)]
        public List<MetricFilterV2> MetricFilters { get; set; } = AWSConfigs.InitializeCollections ? new List<MetricFilterV2>() : null;

        /// <summary>
        /// Checks to see if the MetricFilters property is set.
        /// </summary>
        internal bool IsSetMetricFilters() => this.MetricFilters != null && (this.MetricFilters.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property MetricId. 
        /// <para>
        /// The identifier of the metric.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 150)]
        public string MetricId { get; set; }

        /// <summary>
        /// Checks to see if the MetricId property is set.
        /// </summary>
        internal bool IsSetMetricId() => this.MetricId != null;

        /// <summary>
        /// Gets and sets the property SegmentId. 
        /// <para>
        /// The data segment that the metric reads.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 128)]
        public string SegmentId { get; set; }

        /// <summary>
        /// Checks to see if the SegmentId property is set.
        /// </summary>
        internal bool IsSetSegmentId() => this.SegmentId != null;

        /// <summary>
        /// Gets and sets the property Thresholds. 
        /// <para>
        /// The thresholds of the metric.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 1)]
        public List<MetricThreshold> Thresholds { get; set; } = AWSConfigs.InitializeCollections ? new List<MetricThreshold>() : null;

        /// <summary>
        /// Checks to see if the Thresholds property is set.
        /// </summary>
        internal bool IsSetThresholds() => this.Thresholds != null && (this.Thresholds.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
