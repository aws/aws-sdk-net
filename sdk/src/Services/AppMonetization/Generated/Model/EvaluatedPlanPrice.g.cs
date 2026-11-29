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
    /// Modeled monthly outcome of one price in the request's `planOptions.planPrices`.
    /// </summary>
    public partial class EvaluatedPlanPrice
    {
        /// <summary>
        /// Gets and sets the property CreditPacks. The credit packs at this price, in the same
        /// form as the response's `creditPacks`. At the recommended price, equal to `creditPacks`.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 10)]
        public List<RecommendedCreditPack> CreditPacks { get; set; } = AWSConfigs.InitializeCollections ? new List<RecommendedCreditPack>() : null;

        /// <summary>
        /// Checks to see if the CreditPacks property is set.
        /// </summary>
        internal bool IsSetCreditPacks() => this.CreditPacks != null && (this.CreditPacks.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property MonthlyProfit. Modeled monthly profit at this price, which
        /// can be negative.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 24)]
        public string MonthlyProfit { get; set; }

        /// <summary>
        /// Checks to see if the MonthlyProfit property is set.
        /// </summary>
        internal bool IsSetMonthlyProfit() => this.MonthlyProfit != null;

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
        /// Gets and sets the property PlanCode. The plan code this price was evaluated for.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string PlanCode { get; set; }

        /// <summary>
        /// Checks to see if the PlanCode property is set.
        /// </summary>
        internal bool IsSetPlanCode() => this.PlanCode != null;

        /// <summary>
        /// Gets and sets the property Plans. The recommended plans rebuilt at this price by the
        /// same rules, in the same form as the response's `plans`: a `pro` price sets Pro's overage
        /// rates and the annual plan, and a `pay_as_you_go` rate sets that action's rate. At
        /// the recommended price, equal to `plans`.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 10)]
        public List<RecommendedPlan> Plans { get; set; } = AWSConfigs.InitializeCollections ? new List<RecommendedPlan>() : null;

        /// <summary>
        /// Checks to see if the Plans property is set.
        /// </summary>
        internal bool IsSetPlans() => this.Plans != null && (this.Plans.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Price. The price evaluated: for `pay_as_you_go` with an
        /// `actionName` in the request, that action's rate.
        /// </summary>
        [AWSProperty(Required = true)]
        public Price Price { get; set; }

        /// <summary>
        /// Checks to see if the Price property is set.
        /// </summary>
        internal bool IsSetPrice() => this.Price != null;

        /// <summary>
        /// Gets and sets the property Verdict. Viability verdict at this price.
        /// </summary>
        [AWSProperty(Required = true)]
        public RecommendationVerdict Verdict { get; set; }

        /// <summary>
        /// Checks to see if the Verdict property is set.
        /// </summary>
        internal bool IsSetVerdict() => this.Verdict != null;
    }
}
