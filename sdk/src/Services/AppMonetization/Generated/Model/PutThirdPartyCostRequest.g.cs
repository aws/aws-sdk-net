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
    /// Container for the parameters to the PutThirdPartyCost operation. Adds or updates a
    /// seller-declared third-party (non-AWS) monthly cost for an app. Omit the cost identifier
    /// to create a new cost, or supply an existing cost identifier to update it in place.
    /// The amount is a flat monthly value, and currency defaults to USD when omitted.
    /// </summary>
    public partial class PutThirdPartyCostRequest : AmazonAppMonetizationRequest
    {
        /// <summary>
        /// Gets and sets the property Amount. A flat monthly amount as a decimal string (for
        /// example, "12.50").
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 32)]
        public string Amount { get; set; }

        /// <summary>
        /// Checks to see if the Amount property is set.
        /// </summary>
        internal bool IsSetAmount() => this.Amount != null;

        /// <summary>
        /// Gets and sets the property AppId. The ID of the app the cost belongs to.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string AppId { get; set; }

        /// <summary>
        /// Checks to see if the AppId property is set.
        /// </summary>
        internal bool IsSetAppId() => this.AppId != null;

        /// <summary>
        /// Gets and sets the property ClientToken. AWS App Monetization does not use this value
        /// for this operation. To retry without creating a duplicate cost, pass the `costId`
        /// returned by the first call.
        /// </summary>
        [AWSProperty(Min = 1, Max = 128)]
        public string ClientToken { get; set; }

        /// <summary>
        /// Checks to see if the ClientToken property is set.
        /// </summary>
        internal bool IsSetClientToken() => this.ClientToken != null;

        /// <summary>
        /// Gets and sets the property CostId. The ID of the cost. Omit it to create a new cost,
        /// or supply an existing cost ID to update that cost in place.
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string CostId { get; set; }

        /// <summary>
        /// Checks to see if the CostId property is set.
        /// </summary>
        internal bool IsSetCostId() => this.CostId != null;

        /// <summary>
        /// Gets and sets the property Currency. The currency of the amount. Defaults to USD when
        /// omitted (USD is the only supported currency).
        /// </summary>
        public Currency Currency { get; set; }

        /// <summary>
        /// Checks to see if the Currency property is set.
        /// </summary>
        internal bool IsSetCurrency() => this.Currency != null;

        /// <summary>
        /// Gets and sets the property Description. A free-form description of the cost.
        /// </summary>
        [AWSProperty(Min = 0, Max = 512)]
        public string Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

        /// <summary>
        /// Gets and sets the property EffectiveFrom. First month (YYYY-MM) the cost applies in.
        /// Absent means the cost has no start month.
        /// </summary>
        [AWSProperty(Min = 7, Max = 7)]
        public string EffectiveFrom { get; set; }

        /// <summary>
        /// Checks to see if the EffectiveFrom property is set.
        /// </summary>
        internal bool IsSetEffectiveFrom() => this.EffectiveFrom != null;

        /// <summary>
        /// Gets and sets the property EffectiveTo. Last month (YYYY-MM) the cost applies in.
        /// Absent means the cost has no end month. When both are present, effectiveFrom must
        /// not be after effectiveTo.
        /// </summary>
        [AWSProperty(Min = 7, Max = 7)]
        public string EffectiveTo { get; set; }

        /// <summary>
        /// Checks to see if the EffectiveTo property is set.
        /// </summary>
        internal bool IsSetEffectiveTo() => this.EffectiveTo != null;

        /// <summary>
        /// Gets and sets the property Frequency. How often the cost recurs. MONTHLY is the only
        /// value today.
        /// </summary>
        public ThirdPartyCostFrequency Frequency { get; set; }

        /// <summary>
        /// Checks to see if the Frequency property is set.
        /// </summary>
        internal bool IsSetFrequency() => this.Frequency != null;

        /// <summary>
        /// Gets and sets the property Label. A human-readable label for the cost (for example,
        /// "Anthropic API").
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 128)]
        public string Label { get; set; }

        /// <summary>
        /// Checks to see if the Label property is set.
        /// </summary>
        internal bool IsSetLabel() => this.Label != null;
    }
}
