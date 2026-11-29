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
    /// Container for the parameters to the GetSseConnectRoutes operation. Lists the routes
    /// of an SSE connect in a Region. You can filter the routes by destination CIDR block
    /// or by route destination. Results are paginated. Use the <c>NextToken</c> parameter
    /// to retrieve additional results.
    /// </summary>
    public partial class GetSseConnectRoutesRequest : AmazonNetworkManagerRequest
    {
        /// <summary>
        /// Gets and sets the property DestinationFilters. 
        /// <para>
        /// Filters the routes by route destination. A route matches a filter if any of its destinations
        /// has one of the filter values. If you specify more than one filter, a route must match
        /// all of them. The following filters are supported:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>sse-connect-transit-gateway-attachment-id</c> – The ID of an SSE connect transit
        /// gateway attachment.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>sse-connect-core-network-attachment-id</c> – The ID of an SSE connect core network
        /// attachment.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>sse-region</c> – The Region of the SSE provider destination.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>sse-vendor</c> – The SSE provider of the destination.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>sse-route-type</c> – The type of SSE provider route, <c>DEFAULT</c> or <c>SNAT</c>.
        /// </para>
        ///  </li> </ul>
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
        /// Gets and sets the property ExactCidrMatches. 
        /// <para>
        /// Returns only the routes whose destination CIDR block exactly matches one of these
        /// CIDR blocks.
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
        /// Gets and sets the property RegionName. 
        /// <para>
        /// The Region to return routes for. The Region must be one of the Regions of the SSE
        /// connect or a Region where the SSE connect has an attachment.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 63)]
        public string RegionName { get; set; }

        /// <summary>
        /// Checks to see if the RegionName property is set.
        /// </summary>
        internal bool IsSetRegionName() => this.RegionName != null;

        /// <summary>
        /// Gets and sets the property SseConnectId. 
        /// <para>
        /// The ID of the SSE connect.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 50)]
        public string SseConnectId { get; set; }

        /// <summary>
        /// Checks to see if the SseConnectId property is set.
        /// </summary>
        internal bool IsSetSseConnectId() => this.SseConnectId != null;
    }
}
