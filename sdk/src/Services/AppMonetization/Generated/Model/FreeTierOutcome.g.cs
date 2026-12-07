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
    /// The Free plan's modeled outcome. Absent when `plans` has no Free plan and no free
    /// trial is suggested, for example when the request's `planOptions.freeTierInclusion`
    /// is EXCLUDE, or is absent for ENTERPRISE with no `planOptions.pricingModelPreference`,
    /// or absent with a `pricingModelPreference` other than TIERED. One case is NOT_INCLUDED
    /// instead of absent: a per-use model the service chose, with no `pricingModelPreference`,
    /// for a segment whose default considers a Free plan (`statusSource` SEGMENT_DEFAULT).
    /// `planOptions.freeTierInclusion` INCLUDE never gives a per-use model: with no preference
    /// it limits the choice to TIERED, and with a PER_USE or PER_USE_SPLIT preference it
    /// is rejected.
    /// </summary>
    public partial class FreeTierOutcome
    {
        /// <summary>
        /// Gets and sets the property Conversion. Modeled share of free users who convert to
        /// the paid plan. Not returned.
        /// </summary>
        [AWSProperty(Min = 0, Max = 1)]
        public double? Conversion { get; set; }

        /// <summary>
        /// Checks to see if the Conversion property is set.
        /// </summary>
        internal bool IsSetConversion() => this.Conversion.HasValue;

        /// <summary>
        /// Gets and sets the property FreeUsers. Modeled number of free users, as a whole number.
        /// INCLUDED, or NOT_INCLUDED with what a Free plan would cost.
        /// </summary>
        [AWSProperty(Min = 0)]
        public double? FreeUsers { get; set; }

        /// <summary>
        /// Checks to see if the FreeUsers property is set.
        /// </summary>
        internal bool IsSetFreeUsers() => this.FreeUsers.HasValue;

        /// <summary>
        /// Gets and sets the property MonthlyCost. Monthly cost of serving the free users: for
        /// INCLUDED, the Free plan's cost; for TRIAL_SUGGESTED and NOT_INCLUDED, what a Free
        /// plan at the default quota would cost. Up to 4 decimal places.
        /// </summary>
        public Price MonthlyCost { get; set; }

        /// <summary>
        /// Checks to see if the MonthlyCost property is set.
        /// </summary>
        internal bool IsSetMonthlyCost() => this.MonthlyCost != null;

        /// <summary>
        /// Gets and sets the property Status. Whether a Free plan is included, or what is suggested
        /// instead.
        /// </summary>
        [AWSProperty(Required = true)]
        public FreeTierStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property StatusSource. Whether `status` follows the request's `planOptions.freeTierInclusion`
        /// or the segment's default.
        /// </summary>
        public FreeTierStatusSource StatusSource { get; set; }

        /// <summary>
        /// Checks to see if the StatusSource property is set.
        /// </summary>
        internal bool IsSetStatusSource() => this.StatusSource != null;

        /// <summary>
        /// Gets and sets the property TrialDays. Length of the suggested free trial. TRIAL_SUGGESTED
        /// only.
        /// </summary>
        [AWSProperty(Min = 1, Max = 365)]
        public int? TrialDays { get; set; }

        /// <summary>
        /// Checks to see if the TrialDays property is set.
        /// </summary>
        internal bool IsSetTrialDays() => this.TrialDays.HasValue;
    }
}
