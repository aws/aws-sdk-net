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

namespace Amazon.NetworkManager.Model
{
    /// <summary>
    /// Container for the parameters to the StartCoreNetworkPolicyDryRun operation. Starts
    /// a dry run of a core network policy version. A dry run calculates the routes that the
    /// policy version produces, without applying the policy version to your core network.
    /// Use <c>ListCoreNetworkDryRunRoutes</c> to compare these routes to the current routes
    /// of your core network. <para> The dry run is in the <c>PENDING</c> state when it starts,
    /// and changes to <c>AVAILABLE</c> when its results are ready. To check the state of
    /// a dry run, call <c>GetCoreNetworkPolicy</c> and check the <c>DryRunState</c> of the
    /// policy version. </para>
    /// </summary>
    public partial class StartCoreNetworkPolicyDryRunRequest : AmazonNetworkManagerRequest
    {
        /// <summary>
        /// Gets and sets the property ClientToken. 
        /// <para>
        /// A unique, case-sensitive identifier that you provide to ensure the idempotency of
        /// the request. If a dry run is already in the <c>PENDING</c> state for the policy version,
        /// the service returns the current <c>DryRunState</c> of that dry run and doesn't start
        /// another dry run.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 256)]
        public string ClientToken { get; set; }

        /// <summary>
        /// Checks to see if the ClientToken property is set.
        /// </summary>
        internal bool IsSetClientToken() => this.ClientToken != null;

        /// <summary>
        /// Gets and sets the property CoreNetworkId. 
        /// <para>
        /// The ID of the core network.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 0, Max = 50)]
        public string CoreNetworkId { get; set; }

        /// <summary>
        /// Checks to see if the CoreNetworkId property is set.
        /// </summary>
        internal bool IsSetCoreNetworkId() => this.CoreNetworkId != null;

        /// <summary>
        /// Gets and sets the property PolicyVersionId. 
        /// <para>
        /// The ID of the policy version for which to start the dry run.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public int? PolicyVersionId { get; set; }

        /// <summary>
        /// Checks to see if the PolicyVersionId property is set.
        /// </summary>
        internal bool IsSetPolicyVersionId() => this.PolicyVersionId.HasValue;
    }
}
