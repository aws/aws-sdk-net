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

namespace Amazon.MarketplaceAgreement.Model
{
    /// <summary>
    /// Estimated cost of the agreement.
    /// </summary>
    public partial class EstimatedCharges
    {
        /// <summary>
        /// Gets and sets the property AgreementValue. 
        /// <para>
        /// The total known pre-tax amount the customer has to pay across the lifecycle of the
        /// agreement.
        /// </para>
        ///  <note> 
        /// <para>
        /// This is the sum of the upfront and scheduled charges across the agreement's revisions,
        /// such as those under <c>ConfigurableUpfrontPricingTerm</c>, <c>FixedUpfrontPricingTerm</c>,
        /// and <c>PaymentScheduleTerm</c>. If the accepted terms contain <c>VariablePaymentTerm</c>,
        /// this sum also includes that term's <c>maxTotalChargeAmount</c>, which is the maximum
        /// possible charge via payment requests, not an actual scheduled or upfront charge.
        /// </para>
        ///  
        /// <para>
        /// If the accepted terms contain <c>CommitmentTerm</c>, the agreement value is the greater
        /// of that sum and the commitment's <c>totalAmount</c>.
        /// </para>
        ///  
        /// <para>
        /// The agreement value doesn't include charges under <c>UsageBasedPricingTerm</c> or
        /// <c>RecurringPaymentTerm</c>, because their value isn't specified upfront.
        /// </para>
        ///  </note>
        /// </summary>
        [AWSProperty(Min = 1, Max = 4096)]
        public string AgreementValue { get; set; }

        /// <summary>
        /// Checks to see if the AgreementValue property is set.
        /// </summary>
        internal bool IsSetAgreementValue() => this.AgreementValue != null;

        /// <summary>
        /// Gets and sets the property CurrencyCode. 
        /// <para>
        /// Defines the currency code for the charge.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 3, Max = 3)]
        public string CurrencyCode { get; set; }

        /// <summary>
        /// Checks to see if the CurrencyCode property is set.
        /// </summary>
        internal bool IsSetCurrencyCode() => this.CurrencyCode != null;
    }
}
