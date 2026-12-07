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
    /// A single line in a one-time purchase cart: the one-time price to buy and how many
    /// units.
    /// </summary>
    public partial class CheckoutItem
    {
        /// <summary>
        /// Gets and sets the property OneTimePriceId. The id of the one-time price to buy.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string OneTimePriceId { get; set; }

        /// <summary>
        /// Checks to see if the OneTimePriceId property is set.
        /// </summary>
        internal bool IsSetOneTimePriceId() => this.OneTimePriceId != null;

        /// <summary>
        /// Gets and sets the property Quantity. The number of units of the one-time price to
        /// buy.
        /// </summary>
        [AWSProperty(Min = 1, Max = 40)]
        public int? Quantity { get; set; }

        /// <summary>
        /// Checks to see if the Quantity property is set.
        /// </summary>
        internal bool IsSetQuantity() => this.Quantity.HasValue;
    }
}
