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
    /// A flat metric grant on a plan: a free allowance plus an optional overage policy for
    /// usage beyond it. The flat arm of AppQuotaConfig.
    /// </summary>
    public partial class AppQuota
    {
        /// <summary>
        /// Gets and sets the property IncludedQuantity. The free allowance included with the
        /// plan for this metric.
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
        /// Gets and sets the property OveragePolicy. How usage beyond the included allowance
        /// is handled.
        /// </summary>
        public OveragePolicy OveragePolicy { get; set; }

        /// <summary>
        /// Checks to see if the OveragePolicy property is set.
        /// </summary>
        internal bool IsSetOveragePolicy() => this.OveragePolicy != null;

        /// <summary>
        /// Gets and sets the property OveragePrice. The per-unit price charged for usage beyond
        /// the included allowance under a fixed overage policy.
        /// </summary>
        public Price OveragePrice { get; set; }

        /// <summary>
        /// Checks to see if the OveragePrice property is set.
        /// </summary>
        internal bool IsSetOveragePrice() => this.OveragePrice != null;

        /// <summary>
        /// Gets and sets the property TieredOverage. The tiered overage schedule applied to usage
        /// beyond the included allowance under a tiered overage policy.
        /// </summary>
        public TieredOverage TieredOverage { get; set; }

        /// <summary>
        /// Checks to see if the TieredOverage property is set.
        /// </summary>
        internal bool IsSetTieredOverage() => this.TieredOverage != null;
    }
}
