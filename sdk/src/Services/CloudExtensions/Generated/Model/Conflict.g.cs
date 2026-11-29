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
    /// What a request conflicts with. Exactly one member is set.
    /// </summary>
    public partial class Conflict
    {
        /// <summary>
        /// Gets and sets the property DependencyState. A resource the request depends on is in
        /// a state that doesn't allow the request, such as a draft revised after the caller read
        /// its draftRevision.
        /// </summary>
        public DependencyStateConflict DependencyState { get; set; }

        /// <summary>
        /// Checks to see if the DependencyState property is set.
        /// </summary>
        internal bool IsSetDependencyState() => this.DependencyState != null;

        /// <summary>
        /// Gets and sets the property DuplicateValue. Another resource already has the value
        /// the request gives a field that must be unique, such as a profile's name.
        /// </summary>
        public DuplicateValueConflict DuplicateValue { get; set; }

        /// <summary>
        /// Checks to see if the DuplicateValue property is set.
        /// </summary>
        internal bool IsSetDuplicateValue() => this.DuplicateValue != null;

        /// <summary>
        /// Gets and sets the property ResourceState. The target resource's state doesn't allow
        /// the request.
        /// </summary>
        public ResourceStateConflict ResourceState { get; set; }

        /// <summary>
        /// Checks to see if the ResourceState property is set.
        /// </summary>
        internal bool IsSetResourceState() => this.ResourceState != null;
    }
}
