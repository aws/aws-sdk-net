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

namespace Amazon.DSQL.Model
{
    /// <summary>
    /// This is the response object from the GetCluster operation.
    /// </summary>
    public partial class GetClusterResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property Arn. 
        /// <para>
        /// The ARN of the retrieved cluster.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string Arn { get; set; }

        /// <summary>
        /// Checks to see if the Arn property is set.
        /// </summary>
        internal bool IsSetArn() => this.Arn != null;

        /// <summary>
        /// Gets and sets the property CreationProgressPercent. 
        /// <para>
        /// The percentage of the cluster's data restored so far when you create the cluster from
        /// a source. Present only while a cluster that you create from a source is <c>CREATING</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 100)]
        public int? CreationProgressPercent { get; set; }

        /// <summary>
        /// Checks to see if the CreationProgressPercent property is set.
        /// </summary>
        internal bool IsSetCreationProgressPercent() => this.CreationProgressPercent.HasValue;

        /// <summary>
        /// Gets and sets the property CreationTime. 
        /// <para>
        /// The time of when the cluster was created.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? CreationTime { get; set; }

        /// <summary>
        /// Checks to see if the CreationTime property is set.
        /// </summary>
        internal bool IsSetCreationTime() => this.CreationTime.HasValue;

        /// <summary>
        /// Gets and sets the property DeletionProtectionEnabled. 
        /// <para>
        /// Whether deletion protection is enabled in this cluster.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public bool? DeletionProtectionEnabled { get; set; }

        /// <summary>
        /// Checks to see if the DeletionProtectionEnabled property is set.
        /// </summary>
        internal bool IsSetDeletionProtectionEnabled() => this.DeletionProtectionEnabled.HasValue;

        /// <summary>
        /// Gets and sets the property DeletionTime. 
        /// <para>
        /// The last point in time that Aurora DSQL keeps data for the cluster. It's close to
        /// the time when you deleted the cluster. Present only when the status is <c>DELETING</c>
        /// or <c>DELETED</c>.
        /// </para>
        /// </summary>
        public DateTime? DeletionTime { get; set; }

        /// <summary>
        /// Checks to see if the DeletionTime property is set.
        /// </summary>
        internal bool IsSetDeletionTime() => this.DeletionTime.HasValue;

        /// <summary>
        /// Gets and sets the property EarlyAccess. 
        /// <para>
        /// The early-access features that are in effect on the cluster.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 32)]
        public List<string> EarlyAccess { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the EarlyAccess property is set.
        /// </summary>
        internal bool IsSetEarlyAccess() => this.EarlyAccess != null && (this.EarlyAccess.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property EncryptionDetails. 
        /// <para>
        /// The current encryption configuration details for the cluster.
        /// </para>
        /// </summary>
        public EncryptionDetails EncryptionDetails { get; set; }

        /// <summary>
        /// Checks to see if the EncryptionDetails property is set.
        /// </summary>
        internal bool IsSetEncryptionDetails() => this.EncryptionDetails != null;

        /// <summary>
        /// Gets and sets the property Endpoint. 
        /// <para>
        /// The connection endpoint for the cluster.
        /// </para>
        /// </summary>
        public string Endpoint { get; set; }

        /// <summary>
        /// Checks to see if the Endpoint property is set.
        /// </summary>
        internal bool IsSetEndpoint() => this.Endpoint != null;

        /// <summary>
        /// Gets and sets the property Ephemeral. 
        /// <para>
        /// When Aurora DSQL deletes the cluster automatically. Present only on ephemeral clusters.
        /// </para>
        /// </summary>
        public EphemeralDetails Ephemeral { get; set; }

        /// <summary>
        /// Checks to see if the Ephemeral property is set.
        /// </summary>
        internal bool IsSetEphemeral() => this.Ephemeral != null;

        /// <summary>
        /// Gets and sets the property Identifier. 
        /// <para>
        /// The ID of the retrieved cluster.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string Identifier { get; set; }

        /// <summary>
        /// Checks to see if the Identifier property is set.
        /// </summary>
        internal bool IsSetIdentifier() => this.Identifier != null;

        /// <summary>
        /// Gets and sets the property MetricGroups. 
        /// <para>
        /// The metric groups that you enabled for advanced monitoring on the cluster. If you
        /// haven't enabled any metric groups, the list is empty.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 20)]
        public List<MetricGroupResponse> MetricGroups { get; set; } = AWSConfigs.InitializeCollections ? new List<MetricGroupResponse>() : null;

        /// <summary>
        /// Checks to see if the MetricGroups property is set.
        /// </summary>
        internal bool IsSetMetricGroups() => this.MetricGroups != null && (this.MetricGroups.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property MultiRegionProperties. 
        /// <para>
        /// The current multi-Region cluster configuration, which includes the peer clusters and,
        /// for a cluster that has a witness Region, the witness Region.
        /// </para>
        /// </summary>
        public MultiRegionProperties MultiRegionProperties { get; set; }

        /// <summary>
        /// Checks to see if the MultiRegionProperties property is set.
        /// </summary>
        internal bool IsSetMultiRegionProperties() => this.MultiRegionProperties != null;

        /// <summary>
        /// Gets and sets the property RecoveryDetails. 
        /// <para>
        /// The point-in-time recovery settings and recovery window of the cluster.
        /// </para>
        /// </summary>
        public RecoveryDetails RecoveryDetails { get; set; }

        /// <summary>
        /// Checks to see if the RecoveryDetails property is set.
        /// </summary>
        internal bool IsSetRecoveryDetails() => this.RecoveryDetails != null;

        /// <summary>
        /// Gets and sets the property Source. 
        /// <para>
        /// The source cluster that you created the cluster from. Absent if you created an empty
        /// cluster.
        /// </para>
        /// </summary>
        public ClusterSourceDetails Source { get; set; }

        /// <summary>
        /// Checks to see if the Source property is set.
        /// </summary>
        internal bool IsSetSource() => this.Source != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The status of the retrieved cluster.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public ClusterStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property StatusReason. 
        /// <para>
        /// The reason that the cluster is in its current status. Present only when the status
        /// is <c>FAILED</c>.
        /// </para>
        /// </summary>
        public ClusterStatusReason StatusReason { get; set; }

        /// <summary>
        /// Checks to see if the StatusReason property is set.
        /// </summary>
        internal bool IsSetStatusReason() => this.StatusReason != null;

        /// <summary>
        /// Gets and sets the property Tags.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 200)]
        public Dictionary<string, string> Tags { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, string>() : null;

        /// <summary>
        /// Checks to see if the Tags property is set.
        /// </summary>
        internal bool IsSetTags() => this.Tags != null && (this.Tags.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Versions. 
        /// <para>
        /// The major versions of the cluster. Each entry shows the version, the most recent action
        /// for it, and the status of that action.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<VersionEntryResponse> Versions { get; set; } = AWSConfigs.InitializeCollections ? new List<VersionEntryResponse>() : null;

        /// <summary>
        /// Checks to see if the Versions property is set.
        /// </summary>
        internal bool IsSetVersions() => this.Versions != null && (this.Versions.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
