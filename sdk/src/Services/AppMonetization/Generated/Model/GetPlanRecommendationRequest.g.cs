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
    /// Container for the parameters to the GetPlanRecommendation operation. Returns a recommended
    /// pricing model and plan set for an app, calculated from the billable actions, costs,
    /// customer types, alternatives and preferences in the request. Built to be called by
    /// an agent working with the developer: most inputs are estimates the agent gathers from
    /// the app's code and from the developer (who the users are, what an action saves them,
    /// what it costs to serve), and each optional member's documentation says what its absence
    /// means, so send only the inputs you have a basis for. Stateless: nothing is stored,
    /// no app is required, and repeating a request returns the same recommendation unless
    /// the service has been updated in between. Every response carries the rendered texts
    /// summary and details. Smallest call (MEDIUM confidence): {"segment":"CONSUMER","appType":"DAILY_WORKFLOW","actions":[{"unitCost":0.02,"typicalMonthlyUsage":30,"valuePerUse":0.40}]}.
    /// </summary>
    public partial class GetPlanRecommendationRequest : AmazonAppMonetizationRequest
    {
        /// <summary>
        /// Gets and sets the property Actions. The things that your app charges for, each with
        /// its cost to serve, typical usage, and value to a customer. Names must be unique. Give
        /// a value basis (`minutesSaved`, `moneySaved` or `valuePerUse`, one per action) on every
        /// action or on none: when no action has a value basis and there is no experiential estimate
        /// (see `valueKind`), the price is based on cost (and comparables, if opted in, or `planOptions.publishedPrice`)
        /// and the confidence is LOW. Give `unitCost` on every action or on none.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 10)]
        public List<BillableAction> Actions { get; set; } = AWSConfigs.InitializeCollections ? new List<BillableAction>() : null;

        /// <summary>
        /// Checks to see if the Actions property is set.
        /// </summary>
        internal bool IsSetActions() => this.Actions != null && (this.Actions.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Alternatives. What customers could use instead of the app:
        /// comparable apps and what they do without any product. Absent: no comparables (`comparablesOptIn`
        /// OPTED_OUT) and no outside options.
        /// </summary>
        public AlternativeInputs Alternatives { get; set; }

        /// <summary>
        /// Checks to see if the Alternatives property is set.
        /// </summary>
        internal bool IsSetAlternatives() => this.Alternatives != null;

        /// <summary>
        /// Gets and sets the property AppName. Display name of the app, used in the rendered
        /// text. Absent: `your app`.
        /// </summary>
        [AWSProperty(Min = 1, Max = 128)]
        public string AppName { get; set; }

        /// <summary>
        /// Checks to see if the AppName property is set.
        /// </summary>
        internal bool IsSetAppName() => this.AppName != null;

        /// <summary>
        /// Gets and sets the property AppType. Kind of app. It sets the service's usage and value
        /// benchmarks for this kind of app.
        /// </summary>
        [AWSProperty(Required = true)]
        public PlanRecommendationAppType AppType { get; set; }

        /// <summary>
        /// Checks to see if the AppType property is set.
        /// </summary>
        internal bool IsSetAppType() => this.AppType != null;

        /// <summary>
        /// Gets and sets the property Context. Where the inputs came from, and notes on them.
        /// Changes no price, plan, verdict or confidence label: only how `summary` and `details`
        /// label and word the inputs. Absent: the rendered text uses default labels.
        /// </summary>
        [AWSProperty(Sensitive = true)]
        public RequestContext Context { get; set; }

        /// <summary>
        /// Checks to see if the Context property is set.
        /// </summary>
        internal bool IsSetContext() => this.Context != null;

        /// <summary>
        /// Gets and sets the property Costs. Cost inputs beyond each action's `unitCost`: where
        /// the costs came from, any costs that could not be priced, fixed monthly cost and target
        /// margins. Absent: `costs.source` is inferred from `actions[].unitCost`, and the costs
        /// count as complete but unconfirmed (see `costs.unknown`).
        /// </summary>
        public CostInputs Costs { get; set; }

        /// <summary>
        /// Checks to see if the Costs property is set.
        /// </summary>
        internal bool IsSetCosts() => this.Costs != null;

        /// <summary>
        /// Gets and sets the property Features. How this app scores on the characteristics customers
        /// decide on, and how much each one matters. Required when a comparable or an outside
        /// option in `alternatives` is scored by `features`, and used only then: sent when no
        /// comparable and no outside option is scored by `features`, it is rejected. A comparable
        /// with `alternatives.comparablesOptIn` OPTED_OUT is validated but not used, so `features`
        /// scored only against such comparables is validated with them and changes nothing. Absent:
        /// every comparable and outside option is scored by its `quality`.
        /// </summary>
        [AWSProperty(Sensitive = true)]
        public FeatureScores Features { get; set; }

        /// <summary>
        /// Checks to see if the Features property is set.
        /// </summary>
        internal bool IsSetFeatures() => this.Features != null;

        /// <summary>
        /// Gets and sets the property HourlyRate. What one hour of a customer's time is worth,
        /// in USD: the hourly rate of the person whose time the app saves. Required when any
        /// action has `minutesSaved`. There is no default. It is used only with `actions[].minutesSaved`:
        /// sent when no action has `minutesSaved`, or with `valueKind` EXPERIENTIAL, it is rejected.
        /// </summary>
        [AWSProperty(Sensitive = true, Max = 10000)]
        public double? HourlyRate { get; set; }

        /// <summary>
        /// Checks to see if the HourlyRate property is set.
        /// </summary>
        internal bool IsSetHourlyRate() => this.HourlyRate.HasValue;

        /// <summary>
        /// Gets and sets the property Market. Who the customers are, how many there are and,
        /// for a deployed app, how many pay today; and any checkout drop-off rates to use instead
        /// of the benchmarks. Absent: each member's default (see `MarketInputs`).
        /// </summary>
        public MarketInputs Market { get; set; }

        /// <summary>
        /// Checks to see if the Market property is set.
        /// </summary>
        internal bool IsSetMarket() => this.Market != null;

        /// <summary>
        /// Gets and sets the property PlanOptions. The pricing model and optional plans to consider,
        /// prices to evaluate, and the developer's own price (`publishedPrice`). Absent: each
        /// member's default (see `PlanOptions`); the service chooses the pricing model and plans.
        /// </summary>
        public PlanOptions PlanOptions { get; set; }

        /// <summary>
        /// Checks to see if the PlanOptions property is set.
        /// </summary>
        internal bool IsSetPlanOptions() => this.PlanOptions != null;

        /// <summary>
        /// Gets and sets the property Segment. Who buys the app.
        /// </summary>
        [AWSProperty(Required = true)]
        public CustomerSegment Segment { get; set; }

        /// <summary>
        /// Checks to see if the Segment property is set.
        /// </summary>
        internal bool IsSetSegment() => this.Segment != null;

        /// <summary>
        /// Gets and sets the property ValueKind. What kind of value the app gives its users.
        /// Absent: PRODUCTIVITY. An experiential app has no time or money value, so with EXPERIENTIAL
        /// each of `actions[].minutesSaved`, `actions[].moneySaved`, `actions[].valuePerUse`,
        /// `hourlyRate` and `valueShare` that is sent is rejected. With EXPERIENTIAL, no `planOptions.publishedPrice`
        /// and no comparables used, a CONSUMER app is valued at the typical monthly price of
        /// public apps of its `appType` (there is none for API_WRAPPER), shown as an estimate.
        /// That estimate is not used when it is too close to a typical user's usage cost, so
        /// the estimate alone never makes the verdict NOT_MONETIZABLE. The estimate exists only
        /// for CONSUMER: a PROSUMER or ENTERPRISE experiential app with no `planOptions.publishedPrice`
        /// and no usable comparables is priced from cost (verdict COST_ONLY, or COST_NOT_CHECKED
        /// when costs are not checked: no `unitCost`, or `costs.source` NONE; confidence LOW).
        /// </summary>
        public ValueKind ValueKind { get; set; }

        /// <summary>
        /// Checks to see if the ValueKind property is set.
        /// </summary>
        internal bool IsSetValueKind() => this.ValueKind != null;

        /// <summary>
        /// Gets and sets the property ValueShare. The most a typical customer would pay for the
        /// app, as a share of the time value it saves them (`minutesSaved` / 60 times `hourlyRate`).
        /// Above 1 when the minutes understate the value. The value of one use of an action with
        /// `minutesSaved` is `minutesSaved` / 60 times `hourlyRate` times the share; the share
        /// does not apply to `moneySaved` or `valuePerUse`. When an action's value is above 0,
        /// each outside option's `monthlyCost` is also weighed at this share (see `OutsideOption`).
        /// Absent: the service's benchmark share. For PROSUMER this value scales the service's
        /// benchmark share instead of replacing it. With usable comparables the recommended price
        /// uses the service's benchmark share for comparables instead, but this value still sets
        /// the price from the app's value alone, which the confidence and the texts compare with.
        /// Rejected unless an action's `minutesSaved`, `moneySaved` or `valuePerUse` is above
        /// 0 and, besides, an action has `minutesSaved` (0 counts) or an outside option's `monthlyCost`
        /// is above 0: otherwise it changes nothing (with no value above 0 there is no value
        /// estimate, and an outside option counts in full). Rejected with `valueKind` EXPERIENTIAL.
        /// </summary>
        [AWSProperty(Sensitive = true, Max = 3)]
        public double? ValueShare { get; set; }

        /// <summary>
        /// Checks to see if the ValueShare property is set.
        /// </summary>
        internal bool IsSetValueShare() => this.ValueShare.HasValue;
    }
}
