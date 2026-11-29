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

namespace Amazon.CloudWatchOmni.Model
{
    /// <summary>
    /// The error budget of an SLO over its window so far.
    /// </summary>
    public partial class SloErrorBudget
    {
        /// <summary>
        /// Gets and sets the property Consumed. The budget spent in the window so far.
        /// </summary>
        public double? Consumed { get; set; }

        /// <summary>
        /// Checks to see if the Consumed property is set.
        /// </summary>
        internal bool IsSetConsumed() => this.Consumed.HasValue;

        /// <summary>
        /// Gets and sets the property Total. The budget allowed in the window so far.
        /// </summary>
        public double? Total { get; set; }

        /// <summary>
        /// Checks to see if the Total property is set.
        /// </summary>
        internal bool IsSetTotal() => this.Total.HasValue;

        /// <summary>
        /// Gets and sets the property Unit. Whether the budget is counted in events or in periods.
        /// </summary>
        [AWSProperty(Required = true)]
        public SloBudgetUnit Unit { get; set; }

        /// <summary>
        /// Checks to see if the Unit property is set.
        /// </summary>
        internal bool IsSetUnit() => this.Unit != null;
    }
}
