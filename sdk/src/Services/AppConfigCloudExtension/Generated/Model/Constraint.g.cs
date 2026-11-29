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

namespace Amazon.AppConfigCloudExtension.Model
{
    /// <summary>
    /// The constraint a value failed, named for the Smithy trait or rule that declares it,
    /// with what it allows.
    /// </summary>
    public partial class Constraint
    {
        /// <summary>
        /// Gets and sets the property Enum. The value is not one of the enum's values.
        /// </summary>
        public EnumConstraint Enum { get; set; }

        /// <summary>
        /// Checks to see if the Enum property is set.
        /// </summary>
        internal bool IsSetEnum() => this.Enum != null;

        /// <summary>
        /// Gets and sets the property Length. The value's length is outside @length.
        /// </summary>
        public LengthConstraint Length { get; set; }

        /// <summary>
        /// Checks to see if the Length property is set.
        /// </summary>
        internal bool IsSetLength() => this.Length != null;

        /// <summary>
        /// Gets and sets the property Pattern. The value doesn't match @pattern.
        /// </summary>
        public PatternConstraint Pattern { get; set; }

        /// <summary>
        /// Checks to see if the Pattern property is set.
        /// </summary>
        internal bool IsSetPattern() => this.Pattern != null;

        /// <summary>
        /// Gets and sets the property Range. The value is outside @range.
        /// </summary>
        public RangeConstraint Range { get; set; }

        /// <summary>
        /// Checks to see if the Range property is set.
        /// </summary>
        internal bool IsSetRange() => this.Range != null;

        /// <summary>
        /// Gets and sets the property Required. The member is @required and missing. Always true
        /// when set.
        /// </summary>
        public bool? Required { get; set; }

        /// <summary>
        /// Checks to see if the Required property is set.
        /// </summary>
        internal bool IsSetRequired() => this.Required.HasValue;

        /// <summary>
        /// Gets and sets the property Type. The value is not the member's type.
        /// </summary>
        public TypeConstraint Type { get; set; }

        /// <summary>
        /// Checks to see if the Type property is set.
        /// </summary>
        internal bool IsSetType() => this.Type != null;

        /// <summary>
        /// Gets and sets the property Union. The union sets no member or more than one. Always
        /// true when set.
        /// </summary>
        public bool? Union { get; set; }

        /// <summary>
        /// Checks to see if the Union property is set.
        /// </summary>
        internal bool IsSetUnion() => this.Union.HasValue;
    }
}
