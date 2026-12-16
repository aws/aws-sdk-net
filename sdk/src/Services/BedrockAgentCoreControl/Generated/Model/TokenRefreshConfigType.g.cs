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
    /// Configuration for access token refresh.
    /// </summary>
    public partial class TokenRefreshConfigType
    {
        /// <summary>
        /// Gets and sets the property RefreshBeforeExpirySeconds. 
        /// <para>
        /// The number of seconds before the access token expires at which AgentCore Identity
        /// attempts to obtain a new access token. When the remaining lifetime of a stored access
        /// token is at or below this value, AgentCore Identity no longer returns the stored access
        /// token from the token vault. Instead, AgentCore Identity will attempt to obtain a new
        /// access token. Valid values are 0 to 3600.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 0, Max = 3600)]
        public int? RefreshBeforeExpirySeconds { get; set; }

        /// <summary>
        /// Checks to see if the RefreshBeforeExpirySeconds property is set.
        /// </summary>
        internal bool IsSetRefreshBeforeExpirySeconds() => this.RefreshBeforeExpirySeconds.HasValue;
    }
}
