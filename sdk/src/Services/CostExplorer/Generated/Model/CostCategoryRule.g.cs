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

namespace Amazon.CostExplorer.Model
{
    /// <summary>
    /// Rules are processed in order. If there are multiple rules that match the line item,
    /// then the first rule to match is used to determine that cost category value.
    /// </summary>
    public partial class CostCategoryRule
    {
        /// <summary>
        /// Gets and sets the property InheritedValue. 
        /// <para>
        /// The value the line item is categorized as if the line item contains the matched dimension.
        /// </para>
        /// </summary>
        public CostCategoryInheritedValueDimension InheritedValue { get; set; }

        /// <summary>
        /// Checks to see if the InheritedValue property is set.
        /// </summary>
        internal bool IsSetInheritedValue() => this.InheritedValue != null;

        /// <summary>
        /// Gets and sets the property Rule. 
        /// <para>
        /// An <a href="https://docs.aws.amazon.com/aws-cost-management/latest/APIReference/API_Expression.html">Expression</a>
        /// object used to categorize costs. This supports dimensions, tags, cost categories,
        /// product attributes, and nested expressions. You must specify <c>Rule</c> for <c>REGULAR</c>
        /// rules. Don't specify it for <c>INHERITED_VALUE</c> rules.
        /// </para>
        ///  
        /// <para>
        /// The supported dimensions are <c>LINKED_ACCOUNT</c>, <c>LINKED_ACCOUNT_NAME</c>, <c>SERVICE</c>,
        /// <c>SERVICE_CODE</c>, <c>RECORD_TYPE</c>, <c>REGION</c>, <c>USAGE_TYPE</c>, and <c>BILLING_ENTITY</c>.
        /// </para>
        ///  
        /// <para>
        ///  <c>SERVICE</c> is the service name that Amazon Web Services Cost Explorer shows,
        /// such as <c>EC2 - Other</c>. <c>SERVICE_CODE</c> is the product code as shown in the
        /// Amazon Web Services Cost and Usage Report, such as <c>AmazonEC2</c>. They are separate
        /// dimensions.
        /// </para>
        ///  
        /// <para>
        /// Tags, cost categories, product attributes, and the <c>LINKED_ACCOUNT_NAME</c>, <c>SERVICE</c>,
        /// and <c>USAGE_TYPE</c> dimensions support the <c>CONTAINS</c>, <c>STARTS_WITH</c>,
        /// and <c>ENDS_WITH</c> match options. Only tags support the <c>ABSENT</c> match option.
        /// </para>
        ///  
        /// <para>
        /// For the product attribute keys and how product attribute conditions match, see <a
        /// href="https://docs.aws.amazon.com/awsaccountbilling/latest/aboutv2/manage-cost-categories.html#cost-categories-product-attributes">Product
        /// attributes</a> in the <i>Billing and Cost Management User Guide</i>.
        /// </para>
        ///  
        /// <para>
        /// For more information about supported dimensions and operations, see <a href="https://docs.aws.amazon.com/awsaccountbilling/latest/aboutv2/manage-cost-categories.html#cost-categories-dimensions">Supported
        /// dimensions</a> and <a href="https://docs.aws.amazon.com/awsaccountbilling/latest/aboutv2/manage-cost-categories.html#cost-categories-ops">Supported
        /// operations</a> in the <i>Billing and Cost Management User Guide</i>.
        /// </para>
        ///  
        /// <para>
        ///  <c>RECORD_TYPE</c> is a dimension used for Cost Explorer APIs, and is also supported
        /// for cost category expressions. This dimension uses different terms, depending on whether
        /// you're using the console or API/JSON editor. For a detailed comparison, see <a href="https://docs.aws.amazon.com/awsaccountbilling/latest/aboutv2/manage-cost-categories.html#cost-categories-terms">Term
        /// Comparisons</a> in the <i>Billing and Cost Management User Guide</i>.
        /// </para>
        /// </summary>
        public Expression Rule { get; set; }

        /// <summary>
        /// Checks to see if the Rule property is set.
        /// </summary>
        internal bool IsSetRule() => this.Rule != null;

        /// <summary>
        /// Gets and sets the property Type. 
        /// <para>
        /// You can define the <c>CostCategoryRule</c> rule type as either <c>REGULAR</c> or <c>INHERITED_VALUE</c>.
        /// The <c>INHERITED_VALUE</c> rule type adds the flexibility to define a rule that dynamically
        /// inherits the cost category value. This value is from the dimension value that's defined
        /// by <c>CostCategoryInheritedValueDimension</c>. For example, suppose that you want
        /// to costs to be dynamically grouped based on the value of a specific tag key. First,
        /// choose an inherited value rule type, and then choose the tag dimension and specify
        /// the tag key to use.
        /// </para>
        /// </summary>
        public CostCategoryRuleType Type { get; set; }

        /// <summary>
        /// Checks to see if the Type property is set.
        /// </summary>
        internal bool IsSetType() => this.Type != null;

        /// <summary>
        /// Gets and sets the property Value. 
        /// <para>
        /// The cost category value that Amazon Web Services assigns to a cost when the cost matches
        /// the <c>Rule</c> expression. You must specify <c>Value</c> for <c>REGULAR</c> rules.
        /// Don't specify it for <c>INHERITED_VALUE</c> rules. These rules take their value from
        /// <c>InheritedValue</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 50)]
        public string Value { get; set; }

        /// <summary>
        /// Checks to see if the Value property is set.
        /// </summary>
        internal bool IsSetValue() => this.Value != null;
    }
}
