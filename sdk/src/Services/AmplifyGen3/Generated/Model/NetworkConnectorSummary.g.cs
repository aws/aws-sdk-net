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
    /// Summary information for a network connector.
    /// </summary>
    public partial class NetworkConnectorSummary
    {
        /// <summary>
        /// Gets and sets the property NetworkConnectorArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the network connector.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 512)]
        public string NetworkConnectorArn { get; set; }

        /// <summary>
        /// Checks to see if the NetworkConnectorArn property is set.
        /// </summary>
        internal bool IsSetNetworkConnectorArn() => this.NetworkConnectorArn != null;

        /// <summary>
        /// Gets and sets the property NetworkConnectorName. 
        /// <para>
        /// The name of the network connector.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string NetworkConnectorName { get; set; }

        /// <summary>
        /// Checks to see if the NetworkConnectorName property is set.
        /// </summary>
        internal bool IsSetNetworkConnectorName() => this.NetworkConnectorName != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The status of the network connector.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public NetworkConnectorStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property StatusReason. 
        /// <para>
        /// The reason for the status.
        /// </para>
        /// </summary>
        public string StatusReason { get; set; }

        /// <summary>
        /// Checks to see if the StatusReason property is set.
        /// </summary>
        internal bool IsSetStatusReason() => this.StatusReason != null;
    }
}
