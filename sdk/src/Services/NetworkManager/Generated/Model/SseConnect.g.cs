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
    /// Describes an SSE connect, which connects your transit gateways or core network to
    /// an SSE provider.
    /// </summary>
    public partial class SseConnect
    {
        /// <summary>
        /// Gets and sets the property AttachmentRegions. 
        /// <para>
        /// The Regions where the SSE connect has attachments.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 30)]
        public List<SseConnectAttachmentRegion> AttachmentRegions { get; set; } = AWSConfigs.InitializeCollections ? new List<SseConnectAttachmentRegion>() : null;

        /// <summary>
        /// Checks to see if the AttachmentRegions property is set.
        /// </summary>
        internal bool IsSetAttachmentRegions() => this.AttachmentRegions != null && (this.AttachmentRegions.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property CreatedAt. 
        /// <para>
        /// The timestamp when the SSE connect was created.
        /// </para>
        /// </summary>
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Checks to see if the CreatedAt property is set.
        /// </summary>
        internal bool IsSetCreatedAt() => this.CreatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property Description. 
        /// <para>
        /// The description of the SSE connect.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 256)]
        public string Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

        /// <summary>
        /// Gets and sets the property PartnerLinkStatus. 
        /// <para>
        /// The status of the link between the SSE connect and your account with the SSE provider.
        /// The link status is separate from the state of the SSE connect. Link the SSE connect
        /// before you add attachments.
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>PENDING</c> – Account linking is in progress.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>LINKED</c> – Account linking is complete.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>NOT_LINKED</c> – The SSE connect isn't linked to an account with the SSE provider.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public SseConnectPartnerLinkStatus PartnerLinkStatus { get; set; }

        /// <summary>
        /// Checks to see if the PartnerLinkStatus property is set.
        /// </summary>
        internal bool IsSetPartnerLinkStatus() => this.PartnerLinkStatus != null;

        /// <summary>
        /// Gets and sets the property SseConnectArn. 
        /// <para>
        /// The ARN of the SSE connect.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 500)]
        public string SseConnectArn { get; set; }

        /// <summary>
        /// Checks to see if the SseConnectArn property is set.
        /// </summary>
        internal bool IsSetSseConnectArn() => this.SseConnectArn != null;

        /// <summary>
        /// Gets and sets the property SseConnectId. 
        /// <para>
        /// The ID of the SSE connect.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 50)]
        public string SseConnectId { get; set; }

        /// <summary>
        /// Checks to see if the SseConnectId property is set.
        /// </summary>
        internal bool IsSetSseConnectId() => this.SseConnectId != null;

        /// <summary>
        /// Gets and sets the property SseRegions. 
        /// <para>
        /// The Regions where the SSE connect peers with the SSE provider, and the peer health
        /// in each Region.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 2, Max = 30)]
        public List<SseConnectSseRegion> SseRegions { get; set; } = AWSConfigs.InitializeCollections ? new List<SseConnectSseRegion>() : null;

        /// <summary>
        /// Checks to see if the SseRegions property is set.
        /// </summary>
        internal bool IsSetSseRegions() => this.SseRegions != null && (this.SseRegions.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property SseVendor. 
        /// <para>
        /// The SSE provider.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string SseVendor { get; set; }

        /// <summary>
        /// Checks to see if the SseVendor property is set.
        /// </summary>
        internal bool IsSetSseVendor() => this.SseVendor != null;

        /// <summary>
        /// Gets and sets the property State. 
        /// <para>
        /// The state of the SSE connect. Valid values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>CREATING</c> – The SSE connect is being created.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>AVAILABLE</c> – The SSE connect is available for use.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>UPDATING</c> – An update is in progress.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>FAILED</c> – The operation didn't complete.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>DELETING</c> – The SSE connect is being deleted.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>DELETED</c> – The SSE connect was deleted.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public SseConnectState State { get; set; }

        /// <summary>
        /// Checks to see if the State property is set.
        /// </summary>
        internal bool IsSetState() => this.State != null;

        /// <summary>
        /// Gets and sets the property Tags. 
        /// <para>
        /// The tags associated with the SSE connect.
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

        /// <summary>
        /// Gets and sets the property UpdatedAt. 
        /// <para>
        /// The timestamp when the SSE connect was last updated.
        /// </para>
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Checks to see if the UpdatedAt property is set.
        /// </summary>
        internal bool IsSetUpdatedAt() => this.UpdatedAt.HasValue;
    }
}
