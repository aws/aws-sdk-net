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
    /// Included units of one action in a plan.
    /// </summary>
    public partial class RecommendedQuota
    {
        /// <summary>
        /// Gets and sets the property ActionName.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string ActionName { get; set; }

        /// <summary>
        /// Checks to see if the ActionName property is set.
        /// </summary>
        internal bool IsSetActionName() => this.ActionName != null;

        /// <summary>
        /// Gets and sets the property IncludedQuantity. The number of units included.
        /// </summary>
        [AWSProperty(Required = true, Min = 0)]
        public long? IncludedQuantity { get; set; }

        /// <summary>
        /// Checks to see if the IncludedQuantity property is set.
        /// </summary>
        internal bool IsSetIncludedQuantity() => this.IncludedQuantity.HasValue;

        /// <summary>
        /// Gets and sets the property OveragePolicy. What happens to usage past the included
        /// units.
        /// </summary>
        [AWSProperty(Required = true)]
        public OveragePolicy OveragePolicy { get; set; }

        /// <summary>
        /// Checks to see if the OveragePolicy property is set.
        /// </summary>
        internal bool IsSetOveragePolicy() => this.OveragePolicy != null;

        /// <summary>
        /// Gets and sets the property OveragePrice. Price per unit past the included quantity.
        /// With APPLY_FIXED_OVERAGE only. Overage is not capped.
        /// </summary>
        public Price OveragePrice { get; set; }

        /// <summary>
        /// Checks to see if the OveragePrice property is set.
        /// </summary>
        internal bool IsSetOveragePrice() => this.OveragePrice != null;
    }
}
