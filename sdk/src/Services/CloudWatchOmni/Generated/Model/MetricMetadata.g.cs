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
    /// A single metric observed on a context graph node or edge.
    /// </summary>
    public partial class MetricMetadata
    {
        /// <summary>
        /// Gets and sets the property AggregationTemporality. Aggregation temporality for the
        /// selected metric stream represented by this metadata entry. Present when known, including
        /// cumulative for OTel Summary metrics. Absent for Gauge metrics or when the information
        /// is unavailable.
        /// </summary>
        public MetricAggregationTemporality AggregationTemporality { get; set; }

        /// <summary>
        /// Checks to see if the AggregationTemporality property is set.
        /// </summary>
        internal bool IsSetAggregationTemporality() => this.AggregationTemporality != null;

        /// <summary>
        /// Gets and sets the property Attributes. Per-metric qualifying attributes used to query
        /// this metric's telemetry. Keys are the metric store's own label names, not bare OTel
        /// attribute names: service identity arrives as "@resource.service.name" and "@resource.service.namespace",
        /// and the instrumentation scope as "@instrumentation.@name". Span-derived metrics can
        /// additionally carry the service as a bare data point "service.name" label. Cloud provider,
        /// account and region are not repeated per metric — read those from the node. Values
        /// are RAW, deliberately NOT the node's merged identity, so a selector built from them
        /// matches the emitted series. A merged node can carry different values per metric, which
        /// is why these live here rather than on the node.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 50)]
        public Dictionary<string, string> Attributes { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, string>() : null;

        /// <summary>
        /// Checks to see if the Attributes property is set.
        /// </summary>
        internal bool IsSetAttributes() => this.Attributes != null && (this.Attributes.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property MetricType. OTel metric kind: "gauge", "sum", "histogram",
        /// "exponential_histogram", or "summary" (CloudWatch-vended metrics carry the same kinds).
        /// Absent when the producer did not report one.
        /// </summary>
        public string MetricType { get; set; }

        /// <summary>
        /// Checks to see if the MetricType property is set.
        /// </summary>
        internal bool IsSetMetricType() => this.MetricType != null;

        /// <summary>
        /// Gets and sets the property Monotonicity. Whether the selected Sum metric stream represented
        /// by this metadata entry is a non-negative accumulation. Absent for metrics other than
        /// Sum or when the information is unavailable.
        /// </summary>
        public MetricMonotonicity Monotonicity { get; set; }

        /// <summary>
        /// Checks to see if the Monotonicity property is set.
        /// </summary>
        internal bool IsSetMonotonicity() => this.Monotonicity != null;

        /// <summary>
        /// Gets and sets the property Name. The metric name as emitted, such as "Duration".
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property Operations. Names of the operations this metric measures.
        /// Each is a key in the node's `operationDetails`, whose identifier sets select that
        /// operation on this metric. Absent when the metric measures no operation or when the
        /// association is unknown.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 50)]
        public List<string> Operations { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the Operations property is set.
        /// </summary>
        internal bool IsSetOperations() => this.Operations != null && (this.Operations.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property PreferredStat. The statistic to chart or alarm on, such
        /// as "p99" or "Sum". Free-form and frequently absent.
        /// </summary>
        public string PreferredStat { get; set; }

        /// <summary>
        /// Checks to see if the PreferredStat property is set.
        /// </summary>
        internal bool IsSetPreferredStat() => this.PreferredStat != null;

        /// <summary>
        /// Gets and sets the property Semantics. What the metric means and the unit it is reported
        /// in.
        /// </summary>
        public MetricSemantics Semantics { get; set; }

        /// <summary>
        /// Checks to see if the Semantics property is set.
        /// </summary>
        internal bool IsSetSemantics() => this.Semantics != null;
    }
}
