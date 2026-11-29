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
    /// The Max plan's modeled outcome. Absent when the request's `planOptions.maxTierInclusion`
    /// was EXCLUDE, when `segment` is ENTERPRISE and `planOptions.maxTierInclusion` is not
    /// INCLUDE, when there is no value estimate (no action has a value basis and there is
    /// no experiential estimate, see `valueKind`; the price is then cost-based), and when
    /// `pricingModel` is PER_USE or PER_USE_SPLIT. `planOptions.maxTierInclusion` INCLUDE
    /// with a PER_USE or PER_USE_SPLIT `planOptions.pricingModelPreference` is rejected;
    /// with no preference, a per-use model the service chooses has no Max plan and this is
    /// absent.
    /// </summary>
    public partial class MaxTierOutcome
    {
        /// <summary>
        /// Gets and sets the property Price. The Max plan's price.
        /// </summary>
        public Price Price { get; set; }

        /// <summary>
        /// Checks to see if the Price property is set.
        /// </summary>
        internal bool IsSetPrice() => this.Price != null;

        /// <summary>
        /// Gets and sets the property Status. Whether a Max plan is included, and why.
        /// </summary>
        [AWSProperty(Required = true)]
        public MaxTierStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;
    }
}
