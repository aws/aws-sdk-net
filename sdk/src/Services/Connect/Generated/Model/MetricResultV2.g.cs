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
    /// Contains information about the metric results.
    /// </summary>
    public partial class MetricResultV2
    {
        /// <summary>
        /// Gets and sets the property Collections. 
        /// <para>
        /// The set of metrics.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<MetricDataV2> Collections { get; set; } = AWSConfigs.InitializeCollections ? new List<MetricDataV2>() : null;

        /// <summary>
        /// Checks to see if the Collections property is set.
        /// </summary>
        internal bool IsSetCollections() => this.Collections != null && (this.Collections.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Dimensions. 
        /// <para>
        /// The dimension for the metrics.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public Dictionary<string, string> Dimensions { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, string>() : null;

        /// <summary>
        /// Checks to see if the Dimensions property is set.
        /// </summary>
        internal bool IsSetDimensions() => this.Dimensions != null && (this.Dimensions.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property MetricInterval. 
        /// <para>
        /// The interval period with the start and end time for the metrics. For a result with
        /// a <c>MetricResultType</c> of <c>SNAPSHOT</c>, <c>StartTime</c> and <c>EndTime</c>
        /// both equal the snapshot time.
        /// </para>
        /// </summary>
        public MetricInterval MetricInterval { get; set; }

        /// <summary>
        /// Checks to see if the MetricInterval property is set.
        /// </summary>
        internal bool IsSetMetricInterval() => this.MetricInterval != null;

        /// <summary>
        /// Gets and sets the property MetricResultType. 
        /// <para>
        /// The type of the result. <c>INTERVAL</c> means that the result covers the time range
        /// from <c>StartTime</c> to <c>EndTime</c>. <c>SNAPSHOT</c> means that the result is
        /// the value at one timestamp from <c>SnapshotTimes</c>.
        /// </para>
        ///  
        /// <para>
        /// Valid values: <c>INTERVAL</c> | <c>SNAPSHOT</c> 
        /// </para>
        /// </summary>
        public MetricResultType MetricResultType { get; set; }

        /// <summary>
        /// Checks to see if the MetricResultType property is set.
        /// </summary>
        internal bool IsSetMetricResultType() => this.MetricResultType != null;
    }
}
