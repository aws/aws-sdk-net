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
    /// Omni and is subject to change. An anomaly detected for a monitored service.
    /// </summary>
    public partial class Anomaly
    {
        /// <summary>
        /// Gets and sets the property AnomalyId. The unique identifier of the anomaly episode.
        /// </summary>
        [AWSProperty(Required = true, Min = 64, Max = 64)]
        public string AnomalyId { get; set; }

        /// <summary>
        /// Checks to see if the AnomalyId property is set.
        /// </summary>
        internal bool IsSetAnomalyId() => this.AnomalyId != null;

        /// <summary>
        /// Gets and sets the property AnomalyType. The analyzer-specific classification of what
        /// kind of anomaly this is.
        /// </summary>
        public string AnomalyType { get; set; }

        /// <summary>
        /// Checks to see if the AnomalyType property is set.
        /// </summary>
        internal bool IsSetAnomalyType() => this.AnomalyType != null;

        /// <summary>
        /// Gets and sets the property CloudProvider. Cloud provider from the topology node identity
        /// (e.g. "aws", "azure").
        /// </summary>
        public string CloudProvider { get; set; }

        /// <summary>
        /// Checks to see if the CloudProvider property is set.
        /// </summary>
        internal bool IsSetCloudProvider() => this.CloudProvider != null;

        /// <summary>
        /// Gets and sets the property Description. A human-readable description of the detected
        /// behavior. Sensitive customer content.
        /// </summary>
        [AWSProperty(Sensitive = true)]
        public string Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

        /// <summary>
        /// Gets and sets the property Details. Arbitrary key-value details. Nested values are
        /// flattened to strings. Sensitive customer content.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Sensitive = true)]
        public Dictionary<string, string> Details { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, string>() : null;

        /// <summary>
        /// Checks to see if the Details property is set.
        /// </summary>
        internal bool IsSetDetails() => this.Details != null && (this.Details.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property EvidenceSamples. Up to 100 timestamped per-occurrence samples.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 100)]
        public List<Evidence> EvidenceSamples { get; set; } = AWSConfigs.InitializeCollections ? new List<Evidence>() : null;

        /// <summary>
        /// Checks to see if the EvidenceSamples property is set.
        /// </summary>
        internal bool IsSetEvidenceSamples() => this.EvidenceSamples != null && (this.EvidenceSamples.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property FirstSeenAt. Timestamp of the first occurrence in this
        /// episode, serialized as epoch seconds.
        /// </summary>
        public DateTime? FirstSeenAt { get; set; }

        /// <summary>
        /// Checks to see if the FirstSeenAt property is set.
        /// </summary>
        internal bool IsSetFirstSeenAt() => this.FirstSeenAt.HasValue;

        /// <summary>
        /// Gets and sets the property LastSeenAt. Timestamp of the most recent occurrence in
        /// this episode, serialized as epoch seconds.
        /// </summary>
        public DateTime? LastSeenAt { get; set; }

        /// <summary>
        /// Checks to see if the LastSeenAt property is set.
        /// </summary>
        internal bool IsSetLastSeenAt() => this.LastSeenAt.HasValue;

        /// <summary>
        /// Gets and sets the property NodeId. Topology graph node ID resolved at write time.
        /// Absent when the topology resolver could not match the service to a graph node.
        /// </summary>
        public string NodeId { get; set; }

        /// <summary>
        /// Checks to see if the NodeId property is set.
        /// </summary>
        internal bool IsSetNodeId() => this.NodeId != null;

        /// <summary>
        /// Gets and sets the property NodeType. Whether the node is a service, a resource, or
        /// a remote service.
        /// </summary>
        public NodeType NodeType { get; set; }

        /// <summary>
        /// Checks to see if the NodeType property is set.
        /// </summary>
        internal bool IsSetNodeType() => this.NodeType != null;

        /// <summary>
        /// Gets and sets the property OccurrenceCount. Total occurrences merged into this anomaly
        /// episode.
        /// </summary>
        public int? OccurrenceCount { get; set; }

        /// <summary>
        /// Checks to see if the OccurrenceCount property is set.
        /// </summary>
        internal bool IsSetOccurrenceCount() => this.OccurrenceCount.HasValue;

        /// <summary>
        /// Gets and sets the property Service. The monitored service the anomaly was detected
        /// on.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 1024)]
        public string Service { get; set; }

        /// <summary>
        /// Checks to see if the Service property is set.
        /// </summary>
        internal bool IsSetService() => this.Service != null;

        /// <summary>
        /// Gets and sets the property Severity. The severity of the anomaly as most recently
        /// evaluated.
        /// </summary>
        public Severity Severity { get; set; }

        /// <summary>
        /// Checks to see if the Severity property is set.
        /// </summary>
        internal bool IsSetSeverity() => this.Severity != null;

        /// <summary>
        /// Gets and sets the property SignalType. The kind of telemetry signal the anomaly was
        /// detected in.
        /// </summary>
        [AWSProperty(Required = true)]
        public AnomalySignalType SignalType { get; set; }

        /// <summary>
        /// Checks to see if the SignalType property is set.
        /// </summary>
        internal bool IsSetSignalType() => this.SignalType != null;

        /// <summary>
        /// Gets and sets the property SourceAccountId. Account that produced the signal (may
        /// differ from owner for centralized monitoring).
        /// </summary>
        public string SourceAccountId { get; set; }

        /// <summary>
        /// Checks to see if the SourceAccountId property is set.
        /// </summary>
        internal bool IsSetSourceAccountId() => this.SourceAccountId != null;

        /// <summary>
        /// Gets and sets the property SourceRegion. Region where the source signal was produced.
        /// </summary>
        public string SourceRegion { get; set; }

        /// <summary>
        /// Checks to see if the SourceRegion property is set.
        /// </summary>
        internal bool IsSetSourceRegion() => this.SourceRegion != null;

        /// <summary>
        /// Gets and sets the property Title. Short human-readable label assigned by the analyzer.
        /// Sensitive customer content.
        /// </summary>
        [AWSProperty(Sensitive = true)]
        public string Title { get; set; }

        /// <summary>
        /// Checks to see if the Title property is set.
        /// </summary>
        internal bool IsSetTitle() => this.Title != null;
    }
}
