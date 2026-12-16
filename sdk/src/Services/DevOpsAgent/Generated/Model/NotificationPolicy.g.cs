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

namespace Amazon.DevOpsAgent.Model
{
    /// <summary>
    /// Controls the notifications that AWS DevOps Agent posts to an integration: whether
    /// it posts, and which investigations it posts. An association without a notification
    /// policy receives every notification.
    /// </summary>
    public partial class NotificationPolicy
    {
        /// <summary>
        /// Gets and sets the property Delivery. 
        /// <para>
        /// Whether AWS DevOps Agent posts notifications to the integration. <c>DISABLED</c> stops
        /// investigation updates, mitigation updates, custom agent notifications and triage notices.
        /// If you omit this field, notifications are on.
        /// </para>
        /// </summary>
        public NotificationDeliveryStatus Delivery { get; set; }

        /// <summary>
        /// Checks to see if the Delivery property is set.
        /// </summary>
        internal bool IsSetDelivery() => this.Delivery != null;

        /// <summary>
        /// Gets and sets the property Filter. 
        /// <para>
        /// Chooses which investigations post to the integration. A post goes to the integration
        /// only when it matches every field that you set. If you omit this field, every investigation
        /// posts. The filter doesn't apply to custom agent notifications.
        /// </para>
        /// </summary>
        public NotificationFilter Filter { get; set; }

        /// <summary>
        /// Checks to see if the Filter property is set.
        /// </summary>
        internal bool IsSetFilter() => this.Filter != null;
    }
}
