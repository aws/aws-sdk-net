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
    /// This is the response object from the ListDataSubscriptions operation.
    /// </summary>
    public partial class ListDataSubscriptionsResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property DataSubscriptions. The data subscriptions owned by the
        /// caller, as summaries. Empty when the caller has no subscriptions. Call GetDataSubscription
        /// for the full detail of an entry.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Max = 100)]
        public List<DataSubscriptionSummary> DataSubscriptions { get; set; } = AWSConfigs.InitializeCollections ? new List<DataSubscriptionSummary>() : null;

        /// <summary>
        /// Checks to see if the DataSubscriptions property is set.
        /// </summary>
        internal bool IsSetDataSubscriptions() => this.DataSubscriptions != null && (this.DataSubscriptions.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property NextToken. Opaque pagination token to fetch the next page.
        /// Absent when no more results exist.
        /// </summary>
        [AWSProperty(Min = 1, Max = 2048)]
        public string NextToken { get; set; }

        /// <summary>
        /// Checks to see if the NextToken property is set.
        /// </summary>
        internal bool IsSetNextToken() => this.NextToken != null;
    }
}
