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
    /// A condition on a number value.
    /// </summary>
    public partial class AnalyticsNumberFilterCondition
    {
        /// <summary>
        /// Gets and sets the property Comparison. 
        /// <para>
        /// The comparison operator. Valid values: <c>LESSER</c> | <c>LESSER_OR_EQUAL</c> | <c>GREATER</c>
        /// | <c>GREATER_OR_EQUAL</c> | <c>BETWEEN</c> | <c>EQUAL</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public AnalyticsNumberConditionComparison Comparison { get; set; }

        /// <summary>
        /// Checks to see if the Comparison property is set.
        /// </summary>
        internal bool IsSetComparison() => this.Comparison != null;

        /// <summary>
        /// Gets and sets the property FilterKeyType. 
        /// <para>
        /// The type of the filter key. Valid values: <c>PROFICIENCY</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 25)]
        public string FilterKeyType { get; set; }

        /// <summary>
        /// Checks to see if the FilterKeyType property is set.
        /// </summary>
        internal bool IsSetFilterKeyType() => this.FilterKeyType != null;

        /// <summary>
        /// Gets and sets the property Key. 
        /// <para>
        /// The filter key. Valid values are a predefined attribute key, followed by a double
        /// colon and a value. An example is <c>Language::English</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string Key { get; set; }

        /// <summary>
        /// Checks to see if the Key property is set.
        /// </summary>
        internal bool IsSetKey() => this.Key != null;

        /// <summary>
        /// Gets and sets the property Unit. 
        /// <para>
        /// The unit of the values. Valid values: <c>SECONDS</c> | <c>MINUTES</c> | <c>HOURS</c>
        /// | <c>DAYS</c>.
        /// </para>
        /// </summary>
        public AnalyticsWidgetUnit Unit { get; set; }

        /// <summary>
        /// Checks to see if the Unit property is set.
        /// </summary>
        internal bool IsSetUnit() => this.Unit != null;

        /// <summary>
        /// Gets and sets the property Values. 
        /// <para>
        /// The values to compare against.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 100)]
        public List<double> Values { get; set; } = AWSConfigs.InitializeCollections ? new List<double>() : null;

        /// <summary>
        /// Checks to see if the Values property is set.
        /// </summary>
        internal bool IsSetValues() => this.Values != null && (this.Values.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
