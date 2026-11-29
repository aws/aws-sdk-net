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

namespace Amazon.CloudWatchOmni.Model
{
    /// <summary>
    /// An endpoint of the experiment's AgentCore Runtime.
    /// </summary>
    public partial class AgentCoreRuntimeTarget
    {
        /// <summary>
        /// Gets and sets the property EndpointArn. The ARN of the runtime endpoint. Must belong
        /// to the experiment's runtimeArn.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 2048)]
        public string EndpointArn { get; set; }

        /// <summary>
        /// Checks to see if the EndpointArn property is set.
        /// </summary>
        internal bool IsSetEndpointArn() => this.EndpointArn != null;

        /// <summary>
        /// Gets and sets the property RequestTemplate. The request sent to the agent for each
        /// turn, in the AgentCore datasetExecutionConfig format: a JSON object containing exactly
        /// one {{turn.input}} as a complete string value. The AgentCore default is {"prompt":"{{turn.input}}"}.
        /// An invalid template fails with a ValidationException.
        /// </summary>
        [AWSProperty(Sensitive = true, Max = 10240)]
        public string RequestTemplate { get; set; }

        /// <summary>
        /// Checks to see if the RequestTemplate property is set.
        /// </summary>
        internal bool IsSetRequestTemplate() => this.RequestTemplate != null;

        /// <summary>
        /// Gets and sets the property Version. The runtime version the endpoint pointed to. For
        /// hosted runs, output only and resolved when the run starts. Optional for reported runs.
        /// </summary>
        [AWSProperty(Min = 1, Max = 128)]
        public string Version { get; set; }

        /// <summary>
        /// Checks to see if the Version property is set.
        /// </summary>
        internal bool IsSetVersion() => this.Version != null;
    }
}
