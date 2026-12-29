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
    /// Container for the parameters to the UpdateCluster operation. With the <i>UpdateCluster</i>
    /// API, you can modify both single-Region and multi-Region cluster configurations. Use
    /// the <i>multiRegionProperties</i> parameter to set the peer clusters of a multi-Region
    /// cluster. For a cluster that has a witness Region, you can also set the witness Region.
    /// Use the <i>versions</i> parameter to start and manage a major version upgrade. <note>
    /// <para> <i>UpdateCluster</i> accepts <i>multiRegionProperties</i> when a multi-Region
    /// cluster is in the <c>PENDING_SETUP</c> state. After peering completes, <i>UpdateCluster</i>
    /// rejects any request that includes <i>multiRegionProperties</i>. To use a different
    /// witness Region or peer clusters, create a new multi-Region cluster. </para> <para>
    /// Note that updating multi-Region clusters requires additional IAM permissions beyond
    /// those needed for standard cluster updates, as detailed in the Permissions section.
    /// </para> </note> <para> <b>Required permissions</b> </para> <dl> <dt>dsql:UpdateCluster</dt>
    /// <dd> <para> Permission to update a DSQL cluster. </para> <para> Resources: <c>arn:aws:dsql:<i>region</i>:<i>account-id</i>:cluster/<i>cluster-id</i>
    /// </c> </para> </dd> </dl> <dl> <dt>dsql:UpdateClusterRecoveryConfiguration</dt> <dd>
    /// <para> With this permission, you can set the cluster's recovery period. You need this
    /// permission when you specify <c>recoveryPeriodInDays</c>. </para> <para> Resources:
    /// <c>arn:aws:dsql:<i>region</i>:<i>account-id</i>:cluster/<i>cluster-id</i> </c> </para>
    /// </dd> </dl> <dl> <dt>dsql:UpdateClusterVersions</dt> <dd> <para> To specify <c>versions</c>
    /// in <i>UpdateCluster</i>, you must have the <c>dsql:UpdateClusterVersions</c> permission.
    /// You specify <c>versions</c> to start and manage a major version upgrade of the cluster.
    /// </para> <para> Resources: <c>arn:aws:dsql:<i>region</i>:<i>account-id</i>:cluster/<i>cluster-id</i>
    /// </c> </para> </dd> </dl> <dl> <dt>dsql:PutMultiRegionProperties</dt> <dd> <para> Permission
    /// to configure multi-Region properties for a cluster. </para> <para> Resources: <c>arn:aws:dsql:<i>region</i>:<i>account-id</i>:cluster/<i>cluster-id</i>
    /// </c> </para> </dd> </dl> <dl> <dt>dsql:GetCluster</dt> <dd> <para> Permission to retrieve
    /// cluster information. </para> <para> Resources: <c>arn:aws:dsql:<i>region</i>:<i>account-id</i>:cluster/<i>cluster-id</i>
    /// </c> </para> </dd> <dt>dsql:AddPeerCluster</dt> <dd> <para> Permission to add peer
    /// clusters. </para> <para> Resources: </para> <ul> <li> <para> Local cluster: <c>arn:aws:dsql:<i>region</i>:<i>account-id</i>:cluster/<i>cluster-id</i>
    /// </c> </para> </li> <li> <para> Each peer cluster: exact ARN of each specified peer
    /// cluster </para> </li> </ul> </dd> <dt>dsql:RemovePeerCluster</dt> <dd> <para> Permission
    /// to remove peer clusters. When you list peer clusters in <c>multiRegionProperties.clusters</c>,
    /// you need this permission for each current peer cluster that your list omits. </para>
    /// <para> Resources: </para> <ul> <li> <para> Each removed peer cluster: exact ARN of
    /// each removed peer cluster, in its own Region </para> </li> </ul> </dd> </dl> <dl>
    /// <dt>dsql:PutWitnessRegion</dt> <dd> <para> Permission to set a witness Region. </para>
    /// <para> Resources: <c>arn:aws:dsql:<i>region</i>:<i>account-id</i>:cluster/<i>cluster-id</i>
    /// </c> </para> <para> Condition Keys: dsql:WitnessRegion (matching the specified witness
    /// Region) </para> <para> <b>This permission is checked both in the cluster Region and
    /// in the witness Region.</b> </para> </dd> </dl> <important> <ul> <li> <para> The witness
    /// Region specified in <c>multiRegionProperties.witnessRegion</c> cannot be the same
    /// as the cluster's Region. </para> </li> <li> <para> When you list peer clusters in
    /// <c>multiRegionProperties.clusters</c>, you need <c>dsql:AddPeerCluster</c> for every
    /// peer cluster in your request. You need <c>dsql:RemovePeerCluster</c> only for the
    /// peer clusters that the update removes. </para> </li> </ul> </important>
    /// </summary>
    public partial class UpdateClusterRequest : AmazonDSQLRequest
    {
        /// <summary>
        /// Gets and sets the property ClientToken. 
        /// <para>
        /// A unique, case-sensitive identifier that you provide to ensure the idempotency of
        /// the request. Idempotency ensures that an API request completes only once. With an
        /// idempotent request, if the original request completes successfully. The subsequent
        /// retries with the same client token return the result from the original successful
        /// request and they have no additional effect.
        /// </para>
        ///  
        /// <para>
        /// If you don't specify a client token, the Amazon Web Services SDK automatically generates
        /// one.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 128)]
        public string ClientToken { get; set; }

        /// <summary>
        /// Checks to see if the ClientToken property is set.
        /// </summary>
        internal bool IsSetClientToken() => this.ClientToken != null;

        /// <summary>
        /// Gets and sets the property DeletionProtectionEnabled. 
        /// <para>
        /// Specifies whether to enable deletion protection in your cluster.
        /// </para>
        /// </summary>
        public bool? DeletionProtectionEnabled { get; set; }

        /// <summary>
        /// Checks to see if the DeletionProtectionEnabled property is set.
        /// </summary>
        internal bool IsSetDeletionProtectionEnabled() => this.DeletionProtectionEnabled.HasValue;

        /// <summary>
        /// Gets and sets the property Identifier. 
        /// <para>
        /// The ID of the cluster you want to update.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string Identifier { get; set; }

        /// <summary>
        /// Checks to see if the Identifier property is set.
        /// </summary>
        internal bool IsSetIdentifier() => this.Identifier != null;

        /// <summary>
        /// Gets and sets the property KmsEncryptionKey. 
        /// <para>
        /// The KMS key that encrypts and protects the data on your cluster. You can specify the
        /// ARN, ID, or alias of an existing key or have Amazon Web Services create a default
        /// key for you.
        /// </para>
        ///  
        /// <para>
        /// To switch to the key owned by Amazon Web Services, specify the reserved value <c>AWS_OWNED_KMS_KEY</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 2048)]
        public string KmsEncryptionKey { get; set; }

        /// <summary>
        /// Checks to see if the KmsEncryptionKey property is set.
        /// </summary>
        internal bool IsSetKmsEncryptionKey() => this.KmsEncryptionKey != null;

        /// <summary>
        /// Gets and sets the property MetricGroups. 
        /// <para>
        /// The complete set of metric groups to enable for advanced monitoring on the cluster.
        /// This list replaces the current set, so any metric group that you don't include is
        /// disabled. To disable all metric groups, specify an empty list (<c>[]</c>). If you
        /// omit this parameter, the current setting doesn't change.
        /// </para>
        ///  
        /// <para>
        /// To view the metric groups enabled on a cluster, use <i>GetCluster</i>.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 20)]
        public List<MetricGroupRequest> MetricGroups { get; set; } = AWSConfigs.InitializeCollections ? new List<MetricGroupRequest>() : null;

        /// <summary>
        /// Checks to see if the MetricGroups property is set.
        /// </summary>
        internal bool IsSetMetricGroups() => this.MetricGroups != null && (this.MetricGroups.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property MultiRegionProperties. 
        /// <para>
        /// The new multi-Region cluster configuration settings to be applied during an update
        /// operation.
        /// </para>
        /// </summary>
        public MultiRegionProperties MultiRegionProperties { get; set; }

        /// <summary>
        /// Checks to see if the MultiRegionProperties property is set.
        /// </summary>
        internal bool IsSetMultiRegionProperties() => this.MultiRegionProperties != null;

        /// <summary>
        /// Gets and sets the property RecoveryPeriodInDays. 
        /// <para>
        /// The number of days that you can recover the cluster to an earlier point in time. To
        /// opt the cluster out of point-in-time recovery, specify 0. If you omit this parameter,
        /// the recovery period doesn't change.
        /// </para>
        ///  
        /// <para>
        /// You can't specify a value greater than 0 for an ephemeral cluster.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 35)]
        public int? RecoveryPeriodInDays { get; set; }

        /// <summary>
        /// Checks to see if the RecoveryPeriodInDays property is set.
        /// </summary>
        internal bool IsSetRecoveryPeriodInDays() => this.RecoveryPeriodInDays.HasValue;

        /// <summary>
        /// Gets and sets the property Versions. 
        /// <para>
        /// The complete list of major versions for the cluster, with the action for each version.
        /// This list replaces the current list. If you omit this parameter, the versions don't
        /// change.
        /// </para>
        ///  
        /// <para>
        /// You can specify <c>versions</c> only for a cluster that has the <c>version-upgrades</c>
        /// early-access feature. To enable this feature, specify it in <c>earlyAccess</c> when
        /// you create the cluster with <i>CreateCluster</i>. You can't add it later. For more
        /// information, see <a href="https://docs.aws.amazon.com/aurora-dsql/latest/userguide/ephemeral-clusters.html">Early-access
        /// features and ephemeral clusters in Aurora DSQL</a> in the <i>Aurora DSQL User Guide</i>.
        /// </para>
        ///  
        /// <para>
        /// The list can contain at most two versions. Each version can appear only once, and
        /// exactly one version must have the <c>DEFAULT</c> action. Use this parameter to do
        /// the following:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// To start an upgrade, keep the current version as <c>DEFAULT</c> and add the new version
        /// with the <c>ALLOW</c> action. You can't add a new version as <c>DEFAULT</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// To make the new version the default for new connections, specify <c>DEFAULT</c> for
        /// the new version and <c>ALLOW</c> for the previous version.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// To retire the previous version, specify <c>DRAIN</c> for it. After the drain is complete,
        /// specify <c>DECOMMISSION</c>. You can't undo <c>DECOMMISSION</c>. After the decommission
        /// is complete, <i>GetCluster</i> continues to return the most recently decommissioned
        /// version, with the <c>DECOMMISSION</c> action and the <c>COMPLETE</c> status.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// To cancel an upgrade, omit the new version from the list. You can't specify <c>CANCEL</c>.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        ///  <i>UpdateCluster</i> returns before the change is complete. To view the action and
        /// status of each version, use <i>GetCluster</i>.
        /// </para>
        ///  
        /// <para>
        /// For more information, see <a href="https://docs.aws.amazon.com/aurora-dsql/latest/userguide/version-upgrade.html">Upgrading
        /// cluster versions in Aurora DSQL</a> in the <i>Aurora DSQL User Guide</i>.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<VersionEntryRequest> Versions { get; set; } = AWSConfigs.InitializeCollections ? new List<VersionEntryRequest>() : null;

        /// <summary>
        /// Checks to see if the Versions property is set.
        /// </summary>
        internal bool IsSetVersions() => this.Versions != null && (this.Versions.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
