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

namespace Amazon.Continuum.Model
{
    /// <summary>
    /// One predeclared result path, read by the runtime around the existing gate.
    /// </summary>
    public partial class ValidationProofResultMaterial
    {
        /// <summary>
        /// Gets and sets the property After. 
        /// <para>
        /// Present iff the result existed after the gate. Empty text is a real zero-byte file.
        /// CREATED and MODIFIED require it. UNCHANGED has both contents present and equal, or
        /// both absent.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 131072)]
        public string After { get; set; }

        /// <summary>
        /// Checks to see if the After property is set.
        /// </summary>
        internal bool IsSetAfter() => this.After != null;

        /// <summary>
        /// Gets and sets the property Before. 
        /// <para>
        /// Present iff the result existed before the gate. Empty text is a real zero-byte file.
        /// MODIFIED and DELETED require it. UNCHANGED has both contents present and equal, or
        /// both absent.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 131072)]
        public string Before { get; set; }

        /// <summary>
        /// Checks to see if the Before property is set.
        /// </summary>
        internal bool IsSetBefore() => this.Before != null;

        /// <summary>
        /// Gets and sets the property Change. 
        /// <para>
        /// Computed by comparing runtime reads, never selected by the agent.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public ValidationProofResultChange Change { get; set; }

        /// <summary>
        /// Checks to see if the Change property is set.
        /// </summary>
        internal bool IsSetChange() => this.Change != null;

        /// <summary>
        /// Gets and sets the property Path. 
        /// <para>
        /// Canonical workspace-relative path or sandbox /tmp/... path.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 1024)]
        public string Path { get; set; }

        /// <summary>
        /// Checks to see if the Path property is set.
        /// </summary>
        internal bool IsSetPath() => this.Path != null;
    }
}
