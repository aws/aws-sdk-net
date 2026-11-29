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
    /// This is the response object from the CancelSubscription operation.
    /// </summary>
    public partial class CancelSubscriptionResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property CancellationEffectiveAt. The time when the cancellation
        /// takes effect, at the end of the current billing period. The subscription remains active
        /// until this time.
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? CancellationEffectiveAt { get; set; }

        /// <summary>
        /// Checks to see if the CancellationEffectiveAt property is set.
        /// </summary>
        internal bool IsSetCancellationEffectiveAt() => this.CancellationEffectiveAt.HasValue;

        /// <summary>
        /// Gets and sets the property Subscription. The subscription as it stands after the cancellation
        /// is scheduled.
        /// </summary>
        [AWSProperty(Required = true)]
        public Subscription Subscription { get; set; }

        /// <summary>
        /// Checks to see if the Subscription property is set.
        /// </summary>
        internal bool IsSetSubscription() => this.Subscription != null;
    }
}
