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
    /// Container for the parameters to the DescribeBranches operation. Describes branches.
    /// You can describe one branch, the branches of a DB cluster, or all of your branches
    /// in the Amazon Web Services Region. <para> Results are paginated. If more results are
    /// available, the response includes a <c>Marker</c>. To get the next page, call <c>DescribeBranches</c>
    /// again with that <c>Marker</c>. </para>
    /// </summary>
    public partial class DescribeBranchesRequest : AmazonRDSRequest
    {
        /// <summary>
        /// Gets and sets the property BranchName. 
        /// <para>
        /// The branch to describe. If you specify it, the response includes only that branch.
        /// </para>
        ///  
        /// <para>
        /// Specify either the Amazon Resource Name (ARN) of the branch, or the name of the branch
        /// together with <c>DBClusterIdentifier</c>.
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
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Min = 1, Max = 255)]
        public string BranchName { get; set; }

        /// <summary>
        /// Checks to see if the BranchName property is set.
        /// </summary>
        internal bool IsSetBranchName() => this.BranchName != null;

        /// <summary>
        /// Gets and sets the property DBClusterIdentifier. 
        /// <para>
        /// The name or Amazon Resource Name (ARN) of a root DB cluster. If you specify it, the
        /// response includes only branches of that DB cluster.
        /// </para>
        ///  
        /// <para>
        /// Constraints: A DB cluster ARN must be the ARN of a DB cluster in your Amazon Web Services
        /// account and Amazon Web Services Region.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 255)]
        public string DBClusterIdentifier { get; set; }

        /// <summary>
        /// Checks to see if the DBClusterIdentifier property is set.
        /// </summary>
        internal bool IsSetDBClusterIdentifier() => this.DBClusterIdentifier != null;

        /// <summary>
        /// Gets and sets the property Filters. 
        /// <para>
        /// A filter that specifies one or more branches to describe.
        /// </para>
        ///  
        /// <para>
        /// Supported Filters:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>root-db-cluster-identifier</c> – Accepts DB cluster names and DB cluster Amazon
        /// Resource Names (ARNs). The results list only includes branches of these DB clusters.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>source-branch</c> – Accepts branch names and branch ARNs. The results list only
        /// includes branches created from these branches.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>status</c> – Accepts branch statuses. The results list only includes branches
        /// with these statuses. For the valid values, see <c>Status</c> in <c>Branch</c>.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// Each filter accepts up to 100 values.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<Filter> Filters { get; set; } = AWSConfigs.InitializeCollections ? new List<Filter>() : null;

        /// <summary>
        /// Checks to see if the Filters property is set.
        /// </summary>
        internal bool IsSetFilters() => this.Filters != null && (this.Filters.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Marker. 
        /// <para>
        /// An optional pagination token from a previous <c>DescribeBranches</c> response. If
        /// you specify it, the response includes only records beyond the marker, up to the value
        /// that you specify in <c>MaxRecords</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 340)]
        public string Marker { get; set; }

        /// <summary>
        /// Checks to see if the Marker property is set.
        /// </summary>
        internal bool IsSetMarker() => this.Marker != null;

        /// <summary>
        /// Gets and sets the property MaxRecords. 
        /// <para>
        /// The maximum number of records to include in the response. If more records exist than
        /// the <c>MaxRecords</c> value that you specify, the response includes a pagination token
        /// called a marker that you can use to retrieve the remaining results.
        /// </para>
        ///  
        /// <para>
        /// Default: 100
        /// </para>
        ///  
        /// <para>
        /// Constraints: Minimum 20, maximum 100
        /// </para>
        /// </summary>
        [AWSProperty(Min = 20, Max = 100)]
        public int? MaxRecords { get; set; }

        /// <summary>
        /// Checks to see if the MaxRecords property is set.
        /// </summary>
        internal bool IsSetMaxRecords() => this.MaxRecords.HasValue;
    }
}
