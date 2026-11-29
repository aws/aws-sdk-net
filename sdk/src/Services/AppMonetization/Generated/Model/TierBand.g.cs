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
    /// One band of a tiered price or overage schedule: a unit range and the per-unit price
    /// that applies within it.
    /// </summary>
    public partial class TierBand
    {
        /// <summary>
        /// Gets and sets the property FirstUnit. The first unit covered by this band.
        /// </summary>
        [AWSProperty(Required = true, Min = 1)]
        public long? FirstUnit { get; set; }

        /// <summary>
        /// Checks to see if the FirstUnit property is set.
        /// </summary>
        internal bool IsSetFirstUnit() => this.FirstUnit.HasValue;

        /// <summary>
        /// Gets and sets the property LastUnit. The last unit covered by this band. Absent on
        /// the final, unbounded band.
        /// </summary>
        [AWSProperty(Min = 1)]
        public long? LastUnit { get; set; }

        /// <summary>
        /// Checks to see if the LastUnit property is set.
        /// </summary>
        internal bool IsSetLastUnit() => this.LastUnit.HasValue;

        /// <summary>
        /// Gets and sets the property UnitPrice. The per-unit price charged within this band.
        /// </summary>
        [AWSProperty(Required = true)]
        public Price UnitPrice { get; set; }

        /// <summary>
        /// Checks to see if the UnitPrice property is set.
        /// </summary>
        internal bool IsSetUnitPrice() => this.UnitPrice != null;
    }
}
