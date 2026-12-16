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
    /// A group of expressions on contact attributes.
    /// </summary>
    public partial class ContactAttributeFilterGroup
    {
        /// <summary>
        /// Gets and sets the property Expressions. 
        /// <para>
        /// The expressions of the filter group. You can specify from 1 to 30 expressions. The
        /// filter can have at most 30 expressions across all of its filter groups.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 30)]
        public List<ContactAttributeExpression> Expressions { get; set; } = AWSConfigs.InitializeCollections ? new List<ContactAttributeExpression>() : null;

        /// <summary>
        /// Checks to see if the Expressions property is set.
        /// </summary>
        internal bool IsSetExpressions() => this.Expressions != null && (this.Expressions.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property LogicalOperator. 
        /// <para>
        /// The operator that combines the expressions of the filter group. If the value is <c>AND</c>,
        /// a contact must match every expression. If the value is <c>OR</c>, a contact must match
        /// at least one expression.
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
