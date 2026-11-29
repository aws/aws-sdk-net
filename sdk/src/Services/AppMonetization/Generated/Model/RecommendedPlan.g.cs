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
    /// One recommended plan.
    /// </summary>
    public partial class RecommendedPlan
    {
        /// <summary>
        /// Gets and sets the property BillingCycle. How often the plan bills, as in CreatePlan's
        /// `definition.billingCycle`.
        /// </summary>
        [AWSProperty(Required = true)]
        public BillingCycle BillingCycle { get; set; }

        /// <summary>
        /// Checks to see if the BillingCycle property is set.
        /// </summary>
        internal bool IsSetBillingCycle() => this.BillingCycle != null;

        /// <summary>
        /// Gets and sets the property DowngradePlanCodes. Plan codes a subscriber can downgrade
        /// to, cheapest first.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Max = 10)]
        public List<string> DowngradePlanCodes { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the DowngradePlanCodes property is set.
        /// </summary>
        internal bool IsSetDowngradePlanCodes() => this.DowngradePlanCodes != null && (this.DowngradePlanCodes.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property IncludedQuotas. Units included per action, with what happens
        /// past them.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Max = 10)]
        public List<RecommendedQuota> IncludedQuotas { get; set; } = AWSConfigs.InitializeCollections ? new List<RecommendedQuota>() : null;

        /// <summary>
        /// Checks to see if the IncludedQuotas property is set.
        /// </summary>
        internal bool IsSetIncludedQuotas() => this.IncludedQuotas != null && (this.IncludedQuotas.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Name. Plan name shown to buyers, for example `Pro` or `Annual`.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 128)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property PlanCode. This plan's key within the recommendation, for
        /// example `pro`. The request's `planOptions.planPrices`, and this plan's `upgradePlanCodes`
        /// and `downgradePlanCodes`, refer to plans by it. It is not a PlanId: CreatePlan assigns
        /// the PlanId when the plan is created.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string PlanCode { get; set; }

        /// <summary>
        /// Checks to see if the PlanCode property is set.
        /// </summary>
        internal bool IsSetPlanCode() => this.PlanCode != null;

        /// <summary>
        /// Gets and sets the property Price. Subscription price per billing cycle.
        /// </summary>
        [AWSProperty(Required = true)]
        public Price Price { get; set; }

        /// <summary>
        /// Checks to see if the Price property is set.
        /// </summary>
        internal bool IsSetPrice() => this.Price != null;

        /// <summary>
        /// Gets and sets the property UpgradePlanCodes. Plan codes a subscriber can upgrade to,
        /// cheapest first.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Max = 10)]
        public List<string> UpgradePlanCodes { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the UpgradePlanCodes property is set.
        /// </summary>
        internal bool IsSetUpgradePlanCodes() => this.UpgradePlanCodes != null && (this.UpgradePlanCodes.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
