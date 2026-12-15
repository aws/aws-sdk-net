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
    /// The parts of a payment intent's total that aren't line items. Each amount is optional,
    /// must be zero or more, and must be in the same currency as <c>totalAmount</c>.
    /// </summary>
    public partial class PaymentIntentAmountBreakdown
    {
        /// <summary>
        /// Gets and sets the property Discount. 
        /// <para>
        /// The discount applied to the order, as a positive amount that is subtracted from the
        /// total.
        /// </para>
        /// </summary>
        public PaymentIntentAmount Discount { get; set; }

        /// <summary>
        /// Checks to see if the Discount property is set.
        /// </summary>
        internal bool IsSetDiscount() => this.Discount != null;

        /// <summary>
        /// Gets and sets the property Shipping. 
        /// <para>
        /// The shipping charge for the order.
        /// </para>
        /// </summary>
        public PaymentIntentAmount Shipping { get; set; }

        /// <summary>
        /// Checks to see if the Shipping property is set.
        /// </summary>
        internal bool IsSetShipping() => this.Shipping != null;

        /// <summary>
        /// Gets and sets the property Tax. 
        /// <para>
        /// The tax charged on the order.
        /// </para>
        /// </summary>
        public PaymentIntentAmount Tax { get; set; }

        /// <summary>
        /// Checks to see if the Tax property is set.
        /// </summary>
        internal bool IsSetTax() => this.Tax != null;
    }
}
