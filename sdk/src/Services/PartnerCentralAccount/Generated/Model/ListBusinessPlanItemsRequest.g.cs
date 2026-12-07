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
    /// Container for the parameters to the ListBusinessPlanItems operation. Lists business
    /// plan items, most recently updated first. To list the items of one plan, provide <c>PlanIdentifier</c>.
    /// If you don't, the operation lists the items of all your plans in the catalog. If the
    /// response includes <c>NextToken</c>, call the operation again with that token to get
    /// the next page. <para> The filters match item fields such as <c>Type</c> and <c>Status</c>,
    /// not the fields in an item's <c>Detail</c>. Use <c>ParentItemId</c> to list an initiative's
    /// activities, <c>ContributionByItemId</c> to list the goals and key performance indicators
    /// (KPIs) that an item contributes to, and <c>ContributionToItemId</c> to list the items
    /// that contribute to a goal or KPI. </para>
    /// </summary>
    public partial class ListBusinessPlanItemsRequest : AmazonPartnerCentralAccountRequest
    {
        /// <summary>
        /// Gets and sets the property Catalog. 
        /// <para>
        /// The catalog to list items in. Use one of the following values:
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
        /// Gets and sets the property ContributionByItemId. 
        /// <para>
        /// The ID of an initiative or activity, to list the goals and key performance indicators
        /// (KPIs) that it contributes to. The results list the most recent contribution link
        /// first. Requires <c>PlanIdentifier</c>. You can't use it with <c>ContributionToItemId</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string ContributionByItemId { get; set; }

        /// <summary>
        /// Checks to see if the ContributionByItemId property is set.
        /// </summary>
        internal bool IsSetContributionByItemId() => this.ContributionByItemId != null;

        /// <summary>
        /// Gets and sets the property ContributionToItemId. 
        /// <para>
        /// The ID of a goal or key performance indicator (KPI), to list the initiatives and activities
        /// that contribute to it. The results list the most recent contribution link first. Requires
        /// <c>PlanIdentifier</c>. You can't use it with <c>ContributionByItemId</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string ContributionToItemId { get; set; }

        /// <summary>
        /// Checks to see if the ContributionToItemId property is set.
        /// </summary>
        internal bool IsSetContributionToItemId() => this.ContributionToItemId != null;

        /// <summary>
        /// Gets and sets the property Location. 
        /// <para>
        /// Lists only items with exactly this location. A geographic region such as <c>NORTH_AMERICA</c>
        /// doesn't match items whose location is a sub-region or country in that region.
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
        /// Gets and sets the property ParentItemId. 
        /// <para>
        /// The ID of an initiative, to list its activities.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string ParentItemId { get; set; }

        /// <summary>
        /// Checks to see if the ParentItemId property is set.
        /// </summary>
        internal bool IsSetParentItemId() => this.ParentItemId != null;

        /// <summary>
        /// Gets and sets the property PlanIdentifier. 
        /// <para>
        /// The business plan, to list only that plan's items. If you don't provide it, the operation
        /// lists the items of all your plans in the catalog. Required when you use <c>ContributionByItemId</c>
        /// or <c>ContributionToItemId</c>. Specify one of the following:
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
        [AWSProperty(Min = 1, Max = 200)]
        public string PlanIdentifier { get; set; }

        /// <summary>
        /// Checks to see if the PlanIdentifier property is set.
        /// </summary>
        internal bool IsSetPlanIdentifier() => this.PlanIdentifier != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// Lists only items with this status.
        /// </para>
        /// </summary>
        public BusinessPlanItemStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property Type. 
        /// <para>
        /// Lists only items of this type.
        /// </para>
        /// </summary>
        public BusinessPlanItemType Type { get; set; }

        /// <summary>
        /// Checks to see if the Type property is set.
        /// </summary>
        internal bool IsSetType() => this.Type != null;
    }
}
