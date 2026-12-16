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
    /// Container for the parameters to the AssociateBusinessPlan operation. Links an item
    /// in a business plan to an opportunity or a campaign in AWS Partner Central. If the
    /// link already exists, the request succeeds without changing anything. You can link
    /// items in a plan of any status, and each item can have up to 20 associations.
    /// </summary>
    public partial class AssociateBusinessPlanRequest : AmazonPartnerCentralAccountRequest
    {
        /// <summary>
        /// Gets and sets the property AssociationResourceIdentifier. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the opportunity or campaign to link to the item.
        /// Its catalog must match <c>Catalog</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 200)]
        public string AssociationResourceIdentifier { get; set; }

        /// <summary>
        /// Checks to see if the AssociationResourceIdentifier property is set.
        /// </summary>
        internal bool IsSetAssociationResourceIdentifier() => this.AssociationResourceIdentifier != null;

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
        /// Gets and sets the property PlanItemId. 
        /// <para>
        /// The ID of the business plan item to link.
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
