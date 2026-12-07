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
    /// How a plan reacts to a failed recurring payment. Each member falls back to the service-wide
    /// default when absent.
    /// </summary>
    public partial class PaymentFailurePolicy
    {
        /// <summary>
        /// Gets and sets the property DowngradeToPlanId. Plan to move the subscriber to once
        /// the attempts are exhausted.
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string DowngradeToPlanId { get; set; }

        /// <summary>
        /// Checks to see if the DowngradeToPlanId property is set.
        /// </summary>
        internal bool IsSetDowngradeToPlanId() => this.DowngradeToPlanId != null;

        /// <summary>
        /// Gets and sets the property RetryAttempts. The total number of payment attempts for
        /// a failed recurring payment, including the first attempt, before the failure is final.
        /// For example, 3 means the first attempt and up to 2 retries.
        /// </summary>
        [AWSProperty(Min = 1)]
        public int? RetryAttempts { get; set; }

        /// <summary>
        /// Checks to see if the RetryAttempts property is set.
        /// </summary>
        internal bool IsSetRetryAttempts() => this.RetryAttempts.HasValue;

        /// <summary>
        /// Gets and sets the property RetryWindowDays. The number of days over which to retry
        /// a failed recurring payment.
        /// </summary>
        [AWSProperty(Min = 0)]
        public int? RetryWindowDays { get; set; }

        /// <summary>
        /// Checks to see if the RetryWindowDays property is set.
        /// </summary>
        internal bool IsSetRetryWindowDays() => this.RetryWindowDays.HasValue;
    }
}
