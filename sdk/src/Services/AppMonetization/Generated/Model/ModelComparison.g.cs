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
    /// Modeled monthly outcome of one pricing model.
    /// </summary>
    public partial class ModelComparison
    {
        /// <summary>
        /// Gets and sets the property Margin. Profit as a share of revenue, to 2 decimal places.
        /// Absent when revenue is zero.
        /// </summary>
        public double? Margin { get; set; }

        /// <summary>
        /// Checks to see if the Margin property is set.
        /// </summary>
        internal bool IsSetMargin() => this.Margin.HasValue;

        /// <summary>
        /// Gets and sets the property MonthlyProfit. Modeled monthly profit, which can be negative.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 24)]
        public string MonthlyProfit { get; set; }

        /// <summary>
        /// Checks to see if the MonthlyProfit property is set.
        /// </summary>
        internal bool IsSetMonthlyProfit() => this.MonthlyProfit != null;

        /// <summary>
        /// Gets and sets the property MonthlyRevenue. Modeled monthly revenue.
        /// </summary>
        [AWSProperty(Required = true)]
        public Price MonthlyRevenue { get; set; }

        /// <summary>
        /// Checks to see if the MonthlyRevenue property is set.
        /// </summary>
        internal bool IsSetMonthlyRevenue() => this.MonthlyRevenue != null;

        /// <summary>
        /// Gets and sets the property PaidShare. Modeled share of potential customers who pay,
        /// to 2 decimal places.
        /// </summary>
        [AWSProperty(Required = true, Min = 0, Max = 1)]
        public double? PaidShare { get; set; }

        /// <summary>
        /// Checks to see if the PaidShare property is set.
        /// </summary>
        internal bool IsSetPaidShare() => this.PaidShare.HasValue;

        /// <summary>
        /// Gets and sets the property PricingModel. The pricing model. With a value estimate
        /// a per-use model is listed as PER_USE, also when `pricingModel` is PER_USE_SPLIT; without
        /// one the only row is `pricingModel`.
        /// </summary>
        [AWSProperty(Required = true)]
        public PricingModel PricingModel { get; set; }

        /// <summary>
        /// Checks to see if the PricingModel property is set.
        /// </summary>
        internal bool IsSetPricingModel() => this.PricingModel != null;
    }
}
