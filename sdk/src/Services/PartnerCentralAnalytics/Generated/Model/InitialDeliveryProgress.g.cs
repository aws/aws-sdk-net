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

namespace Amazon.PartnerCentralAnalytics.Model
{
    /// <summary>
    /// Progress of the initial delivery, which is the first fill of the dataset's history.
    /// Present while deliveryState is INITIAL_DELIVERY. Delivery is complete when daysDelivered
    /// equals daysTotal.
    /// </summary>
    public partial class InitialDeliveryProgress
    {
        /// <summary>
        /// Gets and sets the property DaysDelivered. The number of days of history delivered
        /// to your bucket so far. Zero before the first day is delivered.
        /// </summary>
        [AWSProperty(Min = 0)]
        public int? DaysDelivered { get; set; }

        /// <summary>
        /// Checks to see if the DaysDelivered property is set.
        /// </summary>
        internal bool IsSetDaysDelivered() => this.DaysDelivered.HasValue;

        /// <summary>
        /// Gets and sets the property DaysTotal. The total number of days of history the initial
        /// delivery covers, from the dataset's first available date up to the most recent complete
        /// day.
        /// </summary>
        [AWSProperty(Min = 0)]
        public int? DaysTotal { get; set; }

        /// <summary>
        /// Checks to see if the DaysTotal property is set.
        /// </summary>
        internal bool IsSetDaysTotal() => this.DaysTotal.HasValue;
    }
}
