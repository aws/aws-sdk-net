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
    /// Contains information about an association between a business plan item and an opportunity
    /// or a campaign.
    /// </summary>
    public partial class AssociationSummary
    {
        /// <summary>
        /// Gets and sets the property AssociatedAt. 
        /// <para>
        /// The date and time of the first association between the item and the resource, in ISO
        /// 8601 format (UTC). Associating them again doesn't change this value.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? AssociatedAt { get; set; }

        /// <summary>
        /// Checks to see if the AssociatedAt property is set.
        /// </summary>
        internal bool IsSetAssociatedAt() => this.AssociatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property AssociationResourceArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the associated opportunity or campaign.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 200)]
        public string AssociationResourceArn { get; set; }

        /// <summary>
        /// Checks to see if the AssociationResourceArn property is set.
        /// </summary>
        internal bool IsSetAssociationResourceArn() => this.AssociationResourceArn != null;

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
        /// The ID of the business plan item that the association links.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string PlanItemId { get; set; }

        /// <summary>
        /// Checks to see if the PlanItemId property is set.
        /// </summary>
        internal bool IsSetPlanItemId() => this.PlanItemId != null;
    }
}
