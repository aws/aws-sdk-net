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
    /// An expression on one contact attribute. This is a union type, so you specify exactly
    /// one of its members.
    /// 
    ///  
    /// <para>
    /// Every <c>Operator</c> value except <c>NOT_EXISTS</c> matches only contacts that have
    /// the attribute. This includes <c>NOT_EQUALS</c>, <c>NOT_CONTAINS</c>, and <c>IS_FALSE</c>.
    /// To also match contacts that don't have the attribute, add an <c>ExistenceExpression</c>
    /// whose <c>Operator</c> is <c>NOT_EXISTS</c> to the same filter group, and set the <c>LogicalOperator</c>
    /// of the filter group to <c>OR</c>.
    /// </para>
    ///  
    /// <para>
    /// Amazon SES API v2 rejects the request with a <c>BadRequestException</c>, and returns
    /// no contacts, if an expression names one of the following attributes:
    /// </para>
    ///  <ul> <li> 
    /// <para>
    /// An attribute that isn't in the contact attributes schema of the contact list. If the
    /// contact list has no schema, this applies to every attribute.
    /// </para>
    ///  </li> <li> 
    /// <para>
    /// An attribute whose status is <c>PENDING</c>.
    /// </para>
    ///  </li> <li> 
    /// <para>
    /// An attribute whose type in the schema doesn't match the type of the expression. An
    /// <c>ExistenceExpression</c> accepts an attribute of any type.
    /// </para>
    ///  </li> </ul> 
    /// <para>
    /// An attribute name that starts with <c>ses:</c> is an Amazon SES attribute, and the
    /// preceding schema rules don't apply to it. The name must be a supported Amazon SES
    /// attribute, the expression must match the type of that attribute unless it is an <c>ExistenceExpression</c>,
    /// and the attribute must support the <c>Operator</c> value. Otherwise, Amazon SES API
    /// v2 rejects the request with a <c>BadRequestException</c>.
    /// </para>
    /// </summary>
    public partial class ContactAttributeExpression
    {
        /// <summary>
        /// Gets and sets the property BooleanExpression. 
        /// <para>
        /// An expression on an attribute of type <c>BOOLEAN</c>.
        /// </para>
        /// </summary>
        public ContactAttributeBooleanExpression BooleanExpression { get; set; }

        /// <summary>
        /// Checks to see if the BooleanExpression property is set.
        /// </summary>
        internal bool IsSetBooleanExpression() => this.BooleanExpression != null;

        /// <summary>
        /// Gets and sets the property DateExpression. 
        /// <para>
        /// An expression on an attribute of type <c>DATE</c>.
        /// </para>
        /// </summary>
        public ContactAttributeDateExpression DateExpression { get; set; }

        /// <summary>
        /// Checks to see if the DateExpression property is set.
        /// </summary>
        internal bool IsSetDateExpression() => this.DateExpression != null;

        /// <summary>
        /// Gets and sets the property ExistenceExpression. 
        /// <para>
        /// An expression that tests whether a contact has an attribute, for an attribute of any
        /// type.
        /// </para>
        /// </summary>
        public ContactAttributeExistenceExpression ExistenceExpression { get; set; }

        /// <summary>
        /// Checks to see if the ExistenceExpression property is set.
        /// </summary>
        internal bool IsSetExistenceExpression() => this.ExistenceExpression != null;

        /// <summary>
        /// Gets and sets the property NumberExpression. 
        /// <para>
        /// An expression on an attribute of type <c>NUMBER</c>.
        /// </para>
        /// </summary>
        public ContactAttributeNumberExpression NumberExpression { get; set; }

        /// <summary>
        /// Checks to see if the NumberExpression property is set.
        /// </summary>
        internal bool IsSetNumberExpression() => this.NumberExpression != null;

        /// <summary>
        /// Gets and sets the property StringExpression. 
        /// <para>
        /// An expression on an attribute of type <c>STRING</c>.
        /// </para>
        /// </summary>
        public ContactAttributeStringExpression StringExpression { get; set; }

        /// <summary>
        /// Checks to see if the StringExpression property is set.
        /// </summary>
        internal bool IsSetStringExpression() => this.StringExpression != null;
    }
}
