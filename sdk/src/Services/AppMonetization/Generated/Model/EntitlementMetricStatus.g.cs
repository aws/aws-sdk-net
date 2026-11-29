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
    /// The quota status of a single metric for the period.
    /// </summary>
    public partial class EntitlementMetricStatus
    {
        /// <summary>
        /// Gets and sets the property IncludedQuantity. The quantity included for the period,
        /// prorated after a mid-period plan change. Only metrics with a limit are listed.
        /// </summary>
        [AWSProperty(Required = true)]
        public long? IncludedQuantity { get; set; }

        /// <summary>
        /// Checks to see if the IncludedQuantity property is set.
        /// </summary>
        internal bool IsSetIncludedQuantity() => this.IncludedQuantity.HasValue;

        /// <summary>
        /// Gets and sets the property MetricId. The ID of the metric.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string MetricId { get; set; }

        /// <summary>
        /// Checks to see if the MetricId property is set.
        /// </summary>
        internal bool IsSetMetricId() => this.MetricId != null;

        /// <summary>
        /// Gets and sets the property RemainingQuantity. max(0, includedQuantity - usedQuantity).
        /// </summary>
        [AWSProperty(Required = true)]
        public long? RemainingQuantity { get; set; }

        /// <summary>
        /// Checks to see if the RemainingQuantity property is set.
        /// </summary>
        internal bool IsSetRemainingQuantity() => this.RemainingQuantity.HasValue;

        /// <summary>
        /// Gets and sets the property UsedQuantity. The quantity of the metric already used in
        /// the current period.
        /// </summary>
        [AWSProperty(Required = true)]
        public long? UsedQuantity { get; set; }

        /// <summary>
        /// Checks to see if the UsedQuantity property is set.
        /// </summary>
        internal bool IsSetUsedQuantity() => this.UsedQuantity.HasValue;
    }
}
