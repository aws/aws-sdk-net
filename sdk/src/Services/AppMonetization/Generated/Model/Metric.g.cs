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

namespace Amazon.AppMonetization.Model
{
    /// <summary>
    /// A usage metric definition for an app. Metrics aggregate raw usage events (by event
    /// type) into a metered quantity used for quota enforcement and usage-based billing.
    /// </summary>
    public partial class Metric
    {
        /// <summary>
        /// Gets and sets the property AppId. The ID of the app the metric belongs to.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string AppId { get; set; }

        /// <summary>
        /// Checks to see if the AppId property is set.
        /// </summary>
        internal bool IsSetAppId() => this.AppId != null;

        /// <summary>
        /// Gets and sets the property Arn. The Amazon Resource Name (ARN) of the metric. Output
        /// only.
        /// </summary>
        [AWSProperty(Min = 20, Max = 2048)]
        public string Arn { get; set; }

        /// <summary>
        /// Checks to see if the Arn property is set.
        /// </summary>
        internal bool IsSetArn() => this.Arn != null;

        /// <summary>
        /// Gets and sets the property Definition. The aggregation definition: filters, aggregation
        /// function, grouping, and period.
        /// </summary>
        [AWSProperty(Required = true)]
        public MetricDefinition Definition { get; set; }

        /// <summary>
        /// Checks to see if the Definition property is set.
        /// </summary>
        internal bool IsSetDefinition() => this.Definition != null;

        /// <summary>
        /// Gets and sets the property Description. A description of what the metric measures.
        /// </summary>
        [AWSProperty(Required = true, Min = 0, Max = 512)]
        public string Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

        /// <summary>
        /// Gets and sets the property EventType. The event type this metric aggregates.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string EventType { get; set; }

        /// <summary>
        /// Checks to see if the EventType property is set.
        /// </summary>
        internal bool IsSetEventType() => this.EventType != null;

        /// <summary>
        /// Gets and sets the property MetricId. The ID of the metric. We assign this value when
        /// you create the metric; it is unique within the app. Treat it as opaque.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string MetricId { get; set; }

        /// <summary>
        /// Checks to see if the MetricId property is set.
        /// </summary>
        internal bool IsSetMetricId() => this.MetricId != null;

        /// <summary>
        /// Gets and sets the property Name. A human-readable display name for the metric.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 128)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property Stage. The offering stage this metric was read from: DRAFT
        /// or PUBLISHED. Present on metric reads; absent on write responses.
        /// </summary>
        public PlanStage Stage { get; set; }

        /// <summary>
        /// Checks to see if the Stage property is set.
        /// </summary>
        internal bool IsSetStage() => this.Stage != null;

        /// <summary>
        /// Gets and sets the property UnitName. The unit of measure for the metric.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string UnitName { get; set; }

        /// <summary>
        /// Checks to see if the UnitName property is set.
        /// </summary>
        internal bool IsSetUnitName() => this.UnitName != null;
    }
}
