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
    /// Container for the parameters to the CreateMetric operation. Creates a new metric definition
    /// for the specified Connect Customer instance. You can create custom metrics that use
    /// formulas referencing existing Amazon Web Services-managed metrics, optionally with
    /// filters applied.
    /// </summary>
    public partial class CreateMetricRequest : AmazonConnectRequest
    {
        /// <summary>
        /// Gets and sets the property ClientToken. 
        /// <para>
        /// A unique, case-sensitive identifier that you provide to ensure the idempotency of
        /// the request. If not provided, the Amazon Web Services SDK populates this field. For
        /// more information about idempotency, see <a href="https://aws.amazon.com/builders-library/making-retries-safe-with-idempotent-APIs/">Making
        /// retries safe with idempotent APIs</a>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 500)]
        public string ClientToken { get; set; }

        /// <summary>
        /// Checks to see if the ClientToken property is set.
        /// </summary>
        internal bool IsSetClientToken() => this.ClientToken != null;

        /// <summary>
        /// Gets and sets the property Description. 
        /// <para>
        /// The description of the metric.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 500)]
        public string Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

        /// <summary>
        /// Gets and sets the property InstanceId. 
        /// <para>
        /// The identifier of the Connect Customer instance. You can <a href="https://docs.aws.amazon.com/connect/latest/adminguide/find-instance-arn.html">find
        /// the instance ID</a> in the Amazon Resource Name (ARN) of the instance.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 100)]
        public string InstanceId { get; set; }

        /// <summary>
        /// Checks to see if the InstanceId property is set.
        /// </summary>
        internal bool IsSetInstanceId() => this.InstanceId != null;

        /// <summary>
        /// Gets and sets the property MetricCalculation. 
        /// <para>
        /// The calculation definition for the metric, including the formula expression and the
        /// component metrics it references.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public MetricCalculation MetricCalculation { get; set; }

        /// <summary>
        /// Checks to see if the MetricCalculation property is set.
        /// </summary>
        internal bool IsSetMetricCalculation() => this.MetricCalculation != null;

        /// <summary>
        /// Gets and sets the property Name. 
        /// <para>
        /// The name of the metric.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 128)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property PositiveTrendIndicator. 
        /// <para>
        /// How an increase in the metric value should be interpreted. Valid values: <c>POSITIVE</c>,
        /// <c>NEUTRAL</c>, <c>NEGATIVE</c>.
        /// </para>
        /// </summary>
        public TrendIndicator PositiveTrendIndicator { get; set; }

        /// <summary>
        /// Checks to see if the PositiveTrendIndicator property is set.
        /// </summary>
        internal bool IsSetPositiveTrendIndicator() => this.PositiveTrendIndicator != null;

        /// <summary>
        /// Gets and sets the property PrimaryEventSource. 
        /// <para>
        /// The event source whose rows the metric computes values for. Valid values: <c>contact_record</c>,
        /// <c>contact_evaluation_record</c>, and <c>contact_flow_events</c>. You must provide
        /// it if <c>RelatedEventSources</c> is non-empty, and you can't provide it otherwise.
        /// If you omit it, Amazon Connect infers the primary event source from the first calculation
        /// component.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 100)]
        public string PrimaryEventSource { get; set; }

        /// <summary>
        /// Checks to see if the PrimaryEventSource property is set.
        /// </summary>
        internal bool IsSetPrimaryEventSource() => this.PrimaryEventSource != null;

        /// <summary>
        /// Gets and sets the property RelatedEventSources. 
        /// <para>
        /// The related event sources that the metric joins onto its primary event source. Each
        /// related event source adds data to the metric. Calculation components and metric filters
        /// refer to that data with the related event source's <c>Alias</c> as a prefix. A metric
        /// can use at most three related event sources, and each related event source can be
        /// at most two relationships away from the primary event source. If you omit this field,
        /// the metric uses only its primary event source. When you provide related event sources,
        /// each calculation component must name its metric with <c>MetricName</c>, not <c>MetricId</c>.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 3)]
        public List<RelatedEventSource> RelatedEventSources { get; set; } = AWSConfigs.InitializeCollections ? new List<RelatedEventSource>() : null;

        /// <summary>
        /// Checks to see if the RelatedEventSources property is set.
        /// </summary>
        internal bool IsSetRelatedEventSources() => this.RelatedEventSources != null && (this.RelatedEventSources.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The publish status of the metric. Set to <c>PUBLISHED</c> to make the metric available
        /// for use in dashboards and reports, or <c>SAVED</c> to keep it in draft state.
        /// </para>
        /// </summary>
        public MetricStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property Tags. 
        /// <para>
        /// The tags used to organize, track, or control access for this resource. For example,
        /// { "Tags": {"key1":"value1", "key2":"value2"} }.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 50)]
        public Dictionary<string, string> Tags { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, string>() : null;

        /// <summary>
        /// Checks to see if the Tags property is set.
        /// </summary>
        internal bool IsSetTags() => this.Tags != null && (this.Tags.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Unit. 
        /// <para>
        /// The display unit for the metric's data.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public MetricUnit Unit { get; set; }

        /// <summary>
        /// Checks to see if the Unit property is set.
        /// </summary>
        internal bool IsSetUnit() => this.Unit != null;
    }
}
