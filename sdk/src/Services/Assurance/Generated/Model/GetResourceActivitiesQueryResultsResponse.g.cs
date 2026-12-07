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

namespace Amazon.Assurance.Model
{
    /// <summary>
    /// This is the response object from the GetResourceActivitiesQueryResults operation.
    /// </summary>
    public partial class GetResourceActivitiesQueryResultsResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property Entries. 
        /// <para>
        /// A page of query results. The response includes this field only when <c>status</c>
        /// is <c>COMPLETE</c> and the query found activity.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 1000)]
        public List<ResourceActivitiesEntry> Entries { get; set; } = AWSConfigs.InitializeCollections ? new List<ResourceActivitiesEntry>() : null;

        /// <summary>
        /// Checks to see if the Entries property is set.
        /// </summary>
        internal bool IsSetEntries() => this.Entries != null && (this.Entries.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property NextToken. 
        /// <para>
        /// The pagination token for the next page of results. The response includes this field
        /// only when <c>status</c> is <c>COMPLETE</c> and more results are available.
        /// </para>
        /// </summary>
        [AWSProperty(Max = 2048)]
        public string NextToken { get; set; }

        /// <summary>
        /// Checks to see if the NextToken property is set.
        /// </summary>
        internal bool IsSetNextToken() => this.NextToken != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The status of the query. Valid values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>COMPLETE</c> – The query finished, and the results are available.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>EXPIRED</c> – The query and its results are no longer available. Start a new query.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>FAILED</c> – The query failed, and no results are available.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>RUNNING</c> – The query is still running. Call the operation again later.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true)]
        public ResourceActivitiesQueryStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;
    }
}
