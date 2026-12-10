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
    /// allows you to create both single-Region clusters and multi-Region clusters. With the
    /// addition of the <i>multiRegionProperties</i> parameter, you can create a cluster with
    /// witness Region support and establish peer relationships with clusters in other Regions
    /// during creation. <note> <para> Creating multi-Region clusters requires additional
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
    /// you can set the cluster's recovery period. You need this permission in the following
    /// cases: </para> <ul> <li> <para> You create an empty cluster and specify <c>recoveryPeriodInDays</c>.
    /// </para> </li> <li> <para> You create a cluster from a source and the new cluster's
    /// recovery period isn't 0 (the default). The new cluster's recovery period is the value
    /// that you specify. If you don't specify <c>recoveryPeriodInDays</c>, the new cluster
    /// copies the source cluster's recovery period. </para> </li> </ul> <para> Resources:
    /// <c>arn:aws:dsql:region:account-id:cluster/*</c> </para> </dd> <dt>dsql:CreateClusterFromSource</dt>
    /// <dd> <para> With this permission, you can create a cluster from a source cluster's
    /// data. You need this permission when you specify <c>source</c>. </para> <para> Resources:
    /// exact ARN of the source cluster </para> </dd> <dt>dsql:PutWitnessRegion</dt> <dd>
    /// <para> When specifying <c>multiRegionProperties.witnessRegion</c>, permission to set
    /// a witness Region. This permission is checked both in the cluster Region and in the
    /// witness Region. </para> <para> Resources: <c>arn:aws:dsql:region:account-id:cluster/*</c>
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
        /// The configuration settings when creating a multi-Region cluster, including the witness
        /// region and linked cluster properties.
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
        /// cluster copies the source cluster's recovery period.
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
    }
}
