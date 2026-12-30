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

namespace Amazon.BedrockAgentCoreControl.Model
{
    /// <summary>
    /// This configuration controls how prompt caching applies to an evaluator's model calls.
    /// </summary>
    public partial class PromptCachingConfiguration
    {
        /// <summary>
        /// Gets and sets the property Mode. 
        /// <para>
        ///  The prompt caching mode for the evaluator's model calls. Valid values are:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>MODEL_DEFAULT</c> – The service doesn't add cache points, and the model's own
        /// caching behavior applies.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>SERVICE_MANAGED</c> – The service manages prompt caching for the evaluator's model
        /// calls.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>DISABLED</c> – The service turns off prompt caching for models that support it.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true)]
        public PromptCachingMode Mode { get; set; }

        /// <summary>
        /// Checks to see if the Mode property is set.
        /// </summary>
        internal bool IsSetMode() => this.Mode != null;
    }
}
