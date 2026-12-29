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
    /// Container for the parameters to the CreateCluster operation. The CreateCluster API
    /// allows you to create both single-Region clusters and multi-Region clusters. Use the
    /// <i>multiRegionProperties</i> parameter to create a multi-Region cluster. A multi-Region
    /// cluster has either two peer Regions and a witness Region, or three peer Regions and
    /// no witness Region. <note> <para> Creating multi-Region clusters requires additional
    /// IAM permissions beyond those needed for single-Region clusters, as detailed in the
    /// <b>Required permissions</b> section below. </para> </note> <para> <b>Required permissions</b>
    /// </para> <dl> <dt>dsql:CreateCluster</dt> <dd> <para> Required to create a cluster.
    /// </para> <para> Resources: <c>arn:aws:dsql:region:account-id:cluster/*</c> </para>
    /// </dd> <dt>dsql:TagResource</dt> <dd> <para> Permission to add tags to a resource.
    /// </para> <para> Resources: <c>arn:aws:dsql:region:account-id:cluster/*</c> </para>
    /// </dd> <dt>dsql:PutMultiRegionProperties</dt> <dd> <para> Permission to configure multi-Region
    /// properties for a cluster. </para> <para> Resources: <c>arn:aws:dsql:region:account-id:cluster/*</c>
    /// </para> </dd> <dt>dsql:AddPeerCluster</dt> <dd> <para> When specifying <c>multiRegionProperties.clusters</c>,
    /// permission to add peer clusters. </para> <para> Resources: </para> <ul> <li> <para>
    /// Local cluster: <c>arn:aws:dsql:region:account-id:cluster/*</c> </para> </li> <li>
    /// <para> Each peer cluster: exact ARN of each specified peer cluster </para> </li> </ul>
    /// </dd> <dt>dsql:UpdateClusterRecoveryConfiguration</dt> <dd> <para> With this permission,
    /// you can set the cluster's recovery period. You need this permission when you specify
    /// <c>recoveryPeriodInDays</c>. </para> <para> Resources: <c>arn:aws:dsql:region:account-id:cluster/*</c>
    /// </para> </dd> <dt>dsql:CreateClusterFromSource</dt> <dd> <para> With this permission,
    /// you can create a cluster from a source cluster's data. You need this permission when
    /// you specify <c>source</c>. </para> <para> Resources: exact ARN of the source cluster
    /// </para> </dd> <dt>dsql:PutWitnessRegion</dt> <dd> <para> When specifying <c>multiRegionProperties.witnessRegion</c>,
    /// permission to set a witness Region. This permission is checked both in the cluster
    /// Region and in the witness Region. </para> <para> Resources: <c>arn:aws:dsql:region:account-id:cluster/*</c>
    /// </para> <para> Condition Keys: <c>dsql:WitnessRegion</c> (matching the specified witness
    /// region) </para> </dd> </dl> <important> <ul> <li> <para> The witness Region specified
    /// in <c>multiRegionProperties.witnessRegion</c> cannot be the same as the cluster's
    /// Region. </para> </li> </ul> </important>
    /// </summary>
    public partial class CreateClusterRequest : AmazonDSQLRequest
    {
        /// <summary>
        /// Gets and sets the property BypassPolicyLockoutSafetyCheck. 
        /// <para>
        /// An optional field that controls whether to bypass the lockout prevention check. When
        /// set to true, this parameter allows you to apply a policy that might lock you out of
        /// the cluster. Use with caution.
        /// </para>
        /// </summary>
        public bool? BypassPolicyLockoutSafetyCheck { get; set; }

        /// <summary>
        /// Checks to see if the BypassPolicyLockoutSafetyCheck property is set.
        /// </summary>
        internal bool IsSetBypassPolicyLockoutSafetyCheck() => this.BypassPolicyLockoutSafetyCheck.HasValue;

        /// <summary>
        /// Gets and sets the property ClientToken. 
        /// <para>
        /// A unique, case-sensitive identifier that you provide to ensure the idempotency of
        /// the request. Idempotency ensures that an API request completes only once. With an
        /// idempotent request, if the original request completes successfully, the subsequent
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
        /// If enabled, you can't delete your cluster. You must first disable this property before
        /// you can delete your cluster.
        /// </para>
        /// </summary>
        public bool? DeletionProtectionEnabled { get; set; }

        /// <summary>
        /// Checks to see if the DeletionProtectionEnabled property is set.
        /// </summary>
        internal bool IsSetDeletionProtectionEnabled() => this.DeletionProtectionEnabled.HasValue;

        /// <summary>
        /// Gets and sets the property EarlyAccess. 
        /// <para>
        /// The early-access features to enable for the cluster. Each feature can appear only
        /// once. For example:
        /// </para>
        ///  <dl> <dt>version-upgrades</dt> <dd> 
        /// <para>
        /// Makes the cluster eligible for a major version upgrade. To upgrade the cluster, specify
        /// <c>versions</c> in <i>UpdateCluster</i> or use the Aurora DSQL console. For more information,
        /// see <a href="https://docs.aws.amazon.com/aurora-dsql/latest/userguide/version-upgrade.html">Upgrading
        /// cluster versions in Aurora DSQL</a> in the <i>Aurora DSQL User Guide</i>.
        /// </para>
        ///  </dd> <dt>preview-versions</dt> <dd> 
        /// <para>
        /// You can create the cluster on a preview major version. You must specify the preview
        /// version in <c>versions</c>.
        /// </para>
        ///  </dd> </dl> 
        /// <para>
        /// Both <c>version-upgrades</c> and <c>preview-versions</c> require an ephemeral cluster,
        /// so you must also specify <c>ephemeral</c>:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// To create an ephemeral cluster on a preview version, specify <c>ephemeral</c>, <c>preview-versions</c>
        /// in <c>earlyAccess</c>, and one preview version in <c>versions</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// To create an ephemeral cluster from a source, specify <c>ephemeral</c> and <c>version-upgrades</c>
        /// in <c>earlyAccess</c>, and omit <c>versions</c>. You can't specify <c>preview-versions</c>
        /// together with <c>source</c>.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// You can't add or remove early-access features after you create the cluster.
        /// </para>
        ///  
        /// <para>
        /// For more information, see <a href="https://docs.aws.amazon.com/aurora-dsql/latest/userguide/ephemeral-clusters.html">Early-access
        /// features and ephemeral clusters in Aurora DSQL</a> in the <i>Aurora DSQL User Guide</i>.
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
        /// Gets and sets the property Ephemeral. 
        /// <para>
        /// The amount of time that the cluster exists before Aurora DSQL deletes it automatically,
        /// as an ISO 8601 duration such as <c>PT12H</c> or <c>P3D</c>. The maximum is 7 days
        /// (<c>P7D</c>). If you omit this parameter, the cluster isn't ephemeral.
        /// </para>
        ///  
        /// <para>
        /// If you specify <c>ephemeral</c>, you must also specify at least one feature in <c>earlyAccess</c>.
        /// You can't create an ephemeral multi-Region cluster, and you can't change how long
        /// an ephemeral cluster exists after you create it.
        /// </para>
        ///  
        /// <para>
        /// You can't recover an ephemeral cluster to an earlier point in time. Its recovery period
        /// is 0, even if you create it from a source cluster that has a recovery period. If you
        /// specify <c>ephemeral</c> and a <c>recoveryPeriodInDays</c> greater than 0, the request
        /// fails.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string Ephemeral { get; set; }

        /// <summary>
        /// Checks to see if the Ephemeral property is set.
        /// </summary>
        internal bool IsSetEphemeral() => this.Ephemeral != null;

        /// <summary>
        /// Gets and sets the property KmsEncryptionKey. 
        /// <para>
        /// The KMS key that encrypts and protects the data on your cluster. You can specify the
        /// ARN, ID, or alias of an existing key or have Amazon Web Services create a default
        /// key for you.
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
        /// The metric groups to enable for advanced monitoring on the cluster. Advanced monitoring
        /// collects detailed database metrics and logs to help you analyze and resolve performance
        /// issues. If you omit this parameter, no metric groups are enabled.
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
        /// Specifies the multi-Region cluster configuration for the new cluster, such as the
        /// <c>multiRegionEnabled</c> setting, a witness Region, or a set of peer clusters. The
        /// members you provide depend on the cluster's topology.
        /// </para>
        /// </summary>
        public MultiRegionProperties MultiRegionProperties { get; set; }

        /// <summary>
        /// Checks to see if the MultiRegionProperties property is set.
        /// </summary>
        internal bool IsSetMultiRegionProperties() => this.MultiRegionProperties != null;

        /// <summary>
        /// Gets and sets the property Policy. 
        /// <para>
        /// An optional resource-based policy document in JSON format that defines access permissions
        /// for the cluster.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 20480)]
        public string Policy { get; set; }

        /// <summary>
        /// Checks to see if the Policy property is set.
        /// </summary>
        internal bool IsSetPolicy() => this.Policy != null;

        /// <summary>
        /// Gets and sets the property RecoveryPeriodInDays. 
        /// <para>
        /// The number of days that you can recover the cluster to an earlier point in time. To
        /// opt the cluster out of point-in-time recovery, specify 0.
        /// </para>
        ///  
        /// <para>
        /// If you don't specify <c>recoveryPeriodInDays</c> and you create a new cluster, it
        /// defaults to 0. If you create a cluster from a source and don't specify it, the new
        /// cluster copies the source cluster's recovery period, unless the new cluster is ephemeral.
        /// </para>
        ///  
        /// <para>
        /// You can't recover an ephemeral cluster to an earlier point in time. If you specify
        /// <c>ephemeral</c>, the recovery period is 0, even if you create the cluster from a
        /// source cluster that has a recovery period. If you specify <c>ephemeral</c> and a <c>recoveryPeriodInDays</c>
        /// greater than 0, the request fails.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 35)]
        public int? RecoveryPeriodInDays { get; set; }

        /// <summary>
        /// Checks to see if the RecoveryPeriodInDays property is set.
        /// </summary>
        internal bool IsSetRecoveryPeriodInDays() => this.RecoveryPeriodInDays.HasValue;

        /// <summary>
        /// Gets and sets the property Source. 
        /// <para>
        /// The data to create the cluster from. To create a cluster from a source cluster's data
        /// at a point in time, specify <c>pointInTime</c>. If you omit this parameter, the cluster
        /// is created empty.
        /// </para>
        ///  
        /// <para>
        /// Creating a cluster from a source doesn't change the source cluster. The new cluster
        /// is <c>CREATING</c> until its data is restored. While it is, <i>GetCluster</i> returns
        /// its progress in <c>creationProgressPercent</c>.
        /// </para>
        ///  
        /// <para>
        /// To create an ephemeral copy of the source cluster, also specify <c>ephemeral</c> and
        /// <c>earlyAccess</c>.
        /// </para>
        ///  
        /// <para>
        /// To create a multi-Region cluster from a multi-Region source, call <i>CreateCluster</i>
        /// in each Region with that Region's source cluster and the same point in time, then
        /// peer the new clusters. If the Regions don't agree on the source, the clusters fail
        /// when they peer, and <i>GetCluster</i> returns the reason in <c>statusReason</c>.
        /// </para>
        /// </summary>
        public ClusterSource Source { get; set; }

        /// <summary>
        /// Checks to see if the Source property is set.
        /// </summary>
        internal bool IsSetSource() => this.Source != null;

        /// <summary>
        /// Gets and sets the property Tags. 
        /// <para>
        /// A map of key and value pairs to use to tag your cluster.
        /// </para>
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
        /// The major version to create the cluster on. Specify one version. If you omit this
        /// parameter, Aurora DSQL chooses the version.
        /// </para>
        ///  
        /// <para>
        /// To create a cluster on a preview version, such as <c>MVR.2026.1</c>, also specify
        /// <c>preview-versions</c> in <c>earlyAccess</c> and a duration in <c>ephemeral</c>.
        /// </para>
        ///  
        /// <para>
        /// You can't specify <c>versions</c> together with <c>source</c>. A cluster that you
        /// create from a source uses the source cluster's version.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<CreateClusterVersionEntry> Versions { get; set; } = AWSConfigs.InitializeCollections ? new List<CreateClusterVersionEntry>() : null;

        /// <summary>
        /// Checks to see if the Versions property is set.
        /// </summary>
        internal bool IsSetVersions() => this.Versions != null && (this.Versions.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
