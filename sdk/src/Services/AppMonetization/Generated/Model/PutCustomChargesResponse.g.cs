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
    /// This is the response object from the PutCustomCharges operation.
    /// </summary>
    public partial class PutCustomChargesResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property BillingPeriodEndAt. End of the assigned billing period.
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? BillingPeriodEndAt { get; set; }

        /// <summary>
        /// Checks to see if the BillingPeriodEndAt property is set.
        /// </summary>
        internal bool IsSetBillingPeriodEndAt() => this.BillingPeriodEndAt.HasValue;

        /// <summary>
        /// Gets and sets the property BillingPeriodStartAt. The billing period the service assigned
        /// these charges to, resolved from the user's current subscription. The caller supplies
        /// no window; this reports where the charges landed.
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? BillingPeriodStartAt { get; set; }

        /// <summary>
        /// Checks to see if the BillingPeriodStartAt property is set.
        /// </summary>
        internal bool IsSetBillingPeriodStartAt() => this.BillingPeriodStartAt.HasValue;
    }
}
