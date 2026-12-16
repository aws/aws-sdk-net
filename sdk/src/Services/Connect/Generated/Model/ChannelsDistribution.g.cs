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

namespace Amazon.Connect.Model
{
    /// <summary>
    /// Specifies whether an Amazon Web Services Region receives traffic for all channels,
    /// including queued callbacks.
    /// </summary>
    public partial class ChannelsDistribution
    {
        /// <summary>
        /// Gets and sets the property Enabled. 
        /// <para>
        /// Specifies whether the Region is enabled. At least one Region must be enabled. The
        /// result depends on how many Regions you enable:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// If you enable only one Region, that Region receives all telephony and agent traffic,
        /// and agent sign-in uses only that Region. That Region also handles customer first callbacks
        /// that haven't been dialed yet, and new ones.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// If you enable both Regions, telephony and agent traffic are split evenly, and agent
        /// sign-in uses both Regions. Queued callbacks don't shift. Each one stays in the Region
        /// that's handling it.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true)]
        public bool? Enabled { get; set; }

        /// <summary>
        /// Checks to see if the Enabled property is set.
        /// </summary>
        internal bool IsSetEnabled() => this.Enabled.HasValue;

        /// <summary>
        /// Gets and sets the property Region. 
        /// <para>
        /// The Amazon Web Services Region that this channels distribution applies to.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 8, Max = 31)]
        public string Region { get; set; }

        /// <summary>
        /// Checks to see if the Region property is set.
        /// </summary>
        internal bool IsSetRegion() => this.Region != null;
    }
}
