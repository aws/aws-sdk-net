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

namespace Amazon.AmplifyGen3.Model
{
    /// <summary>
    /// The VPC network configuration to update for an environment.
    /// </summary>
    public partial class EnvironmentUpdateNetworkConfigRequest
    {
        /// <summary>
        /// Gets and sets the property BuildNetworkConnectorArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the network connector used for VPC access during
        /// builds. Set an empty value to remove it.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 512)]
        public string BuildNetworkConnectorArn { get; set; }

        /// <summary>
        /// Checks to see if the BuildNetworkConnectorArn property is set.
        /// </summary>
        internal bool IsSetBuildNetworkConnectorArn() => this.BuildNetworkConnectorArn != null;

        /// <summary>
        /// Gets and sets the property ComputeNetworkConnectorArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the network connector used for VPC access at runtime.
        /// Set an empty value to remove it.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 512)]
        public string ComputeNetworkConnectorArn { get; set; }

        /// <summary>
        /// Checks to see if the ComputeNetworkConnectorArn property is set.
        /// </summary>
        internal bool IsSetComputeNetworkConnectorArn() => this.ComputeNetworkConnectorArn != null;
    }
}
