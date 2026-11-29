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

namespace Amazon.CloudWatchOmni.Model
{
    /// <summary>
    /// The values one span attribute took across the cases with spans.
    /// </summary>
    public partial class TraceAttributeStats
    {
        /// <summary>
        /// Gets and sets the property Distinct. The number of distinct values across the cases.
        /// </summary>
        [AWSProperty(Required = true, Min = 0)]
        public int? Distinct { get; set; }

        /// <summary>
        /// Checks to see if the Distinct property is set.
        /// </summary>
        internal bool IsSetDistinct() => this.Distinct.HasValue;

        /// <summary>
        /// Gets and sets the property Name. The span attribute these values are for.
        /// </summary>
        [AWSProperty(Required = true)]
        public TraceAttributeName Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property Values. The most common values, up to 10, ordered by number
        /// of cases (most first) and then by value.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Max = 10)]
        public List<TraceAttributeValue> Values { get; set; } = AWSConfigs.InitializeCollections ? new List<TraceAttributeValue>() : null;

        /// <summary>
        /// Checks to see if the Values property is set.
        /// </summary>
        internal bool IsSetValues() => this.Values != null && (this.Values.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property ValuesHash. A SHA-256 hash of the sorted distinct values,
        /// one per line, in the form sha256:&lt;64 hex digits>. Equal sets of values have equal
        /// hashes, even when values is truncated.
        /// </summary>
        [AWSProperty(Required = true)]
        public string ValuesHash { get; set; }

        /// <summary>
        /// Checks to see if the ValuesHash property is set.
        /// </summary>
        internal bool IsSetValuesHash() => this.ValuesHash != null;

        /// <summary>
        /// Gets and sets the property Version. The version of the attribute's definition. Two
        /// runs' stats are comparable only at equal versions.
        /// </summary>
        [AWSProperty(Required = true, Min = 1)]
        public int? Version { get; set; }

        /// <summary>
        /// Checks to see if the Version property is set.
        /// </summary>
        internal bool IsSetVersion() => this.Version.HasValue;
    }
}
