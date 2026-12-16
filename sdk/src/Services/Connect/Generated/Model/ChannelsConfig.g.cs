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
    /// The distribution of all channels, including queued callbacks, across the Amazon Web
    /// Services Regions of the default traffic distribution group. Each Region is marked
    /// enabled or disabled.
    /// 
    ///  <note> 
    /// <para>
    /// The <c>ChannelsConfig</c> distribution is available only on a default <c>TrafficDistributionGroup</c>.
    /// </para>
    ///  </note>
    /// </summary>
    public partial class ChannelsConfig
    {
        /// <summary>
        /// Gets and sets the property Distributions. 
        /// <para>
        /// The two Amazon Web Services Regions of the traffic distribution group and whether
        /// each one is enabled. The list must include each Region exactly once, and at least
        /// one Region must be enabled.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true)]
        public List<ChannelsDistribution> Distributions { get; set; } = AWSConfigs.InitializeCollections ? new List<ChannelsDistribution>() : null;

        /// <summary>
        /// Checks to see if the Distributions property is set.
        /// </summary>
        internal bool IsSetDistributions() => this.Distributions != null && (this.Distributions.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
