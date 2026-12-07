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
    /// One developer-computed charge.
    /// </summary>
    public partial class CustomCharge
    {
        /// <summary>
        /// Gets and sets the property Amount. The charge, as a decimal string in major currency
        /// units (for example, "12.50").
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 20)]
        public string Amount { get; set; }

        /// <summary>
        /// Checks to see if the Amount property is set.
        /// </summary>
        internal bool IsSetAmount() => this.Amount != null;

        /// <summary>
        /// Gets and sets the property ChargeId. Caller-chosen stable id for THIS charge. It is
        /// the idempotency and replace key: re-submitting the same chargeId within its assigned
        /// period upserts the charge in place. A chargeId is bound to the first period it is
        /// accepted into; re-submitting it after that period rolls over is refused (ConflictException)
        /// rather than billing it again, so it must be unique per charge for this user across
        /// all periods — use a UUID or your own invoice-line id (the caller does not know the
        /// billing period, so it cannot be encoded in the id).
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 128)]
        public string ChargeId { get; set; }

        /// <summary>
        /// Checks to see if the ChargeId property is set.
        /// </summary>
        internal bool IsSetChargeId() => this.ChargeId != null;

        /// <summary>
        /// Gets and sets the property Currency. The ISO 4217 currency of the amount. Only USD
        /// is supported; a non-USD value is rejected.
        /// </summary>
        [AWSProperty(Required = true)]
        public string Currency { get; set; }

        /// <summary>
        /// Checks to see if the Currency property is set.
        /// </summary>
        internal bool IsSetCurrency() => this.Currency != null;

        /// <summary>
        /// Gets and sets the property Description. Human-readable description, surfaced on the
        /// invoice line.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 512)]
        public string Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

        /// <summary>
        /// Gets and sets the property MetricId. Optional metric this charge derives from. Omitted
        /// for a charge not tied to a metric (a flat or custom fee).
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string MetricId { get; set; }

        /// <summary>
        /// Checks to see if the MetricId property is set.
        /// </summary>
        internal bool IsSetMetricId() => this.MetricId != null;

        /// <summary>
        /// Gets and sets the property TaxCode. Optional product tax code; defaults to the service
        /// default when omitted.
        /// </summary>
        [AWSProperty(Min = 13, Max = 13)]
        public string TaxCode { get; set; }

        /// <summary>
        /// Checks to see if the TaxCode property is set.
        /// </summary>
        internal bool IsSetTaxCode() => this.TaxCode != null;
    }
}
