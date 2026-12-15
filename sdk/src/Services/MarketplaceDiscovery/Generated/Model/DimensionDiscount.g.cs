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

namespace Amazon.MarketplaceDiscovery.Model
{
    /// <summary>
    /// The discount for one dimension.
    /// </summary>
    public partial class DimensionDiscount
    {
        /// <summary>
        /// Gets and sets the property DimensionKey. 
        /// <para>
        /// The key of the dimension that the discount applies to.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 4096)]
        public string DimensionKey { get; set; }

        /// <summary>
        /// Checks to see if the DimensionKey property is set.
        /// </summary>
        internal bool IsSetDimensionKey() => this.DimensionKey != null;

        /// <summary>
        /// Gets and sets the property DiscountPercentage. 
        /// <para>
        /// The discount percentage, from <c>0.00</c> to <c>100.00</c>, with up to two decimal
        /// places.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 4096)]
        public string DiscountPercentage { get; set; }

        /// <summary>
        /// Checks to see if the DiscountPercentage property is set.
        /// </summary>
        internal bool IsSetDiscountPercentage() => this.DiscountPercentage != null;

        /// <summary>
        /// Gets and sets the property DisplayName. 
        /// <para>
        /// The human-readable name of the dimension.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 1024)]
        public string DisplayName { get; set; }

        /// <summary>
        /// Checks to see if the DisplayName property is set.
        /// </summary>
        internal bool IsSetDisplayName() => this.DisplayName != null;
    }
}
