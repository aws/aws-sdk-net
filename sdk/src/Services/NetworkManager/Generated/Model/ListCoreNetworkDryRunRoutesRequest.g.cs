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

namespace Amazon.NetworkManager.Model
{
    /// <summary>
    /// Container for the parameters to the ListCoreNetworkDryRunRoutes operation. Returns
    /// the routes that a core network policy version produces in a segment or network function
    /// group at an edge location. Each route shows how it changes compared to the current
    /// routes of the core network. <para> Before you call this operation, use <c>StartCoreNetworkPolicyDryRun</c>
    /// to start a dry run of the policy version, and wait for the dry run to reach the <c>AVAILABLE</c>
    /// state. </para>
    /// </summary>
    public partial class ListCoreNetworkDryRunRoutesRequest : AmazonNetworkManagerRequest
    {
        /// <summary>
        /// Gets and sets the property CoreNetworkId. 
        /// <para>
        /// The ID of the core network.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 0, Max = 50)]
        public string CoreNetworkId { get; set; }

        /// <summary>
        /// Checks to see if the CoreNetworkId property is set.
        /// </summary>
        internal bool IsSetCoreNetworkId() => this.CoreNetworkId != null;

        /// <summary>
        /// Gets and sets the property DestinationFilters. 
        /// <para>
        /// Filters the routes by destination. Possible values: <c>TRANSIT_GATEWAY_ATTACHMENT_ID</c>,
        /// <c>RESOURCE_ID</c>, or <c>RESOURCE_TYPE</c>. You can specify up to 20 filters, with
        /// up to 20 values for each filter.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 20)]
        public Dictionary<string, List<string>> DestinationFilters { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, List<string>>() : null;

        /// <summary>
        /// Checks to see if the DestinationFilters property is set.
        /// </summary>
        internal bool IsSetDestinationFilters() => this.DestinationFilters != null && (this.DestinationFilters.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property DryRunChangeStates. 
        /// <para>
        /// The change states that the routes must have. For a description of each change state,
        /// see <c>NetworkRoute$DryRunChangeState</c>.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 4)]
        public List<string> DryRunChangeStates { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the DryRunChangeStates property is set.
        /// </summary>
        internal bool IsSetDryRunChangeStates() => this.DryRunChangeStates != null && (this.DryRunChangeStates.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property EdgeLocation. 
        /// <para>
        /// The edge location to return routes for.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 63)]
        public string EdgeLocation { get; set; }

        /// <summary>
        /// Checks to see if the EdgeLocation property is set.
        /// </summary>
        internal bool IsSetEdgeLocation() => this.EdgeLocation != null;

        /// <summary>
        /// Gets and sets the property ExactCidrMatches. 
        /// <para>
        /// The Classless Inter-Domain Routing (CIDR) blocks that the routes must exactly match.
        /// You can specify up to 10 values.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 10)]
        public List<string> ExactCidrMatches { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the ExactCidrMatches property is set.
        /// </summary>
        internal bool IsSetExactCidrMatches() => this.ExactCidrMatches != null && (this.ExactCidrMatches.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property IsOverlappingRoute. 
        /// <para>
        /// Specifies whether to return only overlapping routes.
        /// </para>
        /// </summary>
        public bool? IsOverlappingRoute { get; set; }

        /// <summary>
        /// Checks to see if the IsOverlappingRoute property is set.
        /// </summary>
        internal bool IsSetIsOverlappingRoute() => this.IsOverlappingRoute.HasValue;

        /// <summary>
        /// Gets and sets the property LongestPrefixMatches. 
        /// <para>
        /// The CIDR blocks for which to return the most specific route (longest prefix match).
        /// You can specify up to 10 values.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 10)]
        public List<string> LongestPrefixMatches { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the LongestPrefixMatches property is set.
        /// </summary>
        internal bool IsSetLongestPrefixMatches() => this.LongestPrefixMatches != null && (this.LongestPrefixMatches.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property MaxResults. 
        /// <para>
        /// The maximum number of results to return.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 500)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// Checks to see if the MaxResults property is set.
        /// </summary>
        internal bool IsSetMaxResults() => this.MaxResults.HasValue;

        /// <summary>
        /// Gets and sets the property NetworkFunctionGroupName. 
        /// <para>
        /// The name of the network function group to return routes for. You must specify either
        /// <c>SegmentName</c> or <c>NetworkFunctionGroupName</c>, but not both.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 256)]
        public string NetworkFunctionGroupName { get; set; }

        /// <summary>
        /// Checks to see if the NetworkFunctionGroupName property is set.
        /// </summary>
        internal bool IsSetNetworkFunctionGroupName() => this.NetworkFunctionGroupName != null;

        /// <summary>
        /// Gets and sets the property NextToken. 
        /// <para>
        /// The token for the next page of results.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 2048)]
        public string NextToken { get; set; }

        /// <summary>
        /// Checks to see if the NextToken property is set.
        /// </summary>
        internal bool IsSetNextToken() => this.NextToken != null;

        /// <summary>
        /// Gets and sets the property PolicyVersionId. 
        /// <para>
        /// The ID of the policy version that the dry run was started for.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public int? PolicyVersionId { get; set; }

        /// <summary>
        /// Checks to see if the PolicyVersionId property is set.
        /// </summary>
        internal bool IsSetPolicyVersionId() => this.PolicyVersionId.HasValue;

        /// <summary>
        /// Gets and sets the property PrefixListIds. 
        /// <para>
        /// The IDs of the prefix lists that the routes must belong to. You can specify up to
        /// 10 values.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 10)]
        public List<string> PrefixListIds { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the PrefixListIds property is set.
        /// </summary>
        internal bool IsSetPrefixListIds() => this.PrefixListIds != null && (this.PrefixListIds.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property SegmentName. 
        /// <para>
        /// The name of the segment to return routes for. You must specify either <c>SegmentName</c>
        /// or <c>NetworkFunctionGroupName</c>, but not both.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 256)]
        public string SegmentName { get; set; }

        /// <summary>
        /// Checks to see if the SegmentName property is set.
        /// </summary>
        internal bool IsSetSegmentName() => this.SegmentName != null;

        /// <summary>
        /// Gets and sets the property States. 
        /// <para>
        /// The states of the routes to return. You can specify up to 10 values.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 10)]
        public List<string> States { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the States property is set.
        /// </summary>
        internal bool IsSetStates() => this.States != null && (this.States.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property SubnetOfMatches. 
        /// <para>
        /// The CIDR blocks that the CIDR blocks of the routes must be subnets of. You can specify
        /// up to 10 values.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 10)]
        public List<string> SubnetOfMatches { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the SubnetOfMatches property is set.
        /// </summary>
        internal bool IsSetSubnetOfMatches() => this.SubnetOfMatches != null && (this.SubnetOfMatches.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property SupernetOfMatches. 
        /// <para>
        /// The CIDR blocks that the CIDR blocks of the routes must encompass. For example, if
        /// you specify 10.24.34.0/23, the results include 10.24.34.0/22. You can specify up to
        /// 10 values.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 10)]
        public List<string> SupernetOfMatches { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the SupernetOfMatches property is set.
        /// </summary>
        internal bool IsSetSupernetOfMatches() => this.SupernetOfMatches != null && (this.SupernetOfMatches.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Types. 
        /// <para>
        /// The types of the routes to return. You can specify up to 10 values.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 10)]
        public List<string> Types { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the Types property is set.
        /// </summary>
        internal bool IsSetTypes() => this.Types != null && (this.Types.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
