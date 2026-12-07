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
    /// What became of the request's `planOptions`.
    /// </summary>
    public partial class PlanOptionsOutcome
    {
        /// <summary>
        /// Gets and sets the property EvaluatedPlanPrices. Modeled outcome of each price in the
        /// request's `planOptions.planPrices`.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Max = 5)]
        public List<EvaluatedPlanPrice> EvaluatedPlanPrices { get; set; } = AWSConfigs.InitializeCollections ? new List<EvaluatedPlanPrice>() : null;

        /// <summary>
        /// Checks to see if the EvaluatedPlanPrices property is set.
        /// </summary>
        internal bool IsSetEvaluatedPlanPrices() => this.EvaluatedPlanPrices != null && (this.EvaluatedPlanPrices.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property FreeTier. The Free plan's modeled outcome, or the free
        /// trial suggested instead of it.
        /// </summary>
        public FreeTierOutcome FreeTier { get; set; }

        /// <summary>
        /// Checks to see if the FreeTier property is set.
        /// </summary>
        internal bool IsSetFreeTier() => this.FreeTier != null;

        /// <summary>
        /// Gets and sets the property MaxTier. The Max plan's modeled outcome. On the default
        /// menu for CONSUMER and PROSUMER; for ENTERPRISE only when the request's `planOptions.maxTierInclusion`
        /// is INCLUDE.
        /// </summary>
        public MaxTierOutcome MaxTier { get; set; }

        /// <summary>
        /// Checks to see if the MaxTier property is set.
        /// </summary>
        internal bool IsSetMaxTier() => this.MaxTier != null;

        /// <summary>
        /// Gets and sets the property PreferenceOutcome. Whether the request's `planOptions.pricingModelPreference`
        /// was used.
        /// </summary>
        [AWSProperty(Required = true)]
        public PricingPreferenceOutcome PreferenceOutcome { get; set; }

        /// <summary>
        /// Checks to see if the PreferenceOutcome property is set.
        /// </summary>
        internal bool IsSetPreferenceOutcome() => this.PreferenceOutcome != null;
    }
}
