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

namespace Amazon.WorkSpaces.Model
{
    /// <summary>
    /// Container for the parameters to the DeleteAgenticContext operation. Deletes an agentic
    /// context. You can't undo this action. You can't delete a context that a persona configuration
    /// or WorkSpace uses. If you try, the operation returns <c>ConflictException</c>, and
    /// its <c>ResourceId</c> identifies a persona configuration or WorkSpace that uses the
    /// context.
    /// </summary>
    public partial class DeleteAgenticContextRequest : AmazonWorkSpacesRequest
    {
        /// <summary>
        /// Gets and sets the property AgenticContextId. 
        /// <para>
        /// The identifier of the context.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 15, Max = 64)]
        public string AgenticContextId { get; set; }

        /// <summary>
        /// Checks to see if the AgenticContextId property is set.
        /// </summary>
        internal bool IsSetAgenticContextId() => this.AgenticContextId != null;
    }
}
