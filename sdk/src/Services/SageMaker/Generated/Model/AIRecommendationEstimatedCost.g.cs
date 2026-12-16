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

namespace Amazon.SageMaker.Model
{
    /// <summary>
    /// What a recommended deployment costs, and where its price comes from. Prices are the
    /// Amazon Web Services Price List's public on-demand prices when the job ran; <c>PriceSource</c>
    /// is the Price List query that returns the price. Only a Price List price is reported:
    /// when the Price List doesn't return the instance's price, the recommendation has no
    /// <c>EstimatedCost</c>. An estimate, not a bill.
    /// </summary>
    public partial class AIRecommendationEstimatedCost
    {
        /// <summary>
        /// Gets and sets the property CostPerMillionTokens. 
        /// <para>
        /// The cost of one million output tokens at the deployment's measured output token rate,
        /// at the load the recommendation was judged at.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 0)]
        public double? CostPerMillionTokens { get; set; }

        /// <summary>
        /// Checks to see if the CostPerMillionTokens property is set.
        /// </summary>
        internal bool IsSetCostPerMillionTokens() => this.CostPerMillionTokens.HasValue;

        /// <summary>
        /// Gets and sets the property Currency. 
        /// <para>
        ///  <c>HourlyPrice</c> and <c>CostPerMillionTokens</c> are in this currency.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public AIRecommendationCurrency Currency { get; set; }

        /// <summary>
        /// Checks to see if the Currency property is set.
        /// </summary>
        internal bool IsSetCurrency() => this.Currency != null;

        /// <summary>
        /// Gets and sets the property HourlyPrice. 
        /// <para>
        /// The price of the whole deployment per hour: the instance price times <c>InstanceCount</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 0)]
        public double? HourlyPrice { get; set; }

        /// <summary>
        /// Checks to see if the HourlyPrice property is set.
        /// </summary>
        internal bool IsSetHourlyPrice() => this.HourlyPrice.HasValue;

        /// <summary>
        /// Gets and sets the property PriceSource. 
        /// <para>
        /// The Amazon Web Services Price List query that returns the price used.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public AIRecommendationPriceSource PriceSource { get; set; }

        /// <summary>
        /// Checks to see if the PriceSource property is set.
        /// </summary>
        internal bool IsSetPriceSource() => this.PriceSource != null;
    }
}
