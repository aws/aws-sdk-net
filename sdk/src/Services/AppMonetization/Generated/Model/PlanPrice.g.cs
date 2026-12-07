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
    /// A price to evaluate for one recommended plan, or for one action's rate on the pay-as-you-go
    /// plan.
    /// </summary>
    public partial class PlanPrice
    {
        /// <summary>
        /// Gets and sets the property ActionName. With `pay_as_you_go` only: the action this
        /// rate is for, one of `actions[].name`; the other actions keep their recommended rates.
        /// Absent on `pay_as_you_go`: one rate for every charged action, accepted only when `pricingModel`
        /// is PER_USE.
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string ActionName { get; set; }

        /// <summary>
        /// Checks to see if the ActionName property is set.
        /// </summary>
        internal bool IsSetActionName() => this.ActionName != null;

        /// <summary>
        /// Gets and sets the property PlanCode. Plan code as returned in `plans`, for example
        /// `pro`. Each plan code appears once.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string PlanCode { get; set; }

        /// <summary>
        /// Checks to see if the PlanCode property is set.
        /// </summary>
        internal bool IsSetPlanCode() => this.PlanCode != null;

        /// <summary>
        /// Gets and sets the property Price. Price per billing cycle, or per use for `pay_as_you_go`
        /// (at least 0.01). A whole number of cents. USD only: another currencyCode is rejected.
        /// </summary>
        [AWSProperty(Required = true)]
        public Price Price { get; set; }

        /// <summary>
        /// Checks to see if the Price property is set.
        /// </summary>
        internal bool IsSetPrice() => this.Price != null;
    }
}
