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
    /// Container for the parameters to the UpdateTrafficDistribution operation. Updates the
    /// traffic distribution for a given traffic distribution group. <important> <para> When
    /// you shift telephony traffic, also shift agents and/or agent sign-ins to ensure they
    /// can handle the calls in the other Region. If you don't shift the agents, voice calls
    /// will go to the shifted Region but there won't be any agents available to receive the
    /// calls. </para> </important> <note> <para> The <c>SignInConfig</c> distribution is
    /// available only on a default <c>TrafficDistributionGroup</c> (see the <c>IsDefault</c>
    /// parameter in the <a href="https://docs.aws.amazon.com/connect/latest/APIReference/API_TrafficDistributionGroup.html">TrafficDistributionGroup</a>
    /// data type). If you call <c>UpdateTrafficDistribution</c> with a modified <c>SignInConfig</c>
    /// and a non-default <c>TrafficDistributionGroup</c>, an <c>InvalidRequestException</c>
    /// is returned. </para> </note> <para> For more information about updating a traffic
    /// distribution group, see <a href="https://docs.aws.amazon.com/connect/latest/adminguide/update-telephony-traffic-distribution.html">Update
    /// telephony traffic distribution across Amazon Web Services Regions </a> in the <i>Connect
    /// Customer Administrator Guide</i>. </para> <para> <b>Important things to know</b> </para>
    /// <ul> <li> <para> Invoke the UpdateTrafficDistribution API in the region that should
    /// handle traffic. </para> </li> </ul>
    /// </summary>
    public partial class UpdateTrafficDistributionRequest : AmazonConnectRequest
    {
        /// <summary>
        /// Gets and sets the property AgentConfig. 
        /// <para>
        /// The distribution of agents between the instance and its replica(s).
        /// </para>
        /// </summary>
        public AgentConfig AgentConfig { get; set; }

        /// <summary>
        /// Checks to see if the AgentConfig property is set.
        /// </summary>
        internal bool IsSetAgentConfig() => this.AgentConfig != null;

        /// <summary>
        /// Gets and sets the property ChannelsConfig. 
        /// <para>
        /// Specifies the distribution of every channel, including queued callbacks, in one request.
        /// If you also include <c>TelephonyConfig</c>, <c>AgentConfig</c>, or <c>SignInConfig</c>,
        /// Amazon Connect uses that distribution for its channel and applies <c>ChannelsConfig</c>
        /// to the remaining channels.
        /// </para>
        ///  
        /// <para>
        /// Use <c>ChannelsConfig</c> to shift customer first callbacks between Regions. It doesn't
        /// affect agent first callbacks. You can use it only on a default <c>TrafficDistributionGroup</c>.
        /// If you call <c>UpdateTrafficDistribution</c> with <c>ChannelsConfig</c> on a non-default
        /// <c>TrafficDistributionGroup</c>, you get an <c>InvalidRequestException</c>.
        /// </para>
        /// </summary>
        public ChannelsConfig ChannelsConfig { get; set; }

        /// <summary>
        /// Checks to see if the ChannelsConfig property is set.
        /// </summary>
        internal bool IsSetChannelsConfig() => this.ChannelsConfig != null;

        /// <summary>
        /// Gets and sets the property Id. 
        /// <para>
        /// The identifier of the traffic distribution group. This can be the ID or the ARN if
        /// the API is being called in the Region where the traffic distribution group was created.
        /// The ARN must be provided if the call is from the replicated Region. 
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string Id { get; set; }

        /// <summary>
        /// Checks to see if the Id property is set.
        /// </summary>
        internal bool IsSetId() => this.Id != null;

        /// <summary>
        /// Gets and sets the property SignInConfig. 
        /// <para>
        /// The distribution that determines which Amazon Web Services Regions should be used
        /// to sign in agents in to both the instance and its replica(s).
        /// </para>
        /// </summary>
        public SignInConfig SignInConfig { get; set; }

        /// <summary>
        /// Checks to see if the SignInConfig property is set.
        /// </summary>
        internal bool IsSetSignInConfig() => this.SignInConfig != null;

        /// <summary>
        /// Gets and sets the property TelephonyConfig. 
        /// <para>
        /// The distribution of traffic between the instance and its replica(s).
        /// </para>
        /// </summary>
        public TelephonyConfig TelephonyConfig { get; set; }

        /// <summary>
        /// Checks to see if the TelephonyConfig property is set.
        /// </summary>
        internal bool IsSetTelephonyConfig() => this.TelephonyConfig != null;
    }
}
