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
    /// This data type is part of Observations, which is in preview release for Amazon CloudWatch
    /// Omni and is subject to change. What was measured in an evidence window, and how it
    /// compared to the expectation learned for it.
    /// </summary>
    public partial class EvidenceMeasurement
    {
        /// <summary>
        /// Gets and sets the property BaselineIsNew. True when the expectation came from a newly
        /// learned, still-thin baseline, so the comparison is less reliable than usual.
        /// </summary>
        public bool? BaselineIsNew { get; set; }

        /// <summary>
        /// Checks to see if the BaselineIsNew property is set.
        /// </summary>
        internal bool IsSetBaselineIsNew() => this.BaselineIsNew.HasValue;

        /// <summary>
        /// Gets and sets the property CurrentValue. The value observed in this window.
        /// </summary>
        public double? CurrentValue { get; set; }

        /// <summary>
        /// Checks to see if the CurrentValue property is set.
        /// </summary>
        internal bool IsSetCurrentValue() => this.CurrentValue.HasValue;

        /// <summary>
        /// Gets and sets the property ExpectedLower. Lower bound of the expected range. Absent
        /// when the detector produces a point prediction instead, or bounds only the other side.
        /// </summary>
        public double? ExpectedLower { get; set; }

        /// <summary>
        /// Checks to see if the ExpectedLower property is set.
        /// </summary>
        internal bool IsSetExpectedLower() => this.ExpectedLower.HasValue;

        /// <summary>
        /// Gets and sets the property ExpectedUpper. Upper bound of the expected range. Absent
        /// when the detector produces a point prediction instead, or bounds only the other side.
        /// </summary>
        public double? ExpectedUpper { get; set; }

        /// <summary>
        /// Checks to see if the ExpectedUpper property is set.
        /// </summary>
        internal bool IsSetExpectedUpper() => this.ExpectedUpper.HasValue;

        /// <summary>
        /// Gets and sets the property ExpectedValue. The point prediction. Absent when the detector
        /// produces a band instead.
        /// </summary>
        public double? ExpectedValue { get; set; }

        /// <summary>
        /// Checks to see if the ExpectedValue property is set.
        /// </summary>
        internal bool IsSetExpectedValue() => this.ExpectedValue.HasValue;

        /// <summary>
        /// Gets and sets the property PeriodMinutes. Minutes the figures cover: the aggregation
        /// bucket width on most detectors, and the elapsed span of the episode so far on detectors
        /// that report running totals.
        /// </summary>
        [AWSProperty(Min = 0)]
        public int? PeriodMinutes { get; set; }

        /// <summary>
        /// Checks to see if the PeriodMinutes property is set.
        /// </summary>
        internal bool IsSetPeriodMinutes() => this.PeriodMinutes.HasValue;

        /// <summary>
        /// Gets and sets the property Quantity. What was measured. Absent on a metric anomaly,
        /// where the anomaly itself already names the metric.
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string Quantity { get; set; }

        /// <summary>
        /// Checks to see if the Quantity property is set.
        /// </summary>
        internal bool IsSetQuantity() => this.Quantity != null;

        /// <summary>
        /// Gets and sets the property SampleCount. How many units the figures were computed over
        /// — calls for an error rate, turns for a per-turn quantity, events for a log count,
        /// buckets for a volume drop. A rate alone cannot distinguish 5 failures in 20 calls
        /// from 5 in 20,000.
        /// </summary>
        [AWSProperty(Min = 0)]
        public int? SampleCount { get; set; }

        /// <summary>
        /// Checks to see if the SampleCount property is set.
        /// </summary>
        internal bool IsSetSampleCount() => this.SampleCount.HasValue;

        /// <summary>
        /// Gets and sets the property Statistic. How the quantity was aggregated, as a CloudWatch
        /// statistic name — "Sum", "Average", "Maximum", "Minimum", "SampleCount" or a percentile.
        /// Absent when nothing aggregated the figure in CloudWatch's sense, as on a derived error
        /// rate or request rate.
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string Statistic { get; set; }

        /// <summary>
        /// Checks to see if the Statistic property is set.
        /// </summary>
        internal bool IsSetStatistic() => this.Statistic != null;

        /// <summary>
        /// Gets and sets the property Threshold. The value the comparison had to cross for this
        /// detector to fire, in the same unit as currentValue. Distinct from expectedLower and
        /// expectedUpper, which describe the learned normal range: a detector can fire on a boundary
        /// it chose rather than on the edge of that range. Absent whenever the band itself was
        /// the boundary, which is every anomaly but a trace one today.
        /// </summary>
        public double? Threshold { get; set; }

        /// <summary>
        /// Checks to see if the Threshold property is set.
        /// </summary>
        internal bool IsSetThreshold() => this.Threshold.HasValue;

        /// <summary>
        /// Gets and sets the property Transform. Transform applied before comparison. Absent
        /// when the raw value was compared.
        /// </summary>
        [AWSProperty(Min = 1, Max = 32)]
        public string Transform { get; set; }

        /// <summary>
        /// Checks to see if the Transform property is set.
        /// </summary>
        internal bool IsSetTransform() => this.Transform != null;

        /// <summary>
        /// Gets and sets the property Unit. Unit of currentValue, expectedValue, expectedLower
        /// and expectedUpper. On a metric anomaly this is the unit CloudWatch published the metric
        /// as, so it is absent when the metric was published without one, and on a counted statistic,
        /// which has no unit.
        /// </summary>
        [AWSProperty(Min = 1, Max = 32)]
        public string Unit { get; set; }

        /// <summary>
        /// Checks to see if the Unit property is set.
        /// </summary>
        internal bool IsSetUnit() => this.Unit != null;
    }
}
