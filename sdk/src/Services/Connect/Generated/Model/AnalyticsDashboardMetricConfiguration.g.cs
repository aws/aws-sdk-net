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
    /// The metric configuration of a dashboard widget. An inline widget sets <c>Metrics</c>
    /// and the other fields. A linked saved widget sets only <c>Overrides</c>.
    /// </summary>
    public partial class AnalyticsDashboardMetricConfiguration
    {
        /// <summary>
        /// Gets and sets the property DataSegments. 
        /// <para>
        /// The data segments of the widget.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 2)]
        public List<AnalyticsDataSegment> DataSegments { get; set; } = AWSConfigs.InitializeCollections ? new List<AnalyticsDataSegment>() : null;

        /// <summary>
        /// Checks to see if the DataSegments property is set.
        /// </summary>
        internal bool IsSetDataSegments() => this.DataSegments != null && (this.DataSegments.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property DefaultResourceType. 
        /// <para>
        /// The default resource type of the widget.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 25)]
        public string DefaultResourceType { get; set; }

        /// <summary>
        /// Checks to see if the DefaultResourceType property is set.
        /// </summary>
        internal bool IsSetDefaultResourceType() => this.DefaultResourceType != null;

        /// <summary>
        /// Gets and sets the property Filters. 
        /// <para>
        /// The filters applied to the widget data.
        /// </para>
        /// </summary>
        public AnalyticsFilterSearchCriteria Filters { get; set; }

        /// <summary>
        /// Checks to see if the Filters property is set.
        /// </summary>
        internal bool IsSetFilters() => this.Filters != null;

        /// <summary>
        /// Gets and sets the property Groupings. 
        /// <para>
        /// The groupings of the widget data.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 5)]
        public List<AnalyticsWidgetGrouping> Groupings { get; set; } = AWSConfigs.InitializeCollections ? new List<AnalyticsWidgetGrouping>() : null;

        /// <summary>
        /// Checks to see if the Groupings property is set.
        /// </summary>
        internal bool IsSetGroupings() => this.Groupings != null && (this.Groupings.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Metrics. 
        /// <para>
        /// The metrics shown in the widget.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 40)]
        public List<AnalyticsWidgetMetric> Metrics { get; set; } = AWSConfigs.InitializeCollections ? new List<AnalyticsWidgetMetric>() : null;

        /// <summary>
        /// Checks to see if the Metrics property is set.
        /// </summary>
        internal bool IsSetMetrics() => this.Metrics != null && (this.Metrics.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Overrides. 
        /// <para>
        /// Overrides for the metric configuration of a linked saved widget.
        /// </para>
        /// </summary>
        public AnalyticsMetricConfigurationOverrides Overrides { get; set; }

        /// <summary>
        /// Checks to see if the Overrides property is set.
        /// </summary>
        internal bool IsSetOverrides() => this.Overrides != null;

        /// <summary>
        /// Gets and sets the property SortOrder. 
        /// <para>
        /// The sort order of the widget data.
        /// </para>
        /// </summary>
        public AnalyticsWidgetSortOrder SortOrder { get; set; }

        /// <summary>
        /// Checks to see if the SortOrder property is set.
        /// </summary>
        internal bool IsSetSortOrder() => this.SortOrder != null;
    }
}
