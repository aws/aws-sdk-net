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
    /// How the recommendation compares with other pricing models.
    /// </summary>
    public partial class PricingAnalysis
    {
        /// <summary>
        /// Gets and sets the property FrictionAlternative. The pricing model the comparison would
        /// pick if every pricing model lost the same share of buyers at checkout. Present when
        /// `pricingModelCaveats` has CHECKOUT_DROP_OFF.
        /// </summary>
        public PricingModel FrictionAlternative { get; set; }

        /// <summary>
        /// Checks to see if the FrictionAlternative property is set.
        /// </summary>
        internal bool IsSetFrictionAlternative() => this.FrictionAlternative != null;

        /// <summary>
        /// Gets and sets the property ModelComparison. Modeled outcome of each pricing model
        /// compared, under the same modeled demand.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Max = 4)]
        public List<ModelComparison> ModelComparison { get; set; } = AWSConfigs.InitializeCollections ? new List<ModelComparison>() : null;

        /// <summary>
        /// Checks to see if the ModelComparison property is set.
        /// </summary>
        internal bool IsSetModelComparison() => this.ModelComparison != null && (this.ModelComparison.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property PricingModelCaveats. Caveats on the comparison of pricing
        /// models by modeled profit. Empty when none applies or none was checked (see `PricingModelCaveat`).
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Max = 10)]
        public List<string> PricingModelCaveats { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the PricingModelCaveats property is set.
        /// </summary>
        internal bool IsSetPricingModelCaveats() => this.PricingModelCaveats != null && (this.PricingModelCaveats.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
