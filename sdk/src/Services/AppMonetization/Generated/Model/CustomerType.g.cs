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
    /// One type of customer. Usage and value per use are relative to an ordinary user of
    /// the app, and independent of each other: a heavy user can be worth less per use.
    /// </summary>
    public partial class CustomerType
    {
        /// <summary>
        /// Gets and sets the property FeatureWeights. How much each characteristic in `features`
        /// matters to this type, when it differs from the shared `features.weights`. Absent:
        /// `features.weights` (equal weights when that is absent too). Used only when a comparable
        /// or an outside option in `alternatives` is scored by `features`; sent otherwise, it
        /// is rejected.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 6)]
        public Dictionary<string, double> FeatureWeights { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, double>() : null;

        /// <summary>
        /// Checks to see if the FeatureWeights property is set.
        /// </summary>
        internal bool IsSetFeatureWeights() => this.FeatureWeights != null && (this.FeatureWeights.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Name. Short name of the customer type, for example `solo
        /// devs`.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property Share. Share of users of this type. Shares are relative:
        /// they are scaled to sum to 100.
        /// </summary>
        [AWSProperty(Required = true, Max = 100)]
        public double? Share { get; set; }

        /// <summary>
        /// Checks to see if the Share property is set.
        /// </summary>
        internal bool IsSetShare() => this.Share.HasValue;

        /// <summary>
        /// Gets and sets the property UsageMultiplier. Uses per month as a multiple of each action's
        /// `typicalMonthlyUsage` (2 = twice as many).
        /// </summary>
        [AWSProperty(Required = true, Max = 1000)]
        public double? UsageMultiplier { get; set; }

        /// <summary>
        /// Checks to see if the UsageMultiplier property is set.
        /// </summary>
        internal bool IsSetUsageMultiplier() => this.UsageMultiplier.HasValue;

        /// <summary>
        /// Gets and sets the property UsageSpread. How similar customers of this type are in
        /// how much they use the app. Absent: the segment's default.
        /// </summary>
        public UsageSpread UsageSpread { get; set; }

        /// <summary>
        /// Checks to see if the UsageSpread property is set.
        /// </summary>
        internal bool IsSetUsageSpread() => this.UsageSpread != null;

        /// <summary>
        /// Gets and sets the property ValuePerUseMultiplier. Value of one use as a multiple of
        /// an ordinary user's (0.5 = half, 2 = twice).
        /// </summary>
        [AWSProperty(Required = true, Max = 1000)]
        public double? ValuePerUseMultiplier { get; set; }

        /// <summary>
        /// Checks to see if the ValuePerUseMultiplier property is set.
        /// </summary>
        internal bool IsSetValuePerUseMultiplier() => this.ValuePerUseMultiplier.HasValue;
    }
}
