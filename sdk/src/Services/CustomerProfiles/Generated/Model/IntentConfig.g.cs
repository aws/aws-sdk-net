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

namespace Amazon.CustomerProfiles.Model
{
    /// <summary>
    /// The configuration of a single intent type. Specify exactly one member.
    /// </summary>
    public partial class IntentConfig
    {
        /// <summary>
        /// Gets and sets the property LastSearchIntentConfig. 
        /// <para>
        /// The configuration of the <c>LAST_SEARCH_INTENT</c> intent type.
        /// </para>
        /// </summary>
        public LastSearchIntentConfig LastSearchIntentConfig { get; set; }

        /// <summary>
        /// Checks to see if the LastSearchIntentConfig property is set.
        /// </summary>
        internal bool IsSetLastSearchIntentConfig() => this.LastSearchIntentConfig != null;

        /// <summary>
        /// Gets and sets the property PriceSensitivityConfig. 
        /// <para>
        /// The configuration of the <c>PRICE_SENSITIVITY</c> intent type.
        /// </para>
        /// </summary>
        public PriceSensitivityConfig PriceSensitivityConfig { get; set; }

        /// <summary>
        /// Checks to see if the PriceSensitivityConfig property is set.
        /// </summary>
        internal bool IsSetPriceSensitivityConfig() => this.PriceSensitivityConfig != null;

        /// <summary>
        /// Gets and sets the property UpgradeUpsellPropensityConfig. 
        /// <para>
        /// The configuration of the <c>UPGRADE_UPSELL_PROPENSITY</c> intent type.
        /// </para>
        /// </summary>
        public UpgradeUpsellPropensityConfig UpgradeUpsellPropensityConfig { get; set; }

        /// <summary>
        /// Checks to see if the UpgradeUpsellPropensityConfig property is set.
        /// </summary>
        internal bool IsSetUpgradeUpsellPropensityConfig() => this.UpgradeUpsellPropensityConfig != null;

        /// <summary>
        /// Gets and sets the property WebSessionSummaryConfig. 
        /// <para>
        /// The configuration of the <c>WEB_SESSION_SUMMARY</c> intent type.
        /// </para>
        /// </summary>
        public WebSessionSummaryConfig WebSessionSummaryConfig { get; set; }

        /// <summary>
        /// Checks to see if the WebSessionSummaryConfig property is set.
        /// </summary>
        internal bool IsSetWebSessionSummaryConfig() => this.WebSessionSummaryConfig != null;
    }
}
