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

namespace Amazon.CustomerProfiles.Model
{
    /// <summary>
    /// A condition that an intent of a profile must meet.
    /// </summary>
    public partial class IntentFilterCondition
    {
        /// <summary>
        /// Gets and sets the property ComparisonOperator. 
        /// <para>
        /// The operator used to compare the intent against the values. For <c>PRICE_SENSITIVITY</c>
        /// and <c>UPGRADE_UPSELL_PROPENSITY</c>, use <c>INCLUSIVE</c>, <c>EXCLUSIVE</c>, <c>EQUAL</c>,
        /// <c>GREATER_THAN</c>, <c>GREATER_THAN_OR_EQUAL</c>, <c>LESS_THAN</c>, or <c>LESS_THAN_OR_EQUAL</c>.
        /// For <c>LAST_SEARCH_INTENT</c>, use <c>CONTAINS</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public IntentFilterComparisonOperator ComparisonOperator { get; set; }

        /// <summary>
        /// Checks to see if the ComparisonOperator property is set.
        /// </summary>
        internal bool IsSetComparisonOperator() => this.ComparisonOperator != null;

        /// <summary>
        /// Gets and sets the property Intent. 
        /// <para>
        /// The intent to evaluate.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public Intent Intent { get; set; }

        /// <summary>
        /// Checks to see if the Intent property is set.
        /// </summary>
        internal bool IsSetIntent() => this.Intent != null;

        /// <summary>
        /// Gets and sets the property Values. 
        /// <para>
        /// A list of values used for comparison. For <c>PRICE_SENSITIVITY</c> and <c>UPGRADE_UPSELL_PROPENSITY</c>,
        /// specify exactly one value, <c>HIGH</c> or <c>LOW</c>. For <c>LAST_SEARCH_INTENT</c>,
        /// specify up to 10 search phrases. The condition is met if the last search intent of
        /// the profile contains any of the phrases.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 10)]
        public List<string> Values { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the Values property is set.
        /// </summary>
        internal bool IsSetValues() => this.Values != null && (this.Values.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
