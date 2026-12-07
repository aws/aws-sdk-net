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

namespace Amazon.Context.Model
{
    /// <summary>
    /// One operation of a change set. Exactly one member is set. <c>CreateChangeSet</c> takes
    /// it as the operation to write, <c>ListChangeSetOperations</c> returns it, and <c>UpdateChangeSet</c>
    /// takes it to name an operation to remove. Operation values are customer content. A
    /// member set beside an unknown one is used and the unknown one is ignored, as an <c>authorization</c>
    /// member is ignored. An item with no member set, or two, is refused with <c>ValidationException</c>.
    /// A client built from an older model receives a member it does not know as an unknown
    /// member.
    /// </summary>
    public partial class ChangeSetOperation
    {
        /// <summary>
        /// Gets and sets the property Delete. 
        /// <para>
        /// Removes a node or edge. A deleted node takes its unowned edges.
        /// </para>
        /// </summary>
        public DeleteOperation Delete { get; set; }

        /// <summary>
        /// Checks to see if the Delete property is set.
        /// </summary>
        internal bool IsSetDelete() => this.Delete != null;

        /// <summary>
        /// Gets and sets the property Put. 
        /// <para>
        /// Writes a node or edge in full. Creates it if it does not exist.
        /// </para>
        /// </summary>
        public PutOperation Put { get; set; }

        /// <summary>
        /// Checks to see if the Put property is set.
        /// </summary>
        internal bool IsSetPut() => this.Put != null;

        /// <summary>
        /// Gets and sets the property Update. 
        /// <para>
        /// Changes the properties of a node or edge. Like <c>put</c>, it creates a node that
        /// doesn't exist, and every reader of the agent context can read the node unless the
        /// request specifies <c>accessControlConfig</c>.
        /// </para>
        /// </summary>
        public UpdateOperation Update { get; set; }

        /// <summary>
        /// Checks to see if the Update property is set.
        /// </summary>
        internal bool IsSetUpdate() => this.Update != null;
    }
}
