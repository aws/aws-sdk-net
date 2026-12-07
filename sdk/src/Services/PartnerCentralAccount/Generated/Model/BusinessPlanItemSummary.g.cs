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
    /// Contains summary information about a business plan item.
    /// </summary>
    public partial class BusinessPlanItemSummary
    {
        /// <summary>
        /// Gets and sets the property Catalog. 
        /// <para>
        /// The catalog of the business plan: <c>AWS</c> for production or <c>Sandbox</c> for
        /// testing.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string Catalog { get; set; }

        /// <summary>
        /// Checks to see if the Catalog property is set.
        /// </summary>
        internal bool IsSetCatalog() => this.Catalog != null;

        /// <summary>
        /// Gets and sets the property DisplayName. 
        /// <para>
        /// The name of the item, taken from its <c>Detail</c>: the metric name of a goal or key
        /// performance indicator (KPI), or the name of an initiative or activity. The response
        /// doesn't include this field if the <c>Detail</c> doesn't include one.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 255)]
        public string DisplayName { get; set; }

        /// <summary>
        /// Checks to see if the DisplayName property is set.
        /// </summary>
        internal bool IsSetDisplayName() => this.DisplayName != null;

        /// <summary>
        /// Gets and sets the property Location. 
        /// <para>
        /// The location of the item. The response doesn't include this field if the item has
        /// the plan's location.
        /// </para>
        /// </summary>
        public BusinessPlanLocation Location { get; set; }

        /// <summary>
        /// Checks to see if the Location property is set.
        /// </summary>
        internal bool IsSetLocation() => this.Location != null;

        /// <summary>
        /// Gets and sets the property Name.
        /// </summary>
        [AWSProperty(Min = 1, Max = 255)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property Owner. 
        /// <para>
        /// The person in your organization who owns the item. The response doesn't include this
        /// field if the item has no owner.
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
        /// For an activity, the ID of the initiative that contains it. The response doesn't include
        /// this field for other item types.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string ParentItemId { get; set; }

        /// <summary>
        /// Checks to see if the ParentItemId property is set.
        /// </summary>
        internal bool IsSetParentItemId() => this.ParentItemId != null;

        /// <summary>
        /// Gets and sets the property PlanArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the business plan that contains the item.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 200)]
        public string PlanArn { get; set; }

        /// <summary>
        /// Checks to see if the PlanArn property is set.
        /// </summary>
        internal bool IsSetPlanArn() => this.PlanArn != null;

        /// <summary>
        /// Gets and sets the property PlanId. 
        /// <para>
        /// The ID of the business plan that contains the item.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string PlanId { get; set; }

        /// <summary>
        /// Checks to see if the PlanId property is set.
        /// </summary>
        internal bool IsSetPlanId() => this.PlanId != null;

        /// <summary>
        /// Gets and sets the property PlanItemId. 
        /// <para>
        /// The ID of the item.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string PlanItemId { get; set; }

        /// <summary>
        /// Checks to see if the PlanItemId property is set.
        /// </summary>
        internal bool IsSetPlanItemId() => this.PlanItemId != null;

        /// <summary>
        /// Gets and sets the property Stage. 
        /// <para>
        /// The stage that the item belongs to: <c>BUILD</c>, <c>MARKET</c>, <c>SELL</c>, or <c>ONBOARD</c>.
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
        /// The progress status of the item. An item has one of the following statuses:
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
        /// <para>
        /// You set <c>Status</c>. For goals and key performance indicators (KPIs), AWS Partner
        /// Central also reports whether the item met its target in <c>CompletionStatus</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public BusinessPlanItemStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property Type. 
        /// <para>
        /// The type of the item. An item has one of the following types:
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
        ///  </li> <li> 
        /// <para>
        ///  <c>PARTNERSHIP_GOAL</c> - A partnership goal from a business plan that AWS migrated
        /// to AWS Partner Central. You can't create items of this type.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>STRATEGIC_GOAL</c> - A strategic goal from a business plan that AWS migrated to
        /// AWS Partner Central. You can't create items of this type.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true)]
        public BusinessPlanItemType Type { get; set; }

        /// <summary>
        /// Checks to see if the Type property is set.
        /// </summary>
        internal bool IsSetType() => this.Type != null;

        /// <summary>
        /// Gets and sets the property UpdatedAt. 
        /// <para>
        /// The date and time when the item was last updated, in ISO 8601 format (UTC).
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Checks to see if the UpdatedAt property is set.
        /// </summary>
        internal bool IsSetUpdatedAt() => this.UpdatedAt.HasValue;
    }
}
