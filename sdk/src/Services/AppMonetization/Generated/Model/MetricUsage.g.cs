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
    /// A single metric's raw usage over the window.
    /// </summary>
    public partial class MetricUsage
    {
        /// <summary>
        /// Gets and sets the property MetricId. The metric this usage is for.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string MetricId { get; set; }

        /// <summary>
        /// Checks to see if the MetricId property is set.
        /// </summary>
        internal bool IsSetMetricId() => this.MetricId != null;

        /// <summary>
        /// Gets and sets the property Quantity. The metric's usage over the window, as a plain
        /// decimal string (for example, "1500" or "12.5"). For a SUM or COUNT metric this is
        /// the total; for a MAX metric it is the largest value recorded. Within a fixed window
        /// the value can only grow, as late-arriving events are counted.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 22)]
        public string Quantity { get; set; }

        /// <summary>
        /// Checks to see if the Quantity property is set.
        /// </summary>
        internal bool IsSetQuantity() => this.Quantity != null;
    }
}
