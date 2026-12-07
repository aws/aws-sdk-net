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
    /// One reason a request failed validation. Exactly one member is set.
    /// </summary>
    public partial class ValidationError
    {
        /// <summary>
        /// Gets and sets the property FieldConstraint. A field's value failed a constraint, such
        /// as a length limit or a pattern.
        /// </summary>
        public FieldConstraint FieldConstraint { get; set; }

        /// <summary>
        /// Checks to see if the FieldConstraint property is set.
        /// </summary>
        internal bool IsSetFieldConstraint() => this.FieldConstraint != null;

        /// <summary>
        /// Gets and sets the property SemanticError. The request has a problem that a single
        /// constraint doesn't describe, such as an approve entry that names no capability, or
        /// an expired nextToken.
        /// </summary>
        public SemanticError SemanticError { get; set; }

        /// <summary>
        /// Checks to see if the SemanticError property is set.
        /// </summary>
        internal bool IsSetSemanticError() => this.SemanticError != null;
    }
}
