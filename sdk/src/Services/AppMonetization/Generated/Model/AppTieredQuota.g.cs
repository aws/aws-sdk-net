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
    /// A metric grant priced by a tiered schedule (the `tiered` arm of `AppQuotaConfig`).
    /// The free allowance (`includedQuantity`) is set separately from the price schedule
    /// and may be 0 (tier-priced from the first charged unit). Carries no overage members:
    /// a tiered grant is priced by its tiers, never by an overage policy. See TieredPrice.
    /// </summary>
    public partial class AppTieredQuota
    {
        /// <summary>
        /// Gets and sets the property IncludedQuantity. The free allowance included with the
        /// plan for this metric. May be 0, in which case the metric is tier-priced from the first
        /// charged unit.
        /// </summary>
        [AWSProperty(Required = true, Min = 0)]
        public long? IncludedQuantity { get; set; }

        /// <summary>
        /// Checks to see if the IncludedQuantity property is set.
        /// </summary>
        internal bool IsSetIncludedQuantity() => this.IncludedQuantity.HasValue;

        /// <summary>
        /// Gets and sets the property MaxQuantity. Usage at which further entitlement checks
        /// for this metric are denied, in whole units per billing period, counting the included
        /// allowance. Must be at least includedQuantity (equal is a hard stop at the allowance)
        /// and is allowed only on a grant that charges past its allowance. Checked at entitlement
        /// time against usage already recorded; one allowed action's quantity is not clamped.
        /// Prepaid usage-pack units sit outside it. One cap per billing period. Absent means
        /// no cap.
        /// </summary>
        [AWSProperty(Min = 0)]
        public long? MaxQuantity { get; set; }

        /// <summary>
        /// Checks to see if the MaxQuantity property is set.
        /// </summary>
        internal bool IsSetMaxQuantity() => this.MaxQuantity.HasValue;

        /// <summary>
        /// Gets and sets the property TieredPrice. The tiered price schedule applied to charged
        /// usage for this metric.
        /// </summary>
        [AWSProperty(Required = true)]
        public TieredPrice TieredPrice { get; set; }

        /// <summary>
        /// Checks to see if the TieredPrice property is set.
        /// </summary>
        internal bool IsSetTieredPrice() => this.TieredPrice != null;
    }
}
