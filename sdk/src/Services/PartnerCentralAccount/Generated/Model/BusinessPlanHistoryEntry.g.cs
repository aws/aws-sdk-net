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
    /// Contains information about one change to a business plan or to one of its items. The
    /// entry lists the attributes that the change modified.
    /// </summary>
    public partial class BusinessPlanHistoryEntry
    {
        /// <summary>
        /// Gets and sets the property Action. 
        /// <para>
        /// The kind of change: <c>CREATE</c>, <c>UPDATE</c>, or <c>DELETE</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public BusinessPlanHistoryAction Action { get; set; }

        /// <summary>
        /// Checks to see if the Action property is set.
        /// </summary>
        internal bool IsSetAction() => this.Action != null;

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
        /// Gets and sets the property ChangedAt. 
        /// <para>
        /// The date and time when the change was made, in ISO 8601 format (UTC).
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? ChangedAt { get; set; }

        /// <summary>
        /// Checks to see if the ChangedAt property is set.
        /// </summary>
        internal bool IsSetChangedAt() => this.ChangedAt.HasValue;

        /// <summary>
        /// Gets and sets the property ChangedBy. 
        /// <para>
        /// Indicates who made the change: you (<c>PARTNER</c>) or AWS (<c>AWS</c>).
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public BusinessPlanHistoryChangeActor ChangedBy { get; set; }

        /// <summary>
        /// Checks to see if the ChangedBy property is set.
        /// </summary>
        internal bool IsSetChangedBy() => this.ChangedBy != null;

        /// <summary>
        /// Gets and sets the property Changes. 
        /// <para>
        /// The attributes that the change modified. An <c>UPDATE</c> entry lists only the attributes
        /// whose values changed.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 50)]
        public List<BusinessPlanHistoryAttributeChange> Changes { get; set; } = AWSConfigs.InitializeCollections ? new List<BusinessPlanHistoryAttributeChange>() : null;

        /// <summary>
        /// Checks to see if the Changes property is set.
        /// </summary>
        internal bool IsSetChanges() => this.Changes != null && (this.Changes.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Id. 
        /// <para>
        /// The ID of the history entry.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string Id { get; set; }

        /// <summary>
        /// Checks to see if the Id property is set.
        /// </summary>
        internal bool IsSetId() => this.Id != null;

        /// <summary>
        /// Gets and sets the property PlanArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the business plan.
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
        /// The ID of the business plan.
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
        /// The ID of the item that changed. The response includes this field only when <c>Scope</c>
        /// is <c>ITEM</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string PlanItemId { get; set; }

        /// <summary>
        /// Checks to see if the PlanItemId property is set.
        /// </summary>
        internal bool IsSetPlanItemId() => this.PlanItemId != null;

        /// <summary>
        /// Gets and sets the property Scope. 
        /// <para>
        /// Indicates whether the entry records a change to the plan (<c>PLAN</c>) or to one of
        /// its items (<c>ITEM</c>).
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public BusinessPlanHistoryScope Scope { get; set; }

        /// <summary>
        /// Checks to see if the Scope property is set.
        /// </summary>
        internal bool IsSetScope() => this.Scope != null;

        /// <summary>
        /// Gets and sets the property Type. 
        /// <para>
        /// The type of the item that changed. The response includes this field only when <c>Scope</c>
        /// is <c>ITEM</c>.
        /// </para>
        /// </summary>
        public BusinessPlanItemType Type { get; set; }

        /// <summary>
        /// Checks to see if the Type property is set.
        /// </summary>
        internal bool IsSetType() => this.Type != null;
    }
}
