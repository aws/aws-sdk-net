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
    /// A revenue breakdown for a single value of the groupBy dimension.
    /// </summary>
    public partial class RevenueGroup
    {
        /// <summary>
        /// Gets and sets the property Key. The value of the groupBy dimension for this row.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 256)]
        public string Key { get; set; }

        /// <summary>
        /// Checks to see if the Key property is set.
        /// </summary>
        internal bool IsSetKey() => this.Key != null;

        /// <summary>
        /// Gets and sets the property SubscriptionRevenue. The subscription revenue for this
        /// group.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 32)]
        public string SubscriptionRevenue { get; set; }

        /// <summary>
        /// Checks to see if the SubscriptionRevenue property is set.
        /// </summary>
        internal bool IsSetSubscriptionRevenue() => this.SubscriptionRevenue != null;

        /// <summary>
        /// Gets and sets the property TotalRevenue. The total revenue for this group.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 32)]
        public string TotalRevenue { get; set; }

        /// <summary>
        /// Checks to see if the TotalRevenue property is set.
        /// </summary>
        internal bool IsSetTotalRevenue() => this.TotalRevenue != null;

        /// <summary>
        /// Gets and sets the property UsageRevenue. The usage-based revenue for this group.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 32)]
        public string UsageRevenue { get; set; }

        /// <summary>
        /// Checks to see if the UsageRevenue property is set.
        /// </summary>
        internal bool IsSetUsageRevenue() => this.UsageRevenue != null;

        /// <summary>
        /// Gets and sets the property Users. The number of users attributed to this group.
        /// </summary>
        [AWSProperty(Min = 0)]
        public int? Users { get; set; }

        /// <summary>
        /// Checks to see if the Users property is set.
        /// </summary>
        internal bool IsSetUsers() => this.Users.HasValue;
    }
}
