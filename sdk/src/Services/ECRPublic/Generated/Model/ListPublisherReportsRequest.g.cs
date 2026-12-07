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

namespace Amazon.ECRPublic.Model
{
    /// <summary>
    /// Container for the parameters to the ListPublisherReports operation. Lists the publisher
    /// reports for your public registry that were created in the last 365 days. Each report
    /// is a compressed CSV file. Reports include images in your premium repositories and
    /// in free repositories that are associated with a premium repository.
    /// </summary>
    public partial class ListPublisherReportsRequest : AmazonECRPublicRequest
    {
        /// <summary>
        /// Gets and sets the property Granularity. 
        /// <para>
        /// The time period that each report covers. If you don't specify a granularity, reports
        /// of all granularities are listed. Valid values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>WEEKLY</c>: Each report covers one week, from Monday to Sunday.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>MONTHLY</c>: Each report covers one calendar month.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public PublisherReportGranularity Granularity { get; set; }

        /// <summary>
        /// Checks to see if the Granularity property is set.
        /// </summary>
        internal bool IsSetGranularity() => this.Granularity != null;

        /// <summary>
        /// Gets and sets the property MaxResults. 
        /// <para>
        /// The maximum number of results that <c>ListPublisherReports</c> returns in paginated
        /// output. When you use this parameter, <c>ListPublisherReports</c> returns only <c>maxResults</c>
        /// results in a single page along with a <c>nextToken</c> response element. To see the
        /// remaining results, send another <c>ListPublisherReports</c> request with the returned
        /// <c>nextToken</c> value. You can specify a value between 1 and 1000. If you don't use
        /// this parameter, <c>ListPublisherReports</c> returns up to 100 results and a <c>nextToken</c>
        /// value, if applicable. A page can contain fewer than <c>maxResults</c> reports, so
        /// use <c>nextToken</c> to check for more.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 1000)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// Checks to see if the MaxResults property is set.
        /// </summary>
        internal bool IsSetMaxResults() => this.MaxResults.HasValue;

        /// <summary>
        /// Gets and sets the property NextToken. 
        /// <para>
        /// The <c>nextToken</c> value that's returned from a previous paginated <c>ListPublisherReports</c>
        /// request. Pagination continues from the end of the previous results. You must specify
        /// the same <c>reportType</c> and <c>granularity</c> values as the request that returned
        /// the token; otherwise, the request fails with <c>InvalidParameterException</c>.
        /// </para>
        ///  <note> 
        /// <para>
        /// This token should be treated as an opaque identifier that is only used to retrieve
        /// the next items in a list and not for other programmatic purposes.
        /// </para>
        ///  </note>
        /// </summary>
        public string NextToken { get; set; }

        /// <summary>
        /// Checks to see if the NextToken property is set.
        /// </summary>
        internal bool IsSetNextToken() => this.NextToken != null;

        /// <summary>
        /// Gets and sets the property ReportType. 
        /// <para>
        /// The type of report to list. If you don't specify a type, reports of all types are
        /// listed. Valid values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>SUMMARY</c>: The number of pulls and version checks for each image.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>TRENDS</c>: The same counts for each image, broken down by the country, cloud
        /// provider, client, domain and company of the puller.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public PublisherReportType ReportType { get; set; }

        /// <summary>
        /// Checks to see if the ReportType property is set.
        /// </summary>
        internal bool IsSetReportType() => this.ReportType != null;
    }
}
