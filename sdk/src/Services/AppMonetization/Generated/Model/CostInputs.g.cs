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
    /// Cost inputs beyond each action's `unitCost`. Couplings outside this group: `margins`
    /// sets the lowest credit-pack and overage price per unit; `fixedMonthlyCost` with `market.expectedUsers`
    /// sets the fixed cost per payer; HIGH confidence needs `source` LIVE or ACTUALS plus
    /// comparables in `alternatives` that agree.
    /// </summary>
    public partial class CostInputs
    {
        /// <summary>
        /// Gets and sets the property FixedMonthlyCost. Fixed monthly cost to run the app in
        /// USD, including non-AWS fixed costs. Defaults to 0. It raises break-even (fixed cost
        /// per payer, with `market.expectedUsers`), so it can change the verdict and the price.
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 0, Max = 1000000)]
        public double? FixedMonthlyCost { get; set; }

        /// <summary>
        /// Checks to see if the FixedMonthlyCost property is set.
        /// </summary>
        internal bool IsSetFixedMonthlyCost() => this.FixedMonthlyCost.HasValue;

        /// <summary>
        /// Gets and sets the property Margins. Margins the developer named, each in [0, 1). `costs.coverPrices`
        /// in the response shows the price that covers cost to serve at each margin above 0.
        /// The lowest margin also sets the lowest overage and credit-pack price per unit; order
        /// does not matter. With no value basis and no experiential estimate (see `valueKind`)
        /// the price is cost to serve at the lowest margin; omitted means a default margin of
        /// 0, labelled as a default, which prices at cost, the same as `[0]`. Omitted, or only
        /// 0: `costs.coverPrices` in the response is empty.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Sensitive = true, Max = 5)]
        public List<double> Margins { get; set; } = AWSConfigs.InitializeCollections ? new List<double>() : null;

        /// <summary>
        /// Checks to see if the Margins property is set.
        /// </summary>
        internal bool IsSetMargins() => this.Margins != null && (this.Margins.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Source. Where the cost figures came from. Required when
        /// any `actions[].unitCost` is 0. Absent: NONE when no action has `unitCost`, ESTIMATE
        /// when every action has it. ACTUALS, LIVE and ESTIMATE need `unitCost` on every action.
        /// </summary>
        public CostSource Source { get; set; }

        /// <summary>
        /// Checks to see if the Source property is set.
        /// </summary>
        internal bool IsSetSource() => this.Source != null;

        /// <summary>
        /// Gets and sets the property Unknown. Costs the developer knows exist but could not
        /// price, for example `email provider`. Omitted: the costs count as complete but unconfirmed,
        /// and the rendered text asks the developer to add any that are missing. Empty (`[]`):
        /// the developer confirmed there are no other costs. One or more items: the costs are
        /// incomplete, so `costs.status` in the response is INCOMPLETE and the confidence is
        /// LOW, and the rendered text names each item. With `source` NONE the items are only
        /// shown.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 10)]
        public List<string> Unknown { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the Unknown property is set.
        /// </summary>
        internal bool IsSetUnknown() => this.Unknown != null && (this.Unknown.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
