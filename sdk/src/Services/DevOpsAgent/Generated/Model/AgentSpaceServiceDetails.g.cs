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

namespace Amazon.DevOpsAgent.Model
{
    /// <summary>
    /// Contains the service details for an AgentSpace integration, including the role that
    /// AWS DevOps Agent assumes as this AgentSpace's identity when it calls linked AgentSpaces.
    /// </summary>
    public partial class AgentSpaceServiceDetails
    {
        /// <summary>
        /// Gets and sets the property AssumableRoleArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the IAM role that AWS DevOps Agent assumes as this
        /// AgentSpace's identity when it calls linked AgentSpaces.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 255)]
        public string AssumableRoleArn { get; set; }

        /// <summary>
        /// Checks to see if the AssumableRoleArn property is set.
        /// </summary>
        internal bool IsSetAssumableRoleArn() => this.AssumableRoleArn != null;
    }
}
