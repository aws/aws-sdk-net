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

namespace Amazon.CloudExtensions.Model
{
    /// <summary>
    /// A field whose value failed a constraint.
    /// </summary>
    public partial class FieldConstraint
    {
        /// <summary>
        /// Gets and sets the property Constraint. The reason why the field's value is invalid.
        /// </summary>
        public string Constraint { get; set; }

        /// <summary>
        /// Checks to see if the Constraint property is set.
        /// </summary>
        internal bool IsSetConstraint() => this.Constraint != null;

        /// <summary>
        /// Gets and sets the property ConstraintValuesFrom. Where each of the constraint's values
        /// came from, when any was read from another field. Each entry is the path of that field,
        /// or a {label} such as {account.maxExtensionSize} for a value the caller doesn't set.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<string> ConstraintValuesFrom { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the ConstraintValuesFrom property is set.
        /// </summary>
        internal bool IsSetConstraintValuesFrom() => this.ConstraintValuesFrom != null && (this.ConstraintValuesFrom.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Field. The path of the field that failed validation, with
        /// nested members joined by dots, such as `versionPolicy.versionSelector`.
        /// </summary>
        public string Field { get; set; }

        /// <summary>
        /// Checks to see if the Field property is set.
        /// </summary>
        internal bool IsSetField() => this.Field != null;

        /// <summary>
        /// Gets and sets the property Value. The value the constraint evaluated: the field's
        /// value, or its length when the constraint is len.
        /// </summary>
        public string Value { get; set; }

        /// <summary>
        /// Checks to see if the Value property is set.
        /// </summary>
        internal bool IsSetValue() => this.Value != null;
    }
}
