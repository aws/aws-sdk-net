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
    /// Container for the parameters to the ListBusinessPlanSubmissionTasks operation. Lists
    /// the submission tasks of a business plan, newest first. The list includes every time
    /// that the plan was submitted for review. If the response includes <c>NextToken</c>,
    /// call the operation again with that token to get the next page.
    /// </summary>
    public partial class ListBusinessPlanSubmissionTasksRequest : AmazonPartnerCentralAccountRequest
    {
        /// <summary>
        /// Gets and sets the property Catalog. 
        /// <para>
        /// The catalog of the business plan. Use one of the following values:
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
        /// Gets and sets the property PlanIdentifier. 
        /// <para>
        /// The business plan. Specify one of the following:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// The plan ID, for example <c>bp-a1b2c3d4e5f6g</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The plan's Amazon Resource Name (ARN). Its catalog must match <c>Catalog</c>.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 200)]
        public string PlanIdentifier { get; set; }

        /// <summary>
        /// Checks to see if the PlanIdentifier property is set.
        /// </summary>
        internal bool IsSetPlanIdentifier() => this.PlanIdentifier != null;
    }
}
