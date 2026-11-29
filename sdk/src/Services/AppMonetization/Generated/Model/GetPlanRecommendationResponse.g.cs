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
    /// This is the response object from the GetPlanRecommendation operation.
    /// </summary>
    public partial class GetPlanRecommendationResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property Alternatives. Which comparable apps were used and which
        /// were not.
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true)]
        public AlternativesOutcome Alternatives { get; set; }

        /// <summary>
        /// Checks to see if the Alternatives property is set.
        /// </summary>
        internal bool IsSetAlternatives() => this.Alternatives != null;

        /// <summary>
        /// Gets and sets the property Analysis. How the recommendation compares with other pricing
        /// models.
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true)]
        public PricingAnalysis Analysis { get; set; }

        /// <summary>
        /// Checks to see if the Analysis property is set.
        /// </summary>
        internal bool IsSetAnalysis() => this.Analysis != null;

        /// <summary>
        /// Gets and sets the property Basis. What the price is based on: modeled demand, or,
        /// without a value estimate, cost or comparables.
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true, Min = 1, Max = 1024)]
        public string Basis { get; set; }

        /// <summary>
        /// Checks to see if the Basis property is set.
        /// </summary>
        internal bool IsSetBasis() => this.Basis != null;

        /// <summary>
        /// Gets and sets the property Confidence. Confidence in the recommendation.
        /// </summary>
        [AWSProperty(Required = true)]
        public RecommendationConfidence Confidence { get; set; }

        /// <summary>
        /// Checks to see if the Confidence property is set.
        /// </summary>
        internal bool IsSetConfidence() => this.Confidence != null;

        /// <summary>
        /// Gets and sets the property ConfidenceReason. Why the confidence is what it is.
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true, Min = 1, Max = 1024)]
        public string ConfidenceReason { get; set; }

        /// <summary>
        /// Checks to see if the ConfidenceReason property is set.
        /// </summary>
        internal bool IsSetConfidenceReason() => this.ConfidenceReason != null;

        /// <summary>
        /// Gets and sets the property Costs. How the recommended price relates to cost to serve.
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true)]
        public CostOutcome Costs { get; set; }

        /// <summary>
        /// Checks to see if the Costs property is set.
        /// </summary>
        internal bool IsSetCosts() => this.Costs != null;

        /// <summary>
        /// Gets and sets the property CreditPacks. One-time credit packs sold alongside the plans.
        /// Empty unless the request's `planOptions.creditPackInclusion` was INCLUDE.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Max = 10)]
        public List<RecommendedCreditPack> CreditPacks { get; set; } = AWSConfigs.InitializeCollections ? new List<RecommendedCreditPack>() : null;

        /// <summary>
        /// Checks to see if the CreditPacks property is set.
        /// </summary>
        internal bool IsSetCreditPacks() => this.CreditPacks != null && (this.CreditPacks.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Details. The same text as `summary` with a Details section
        /// on how the recommendation was worked out, for a developer who asks for details. Some
        /// figures appear only in `summary` and `details`.
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true, Min = 1, Max = 32768)]
        public string Details { get; set; }

        /// <summary>
        /// Checks to see if the Details property is set.
        /// </summary>
        internal bool IsSetDetails() => this.Details != null;

        /// <summary>
        /// Gets and sets the property PlanOptions. What became of the request's `planOptions`:
        /// the pricing-model preference, the Free and Max plans and the evaluated plan prices.
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true)]
        public PlanOptionsOutcome PlanOptions { get; set; }

        /// <summary>
        /// Checks to see if the PlanOptions property is set.
        /// </summary>
        internal bool IsSetPlanOptions() => this.PlanOptions != null;

        /// <summary>
        /// Gets and sets the property Plans. The recommended plans. To create them, map each
        /// `actionName` to the app's metric ID.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Max = 10)]
        public List<RecommendedPlan> Plans { get; set; } = AWSConfigs.InitializeCollections ? new List<RecommendedPlan>() : null;

        /// <summary>
        /// Checks to see if the Plans property is set.
        /// </summary>
        internal bool IsSetPlans() => this.Plans != null && (this.Plans.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property PricingModel. The recommended pricing model. Equals the
        /// request's `planOptions.pricingModelPreference` when `planOptions.preferenceOutcome`
        /// is HONORED.
        /// </summary>
        [AWSProperty(Required = true)]
        public PricingModel PricingModel { get; set; }

        /// <summary>
        /// Checks to see if the PricingModel property is set.
        /// </summary>
        internal bool IsSetPricingModel() => this.PricingModel != null;

        /// <summary>
        /// Gets and sets the property RecommendationVersion. Identifies the recommendation model
        /// and benchmark data behind this answer, for support. It changes when either changes.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string RecommendationVersion { get; set; }

        /// <summary>
        /// Checks to see if the RecommendationVersion property is set.
        /// </summary>
        internal bool IsSetRecommendationVersion() => this.RecommendationVersion != null;

        /// <summary>
        /// Gets and sets the property RecommendedPrice. Recommended monthly price of the main
        /// paid plan, for FLAT and TIERED. When an annual plan is recommended, it is in `plans`
        /// with `billingCycle` ANNUAL; this is still the monthly price.
        /// </summary>
        public Price RecommendedPrice { get; set; }

        /// <summary>
        /// Checks to see if the RecommendedPrice property is set.
        /// </summary>
        internal bool IsSetRecommendedPrice() => this.RecommendedPrice != null;

        /// <summary>
        /// Gets and sets the property RecommendedPriceRange. Prices whose modeled profit is within
        /// a few percent of the best, when the profit curve is flat near its top. `recommendedPrice`
        /// is the middle of this range.
        /// </summary>
        public PriceRange RecommendedPriceRange { get; set; }

        /// <summary>
        /// Checks to see if the RecommendedPriceRange property is set.
        /// </summary>
        internal bool IsSetRecommendedPriceRange() => this.RecommendedPriceRange != null;

        /// <summary>
        /// Gets and sets the property Summary. The recommendation as text for the developer:
        /// the price, the plans, the reasons and the assumptions behind them.
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true, Min = 1, Max = 32768)]
        public string Summary { get; set; }

        /// <summary>
        /// Checks to see if the Summary property is set.
        /// </summary>
        internal bool IsSetSummary() => this.Summary != null;

        /// <summary>
        /// Gets and sets the property UnitPrices. Price per use of each action, for PER_USE and
        /// PER_USE_SPLIT.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 10)]
        public List<UnitPrice> UnitPrices { get; set; } = AWSConfigs.InitializeCollections ? new List<UnitPrice>() : null;

        /// <summary>
        /// Checks to see if the UnitPrices property is set.
        /// </summary>
        internal bool IsSetUnitPrices() => this.UnitPrices != null && (this.UnitPrices.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Verdict. Viability verdict.
        /// </summary>
        [AWSProperty(Required = true)]
        public RecommendationVerdict Verdict { get; set; }

        /// <summary>
        /// Checks to see if the Verdict property is set.
        /// </summary>
        internal bool IsSetVerdict() => this.Verdict != null;
    }
}
