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
    /// Cost to serve one payer at one modeled scale.
    /// </summary>
    public partial class BreakEvenPoint
    {
        /// <summary>
        /// Gets and sets the property CostPerPayer. Monthly cost to serve one payer, including
        /// the payer's share of fixed cost and free users. Up to 4 decimal places.
        /// </summary>
        [AWSProperty(Required = true)]
        public Price CostPerPayer { get; set; }

        /// <summary>
        /// Checks to see if the CostPerPayer property is set.
        /// </summary>
        internal bool IsSetCostPerPayer() => this.CostPerPayer != null;

        /// <summary>
        /// Gets and sets the property Payers. Modeled number of payers, as a whole number.
        /// </summary>
        [AWSProperty(Required = true, Min = 0)]
        public double? Payers { get; set; }

        /// <summary>
        /// Checks to see if the Payers property is set.
        /// </summary>
        internal bool IsSetPayers() => this.Payers.HasValue;
    }
}
