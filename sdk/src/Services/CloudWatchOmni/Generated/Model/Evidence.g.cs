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
    /// Omni and is subject to change. A single per-occurrence evidence sample retained for
    /// an anomaly episode. Sensitive customer content.
    /// </summary>
    public partial class Evidence
    {
        /// <summary>
        /// Gets and sets the property Detector. The rule that raised this occurrence. May differ
        /// between occurrences in the same episode.
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string Detector { get; set; }

        /// <summary>
        /// Checks to see if the Detector property is set.
        /// </summary>
        internal bool IsSetDetector() => this.Detector != null;

        /// <summary>
        /// Gets and sets the property EndedAt. End of the window these figures cover.
        /// </summary>
        public DateTime? EndedAt { get; set; }

        /// <summary>
        /// Checks to see if the EndedAt property is set.
        /// </summary>
        internal bool IsSetEndedAt() => this.EndedAt.HasValue;

        /// <summary>
        /// Gets and sets the property Measurement. What was measured in this window and how it
        /// compared to expectation.
        /// </summary>
        public EvidenceMeasurement Measurement { get; set; }

        /// <summary>
        /// Checks to see if the Measurement property is set.
        /// </summary>
        internal bool IsSetMeasurement() => this.Measurement != null;

        /// <summary>
        /// Gets and sets the property OmittedContributors. Contributors with excess beyond those
        /// listed in topContributors.
        /// </summary>
        [AWSProperty(Min = 0)]
        public int? OmittedContributors { get; set; }

        /// <summary>
        /// Checks to see if the OmittedContributors property is set.
        /// </summary>
        internal bool IsSetOmittedContributors() => this.OmittedContributors.HasValue;

        /// <summary>
        /// Gets and sets the property SampledFraction. The trace sampling rate: the share of
        /// the service's calls that its raw spans kept, measured over the last hour against a
        /// view that counts every call. When `source` is "raw", this is the lowest share measured
        /// against any of the service's views. When `source` names a view, it is the share measured
        /// against that view. Absent when the view it is measured against (for raw evidence,
        /// every view of the service) counted too few calls in the last hour. Present only on
        /// trace evidence.
        /// </summary>
        [AWSProperty(Min = 0, Max = 1)]
        public double? SampledFraction { get; set; }

        /// <summary>
        /// Checks to see if the SampledFraction property is set.
        /// </summary>
        internal bool IsSetSampledFraction() => this.SampledFraction.HasValue;

        /// <summary>
        /// Gets and sets the property SignalDetails. Fields specific to the signal type.
        /// </summary>
        public EvidenceDetails SignalDetails { get; set; }

        /// <summary>
        /// Checks to see if the SignalDetails property is set.
        /// </summary>
        internal bool IsSetSignalDetails() => this.SignalDetails != null;

        /// <summary>
        /// Gets and sets the property Source. What the figures were computed from.
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string Source { get; set; }

        /// <summary>
        /// Checks to see if the Source property is set.
        /// </summary>
        internal bool IsSetSource() => this.Source != null;

        /// <summary>
        /// Gets and sets the property StartedAt. Start of the window these figures cover.
        /// </summary>
        public DateTime? StartedAt { get; set; }

        /// <summary>
        /// Checks to see if the StartedAt property is set.
        /// </summary>
        internal bool IsSetStartedAt() => this.StartedAt.HasValue;

        /// <summary>
        /// Gets and sets the property TelemetrySamples. Telemetry recorded in this window. May
        /// be absent on older occurrences even when the signal type produces samples, because
        /// the total retained per anomaly is bounded and the most recent occurrences are kept.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 0, Max = 5)]
        public List<TelemetrySample> TelemetrySamples { get; set; } = AWSConfigs.InitializeCollections ? new List<TelemetrySample>() : null;

        /// <summary>
        /// Checks to see if the TelemetrySamples property is set.
        /// </summary>
        internal bool IsSetTelemetrySamples() => this.TelemetrySamples != null && (this.TelemetrySamples.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property TopContributors. What accounted for the anomalous excess,
        /// by dimension.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 0, Max = 10)]
        public List<TopContributor> TopContributors { get; set; } = AWSConfigs.InitializeCollections ? new List<TopContributor>() : null;

        /// <summary>
        /// Checks to see if the TopContributors property is set.
        /// </summary>
        internal bool IsSetTopContributors() => this.TopContributors != null && (this.TopContributors.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
