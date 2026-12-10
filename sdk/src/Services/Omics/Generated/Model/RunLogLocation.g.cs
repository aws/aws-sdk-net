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

namespace Amazon.Omics.Model
{
    /// <summary>
    /// The log stream Amazon Resource Names (ARNs) for the run.
    /// </summary>
    public partial class RunLogLocation
    {
        /// <summary>
        /// Gets and sets the property EngineLogStream. 
        /// <para>
        /// The log stream ARN for the engine log.
        /// </para>
        /// </summary>
        public string EngineLogStream { get; set; }

        /// <summary>
        /// Checks to see if the EngineLogStream property is set.
        /// </summary>
        internal bool IsSetEngineLogStream() => this.EngineLogStream != null;

        /// <summary>
        /// Gets and sets the property ManifestLogStream. 
        /// <para>
        /// The log stream ARN for the run manifest. This value is usually available within seconds
        /// after <c>GetRun</c> returns <c>COMPLETED</c>, <c>FAILED</c>, or <c>CANCELLED</c>,
        /// and almost always within 2 minutes. If you need the value, call <c>GetRun</c> again
        /// with backoff and a time limit, such as 5 minutes. A run might end without a value,
        /// for example, when its log level is <c>OFF</c>. Runs that ended before this field was
        /// available have no value.
        /// </para>
        /// </summary>
        public string ManifestLogStream { get; set; }

        /// <summary>
        /// Checks to see if the ManifestLogStream property is set.
        /// </summary>
        internal bool IsSetManifestLogStream() => this.ManifestLogStream != null;

        /// <summary>
        /// Gets and sets the property RunLogStream. 
        /// <para>
        /// The log stream ARN for the run log.
        /// </para>
        /// </summary>
        public string RunLogStream { get; set; }

        /// <summary>
        /// Checks to see if the RunLogStream property is set.
        /// </summary>
        internal bool IsSetRunLogStream() => this.RunLogStream != null;
    }
}
