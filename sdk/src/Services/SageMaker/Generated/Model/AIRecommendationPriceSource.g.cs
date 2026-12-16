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

namespace Amazon.SageMaker.Model
{
    /// <summary>
    /// Where a price comes from: an Amazon Web Services Price List query, as the <c>ServiceCode</c>
    /// and <c>Filters</c> of a Price List <c>GetProducts</c> request. Run that request and
    /// it returns one product, whose on-demand price is the instance price used. For a SageMaker
    /// AI real-time hosting instance the query is <c>ServiceCode</c> <c>AmazonSageMaker</c>
    /// with the filters <c>regionCode</c> (the job's Region), <c>productFamily</c> (<c>ML
    /// Instance</c>), component (<c>Hosting</c>) and <c>instanceName</c> (for example <c>ml.g6e.12xlarge</c>).
    /// A price from another service or component arrives as other filter values in the same
    /// shape.
    /// </summary>
    public partial class AIRecommendationPriceSource
    {
        /// <summary>
        /// Gets and sets the property Filters. 
        /// <para>
        /// The query's filters. Every filter must match for a product to be returned.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 10)]
        public List<AIRecommendationPriceFilter> Filters { get; set; } = AWSConfigs.InitializeCollections ? new List<AIRecommendationPriceFilter>() : null;

        /// <summary>
        /// Checks to see if the Filters property is set.
        /// </summary>
        internal bool IsSetFilters() => this.Filters != null && (this.Filters.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property ServiceCode. 
        /// <para>
        /// The Price List service code, for example <c>AmazonSageMaker</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 1024)]
        public string ServiceCode { get; set; }

        /// <summary>
        /// Checks to see if the ServiceCode property is set.
        /// </summary>
        internal bool IsSetServiceCode() => this.ServiceCode != null;
    }
}
