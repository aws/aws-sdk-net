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

namespace Amazon.AppMonetization.Model
{
    /// <summary>
    /// A tiered price schedule, selected by the `tiered` arm of `AppQuotaConfig`. Bands count
    /// charged units past the free allowance, as TieredOverage bands do. Unlike TieredOverage,
    /// which is an overage policy on a flat grant, this is the metric's price model, and
    /// its free allowance (includedQuantity) is set separately and may be 0 (tier-priced
    /// from the first unit). GRADUATED prices the units within each band at that band's rate
    /// and sums; VOLUME prices every charged unit at the rate of the highest band reached.
    /// </summary>
    public partial class TieredPrice
    {
        /// <summary>
        /// Gets and sets the property Semantics. Whether the bands price graduated (each band's
        /// units at its own rate, summed) or volume (all charged units at the rate of the band
        /// reached).
        /// </summary>
        [AWSProperty(Required = true)]
        public TierSemantics Semantics { get; set; }

        /// <summary>
        /// Checks to see if the Semantics property is set.
        /// </summary>
        internal bool IsSetSemantics() => this.Semantics != null;

        /// <summary>
        /// Gets and sets the property Tiers. The ordered price bands, from lowest units to highest.
        /// Uses the same TierBand shape (firstUnit/lastUnit/unitPrice) as tiered overage bands.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 50)]
        public List<TierBand> Tiers { get; set; } = AWSConfigs.InitializeCollections ? new List<TierBand>() : null;

        /// <summary>
        /// Checks to see if the Tiers property is set.
        /// </summary>
        internal bool IsSetTiers() => this.Tiers != null && (this.Tiers.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
