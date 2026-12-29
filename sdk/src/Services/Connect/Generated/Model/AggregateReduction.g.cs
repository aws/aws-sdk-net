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

namespace Amazon.Connect.Model
{
    /// <summary>
    /// A cardinality reduction that reduces the related rows to a single row of named aggregate
    /// values.
    /// </summary>
    public partial class AggregateReduction
    {
        /// <summary>
        /// Gets and sets the property Aggregates. 
        /// <para>
        /// The aggregates computed over the related rows. Beyond <c>$EXISTS</c>, the metric can
        /// read only the aliases defined here from the related event source. Each <c>Alias</c>
        /// must be unique within the list.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 5)]
        public List<EventAggregate> Aggregates { get; set; } = AWSConfigs.InitializeCollections ? new List<EventAggregate>() : null;

        /// <summary>
        /// Checks to see if the Aggregates property is set.
        /// </summary>
        internal bool IsSetAggregates() => this.Aggregates != null && (this.Aggregates.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
