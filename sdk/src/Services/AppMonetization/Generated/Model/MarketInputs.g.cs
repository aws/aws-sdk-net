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
    /// Who the customers are, how many there are, how many pay today and how many drop out
    /// at checkout. Coupling outside this group: `expectedUsers` with `costs.fixedMonthlyCost`
    /// sets the fixed cost per payer. `measuredConversion` is used only without a value estimate,
    /// and `checkoutDropOff` only with one (see each member).
    /// </summary>
    public partial class MarketInputs
    {
        /// <summary>
        /// Gets and sets the property CheckoutDropOff. The developer's own checkout drop-off
        /// rates, one per pricing model, in place of the service's benchmarks. A member that
        /// is absent keeps its benchmark; `{}` keeps all four. Used only with a value estimate;
        /// without one the price does not depend on them. Absent: every benchmark.
        /// </summary>
        [AWSProperty(Sensitive = true)]
        public CheckoutDropOff CheckoutDropOff { get; set; }

        /// <summary>
        /// Checks to see if the CheckoutDropOff property is set.
        /// </summary>
        internal bool IsSetCheckoutDropOff() => this.CheckoutDropOff != null;

        /// <summary>
        /// Gets and sets the property CustomerTypes. The types of customer who use the app, from
        /// one to three, each with its share of users and how its usage and value per use differ
        /// from an ordinary user. Absent: one ordinary type.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 3)]
        public List<CustomerType> CustomerTypes { get; set; } = AWSConfigs.InitializeCollections ? new List<CustomerType>() : null;

        /// <summary>
        /// Checks to see if the CustomerTypes property is set.
        /// </summary>
        internal bool IsSetCustomerTypes() => this.CustomerTypes != null && (this.CustomerTypes.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property ExpectedUsers. Market size: the number of potential customers,
        /// meaning people who have the problem the app solves and would consider paying for a
        /// tool to solve it. Paying users are this number times the modeled paying share. Do
        /// not count installs, sign-ups or people who would only try the app. It changes paying
        /// users, cost to serve and the verdict, and the price only when fixed cost per paying
        /// user decides it. Defaults to the service's pre-launch benchmark.
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 1, Max = 10000000000)]
        public long? ExpectedUsers { get; set; }

        /// <summary>
        /// Checks to see if the ExpectedUsers property is set.
        /// </summary>
        internal bool IsSetExpectedUsers() => this.ExpectedUsers.HasValue;

        /// <summary>
        /// Gets and sets the property MeasuredConversion. For a deployed app: how many of its
        /// users pay today. It takes effect when at least 30 users pay; with fewer, it is ignored
        /// with no error and the segment's benchmark conversion is used. `payingUsers` must not
        /// exceed `users`. Used only without a value estimate (no action has `minutesSaved`,
        /// `moneySaved` or `valuePerUse`, and there is no experiential estimate, see `valueKind`):
        /// then paying users are the market size (`expectedUsers`, or its benchmark) times `payingUsers`
        /// / `users` instead of times the segment's benchmark conversion, which sets the fixed
        /// and Free-plan cost per paying user behind the cost-based price, the Free plan's quota
        /// (or a trial instead), and the what-if results in `planOptions.evaluatedPlanPrices`.
        /// With a value estimate the modeled demand sets the paying share, and the measured conversion
        /// is shown in the rendered text but not used. Absent: the segment's benchmark conversion.
        /// </summary>
        [AWSProperty(Sensitive = true)]
        public MeasuredConversion MeasuredConversion { get; set; }

        /// <summary>
        /// Checks to see if the MeasuredConversion property is set.
        /// </summary>
        internal bool IsSetMeasuredConversion() => this.MeasuredConversion != null;
    }
}
