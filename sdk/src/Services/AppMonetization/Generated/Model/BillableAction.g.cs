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
    /// One billable action: something a user does that costs money to serve and can be charged
    /// for.
    /// </summary>
    public partial class BillableAction
    {
        /// <summary>
        /// Gets and sets the property MinutesSaved. Minutes one unit saves a customer compared
        /// with doing the task by hand. Sets the value of one use, together with `hourlyRate`
        /// (required with it): `minutesSaved` / 60 x `hourlyRate` x the value share that `valueShare`
        /// describes. Give at most one of `minutesSaved`, `moneySaved` and `valuePerUse` per
        /// action: a request that gives two on the same action is rejected. Rejected with `valueKind`
        /// EXPERIENTIAL, as are `moneySaved` and `valuePerUse`. Absent: this action's value,
        /// if any, is `moneySaved` or `valuePerUse` (see `valuePerUse` for no value).
        /// </summary>
        [AWSProperty(Min = 0, Max = 1000000000)]
        public double? MinutesSaved { get; set; }

        /// <summary>
        /// Checks to see if the MinutesSaved property is set.
        /// </summary>
        internal bool IsSetMinutesSaved() => this.MinutesSaved.HasValue;

        /// <summary>
        /// Gets and sets the property MoneySaved. Money one use saves the buyer, in USD: what
        /// they would otherwise spend on it (a service, a contractor, compute or paid staff time).
        /// The server values one use at a share of it; the share is set server-side, not an input
        /// (`valueShare` does not apply). Give at most one of `minutesSaved`, `moneySaved` and
        /// `valuePerUse` per action: a request that gives two on the same action is rejected.
        /// Use `valuePerUse` when you have already worked out the dollar value of one use. Rejected
        /// with `valueKind` EXPERIENTIAL. Absent: this action's value, if any, is `minutesSaved`
        /// or `valuePerUse` (see `valuePerUse` for no value).
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 0, Max = 1000000)]
        public double? MoneySaved { get; set; }

        /// <summary>
        /// Checks to see if the MoneySaved property is set.
        /// </summary>
        internal bool IsSetMoneySaved() => this.MoneySaved.HasValue;

        /// <summary>
        /// Gets and sets the property Name. Action name, used as the metric key in `plans`, `unitPrices`
        /// and `creditPacks`. Unique within the request. Required when there is more than one
        /// action. Absent with exactly one action: `usage`.
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property TypicalMonthlyUsage. Typical number of units one user consumes
        /// per month.
        /// </summary>
        [AWSProperty(Required = true, Max = 1000000000)]
        public double? TypicalMonthlyUsage { get; set; }

        /// <summary>
        /// Checks to see if the TypicalMonthlyUsage property is set.
        /// </summary>
        internal bool IsSetTypicalMonthlyUsage() => this.TypicalMonthlyUsage.HasValue;

        /// <summary>
        /// Gets and sets the property Unit. Unit the action is counted in, for example `lesson`
        /// or `report`. Defaults to `name`.
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string Unit { get; set; }

        /// <summary>
        /// Checks to see if the Unit property is set.
        /// </summary>
        internal bool IsSetUnit() => this.Unit != null;

        /// <summary>
        /// Gets and sets the property UnitCost. Cost to serve one unit, in USD. Give it on every
        /// action or on none: required when another action has `unitCost`, and when `costs.source`
        /// is ACTUALS, LIVE or ESTIMATE. Absent on every action: cost to serve is not checked
        /// (`costs.source` NONE). When any action's `unitCost` is 0, `costs.source` is required.
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 0, Max = 1000000)]
        public double? UnitCost { get; set; }

        /// <summary>
        /// Checks to see if the UnitCost property is set.
        /// </summary>
        internal bool IsSetUnitCost() => this.UnitCost.HasValue;

        /// <summary>
        /// Gets and sets the property ValuePerUse. Value of one unit to a typical customer, in
        /// USD: the final dollar value of one use (`valueShare` does not apply), for an action
        /// that saves no time or money but has a dollar value (for example a lead worth 2 USD).
        /// Give at most one of `minutesSaved`, `moneySaved` and `valuePerUse` per action: a request
        /// that gives two on the same action is rejected. One of them is required when another
        /// action has a value basis (0 is allowed). When no action has a value basis and there
        /// is no experiential estimate (see `valueKind`), the price is based on cost (and comparables,
        /// if opted in, or `planOptions.publishedPrice`) and the confidence is LOW. For an action
        /// whose value is the time it saves, give `minutesSaved` instead; say how the figures
        /// were worked out in `context.valueBasis`. Rejected with `valueKind` EXPERIENTIAL.
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 0, Max = 1000000)]
        public double? ValuePerUse { get; set; }

        /// <summary>
        /// Checks to see if the ValuePerUse property is set.
        /// </summary>
        internal bool IsSetValuePerUse() => this.ValuePerUse.HasValue;
    }
}
