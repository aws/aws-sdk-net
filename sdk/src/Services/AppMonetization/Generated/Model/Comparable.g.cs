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
    /// A comparable app, read from its public pricing page. Give `quality` or `features`:
    /// one of them is required.
    /// </summary>
    public partial class Comparable
    {
        /// <summary>
        /// Gets and sets the property Cap. Monthly usage cap of the free tier, for FREE_CAPPED
        /// and FREEMIUM. A free tier without a cap is not used.
        /// </summary>
        [AWSProperty(Min = 0, Max = 1000000000)]
        public double? Cap { get; set; }

        /// <summary>
        /// Checks to see if the Cap property is set.
        /// </summary>
        internal bool IsSetCap() => this.Cap.HasValue;

        /// <summary>
        /// Gets and sets the property Features. Its scores on the characteristics in `features`,
        /// instead of `quality`. Required when `quality` is absent.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 6)]
        public Dictionary<string, double> Features { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, double>() : null;

        /// <summary>
        /// Checks to see if the Features property is set.
        /// </summary>
        internal bool IsSetFeatures() => this.Features != null && (this.Features.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property IncludedUnits. For PAID_SUB: units of this app's billable
        /// action the plan includes per month. With `overageRate`, a customer pays the plan price
        /// plus overage at their own usage; without it, the plan stops at this allowance. Absent:
        /// the plan price covers any usage.
        /// </summary>
        [AWSProperty(Min = 0, Max = 1000000000)]
        public double? IncludedUnits { get; set; }

        /// <summary>
        /// Checks to see if the IncludedUnits property is set.
        /// </summary>
        internal bool IsSetIncludedUnits() => this.IncludedUnits.HasValue;

        /// <summary>
        /// Gets and sets the property Mechanism. How the comparable charges.
        /// </summary>
        [AWSProperty(Required = true)]
        public ComparableMechanism Mechanism { get; set; }

        /// <summary>
        /// Checks to see if the Mechanism property is set.
        /// </summary>
        internal bool IsSetMechanism() => this.Mechanism != null;

        /// <summary>
        /// Gets and sets the property Name. Short name of the comparable app. Absent: the host
        /// of `url`, lowercased, without a leading `www.`; when two comparables get the same
        /// name, the later ones get ` (2)`, ` (3)`.
        /// </summary>
        [AWSProperty(Min = 1, Max = 128)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property OverageRate. For PAID_SUB with `includedUnits`: price per
        /// unit past the allowance, in USD. Absent: the plan stops at `includedUnits` (no overage).
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 0, Max = 1000000)]
        public double? OverageRate { get; set; }

        /// <summary>
        /// Checks to see if the OverageRate property is set.
        /// </summary>
        internal bool IsSetOverageRate() => this.OverageRate.HasValue;

        /// <summary>
        /// Gets and sets the property Price. Its price: per month for PAID_SUB, per use for PER_REQUEST,
        /// 0 for FREE_CAPPED and FREEMIUM, the one-time price for ONE_TIME. USD only: another
        /// currencyCode is rejected.
        /// </summary>
        [AWSProperty(Required = true)]
        public Price Price { get; set; }

        /// <summary>
        /// Checks to see if the Price property is set.
        /// </summary>
        internal bool IsSetPrice() => this.Price != null;

        /// <summary>
        /// Gets and sets the property Quality. How good it is compared with this app, where this
        /// app is 1.
        /// </summary>
        [AWSProperty(Min = 0, Max = 10)]
        public double? Quality { get; set; }

        /// <summary>
        /// Checks to see if the Quality property is set.
        /// </summary>
        internal bool IsSetQuality() => this.Quality.HasValue;

        /// <summary>
        /// Gets and sets the property Url. The public pricing page the price was read from.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 2048)]
        public string Url { get; set; }

        /// <summary>
        /// Checks to see if the Url property is set.
        /// </summary>
        internal bool IsSetUrl() => this.Url != null;
    }
}
