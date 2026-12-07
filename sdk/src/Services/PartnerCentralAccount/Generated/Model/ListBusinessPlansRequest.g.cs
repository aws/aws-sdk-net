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

namespace Amazon.PartnerCentralAccount.Model
{
    /// <summary>
    /// Container for the parameters to the ListBusinessPlans operation. Lists your business
    /// plans in a catalog, most recently updated first. You can filter the results by status,
    /// name, location, and end date. If the response includes <c>NextToken</c>, call the
    /// operation again with that token to get the next page.
    /// </summary>
    public partial class ListBusinessPlansRequest : AmazonPartnerCentralAccountRequest
    {
        /// <summary>
        /// Gets and sets the property Catalog. 
        /// <para>
        /// The catalog to list business plans in. Use one of the following values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>AWS</c> - For production.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>Sandbox</c> - For testing.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string Catalog { get; set; }

        /// <summary>
        /// Checks to see if the Catalog property is set.
        /// </summary>
        internal bool IsSetCatalog() => this.Catalog != null;

        /// <summary>
        /// Gets and sets the property EndedAfter. 
        /// <para>
        /// Lists only plans whose end date is on or after this date and time.
        /// </para>
        /// </summary>
        public DateTime? EndedAfter { get; set; }

        /// <summary>
        /// Checks to see if the EndedAfter property is set.
        /// </summary>
        internal bool IsSetEndedAfter() => this.EndedAfter.HasValue;

        /// <summary>
        /// Gets and sets the property EndedBefore. 
        /// <para>
        /// Lists only plans whose end date is before this date and time.
        /// </para>
        /// </summary>
        public DateTime? EndedBefore { get; set; }

        /// <summary>
        /// Checks to see if the EndedBefore property is set.
        /// </summary>
        internal bool IsSetEndedBefore() => this.EndedBefore.HasValue;

        /// <summary>
        /// Gets and sets the property Location. 
        /// <para>
        /// Lists only plans with exactly this location. A geographic region such as <c>NORTH_AMERICA</c>
        /// doesn't match plans whose location is a sub-region or country in that region.
        /// </para>
        /// </summary>
        public BusinessPlanLocation Location { get; set; }

        /// <summary>
        /// Checks to see if the Location property is set.
        /// </summary>
        internal bool IsSetLocation() => this.Location != null;

        /// <summary>
        /// Gets and sets the property MaxResults. 
        /// <para>
        /// The maximum number of results to return in one page. The default is 25.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 100)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// Checks to see if the MaxResults property is set.
        /// </summary>
        internal bool IsSetMaxResults() => this.MaxResults.HasValue;

        /// <summary>
        /// Gets and sets the property Name. 
        /// <para>
        /// Lists only plans whose name contains this text. The match isn't case sensitive.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 255)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property NextToken. 
        /// <para>
        /// The token for the next page of results, from a previous response.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 2048)]
        public string NextToken { get; set; }

        /// <summary>
        /// Checks to see if the NextToken property is set.
        /// </summary>
        internal bool IsSetNextToken() => this.NextToken != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// Lists only plans with this status.
        /// </para>
        /// </summary>
        public BusinessPlanStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;
    }
}
