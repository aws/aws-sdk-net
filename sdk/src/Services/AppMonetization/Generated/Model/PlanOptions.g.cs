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
    /// The pricing model and optional plans to consider, prices to evaluate, and the developer's
    /// own price. The response's `planOptions.freeTier` and `planOptions.maxTier` report
    /// the outcome of the inclusion members. A per-use price has no Free, Max or Annual plan,
    /// so `freeTierInclusion`, `maxTierInclusion` or `annualPlanInclusion` INCLUDE together
    /// with a `pricingModelPreference` of PER_USE or PER_USE_SPLIT is rejected. A Free plan
    /// makes a flat price tiered, so `freeTierInclusion` INCLUDE with FLAT is rejected too:
    /// TIERED with `freeTierInclusion` INCLUDE asks for a Free plan.
    /// </summary>
    public partial class PlanOptions
    {
        /// <summary>
        /// Gets and sets the property AnnualPlanInclusion. Whether to add an annual plan (`Annual`).
        /// Absent: it is added when a subscription (FLAT or TIERED) is recommended, without changing
        /// the pricing model, unless every action is used less than once a month on average (`typicalMonthlyUsage`
        /// below 1). INCLUDE adds it at any usage and, when the request sends no `pricingModelPreference`,
        /// also limits the choice to subscriptions; INCLUDE with a PER_USE or PER_USE_SPLIT preference
        /// is rejected. EXCLUDE leaves it out.
        /// </summary>
        public PlanInclusion AnnualPlanInclusion { get; set; }

        /// <summary>
        /// Checks to see if the AnnualPlanInclusion property is set.
        /// </summary>
        internal bool IsSetAnnualPlanInclusion() => this.AnnualPlanInclusion != null;

        /// <summary>
        /// Gets and sets the property CreditPackInclusion. Whether to add one-time credit packs
        /// alongside the plans, the response's `creditPacks`. Absent: EXCLUDE. INCLUDE is allowed
        /// with every pricing model, per-use included.
        /// </summary>
        public PlanInclusion CreditPackInclusion { get; set; }

        /// <summary>
        /// Checks to see if the CreditPackInclusion property is set.
        /// </summary>
        internal bool IsSetCreditPackInclusion() => this.CreditPackInclusion != null;

        /// <summary>
        /// Gets and sets the property FreeTierInclusion. Whether to include a Free plan. Absent:
        /// the segment's default, which considers a Free plan for CONSUMER and PROSUMER and not
        /// for ENTERPRISE; with a `pricingModelPreference`, a Free plan is considered only for
        /// TIERED. INCLUDE with no `pricingModelPreference` limits the choice to TIERED; INCLUDE
        /// with a PER_USE, PER_USE_SPLIT or FLAT preference is rejected. The response's `planOptions.freeTier`
        /// gives the outcome.
        /// </summary>
        public PlanInclusion FreeTierInclusion { get; set; }

        /// <summary>
        /// Checks to see if the FreeTierInclusion property is set.
        /// </summary>
        internal bool IsSetFreeTierInclusion() => this.FreeTierInclusion != null;

        /// <summary>
        /// Gets and sets the property MaxTierInclusion. Whether to include a Max plan for heavy
        /// users. On the default menu for CONSUMER and PROSUMER; for ENTERPRISE only when this
        /// is INCLUDE. Only with a value estimate: when no action has a value basis (`minutesSaved`,
        /// `moneySaved` or `valuePerUse`) and there is no experiential estimate (see `valueKind`),
        /// the price is cost-based and this is ignored, with no error: the response has no Max
        /// plan and no `planOptions.maxTier` outcome. A Max plan goes with a TIERED or FLAT model,
        /// never PER_USE or PER_USE_SPLIT: INCLUDE with a PER_USE or PER_USE_SPLIT preference
        /// is rejected, and a per-use model the service chooses has no Max plan. Absent, for
        /// CONSUMER and PROSUMER: a TIERED recommendation includes it unless it would clearly
        /// lower the modeled profit or almost no paying customer would move up to it; a FLAT
        /// one includes it only when it improves the recommendation. Absent, for ENTERPRISE:
        /// no Max plan. A TIERED Max is unlimited (`includedQuantity` 1,000,000,000 with NO_OVERAGE_THROTTLE)
        /// unless its buyers' usage would cost too much of the Max price; then it has an allowance
        /// and overage. A FLAT Max always has an allowance.
        /// </summary>
        public PlanInclusion MaxTierInclusion { get; set; }

        /// <summary>
        /// Checks to see if the MaxTierInclusion property is set.
        /// </summary>
        internal bool IsSetMaxTierInclusion() => this.MaxTierInclusion != null;

        /// <summary>
        /// Gets and sets the property PlanPrices. Prices to evaluate instead of the recommended
        /// ones, one per plan. Each is evaluated against the same modeled demand and returned
        /// in `planOptions.evaluatedPlanPrices`, with the recommended plans and credit packs
        /// rebuilt at that price; the recommendation itself does not change. A `pro` price is
        /// evaluated with the Max plan as recommended; when that Max would sit too close to the
        /// `pro` price, Max is re-priced or left out, as the recommendation does when it moves
        /// Pro, and the rendered text says which. A `max` price in the same request does not
        /// change this, so a `pro` item is the same as for that `pro` price alone. A `max` price
        /// must be above Pro's price, and is evaluated with this request's `pro` price if it
        /// has one. Absent: none, and `planOptions.evaluatedPlanPrices` is empty.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 5)]
        public List<PlanPrice> PlanPrices { get; set; } = AWSConfigs.InitializeCollections ? new List<PlanPrice>() : null;

        /// <summary>
        /// Checks to see if the PlanPrices property is set.
        /// </summary>
        internal bool IsSetPlanPrices() => this.PlanPrices != null && (this.PlanPrices.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property PricingModelPreference. Pricing model to use instead of
        /// letting the service choose. `planOptions.preferenceOutcome` in the response says whether
        /// it was used. Absent: the service chooses (`preferenceOutcome` NOT_REQUESTED). PER_USE_SPLIT
        /// needs two or more actions. PER_USE or PER_USE_SPLIT with `freeTierInclusion`, `maxTierInclusion`
        /// or `annualPlanInclusion` INCLUDE is rejected, and so is FLAT with `freeTierInclusion`
        /// INCLUDE.
        /// </summary>
        public PricingModel PricingModelPreference { get; set; }

        /// <summary>
        /// Checks to see if the PricingModelPreference property is set.
        /// </summary>
        internal bool IsSetPricingModelPreference() => this.PricingModelPreference != null;

        /// <summary>
        /// Gets and sets the property PublishedPrice. Your current or intended monthly price,
        /// in USD (another currencyCode is rejected). Shown for comparison, except when no action
        /// has a value basis and no comparables are used: then it is the recommended price, raised
        /// to cost to serve at the lowest margin in `costs.margins` (0, which is cost, when margins
        /// are omitted) when it is below that. Absent: no price is shown for comparison, and
        /// the price comes from the value estimate, comparables or cost.
        /// </summary>
        [AWSProperty(Sensitive = true)]
        public PublishedPrice PublishedPrice { get; set; }

        /// <summary>
        /// Checks to see if the PublishedPrice property is set.
        /// </summary>
        internal bool IsSetPublishedPrice() => this.PublishedPrice != null;
    }
}
