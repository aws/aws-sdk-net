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
    /// A member whose value failed one of its constraints.
    /// </summary>
    public partial class FieldConstraint
    {
        /// <summary>
        /// Gets and sets the property Constraint. The constraint the value failed.
        /// </summary>
        [AWSProperty(Required = true)]
        public Constraint Constraint { get; set; }

        /// <summary>
        /// Checks to see if the Constraint property is set.
        /// </summary>
        internal bool IsSetConstraint() => this.Constraint != null;

        /// <summary>
        /// Gets and sets the property Field. The member's path from the input: a.b for a nested
        /// member, a[0] for a list element, a[key] for a map value.
        /// </summary>
        [AWSProperty(Required = true)]
        public string Field { get; set; }

        /// <summary>
        /// Checks to see if the Field property is set.
        /// </summary>
        internal bool IsSetField() => this.Field != null;

        /// <summary>
        /// Gets and sets the property Value. The value as sent. It is omitted for a missing member,
        /// a length or union failure, and a @sensitive member.
        /// </summary>
        public string Value { get; set; }

        /// <summary>
        /// Checks to see if the Value property is set.
        /// </summary>
        internal bool IsSetValue() => this.Value != null;
    }
}
