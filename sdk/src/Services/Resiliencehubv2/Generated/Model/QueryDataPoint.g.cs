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

namespace Amazon.Resiliencehubv2.Model
{
    /// <summary>
    /// A data point in a dependency query range.
    /// </summary>
    public partial class QueryDataPoint
    {
        /// <summary>
        /// Gets and sets the property AttributedResourceCount. 
        /// <para>
        /// The number of distinct resources that the dependency's DNS queries are attributed
        /// to in the data point's period. For an hourly data point, the count is exact. For a
        /// daily data point, a count above 25 can be a lower bound.
        /// </para>
        /// </summary>
        public int? AttributedResourceCount { get; set; }

        /// <summary>
        /// Checks to see if the AttributedResourceCount property is set.
        /// </summary>
        internal bool IsSetAttributedResourceCount() => this.AttributedResourceCount.HasValue;

        /// <summary>
        /// Gets and sets the property QueryCount. 
        /// <para>
        /// The number of queries at this data point.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public long? QueryCount { get; set; }

        /// <summary>
        /// Checks to see if the QueryCount property is set.
        /// </summary>
        internal bool IsSetQueryCount() => this.QueryCount.HasValue;

        /// <summary>
        /// Gets and sets the property Timestamp. 
        /// <para>
        /// The timestamp of the data point.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? Timestamp { get; set; }

        /// <summary>
        /// Checks to see if the Timestamp property is set.
        /// </summary>
        internal bool IsSetTimestamp() => this.Timestamp.HasValue;
    }
}
