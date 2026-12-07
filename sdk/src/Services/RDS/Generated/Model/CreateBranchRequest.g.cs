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
    /// Container for the parameters to the CreateBranch operation. Creates a branch of an
    /// Amazon Aurora PostgreSQL DB cluster, called the root DB cluster of the branch. Amazon
    /// Relational Database Service (Amazon RDS) creates the branch as an isolated, writable
    /// copy of the DB cluster with its own endpoint, for development and testing. <para>
    /// Every branch has a time to live (TTL). When the TTL ends, Amazon RDS deletes the branch.
    /// </para> <para> A DB cluster can have up to 50 branches, or up to 10 branches for a
    /// free plan account. Branches that are being deleted count toward this quota. For the
    /// quota on branches per account, see <a href="https://docs.aws.amazon.com/AmazonRDS/latest/AuroraUserGuide/CHAP_Limits.html">Quotas
    /// for Amazon Aurora</a> in the <i>Amazon Aurora User Guide</i>. </para> <para> CreateBranch
    /// returns the branch with the status <c>creating</c>. </para>
    /// </summary>
    public partial class CreateBranchRequest : AmazonRDSRequest
    {
        /// <summary>
        /// Gets and sets the property BranchName. 
        /// <para>
        /// The name of the branch. The name must be unique among the branches of the root DB
        /// cluster.
        /// </para>
        ///  
        /// <para>
        /// Branch names aren't case-sensitive. Amazon RDS keeps the name in the case that you
        /// specify, but a DB cluster can't have two branches whose names differ only in case.
        /// </para>
        ///  
        /// <para>
        /// The following constraints apply to this parameter:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// Must contain from 1 to 63 alphanumeric characters or hyphens.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// First character must be a letter.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// Example: <c>my-feature-branch</c> 
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 63)]
        public string BranchName { get; set; }

        /// <summary>
        /// Checks to see if the BranchName property is set.
        /// </summary>
        internal bool IsSetBranchName() => this.BranchName != null;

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
        /// Gets and sets the property SourceBranchName. 
        /// <para>
        /// The name or Amazon Resource Name (ARN) of the branch to create the branch from. The
        /// source branch must belong to the DB cluster that you specify in <c>SourceDBClusterIdentifier</c>.
        /// </para>
        ///  
        /// <para>
        /// If you don't specify this parameter, Amazon RDS creates the branch from the DB cluster.
        /// </para>
        ///  
        /// <para>
        /// The following constraints apply to this parameter:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// A branch name must contain from 1 to 63 alphanumeric characters or hyphens, and start
        /// with a letter.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// A branch ARN must be the ARN of a branch in your Amazon Web Services account and Amazon
        /// Web Services Region.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The source branch must be available.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The source branch can't itself have been created from a branch.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The source branch must expire in at least 3600 seconds (1 hour).
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Can't be specified with <c>TtlSeconds</c>.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Min = 1, Max = 255)]
        public string SourceBranchName { get; set; }

        /// <summary>
        /// Checks to see if the SourceBranchName property is set.
        /// </summary>
        internal bool IsSetSourceBranchName() => this.SourceBranchName != null;

        /// <summary>
        /// Gets and sets the property SourceDBClusterIdentifier. 
        /// <para>
        /// The identifier of the DB cluster to create the branch from. If you specify <c>SourceBranchName</c>,
        /// this is the root DB cluster of the source branch.
        /// </para>
        ///  
        /// <para>
        /// You can specify either of the following:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// The name of the DB cluster.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The Amazon Resource Name (ARN) of the DB cluster.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// You can't specify the DB cluster of a branch.
        /// </para>
        ///  
        /// <para>
        /// The following constraints apply to this parameter:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// Must match the identifier of an existing DB cluster.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The DB cluster and its writer DB instance must be available.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// A DB cluster ARN must be the ARN of a DB cluster in your Amazon Web Services account
        /// and Amazon Web Services Region.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 255)]
        public string SourceDBClusterIdentifier { get; set; }

        /// <summary>
        /// Checks to see if the SourceDBClusterIdentifier property is set.
        /// </summary>
        internal bool IsSetSourceDBClusterIdentifier() => this.SourceDBClusterIdentifier != null;

        /// <summary>
        /// Gets and sets the property Tags. 
        /// <para>
        /// Tags to assign to the branch.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<Tag> Tags { get; set; } = AWSConfigs.InitializeCollections ? new List<Tag>() : null;

        /// <summary>
        /// Checks to see if the Tags property is set.
        /// </summary>
        internal bool IsSetTags() => this.Tags != null && (this.Tags.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property TtlSeconds. 
        /// <para>
        /// The number of seconds after the branch is created that Amazon RDS deletes it.
        /// </para>
        ///  
        /// <para>
        /// Default: 86400 (24 hours)
        /// </para>
        ///  
        /// <para>
        /// The following constraints apply to this parameter:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// Must be a value from 3600 (1 hour) to 7776000 (90 days).
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Can't be specified with <c>SourceBranchName</c>. A branch created from a branch expires
        /// when its source branch expires.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public long? TtlSeconds { get; set; }

        /// <summary>
        /// Checks to see if the TtlSeconds property is set.
        /// </summary>
        internal bool IsSetTtlSeconds() => this.TtlSeconds.HasValue;
    }
}
