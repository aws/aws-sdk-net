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
    /// A request the Extension refused for a reason of its own, named by problem.
    /// </summary>
    public partial class SemanticError
    {
        /// <summary>
        /// Gets and sets the property Item. The member or item the problem concerns.
        /// </summary>
        public string Item { get; set; }

        /// <summary>
        /// Checks to see if the Item property is set.
        /// </summary>
        internal bool IsSetItem() => this.Item != null;

        /// <summary>
        /// Gets and sets the property Problem. An UPPER_SNAKE code for what was wrong.
        /// </summary>
        [AWSProperty(Required = true)]
        public string Problem { get; set; }

        /// <summary>
        /// Checks to see if the Problem property is set.
        /// </summary>
        internal bool IsSetProblem() => this.Problem != null;

        /// <summary>
        /// Gets and sets the property Value. The value the problem concerns.
        /// </summary>
        public string Value { get; set; }

        /// <summary>
        /// Checks to see if the Value property is set.
        /// </summary>
        internal bool IsSetValue() => this.Value != null;
    }
}
