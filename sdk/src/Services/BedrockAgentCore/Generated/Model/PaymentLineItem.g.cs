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

namespace Amazon.BedrockAgentCore.Model
{
    /// <summary>
    /// A line item in a payment intent
    /// </summary>
    public partial class PaymentLineItem
    {
        /// <summary>
        /// Gets and sets the property Amount. The unit price of one item. The line total is `amount`
        /// × `quantity`.
        /// </summary>
        [AWSProperty(Required = true)]
        public PaymentIntentAmount Amount { get; set; }

        /// <summary>
        /// Checks to see if the Amount property is set.
        /// </summary>
        internal bool IsSetAmount() => this.Amount != null;

        /// <summary>
        /// Gets and sets the property Quantity. The quantity of this line item. Defaults to 1
        /// if not specified.
        /// </summary>
        [AWSProperty(Required = true, Min = 1)]
        public int? Quantity { get; set; }

        /// <summary>
        /// Checks to see if the Quantity property is set.
        /// </summary>
        internal bool IsSetQuantity() => this.Quantity.HasValue;

        /// <summary>
        /// Gets and sets the property Sku. The SKU identifier for this line item.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 256)]
        public string Sku { get; set; }

        /// <summary>
        /// Checks to see if the Sku property is set.
        /// </summary>
        internal bool IsSetSku() => this.Sku != null;
    }
}
