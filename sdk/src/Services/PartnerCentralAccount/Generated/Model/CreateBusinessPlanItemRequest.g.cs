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
    /// Container for the parameters to the CreateBusinessPlanItem operation. Creates an item
    /// in a business plan. An item is a goal, key performance indicator (KPI), initiative,
    /// or activity. The plan must be in <c>DRAFT</c> or <c>ACTIVE</c> status. <para> The
    /// item's <c>Detail</c> must follow the plan's item schema. To get the schema, call <c>GetBusinessPlanItemSchema</c>.
    /// The <i>Items per business plan</i> quota limits how many items a plan can contain.
    /// For more information, see <a href="https://docs.aws.amazon.com/partner-central/latest/developer-guide/account-quotas.html">Quotas
    /// for the AWS Partner Central Account API</a>. </para>
    /// </summary>
    public partial class CreateBusinessPlanItemRequest : AmazonPartnerCentralAccountRequest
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
        /// Gets and sets the property ClientToken. 
        /// <para>
        /// A unique, case-sensitive identifier that you provide to ensure that the operation
        /// completes no more than one time. If you retry a request with the same token and the
        /// same parameters, the operation doesn't make the change again and returns the result
        /// of the first request. If you use the same token with different parameters, the operation
        /// returns a <c>ConflictException</c>. If you use an AWS SDK and don't provide a token,
        /// the SDK generates one.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string ClientToken { get; set; }

        /// <summary>
        /// Checks to see if the ClientToken property is set.
        /// </summary>
        internal bool IsSetClientToken() => this.ClientToken != null;

        /// <summary>
        /// Gets and sets the property ContributesToItemIds. 
        /// <para>
        /// The IDs of the goals and key performance indicators (KPIs) in the same plan that the
        /// item contributes to. Applies only to initiatives and activities. You can list up to
        /// 10 goals and 10 KPIs.
        /// </para>
        ///  
        /// <para>
        /// When you update an item, the list that you provide replaces the current list, and
        /// an empty list removes all contribution links. If you send two updates to the same
        /// item at the same time, the update that AWS Partner Central processes last takes effect.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 20)]
        public List<string> ContributesToItemIds { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the ContributesToItemIds property is set.
        /// </summary>
        internal bool IsSetContributesToItemIds() => this.ContributesToItemIds != null && (this.ContributesToItemIds.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Detail. 
        /// <para>
        /// The content of the item, as a JSON document that follows the plan's item schema. Its
        /// structure depends on the item's <c>Type</c> and, for an activity, its <c>Stage</c>.
        /// To get the schema, call <c>GetBusinessPlanItemSchema</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true)]
        public Amazon.Runtime.Documents.Document Detail { get; set; }

        /// <summary>
        /// Checks to see if the Detail property is set.
        /// </summary>
        internal bool IsSetDetail() => !this.Detail.IsNull();

        /// <summary>
        /// Gets and sets the property DueAt. 
        /// <para>
        /// The date and time when the item is due, in ISO 8601 format (UTC). Applies only to
        /// initiatives and activities. After you set a due date, you can change it but not remove
        /// it.
        /// </para>
        /// </summary>
        public DateTime? DueAt { get; set; }

        /// <summary>
        /// Checks to see if the DueAt property is set.
        /// </summary>
        internal bool IsSetDueAt() => this.DueAt.HasValue;

        /// <summary>
        /// Gets and sets the property Keywords. 
        /// <para>
        /// Keywords for the item, up to 20. When you update an item, the list that you provide
        /// replaces the current list, and an empty list removes all keywords.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 20)]
        public List<string> Keywords { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the Keywords property is set.
        /// </summary>
        internal bool IsSetKeywords() => this.Keywords != null && (this.Keywords.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Location. 
        /// <para>
        /// The location of the item. Locations have four levels: <c>GLOBAL</c>, a geographic
        /// region such as <c>NORTH_AMERICA</c>, a sub-region such as <c>CANADA_SUB_REGION</c>,
        /// and a country, as an ISO 3166-1 alpha-2 code such as <c>CA</c>. Each level contains
        /// the levels below it. The item's location must be the same as, or within, the location
        /// of the plan and of the item's parent initiative. For example, in a plan whose location
        /// is <c>NORTH_AMERICA</c>, an item can use <c>NORTH_AMERICA</c>, <c>CANADA_SUB_REGION</c>,
        /// or <c>CA</c>, but not <c>GLOBAL</c> or <c>EUROPE_NORTH</c>. If you don't provide a
        /// location when you create an item, the item has the plan's location.
        /// </para>
        /// </summary>
        public BusinessPlanLocation Location { get; set; }

        /// <summary>
        /// Checks to see if the Location property is set.
        /// </summary>
        internal bool IsSetLocation() => this.Location != null;

        /// <summary>
        /// Gets and sets the property Name. 
        /// <para>
        /// The name that you give the item. Required when you create or update an item of any
        /// type. When you update an item, the name that you provide replaces the current name.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 255)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property Owner. 
        /// <para>
        /// The person in your organization who owns the item. If you don't provide an owner when
        /// you create an item, the item has no owner. When you update an item, the owner doesn't
        /// change if you don't provide one.
        /// </para>
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 1, Max = 255)]
        public string Owner { get; set; }

        /// <summary>
        /// Checks to see if the Owner property is set.
        /// </summary>
        internal bool IsSetOwner() => this.Owner != null;

        /// <summary>
        /// Gets and sets the property ParentItemId. 
        /// <para>
        /// The ID of the initiative that contains the activity. The initiative must be in the
        /// same plan. Required for activities and not allowed for other item types.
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

        /// <summary>
        /// Gets and sets the property Stage. 
        /// <para>
        /// The stage that the item belongs to: <c>BUILD</c>, <c>MARKET</c>, <c>SELL</c>, or <c>ONBOARD</c>.
        /// If an activity's stage is <c>MARKET</c>, its <c>Detail</c> must follow the <c>MARKETING_ACTIVITY</c>
        /// entry of the plan's item schema.
        /// </para>
        /// </summary>
        public BusinessPlanItemStage Stage { get; set; }

        /// <summary>
        /// Checks to see if the Stage property is set.
        /// </summary>
        internal bool IsSetStage() => this.Stage != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The progress status of the item. If you don't provide a status when you create an
        /// item, the status is <c>NOT_STARTED</c>. You can use the following statuses:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>NOT_STARTED</c> - Work on the item hasn't started.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>ON_TRACK</c> - The item is on track.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>AT_RISK</c> - The item is at risk.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>DROPPED</c> - You stopped working on the item. You can change the status again
        /// later.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>COMPLETED</c> - The item is complete.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>MISSED</c> - The item didn't meet its target. Applies only to <c>GOAL</c>, <c>KPI</c>,
        /// <c>PARTNERSHIP_GOAL</c>, and <c>STRATEGIC_GOAL</c> items.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>NOT_COMPLETE</c> - The item wasn't completed. Applies only to <c>INITIATIVE</c>
        /// and <c>ACTIVITY</c> items.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public BusinessPlanItemStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property Type. 
        /// <para>
        /// The type of the item. You can create items of the following types:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>GOAL</c> - A revenue objective for the plan year, with a target.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>KPI</c> - A key performance indicator (KPI) that measures one of the predefined
        /// business plan metrics.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>INITIATIVE</c> - A program that you run during the plan year.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>ACTIVITY</c> - A task in an initiative.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// You can't create <c>PARTNERSHIP_GOAL</c> or <c>STRATEGIC_GOAL</c> items.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public BusinessPlanItemType Type { get; set; }

        /// <summary>
        /// Checks to see if the Type property is set.
        /// </summary>
        internal bool IsSetType() => this.Type != null;
    }
}
