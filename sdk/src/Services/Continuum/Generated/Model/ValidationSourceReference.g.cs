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
    /// Source lines retained by the runtime, apart from secret redaction.
    /// </summary>
    public partial class ValidationSourceReference
    {
        /// <summary>
        /// Gets and sets the property EndLine. 
        /// <para>
        /// Last line, inclusive. Absent means one line.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1)]
        public int? EndLine { get; set; }

        /// <summary>
        /// Checks to see if the EndLine property is set.
        /// </summary>
        internal bool IsSetEndLine() => this.EndLine.HasValue;

        /// <summary>
        /// Gets and sets the property Excerpt. 
        /// <para>
        /// Exact source text read by the runtime, apart from secret redaction.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 16384)]
        public string Excerpt { get; set; }

        /// <summary>
        /// Checks to see if the Excerpt property is set.
        /// </summary>
        internal bool IsSetExcerpt() => this.Excerpt != null;

        /// <summary>
        /// Gets and sets the property NodeId. 
        /// <para>
        /// The diagram node supported by these lines.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string NodeId { get; set; }

        /// <summary>
        /// Checks to see if the NodeId property is set.
        /// </summary>
        internal bool IsSetNodeId() => this.NodeId != null;

        /// <summary>
        /// Gets and sets the property Path. 
        /// <para>
        /// File relative to the validation workspace root.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 1024)]
        public string Path { get; set; }

        /// <summary>
        /// Checks to see if the Path property is set.
        /// </summary>
        internal bool IsSetPath() => this.Path != null;

        /// <summary>
        /// Gets and sets the property StartLine. 
        /// <para>
        /// First line, one-based and inclusive.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1)]
        public int? StartLine { get; set; }

        /// <summary>
        /// Checks to see if the StartLine property is set.
        /// </summary>
        internal bool IsSetStartLine() => this.StartLine.HasValue;
    }
}
