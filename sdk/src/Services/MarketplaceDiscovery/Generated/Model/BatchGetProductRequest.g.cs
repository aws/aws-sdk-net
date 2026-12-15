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

namespace Amazon.MarketplaceDiscovery.Model
{
    /// <summary>
    /// Container for the parameters to the BatchGetProduct operation. Retrieves multiple
    /// products in one call. The operation returns partial results: the products that were
    /// found are in <c>products</c>, and failures for individual product IDs are in <c>errors</c>.
    /// An empty <c>errors</c> list means that every requested product was returned.
    /// </summary>
    public partial class BatchGetProductRequest : AmazonMarketplaceDiscoveryRequest
    {
        /// <summary>
        /// Gets and sets the property Requests. 
        /// <para>
        /// The products to retrieve. Each entry contains a product ID and its own locale. Product
        /// IDs must be unique within a request.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 25)]
        public List<BatchGetProductRequestEntry> Requests { get; set; } = AWSConfigs.InitializeCollections ? new List<BatchGetProductRequestEntry>() : null;

        /// <summary>
        /// Checks to see if the Requests property is set.
        /// </summary>
        internal bool IsSetRequests() => this.Requests != null && (this.Requests.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
