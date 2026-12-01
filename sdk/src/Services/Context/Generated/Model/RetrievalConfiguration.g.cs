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
    /// Bounds and configures the agent loop. The loop stops once maxIterations is reached
    /// (or the service's wall-clock ceiling elapses), or earlier once the agent judges the
    /// answer complete.
    /// </summary>
    public partial class RetrievalConfiguration
    {
        /// <summary>
        /// Gets and sets the property MaxIterations. The maximum number of agent turns, from
        /// 2 to 50. One turn is roughly one round of tool calls and their results. If you omit
        /// it, AWS Context uses 30. The minimum is 2, because the agent needs at least one planning
        /// turn and one acting turn.
        /// </summary>
        [AWSProperty(Min = 2, Max = 50)]
        public int? MaxIterations { get; set; }

        /// <summary>
        /// Checks to see if the MaxIterations property is set.
        /// </summary>
        internal bool IsSetMaxIterations() => this.MaxIterations.HasValue;
    }
}
