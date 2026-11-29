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
    /// A resource the request depends on is in a state that doesn't allow the request.
    /// </summary>
    public partial class DependencyStateConflict
    {
        /// <summary>
        /// Gets and sets the property Dependency. The dependency causing the conflict.
        /// </summary>
        public string Dependency { get; set; }

        /// <summary>
        /// Checks to see if the Dependency property is set.
        /// </summary>
        internal bool IsSetDependency() => this.Dependency != null;

        /// <summary>
        /// Gets and sets the property Identifier. An identifier for the conflicting dependency.
        /// </summary>
        public string Identifier { get; set; }

        /// <summary>
        /// Checks to see if the Identifier property is set.
        /// </summary>
        internal bool IsSetIdentifier() => this.Identifier != null;

        /// <summary>
        /// Gets and sets the property Problem. The problem caused by the dependency's state.
        /// </summary>
        public string Problem { get; set; }

        /// <summary>
        /// Checks to see if the Problem property is set.
        /// </summary>
        internal bool IsSetProblem() => this.Problem != null;

        /// <summary>
        /// Gets and sets the property State. The state of the dependency that conflicts with
        /// the request.
        /// </summary>
        public string State { get; set; }

        /// <summary>
        /// Checks to see if the State property is set.
        /// </summary>
        internal bool IsSetState() => this.State != null;
    }
}
