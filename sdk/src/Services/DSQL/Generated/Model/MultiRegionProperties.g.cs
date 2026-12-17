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
    /// Defines the structure for multi-Region cluster configurations, including the set of
    /// linked clusters and, for a cluster that has a witness Region, the witness Region.
    /// </summary>
    public partial class MultiRegionProperties
    {
        /// <summary>
        /// Gets and sets the property Clusters. 
        /// <para>
        /// The Amazon Resource Names (ARNs) of the clusters in the multi-Region cluster, one
        /// cluster per Amazon Web Services Region. In a request, specify the ARNs of the peer
        /// clusters. <i>GetCluster</i> returns the ARNs of all the clusters in the multi-Region
        /// cluster, including the cluster that you requested.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<string> Clusters { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the Clusters property is set.
        /// </summary>
        internal bool IsSetClusters() => this.Clusters != null && (this.Clusters.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property MultiRegionEnabled. 
        /// <para>
        /// Specifies whether to create the cluster as part of a multi-Region cluster. To create
        /// a multi-Region cluster that has three peer Regions and no witness Region, set this
        /// property to <c>true</c> and omit <c>witnessRegion</c>. The cluster stays in the <c>PENDING_SETUP</c>
        /// state until you peer it with the other clusters by using <i>UpdateCluster</i>. For
        /// the steps, see <a href="https://docs.aws.amazon.com/aurora-dsql/latest/userguide/multi-region-aws-cli.html#creating-three-region-clusters">Create
        /// a three-Region cluster</a> in the <i>Aurora DSQL User Guide</i>.
        /// </para>
        ///  
        /// <para>
        /// Specify this property only in requests. <i>GetCluster</i> doesn't return <c>multiRegionEnabled</c>.
        /// </para>
        ///  
        /// <para>
        /// Aurora DSQL rejects the request in the following cases:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// You provide <c>multiRegionProperties</c> without <c>multiRegionEnabled</c>, a <c>witnessRegion</c>,
        /// or <c>clusters</c>. To create a single-Region cluster, omit <c>multiRegionProperties</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// In <i>CreateCluster</i>, you set <c>multiRegionEnabled</c> to <c>false</c> and also
        /// provide a <c>witnessRegion</c> or a non-empty <c>clusters</c> list.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// In <i>UpdateCluster</i>, you set <c>multiRegionEnabled</c> to <c>false</c>.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// Removing <c>multiRegionProperties</c> doesn't change a multi-Region cluster into a
        /// single-Region cluster.
        /// </para>
        /// </summary>
        public bool? MultiRegionEnabled { get; set; }

        /// <summary>
        /// Checks to see if the MultiRegionEnabled property is set.
        /// </summary>
        internal bool IsSetMultiRegionEnabled() => this.MultiRegionEnabled.HasValue;

        /// <summary>
        /// Gets and sets the property WitnessRegion. 
        /// <para>
        /// The Amazon Web Services Region that serves as the witness region for a multi-Region
        /// cluster. The witness Region helps maintain cluster consistency and quorum.
        /// </para>
        ///  
        /// <para>
        /// This property applies only to a multi-Region cluster that has two peer Regions and
        /// a witness Region. A multi-Region cluster that has three peer Regions has no witness
        /// Region and doesn't include this property.
        /// </para>
        /// </summary>
        [AWSProperty(Max = 50)]
        public string WitnessRegion { get; set; }

        /// <summary>
        /// Checks to see if the WitnessRegion property is set.
        /// </summary>
        internal bool IsSetWitnessRegion() => this.WitnessRegion != null;
    }
}
