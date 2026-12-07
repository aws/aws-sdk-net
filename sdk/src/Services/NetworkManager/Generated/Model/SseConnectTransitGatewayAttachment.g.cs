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
    /// Describes an attachment between an SSE connect and a transit gateway.
    /// </summary>
    public partial class SseConnectTransitGatewayAttachment
    {
        /// <summary>
        /// Gets and sets the property CreatedAt. 
        /// <para>
        /// The timestamp when the attachment was created.
        /// </para>
        /// </summary>
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Checks to see if the CreatedAt property is set.
        /// </summary>
        internal bool IsSetCreatedAt() => this.CreatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property OwnerAccountId. 
        /// <para>
        /// The ID of the account that owns the attachment.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 12, Max = 12)]
        public string OwnerAccountId { get; set; }

        /// <summary>
        /// Checks to see if the OwnerAccountId property is set.
        /// </summary>
        internal bool IsSetOwnerAccountId() => this.OwnerAccountId != null;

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
        /// Gets and sets the property SseConnectTransitGatewayAttachmentArn. 
        /// <para>
        /// The ARN of the SSE connect transit gateway attachment.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 500)]
        public string SseConnectTransitGatewayAttachmentArn { get; set; }

        /// <summary>
        /// Checks to see if the SseConnectTransitGatewayAttachmentArn property is set.
        /// </summary>
        internal bool IsSetSseConnectTransitGatewayAttachmentArn() => this.SseConnectTransitGatewayAttachmentArn != null;

        /// <summary>
        /// Gets and sets the property SseConnectTransitGatewayAttachmentId. 
        /// <para>
        /// The ID of the SSE connect transit gateway attachment.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 50)]
        public string SseConnectTransitGatewayAttachmentId { get; set; }

        /// <summary>
        /// Checks to see if the SseConnectTransitGatewayAttachmentId property is set.
        /// </summary>
        internal bool IsSetSseConnectTransitGatewayAttachmentId() => this.SseConnectTransitGatewayAttachmentId != null;

        /// <summary>
        /// Gets and sets the property State. 
        /// <para>
        /// The state of the attachment. Valid values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>CREATING</c> – The attachment is being created.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>PENDING_ATTACHMENT_ACCEPTANCE</c> – The transit gateway owner must accept the
        /// attachment.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>AVAILABLE</c> – The attachment is available for routing.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>UPDATING</c> – An update is in progress.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>FAILED</c> – The attachment couldn't be created or updated.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>REJECTED</c> – The transit gateway owner rejected the attachment.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>DELETING</c> – The attachment is being deleted.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>DELETED</c> – The attachment was deleted.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public SseConnectTransitGatewayAttachmentState State { get; set; }

        /// <summary>
        /// Checks to see if the State property is set.
        /// </summary>
        internal bool IsSetState() => this.State != null;

        /// <summary>
        /// Gets and sets the property StateReason. 
        /// <para>
        /// The reason for the current state of the attachment, if available.
        /// </para>
        /// </summary>
        public SseConnectTransitGatewayAttachmentStateReason StateReason { get; set; }

        /// <summary>
        /// Checks to see if the StateReason property is set.
        /// </summary>
        internal bool IsSetStateReason() => this.StateReason != null;

        /// <summary>
        /// Gets and sets the property Tags. 
        /// <para>
        /// The tags associated with the attachment.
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
        /// Gets and sets the property TransitGatewayArn. 
        /// <para>
        /// The ARN of the transit gateway.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 500)]
        public string TransitGatewayArn { get; set; }

        /// <summary>
        /// Checks to see if the TransitGatewayArn property is set.
        /// </summary>
        internal bool IsSetTransitGatewayArn() => this.TransitGatewayArn != null;

        /// <summary>
        /// Gets and sets the property TransitGatewayAttachmentId. 
        /// <para>
        /// The ID of the underlying transit gateway attachment. Use this ID to accept or reject
        /// the attachment and to configure transit gateway route table association and propagation.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 50)]
        public string TransitGatewayAttachmentId { get; set; }

        /// <summary>
        /// Checks to see if the TransitGatewayAttachmentId property is set.
        /// </summary>
        internal bool IsSetTransitGatewayAttachmentId() => this.TransitGatewayAttachmentId != null;

        /// <summary>
        /// Gets and sets the property UpdatedAt. 
        /// <para>
        /// The timestamp when the attachment was last updated.
        /// </para>
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Checks to see if the UpdatedAt property is set.
        /// </summary>
        internal bool IsSetUpdatedAt() => this.UpdatedAt.HasValue;
    }
}
