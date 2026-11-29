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

namespace Amazon.CloudWatchOmni.Model
{
    /// <summary>
    /// Container for the parameters to the ListObservations operation. This operation is
    /// part of Observations, which is in preview release for Amazon CloudWatch Omni and is
    /// subject to change. Lists observations matching the given filters.
    /// </summary>
    public partial class ListObservationsRequest : AmazonCloudWatchOmniRequest
    {
        /// <summary>
        /// Gets and sets the property Filters. Criteria restricting which observations are returned.
        /// </summary>
        public ObservationFilters Filters { get; set; }

        /// <summary>
        /// Checks to see if the Filters property is set.
        /// </summary>
        internal bool IsSetFilters() => this.Filters != null;

        /// <summary>
        /// Gets and sets the property MaxResults. The maximum number of observations to return
        /// in a single page. Valid range is 1 to 100. When omitted, the service defaults to 50.
        /// </summary>
        [AWSProperty(Min = 1, Max = 100)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// Checks to see if the MaxResults property is set.
        /// </summary>
        internal bool IsSetMaxResults() => this.MaxResults.HasValue;

        /// <summary>
        /// Gets and sets the property NextToken. Pagination token from a previous response, to
        /// retrieve the next page.
        /// </summary>
        [AWSProperty(Min = 1, Max = 2048)]
        public string NextToken { get; set; }

        /// <summary>
        /// Checks to see if the NextToken property is set.
        /// </summary>
        internal bool IsSetNextToken() => this.NextToken != null;

        /// <summary>
        /// Gets and sets the property ObservationIds. Optional batch-get filter. When set, observations
        /// are fetched by ID under the caller's account. Pagination still applies: maxResults
        /// bounds the returned observations per page; nextToken cursors through the input ID
        /// list. An ID that does not exist, or that the caller is not permitted to read, is omitted
        /// from items; compare the IDs you requested against the IDs returned across all pages
        /// to find them. observationIds is mutually exclusive with filters: passing filters alongside
        /// observationIds returns a ValidationException. Use a follow-up ListObservations call
        /// without observationIds for filtered queries.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 100)]
        public List<string> ObservationIds { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the ObservationIds property is set.
        /// </summary>
        internal bool IsSetObservationIds() => this.ObservationIds != null && (this.ObservationIds.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
