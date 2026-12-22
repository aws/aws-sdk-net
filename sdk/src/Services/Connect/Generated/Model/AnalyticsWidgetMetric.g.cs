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
    /// A metric shown in a widget.
    /// </summary>
    public partial class AnalyticsWidgetMetric
    {
        /// <summary>
        /// Gets and sets the property DisplayProperties. 
        /// <para>
        /// The display properties of the metric, as a JSON string.
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>Mark</c>: The mark applied to this metric. It applies to widget presentation type
        /// <c>CHART</c>. Valid values are: <c>BAR</c> | <c>LINE</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>CellType</c>: The cell format for the specified metric, for a <c>TABLE</c> presentation
        /// type. Valid values are: <c>MINI_BAR_CHART</c> | <c>MINI_PROGRESS_BAR</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>Width</c>: The width for the specified metric, for a <c>TABLE</c> presentation
        /// type.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>ConditionalFormats</c>: The conditional formats for the widget, defined as a list.
        /// Each list item includes the following:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>Color</c>: The color for the conditional format. Valid values are: <c>RED</c>
        /// | <c>YELLOW</c> | <c>GREEN</c>.
        /// </para>
        ///  
        /// <para>
        /// Required: Yes
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>AndConditions</c>: The list of conditions (defined by Condition below) to match
        /// in order to display the above color.
        /// </para>
        ///  
        /// <para>
        /// Required: Yes if Condition is not defined
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>Condition</c>: The condition to meet to display the above color. It includes the
        /// following:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>MetricAlias</c>: The point on the x-axis. Can be set to <c>{now}</c> for when
        /// <c>LAST_UPDATE</c> is set for the type.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>MetricAlias</c>: The alias for the metric set in <c>Metrics</c>.
        /// </para>
        ///  
        /// <para>
        /// Required: Yes
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>Comparison</c>: The comparison to use for the metric. Valid values are: <c>MATCHES_ANY</c>
        /// | <c>LESSER</c> | <c>LESSER_OR_EQUAL</c> | <c>GREATER</c> | <c>GREATER_OR_EQUAL</c>
        /// | <c>BETWEEN</c>.
        /// </para>
        ///  
        /// <para>
        /// Required: Yes
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>Values</c>: The value(s) set for comparison. It should include two values when
        /// using a comparison of <c>BETWEEN</c>.
        /// </para>
        ///  
        /// <para>
        /// Required: Yes
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>Unit</c>: The unit to use for comparison. Can be set to <c>{now}</c> for when
        /// <c>LAST_UPDATE</c> is set for the type.
        /// </para>
        ///  
        /// <para>
        /// Required: No
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// Required: Yes if AndConditions is not defined
        /// </para>
        ///  </li> </ul> </li> <li> 
        /// <para>
        ///  <c>Tooltip</c>: The tooltip displayed next to the metric header. It includes the
        /// following:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>Content</c>: The content to be displayed in the tooltip.
        /// </para>
        ///  </li> </ul> </li> </ul>
        /// </summary>
        [AWSProperty(Min = 1, Max = 10000)]
        public string DisplayProperties { get; set; }

        /// <summary>
        /// Checks to see if the DisplayProperties property is set.
        /// </summary>
        internal bool IsSetDisplayProperties() => this.DisplayProperties != null;

        /// <summary>
        /// Gets and sets the property MetricDefinition. 
        /// <para>
        /// The metric to show, as a metric ID or a metric expression.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public AnalyticsMetricDefinition MetricDefinition { get; set; }

        /// <summary>
        /// Checks to see if the MetricDefinition property is set.
        /// </summary>
        internal bool IsSetMetricDefinition() => this.MetricDefinition != null;

        /// <summary>
        /// Gets and sets the property Overrides. 
        /// <para>
        /// Overrides for the metric.
        /// </para>
        /// </summary>
        public AnalyticsWidgetMetricOverrides Overrides { get; set; }

        /// <summary>
        /// Checks to see if the Overrides property is set.
        /// </summary>
        internal bool IsSetOverrides() => this.Overrides != null;

        /// <summary>
        /// Gets and sets the property Visibility. 
        /// <para>
        /// The visibility of the metric.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 25)]
        public string Visibility { get; set; }

        /// <summary>
        /// Checks to see if the Visibility property is set.
        /// </summary>
        internal bool IsSetVisibility() => this.Visibility != null;
    }
}
