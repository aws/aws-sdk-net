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
    /// How one metric is priced on a plan: exactly one of a flat grant or a tiered-priced
    /// grant. Both arms carry the free allowance (`includedQuantity`) with the same meaning.
    /// </summary>
    public partial class AppQuotaConfig
    {
        /// <summary>
        /// Gets and sets the property Flat. A flat grant: free allowance plus an optional overage
        /// policy.
        /// </summary>
        public AppQuota Flat { get; set; }

        /// <summary>
        /// Checks to see if the Flat property is set.
        /// </summary>
        internal bool IsSetFlat() => this.Flat != null;

        /// <summary>
        /// Gets and sets the property Tiered. A tiered-priced grant: free allowance plus a tier-ladder
        /// price schedule.
        /// </summary>
        public AppTieredQuota Tiered { get; set; }

        /// <summary>
        /// Checks to see if the Tiered property is set.
        /// </summary>
        internal bool IsSetTiered() => this.Tiered != null;
    }
}
