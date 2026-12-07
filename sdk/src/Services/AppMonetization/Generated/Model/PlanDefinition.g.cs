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
    /// What a plan sells: its price, billing cycle and included usage. A plan has no spend
    /// limit: overage past the included usage is billed without a cap.
    /// </summary>
    public partial class PlanDefinition
    {
        /// <summary>
        /// Gets and sets the property BillingCycle. How often the plan bills.
        /// </summary>
        [AWSProperty(Required = true)]
        public BillingCycle BillingCycle { get; set; }

        /// <summary>
        /// Checks to see if the BillingCycle property is set.
        /// </summary>
        internal bool IsSetBillingCycle() => this.BillingCycle != null;

        /// <summary>
        /// Gets and sets the property Description. A human-readable description of the plan.
        /// </summary>
        [AWSProperty(Max = 1024)]
        public string Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

        /// <summary>
        /// Gets and sets the property IncludedQuotas. The usage quotas included with the plan,
        /// keyed by metric ID. Each entry prices one metric with either a flat grant or a tiered-priced
        /// grant.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 100)]
        public Dictionary<string, AppQuotaConfig> IncludedQuotas { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, AppQuotaConfig>() : null;

        /// <summary>
        /// Checks to see if the IncludedQuotas property is set.
        /// </summary>
        internal bool IsSetIncludedQuotas() => this.IncludedQuotas != null && (this.IncludedQuotas.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Name. A human-readable display name for the plan.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 256)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property PaymentFailurePolicy. How the plan handles a failed recurring
        /// payment.
        /// </summary>
        public PaymentFailurePolicy PaymentFailurePolicy { get; set; }

        /// <summary>
        /// Checks to see if the PaymentFailurePolicy property is set.
        /// </summary>
        internal bool IsSetPaymentFailurePolicy() => this.PaymentFailurePolicy != null;

        /// <summary>
        /// Gets and sets the property SubscriptionPrice. The recurring subscription price charged
        /// each billing cycle.
        /// </summary>
        [AWSProperty(Required = true)]
        public Price SubscriptionPrice { get; set; }

        /// <summary>
        /// Checks to see if the SubscriptionPrice property is set.
        /// </summary>
        internal bool IsSetSubscriptionPrice() => this.SubscriptionPrice != null;

        /// <summary>
        /// Gets and sets the property TaxCode. The product tax code for the plan's price. See
        /// ProductTaxCode.
        /// </summary>
        [AWSProperty(Min = 13, Max = 13)]
        public string TaxCode { get; set; }

        /// <summary>
        /// Checks to see if the TaxCode property is set.
        /// </summary>
        internal bool IsSetTaxCode() => this.TaxCode != null;
    }
}
