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

namespace Amazon.Startups.Model
{
    /// <summary>
    /// The successfully generated summary of credits for your account
    /// </summary>
    public partial class SpendSummaryCreditsResult
    {
        /// <summary>
        /// Gets and sets the property Balance. Total credit balance
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string Balance { get; set; }

        /// <summary>
        /// Checks to see if the Balance property is set.
        /// </summary>
        internal bool IsSetBalance() => this.Balance != null;

        /// <summary>
        /// Gets and sets the property EstimatedExhaustionDate. Projected exhaustion date based
        /// on current balance and forecasted costs
        /// </summary>
        [AWSProperty(Min = 10, Max = 10)]
        public string EstimatedExhaustionDate { get; set; }

        /// <summary>
        /// Checks to see if the EstimatedExhaustionDate property is set.
        /// </summary>
        internal bool IsSetEstimatedExhaustionDate() => this.EstimatedExhaustionDate != null;
    }
}
