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
    /// Container for the parameters to the UpdateSseConnect operation. Updates the description
    /// or the Regions of an SSE connect. Specify at least one of <c>Description</c> or <c>SseRegions</c>.
    /// You can't change the SSE provider. The SSE connect must be in the <c>AVAILABLE</c>
    /// state. <para> You can't remove a Region while a core network is attached to the SSE
    /// connect in that Region. Update the core network attachment first. </para>
    /// </summary>
    public partial class UpdateSseConnectRequest : AmazonNetworkManagerRequest
    {
        /// <summary>
        /// Gets and sets the property Description. 
        /// <para>
        /// The new description of the SSE connect. If you omit this parameter, the description
        /// is unchanged.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 256)]
        public string Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

        /// <summary>
        /// Gets and sets the property DryRun. 
        /// <para>
        /// Checks whether you have the required permissions for the action, without actually
        /// making the request, and provides an error response. If you have the required permissions,
        /// the error response is <c>DryRunOperation</c>. Otherwise, it is <c>AccessDeniedException</c>.
        /// </para>
        /// </summary>
        public bool? DryRun { get; set; }

        /// <summary>
        /// Checks to see if the DryRun property is set.
        /// </summary>
        internal bool IsSetDryRun() => this.DryRun.HasValue;

        /// <summary>
        /// Gets and sets the property SseConnectId. 
        /// <para>
        /// The ID of the SSE connect to update.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 50)]
        public string SseConnectId { get; set; }

        /// <summary>
        /// Checks to see if the SseConnectId property is set.
        /// </summary>
        internal bool IsSetSseConnectId() => this.SseConnectId != null;

        /// <summary>
        /// Gets and sets the property SseRegions. 
        /// <para>
        /// The complete list of Regions where the SSE connect peers with the SSE provider. This
        /// list replaces the current Regions. You must specify at least two Regions, and the
        /// SSE provider must be available in each Region. If you omit this parameter, the Regions
        /// are unchanged.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 2, Max = 30)]
        public List<string> SseRegions { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the SseRegions property is set.
        /// </summary>
        internal bool IsSetSseRegions() => this.SseRegions != null && (this.SseRegions.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
