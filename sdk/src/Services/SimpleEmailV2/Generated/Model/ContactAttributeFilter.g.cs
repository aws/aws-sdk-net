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

namespace Amazon.SimpleEmailV2.Model
{
    /// <summary>
    /// A filter that selects contacts by the values of their contact attributes. The filter
    /// contains from 1 to 5 filter groups, and each filter group contains from 1 to 30 expressions.
    /// If the filter contains more than 30 expressions in total across all of its filter
    /// groups, or more than 30 <c>CONTAINS</c> values in total, Amazon SES API v2 rejects
    /// the request with a <c>BadRequestException</c>.
    /// </summary>
    public partial class ContactAttributeFilter
    {
        /// <summary>
        /// Gets and sets the property FilterGroups. 
        /// <para>
        /// The filter groups of the filter. You can specify from 1 to 5 filter groups.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 5)]
        public List<ContactAttributeFilterGroup> FilterGroups { get; set; } = AWSConfigs.InitializeCollections ? new List<ContactAttributeFilterGroup>() : null;

        /// <summary>
        /// Checks to see if the FilterGroups property is set.
        /// </summary>
        internal bool IsSetFilterGroups() => this.FilterGroups != null && (this.FilterGroups.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property LogicalOperator. 
        /// <para>
        /// The operator that combines the filter groups. If the value is <c>AND</c>, a contact
        /// must match every filter group. If the value is <c>OR</c>, a contact must match at
        /// least one filter group.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public ContactAttributeLogicalOperator LogicalOperator { get; set; }

        /// <summary>
        /// Checks to see if the LogicalOperator property is set.
        /// </summary>
        internal bool IsSetLogicalOperator() => this.LogicalOperator != null;
    }
}
