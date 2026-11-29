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
    /// Container for the parameters to the CreateSseConnect operation. Creates an Amazon
    /// VPC SSE connect (SSE connect). An SSE connect sends traffic from your Amazon Web Services
    /// Transit Gateway or Amazon Web Services Cloud WAN network through a third-party Security
    /// Service Edge (SSE) provider for inspection, policy enforcement, and internet egress.
    /// <para> You can create one SSE connect for each SSE provider in your account. The SSE
    /// provider must be available in each Amazon Web Services Region that you specify. To
    /// find these Regions, use <a>ListSSERegions</a>. </para>
    /// </summary>
    public partial class CreateSseConnectRequest : AmazonNetworkManagerRequest
    {
        /// <summary>
        /// Gets and sets the property ClientToken. 
        /// <para>
        /// A unique, case-sensitive identifier that you provide to ensure that the operation
        /// completes no more than one time. If you retry a request with the same client token,
        /// the operation returns the result of the original request instead of creating another
        /// resource.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 256)]
        public string ClientToken { get; set; }

        /// <summary>
        /// Checks to see if the ClientToken property is set.
        /// </summary>
        internal bool IsSetClientToken() => this.ClientToken != null;

        /// <summary>
        /// Gets and sets the property Description. 
        /// <para>
        /// A description of the SSE connect.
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
        /// Gets and sets the property SseLicenseModel. 
        /// <para>
        /// How you subscribe to the SSE provider. Valid values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>BRING_YOUR_OWN_LICENSE</c> – You have an agreement directly with the SSE provider.
        /// This is the default.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>AWS_MARKETPLACE</c> – You subscribed to the SSE provider through Amazon Web Services
        /// Marketplace.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public SseLicenseModel SseLicenseModel { get; set; }

        /// <summary>
        /// Checks to see if the SseLicenseModel property is set.
        /// </summary>
        internal bool IsSetSseLicenseModel() => this.SseLicenseModel != null;

        /// <summary>
        /// Gets and sets the property SseRegions. 
        /// <para>
        /// The Regions where the SSE connect peers with the SSE provider. You must specify at
        /// least two Regions, and the SSE provider must be available in each Region.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 2, Max = 30)]
        public List<string> SseRegions { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the SseRegions property is set.
        /// </summary>
        internal bool IsSetSseRegions() => this.SseRegions != null && (this.SseRegions.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property SseVendor. 
        /// <para>
        /// The SSE provider to connect to. You can't change the SSE provider after you create
        /// the SSE connect.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string SseVendor { get; set; }

        /// <summary>
        /// Checks to see if the SseVendor property is set.
        /// </summary>
        internal bool IsSetSseVendor() => this.SseVendor != null;

        /// <summary>
        /// Gets and sets the property Tags. 
        /// <para>
        /// The tags to apply to the SSE connect.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<Tag> Tags { get; set; } = AWSConfigs.InitializeCollections ? new List<Tag>() : null;

        /// <summary>
        /// Checks to see if the Tags property is set.
        /// </summary>
        internal bool IsSetTags() => this.Tags != null && (this.Tags.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
