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
    /// Omni and is subject to change. An issue that Observations raises from correlated anomalies.
    /// </summary>
    public partial class Observation
    {
        /// <summary>
        /// Gets and sets the property AccountId. The account the observation belongs to.
        /// </summary>
        [AWSProperty(Required = true, Min = 12, Max = 12)]
        public string AccountId { get; set; }

        /// <summary>
        /// Checks to see if the AccountId property is set.
        /// </summary>
        internal bool IsSetAccountId() => this.AccountId != null;

        /// <summary>
        /// Gets and sets the property AffectedNodes. The nodes this observation affects.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 0, Max = 100)]
        public List<ObservationNode> AffectedNodes { get; set; } = AWSConfigs.InitializeCollections ? new List<ObservationNode>() : null;

        /// <summary>
        /// Checks to see if the AffectedNodes property is set.
        /// </summary>
        internal bool IsSetAffectedNodes() => this.AffectedNodes != null && (this.AffectedNodes.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Anomalies. The identifiers of the anomalies this observation
        /// correlates. At most 100 are listed: when it correlates more, the 100 most recent.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true, Min = 0, Max = 100)]
        public List<string> Anomalies { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the Anomalies property is set.
        /// </summary>
        internal bool IsSetAnomalies() => this.Anomalies != null && (this.Anomalies.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property CreatedAt. When the observation was created.
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Checks to see if the CreatedAt property is set.
        /// </summary>
        internal bool IsSetCreatedAt() => this.CreatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property ObservationId. The unique identifier of the observation.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string ObservationId { get; set; }

        /// <summary>
        /// Checks to see if the ObservationId property is set.
        /// </summary>
        internal bool IsSetObservationId() => this.ObservationId != null;

        /// <summary>
        /// Gets and sets the property Reasoning. The explanation of how the correlated anomalies
        /// led to this observation. It is either plain text, or a JSON array written as a string,
        /// where each element is an object with a statement and the anomalyIds that statement
        /// is based on, in the order of the explanation. It is the array form only if it parses
        /// as a JSON array of objects, each with a statement; any other value is plain text.
        /// The value can be empty.
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true)]
        public string Reasoning { get; set; }

        /// <summary>
        /// Checks to see if the Reasoning property is set.
        /// </summary>
        internal bool IsSetReasoning() => this.Reasoning != null;

        /// <summary>
        /// Gets and sets the property RelatedChanges. The changes that the observation cites
        /// as related, oldest first. A change tied to more than one node appears once for each
        /// node, with the same changeId. At most 50 are listed: when the observation cites more,
        /// the 50 oldest. Absent when it cites none.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 0, Max = 50)]
        public List<RelatedChange> RelatedChanges { get; set; } = AWSConfigs.InitializeCollections ? new List<RelatedChange>() : null;

        /// <summary>
        /// Checks to see if the RelatedChanges property is set.
        /// </summary>
        internal bool IsSetRelatedChanges() => this.RelatedChanges != null && (this.RelatedChanges.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Severity. The severity assigned to the observation.
        /// </summary>
        [AWSProperty(Required = true)]
        public ObservationSeverity Severity { get; set; }

        /// <summary>
        /// Checks to see if the Severity property is set.
        /// </summary>
        internal bool IsSetSeverity() => this.Severity != null;

        /// <summary>
        /// Gets and sets the property Status. The current status of the observation.
        /// </summary>
        [AWSProperty(Required = true)]
        public ObservationStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property Summary. A human-readable summary of what was found.
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true)]
        public string Summary { get; set; }

        /// <summary>
        /// Checks to see if the Summary property is set.
        /// </summary>
        internal bool IsSetSummary() => this.Summary != null;

        /// <summary>
        /// Gets and sets the property Title. A short human-readable headline for the observation.
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true)]
        public string Title { get; set; }

        /// <summary>
        /// Checks to see if the Title property is set.
        /// </summary>
        internal bool IsSetTitle() => this.Title != null;

        /// <summary>
        /// Gets and sets the property UpdatedAt. When the observation was last modified.
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Checks to see if the UpdatedAt property is set.
        /// </summary>
        internal bool IsSetUpdatedAt() => this.UpdatedAt.HasValue;
    }
}
