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
    /// One validation failure: either a constraint a member failed, or a semantic error.
    /// </summary>
    public partial class ValidationError
    {
        /// <summary>
        /// Gets and sets the property FieldConstraint. A member's value failed a constraint the
        /// model declares.
        /// </summary>
        public FieldConstraint FieldConstraint { get; set; }

        /// <summary>
        /// Checks to see if the FieldConstraint property is set.
        /// </summary>
        internal bool IsSetFieldConstraint() => this.FieldConstraint != null;

        /// <summary>
        /// Gets and sets the property SemanticError. A request the Extension refused for a reason
        /// of its own.
        /// </summary>
        public SemanticError SemanticError { get; set; }

        /// <summary>
        /// Checks to see if the SemanticError property is set.
        /// </summary>
        internal bool IsSetSemanticError() => this.SemanticError != null;
    }
}
