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
    /// How the recommended price relates to cost to serve.
    /// </summary>
    public partial class CostOutcome
    {
        /// <summary>
        /// Gets and sets the property BreakEven. Cost to serve one payer at the expected number
        /// of payers, at one tenth and at ten times.
        /// </summary>
        [AWSProperty(Sensitive = true)]
        public BreakEvenRange BreakEven { get; set; }

        /// <summary>
        /// Checks to see if the BreakEven property is set.
        /// </summary>
        internal bool IsSetBreakEven() => this.BreakEven != null;

        /// <summary>
        /// Gets and sets the property CoverPrices. The price that covers cost to serve at each
        /// margin above 0 in the request's `costs.margins`. Reference only.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true, Max = 5)]
        public List<CostCover> CoverPrices { get; set; } = AWSConfigs.InitializeCollections ? new List<CostCover>() : null;

        /// <summary>
        /// Checks to see if the CoverPrices property is set.
        /// </summary>
        internal bool IsSetCoverPrices() => this.CoverPrices != null && (this.CoverPrices.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property CoverStatus. Whether the recommended price covers cost
        /// to serve as modeled, was raised to cover it, or could not cover it at any price.
        /// </summary>
        [AWSProperty(Required = true)]
        public CostCoverStatus CoverStatus { get; set; }

        /// <summary>
        /// Checks to see if the CoverStatus property is set.
        /// </summary>
        internal bool IsSetCoverStatus() => this.CoverStatus != null;

        /// <summary>
        /// Gets and sets the property ImpliedMargin. Share of revenue left after cost to serve
        /// at the recommended price and expected scale, to 2 decimal places.
        /// </summary>
        public double? ImpliedMargin { get; set; }

        /// <summary>
        /// Checks to see if the ImpliedMargin property is set.
        /// </summary>
        internal bool IsSetImpliedMargin() => this.ImpliedMargin.HasValue;

        /// <summary>
        /// Gets and sets the property Status. Whether the costs behind `verdict` and `costs.breakEven`
        /// are complete.
        /// </summary>
        [AWSProperty(Required = true)]
        public PlanRecommendationCostStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;
    }
}
