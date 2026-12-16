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

namespace Amazon.MarketplaceAgreement.Model
{
    /// <summary>
    /// A discount rule that applies per-dimension discounts to a set of products.
    /// </summary>
    public partial class DiscountRule
    {
        /// <summary>
        /// Gets and sets the property AppliesTo. 
        /// <para>
        /// The products that the discount rule applies to.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DiscountAppliesTo AppliesTo { get; set; }

        /// <summary>
        /// Checks to see if the AppliesTo property is set.
        /// </summary>
        internal bool IsSetAppliesTo() => this.AppliesTo != null;

        /// <summary>
        /// Gets and sets the property DimensionDiscounts. 
        /// <para>
        /// The discount percentage for each dimension that the rule covers.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 1)]
        public List<DimensionDiscount> DimensionDiscounts { get; set; } = AWSConfigs.InitializeCollections ? new List<DimensionDiscount>() : null;

        /// <summary>
        /// Checks to see if the DimensionDiscounts property is set.
        /// </summary>
        internal bool IsSetDimensionDiscounts() => this.DimensionDiscounts != null && (this.DimensionDiscounts.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property PriceProtection. 
        /// <para>
        /// Whether price protection applies to the rule. Price protection covers whole products
        /// rather than only the discounted dimensions. When <c>Enabled</c>, the base-offer price
        /// at acceptance becomes the maximum price for every dimension that the base offer prices
        /// at acceptance, including dimensions that no rule discounts. A later price increase
        /// doesn't apply to those dimensions, and a later price decrease does.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public PriceProtection PriceProtection { get; set; }

        /// <summary>
        /// Checks to see if the PriceProtection property is set.
        /// </summary>
        internal bool IsSetPriceProtection() => this.PriceProtection != null;
    }
}
