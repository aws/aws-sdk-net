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
    /// Container for the parameters to the GetDataSubscription operation. Returns the full
    /// details of a data subscription owned by the calling account, including its delivery
    /// status and how far delivery has progressed.
    /// </summary>
    public partial class GetDataSubscriptionRequest : AmazonPartnerCentralAnalyticsRequest
    {
        /// <summary>
        /// Gets and sets the property Catalog. The catalog the subscription belongs to.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 250)]
        public string Catalog { get; set; }

        /// <summary>
        /// Checks to see if the Catalog property is set.
        /// </summary>
        internal bool IsSetCatalog() => this.Catalog != null;

        /// <summary>
        /// Gets and sets the property DataSubscriptionIdentifier. The ARN of the data subscription.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 1023)]
        public string DataSubscriptionIdentifier { get; set; }

        /// <summary>
        /// Checks to see if the DataSubscriptionIdentifier property is set.
        /// </summary>
        internal bool IsSetDataSubscriptionIdentifier() => this.DataSubscriptionIdentifier != null;
    }
}
