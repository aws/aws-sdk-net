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
    /// An expression that compares a number attribute with one or more values.
    /// 
    ///  
    /// <para>
    /// For the <c>EQUALS</c> and <c>NOT_EQUALS</c> operators, specify <c>Values</c> and not
    /// <c>Value</c>. For the other operators, specify <c>Value</c> and not <c>Values</c>.
    /// Amazon SES API v2 rejects any other combination with a <c>BadRequestException</c>.
    /// </para>
    /// </summary>
    public partial class ContactAttributeNumberExpression
    {
        /// <summary>
        /// Gets and sets the property AttributeName. 
        /// <para>
        /// The name of the attribute.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string AttributeName { get; set; }

        /// <summary>
        /// Checks to see if the AttributeName property is set.
        /// </summary>
        internal bool IsSetAttributeName() => this.AttributeName != null;

        /// <summary>
        /// Gets and sets the property Operator. 
        /// <para>
        /// The operator to apply. The following are the possible values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>EQUALS</c> – The attribute equals at least one of the <c>Values</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>NOT_EQUALS</c> – The contact has the attribute, and the attribute equals none
        /// of the <c>Values</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>GREATER_THAN</c>, <c>GREATER_THAN_OR_EQUAL</c>, <c>LESS_THAN</c>, and <c>LESS_THAN_OR_EQUAL</c>
        /// – The attribute is greater than, greater than or equal to, less than, or less than
        /// or equal to <c>Value</c>, respectively.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true)]
        public ContactAttributeNumberOperator Operator { get; set; }

        /// <summary>
        /// Checks to see if the Operator property is set.
        /// </summary>
        internal bool IsSetOperator() => this.Operator != null;

        /// <summary>
        /// Gets and sets the property Value. 
        /// <para>
        /// The value to compare the attribute with, for the <c>GREATER_THAN</c>, <c>GREATER_THAN_OR_EQUAL</c>,
        /// <c>LESS_THAN</c>, and <c>LESS_THAN_OR_EQUAL</c> operators.
        /// </para>
        /// </summary>
        [AWSProperty(Sensitive = true)]
        public double? Value { get; set; }

        /// <summary>
        /// Checks to see if the Value property is set.
        /// </summary>
        internal bool IsSetValue() => this.Value.HasValue;

        /// <summary>
        /// Gets and sets the property Values. 
        /// <para>
        /// The values to compare the attribute with, for the <c>EQUALS</c> and <c>NOT_EQUALS</c>
        /// operators. You can specify from 1 to 10 values.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 10)]
        public List<double> Values { get; set; } = AWSConfigs.InitializeCollections ? new List<double>() : null;

        /// <summary>
        /// Checks to see if the Values property is set.
        /// </summary>
        internal bool IsSetValues() => this.Values != null && (this.Values.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
