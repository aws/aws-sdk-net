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
    /// A scheduled change that has not taken effect yet.
    /// </summary>
    public partial class PendingChange
    {
        /// <summary>
        /// Gets and sets the property EffectiveAt. The time when the pending change takes effect,
        /// at the end of the current billing period.
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? EffectiveAt { get; set; }

        /// <summary>
        /// Checks to see if the EffectiveAt property is set.
        /// </summary>
        internal bool IsSetEffectiveAt() => this.EffectiveAt.HasValue;

        /// <summary>
        /// Gets and sets the property PlanId. The plan the subscription moves to. Absent for
        /// a cancellation.
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string PlanId { get; set; }

        /// <summary>
        /// Checks to see if the PlanId property is set.
        /// </summary>
        internal bool IsSetPlanId() => this.PlanId != null;

        /// <summary>
        /// Gets and sets the property PlanName. Display name of planId's plan, when known.
        /// </summary>
        [AWSProperty(Min = 1, Max = 128)]
        public string PlanName { get; set; }

        /// <summary>
        /// Checks to see if the PlanName property is set.
        /// </summary>
        internal bool IsSetPlanName() => this.PlanName != null;
    }
}
