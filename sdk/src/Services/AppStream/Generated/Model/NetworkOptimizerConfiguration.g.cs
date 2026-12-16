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

namespace Amazon.AppStream.Model
{
    /// <summary>
    /// Describes the network optimization configuration for a stack. When network optimization
    /// is enabled, WorkSpaces Applications automatically routes streaming traffic over the
    /// AWS global network if the connection can benefit. Traffic may be routed through other
    /// AWS Regions, including commercial and opt-in Regions.
    /// 
    ///  
    /// <para>
    /// If you don't specify a network optimization configuration for a stack, the AWS default
    /// applies. The AWS default is currently disabled.
    /// </para>
    /// </summary>
    public partial class NetworkOptimizerConfiguration
    {
        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// Specifies whether network optimization is enabled for the stack. ENABLED corresponds
        /// to Always on in the console, and DISABLED corresponds to Always off.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public NetworkOptimizerStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;
    }
}
