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

namespace Amazon.RDS.Model
{
    /// <summary>
    /// Contains the details of a branch of an Aurora PostgreSQL DB cluster.
    /// 
    ///  
    /// <para>
    /// This data type is used as a response element in the <c>CreateBranch</c>, <c>DeleteBranch</c>,
    /// and <c>DescribeBranches</c> actions.
    /// </para>
    /// </summary>
    public partial class Branch
    {
        /// <summary>
        /// Gets and sets the property BranchArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the branch.
        /// </para>
        /// </summary>
        public string BranchArn { get; set; }

        /// <summary>
        /// Checks to see if the BranchArn property is set.
        /// </summary>
        internal bool IsSetBranchArn() => this.BranchArn != null;

        /// <summary>
        /// Gets and sets the property BranchCreateTime. 
        /// <para>
        /// The time when the branch was created, in Universal Coordinated Time (UTC).
        /// </para>
        /// </summary>
        public DateTime? BranchCreateTime { get; set; }

        /// <summary>
        /// Checks to see if the BranchCreateTime property is set.
        /// </summary>
        internal bool IsSetBranchCreateTime() => this.BranchCreateTime.HasValue;

        /// <summary>
        /// Gets and sets the property BranchExpiryTime. 
        /// <para>
        /// The time when the branch expires, in Universal Coordinated Time (UTC). Amazon RDS
        /// deletes the branch at this time.
        /// </para>
        /// </summary>
        public DateTime? BranchExpiryTime { get; set; }

        /// <summary>
        /// Checks to see if the BranchExpiryTime property is set.
        /// </summary>
        internal bool IsSetBranchExpiryTime() => this.BranchExpiryTime.HasValue;

        /// <summary>
        /// Gets and sets the property BranchName. 
        /// <para>
        /// The name of the branch.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 63)]
        public string BranchName { get; set; }

        /// <summary>
        /// Checks to see if the BranchName property is set.
        /// </summary>
        internal bool IsSetBranchName() => this.BranchName != null;

        /// <summary>
        /// Gets and sets the property BranchResourceId. 
        /// <para>
        /// The Amazon Web Services Region-unique, immutable identifier of the branch.
        /// </para>
        /// </summary>
        public string BranchResourceId { get; set; }

        /// <summary>
        /// Checks to see if the BranchResourceId property is set.
        /// </summary>
        internal bool IsSetBranchResourceId() => this.BranchResourceId != null;

        /// <summary>
        /// Gets and sets the property DBClusterParameterGroup. 
        /// <para>
        /// The name of the DB cluster parameter group of the branch.
        /// </para>
        /// </summary>
        public string DBClusterParameterGroup { get; set; }

        /// <summary>
        /// Checks to see if the DBClusterParameterGroup property is set.
        /// </summary>
        internal bool IsSetDBClusterParameterGroup() => this.DBClusterParameterGroup != null;

        /// <summary>
        /// Gets and sets the property DBSubnetGroup. 
        /// <para>
        /// The name of the DB subnet group of the branch.
        /// </para>
        /// </summary>
        public string DBSubnetGroup { get; set; }

        /// <summary>
        /// Checks to see if the DBSubnetGroup property is set.
        /// </summary>
        internal bool IsSetDBSubnetGroup() => this.DBSubnetGroup != null;

        /// <summary>
        /// Gets and sets the property Endpoint. 
        /// <para>
        /// The DNS address of the branch. Connect to the branch at this address.
        /// </para>
        /// </summary>
        public string Endpoint { get; set; }

        /// <summary>
        /// Checks to see if the Endpoint property is set.
        /// </summary>
        internal bool IsSetEndpoint() => this.Endpoint != null;

        /// <summary>
        /// Gets and sets the property Engine. 
        /// <para>
        /// The database engine of the branch.
        /// </para>
        /// </summary>
        public string Engine { get; set; }

        /// <summary>
        /// Checks to see if the Engine property is set.
        /// </summary>
        internal bool IsSetEngine() => this.Engine != null;

        /// <summary>
        /// Gets and sets the property EngineVersion. 
        /// <para>
        /// The version of the database engine of the branch.
        /// </para>
        /// </summary>
        public string EngineVersion { get; set; }

        /// <summary>
        /// Checks to see if the EngineVersion property is set.
        /// </summary>
        internal bool IsSetEngineVersion() => this.EngineVersion != null;

        /// <summary>
        /// Gets and sets the property HttpEndpointEnabled. 
        /// <para>
        /// Indicates whether you can use the RDS Data API through the HTTP endpoint of the branch.
        /// </para>
        /// </summary>
        public bool? HttpEndpointEnabled { get; set; }

        /// <summary>
        /// Checks to see if the HttpEndpointEnabled property is set.
        /// </summary>
        internal bool IsSetHttpEndpointEnabled() => this.HttpEndpointEnabled.HasValue;

        /// <summary>
        /// Gets and sets the property IAMDatabaseAuthenticationEnabled. 
        /// <para>
        /// Indicates whether mapping of Amazon Web Services Identity and Access Management (IAM)
        /// accounts to database accounts is enabled for the branch.
        /// </para>
        /// </summary>
        public bool? IAMDatabaseAuthenticationEnabled { get; set; }

        /// <summary>
        /// Checks to see if the IAMDatabaseAuthenticationEnabled property is set.
        /// </summary>
        internal bool IsSetIAMDatabaseAuthenticationEnabled() => this.IAMDatabaseAuthenticationEnabled.HasValue;

        /// <summary>
        /// Gets and sets the property InternetAccessGatewayEnabled. 
        /// <para>
        /// Indicates whether the branch has internet-based connectivity enabled through an internet
        /// access gateway. With an internet access gateway, you connect to the branch over the
        /// internet without a VPC.
        /// </para>
        /// </summary>
        public bool? InternetAccessGatewayEnabled { get; set; }

        /// <summary>
        /// Checks to see if the InternetAccessGatewayEnabled property is set.
        /// </summary>
        internal bool IsSetInternetAccessGatewayEnabled() => this.InternetAccessGatewayEnabled.HasValue;

        /// <summary>
        /// Gets and sets the property Port. 
        /// <para>
        /// The port that the branch listens on.
        /// </para>
        /// </summary>
        public int? Port { get; set; }

        /// <summary>
        /// Checks to see if the Port property is set.
        /// </summary>
        internal bool IsSetPort() => this.Port.HasValue;

        /// <summary>
        /// Gets and sets the property RootArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the root DB cluster of the branch.
        /// </para>
        /// </summary>
        public string RootArn { get; set; }

        /// <summary>
        /// Checks to see if the RootArn property is set.
        /// </summary>
        internal bool IsSetRootArn() => this.RootArn != null;

        /// <summary>
        /// Gets and sets the property ScalingConfiguration. 
        /// <para>
        /// The capacity settings of the branch.
        /// </para>
        /// </summary>
        public BranchScalingConfiguration ScalingConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the ScalingConfiguration property is set.
        /// </summary>
        internal bool IsSetScalingConfiguration() => this.ScalingConfiguration != null;

        /// <summary>
        /// Gets and sets the property SourceArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the source of the branch: the root DB cluster, or
        /// the branch that the branch was created from.
        /// </para>
        /// </summary>
        public string SourceArn { get; set; }

        /// <summary>
        /// Checks to see if the SourceArn property is set.
        /// </summary>
        internal bool IsSetSourceArn() => this.SourceArn != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The status of the branch.
        /// </para>
        ///  
        /// <para>
        /// The branch status can be one of the following values:
        /// </para>
        ///  <dl> <dt>creating</dt> <dd> 
        /// <para>
        /// The branch is being created.
        /// </para>
        ///  </dd> <dt>available</dt> <dd> 
        /// <para>
        /// The branch is ready for use.
        /// </para>
        ///  </dd> <dt>deleting</dt> <dd> 
        /// <para>
        /// The branch is being deleted.
        /// </para>
        ///  </dd> <dt>failed</dt> <dd> 
        /// <para>
        /// The branch couldn't be created.
        /// </para>
        ///  </dd> <dt>insufficient-capacity</dt> <dd> 
        /// <para>
        /// The branch couldn't be created because there wasn't enough capacity. Delete the branch
        /// and try again later.
        /// </para>
        ///  </dd> <dt>incompatible-network</dt> <dd> 
        /// <para>
        /// The branch couldn't be created because of the network configuration of the source
        /// DB cluster.
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        public BranchStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property TagList. 
        /// <para>
        /// The tags assigned to the branch.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<Tag> TagList { get; set; } = AWSConfigs.InitializeCollections ? new List<Tag>() : null;

        /// <summary>
        /// Checks to see if the TagList property is set.
        /// </summary>
        internal bool IsSetTagList() => this.TagList != null && (this.TagList.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property TtlSeconds. 
        /// <para>
        /// The time to live (TTL) of the branch, in seconds after the branch was created.
        /// </para>
        /// </summary>
        public long? TtlSeconds { get; set; }

        /// <summary>
        /// Checks to see if the TtlSeconds property is set.
        /// </summary>
        internal bool IsSetTtlSeconds() => this.TtlSeconds.HasValue;

        /// <summary>
        /// Gets and sets the property VpcSecurityGroups. 
        /// <para>
        /// The VPC security groups of the branch.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<VpcSecurityGroupMembership> VpcSecurityGroups { get; set; } = AWSConfigs.InitializeCollections ? new List<VpcSecurityGroupMembership>() : null;

        /// <summary>
        /// Checks to see if the VpcSecurityGroups property is set.
        /// </summary>
        internal bool IsSetVpcSecurityGroups() => this.VpcSecurityGroups != null && (this.VpcSecurityGroups.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
