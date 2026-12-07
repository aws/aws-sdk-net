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
    /// Replacement checkout drop-off rates, by pricing model: the share of buyers who start
    /// a checkout but don't finish. Each member replaces the service's benchmark for that
    /// pricing model.
    /// </summary>
    public partial class CheckoutDropOff
    {
        /// <summary>
        /// Gets and sets the property Flat. Share of buyers who start a checkout for a flat plan
        /// but don't finish. In [0, 1); 1 is rejected. Absent: the service's benchmark for that
        /// pricing model.
        /// </summary>
        [AWSProperty(Min = 0, Max = 1)]
        public double? Flat { get; set; }

        /// <summary>
        /// Checks to see if the Flat property is set.
        /// </summary>
        internal bool IsSetFlat() => this.Flat.HasValue;

        /// <summary>
        /// Gets and sets the property FreePlan. Share of buyers who start signing up for a Free
        /// plan but don't finish. In [0, 1); 1 is rejected. Absent: the service's benchmark for
        /// that pricing model.
        /// </summary>
        [AWSProperty(Min = 0, Max = 1)]
        public double? FreePlan { get; set; }

        /// <summary>
        /// Checks to see if the FreePlan property is set.
        /// </summary>
        internal bool IsSetFreePlan() => this.FreePlan.HasValue;

        /// <summary>
        /// Gets and sets the property PerUse. Share of buyers who start a checkout for per-use
        /// pricing but don't finish. In [0, 1); 1 is rejected. Absent: the service's benchmark
        /// for that pricing model.
        /// </summary>
        [AWSProperty(Min = 0, Max = 1)]
        public double? PerUse { get; set; }

        /// <summary>
        /// Checks to see if the PerUse property is set.
        /// </summary>
        internal bool IsSetPerUse() => this.PerUse.HasValue;

        /// <summary>
        /// Gets and sets the property Tiered. Share of buyers who start a checkout for a tiered
        /// plan but don't finish. In [0, 1); 1 is rejected. Absent: the service's benchmark for
        /// that pricing model.
        /// </summary>
        [AWSProperty(Min = 0, Max = 1)]
        public double? Tiered { get; set; }

        /// <summary>
        /// Checks to see if the Tiered property is set.
        /// </summary>
        internal bool IsSetTiered() => this.Tiered.HasValue;
    }
}
