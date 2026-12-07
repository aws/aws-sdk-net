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

namespace Amazon.CertificateManager.Model
{
    /// <summary>
    /// Certificate expiry notifications for the organization. A notification is sent at the
    /// chosen Frequency for each certificate that is not expired or revoked and whose NotAfter
    /// is within LeadTimeDays. With Enabled true, the topic must be a standard (non-FIFO)
    /// Amazon SNS topic in the management account and the home Region. It must also be in
    /// the partition of the endpoint you call. PutInventoryConfiguration checks only the
    /// ARN. Each save with Enabled true verifies the topic again after the call returns.
    /// Nothing is delivered until LastDeliveryStatus is VERIFIED. Notifications are sent
    /// only while inventory Status is ENABLED. The setting is returned as saved.
    /// </summary>
    public partial class InventoryExpiryNotification
    {
        /// <summary>
        /// Gets and sets the property Channel. Where notifications are delivered. Set together
        /// with TopicArn.
        /// </summary>
        public InventoryNotificationChannel Channel { get; set; }

        /// <summary>
        /// Checks to see if the Channel property is set.
        /// </summary>
        internal bool IsSetChannel() => this.Channel != null;

        /// <summary>
        /// Gets and sets the property Enabled. Whether notifications are sent. Defaults to false.
        /// When true, Channel and TopicArn are required.
        /// </summary>
        public bool? Enabled { get; set; }

        /// <summary>
        /// Checks to see if the Enabled property is set.
        /// </summary>
        internal bool IsSetEnabled() => this.Enabled.HasValue;

        /// <summary>
        /// Gets and sets the property Frequency. How often a notification is sent for a certificate
        /// within LeadTimeDays. Defaults to ONCE.
        /// </summary>
        public InventoryNotificationFrequency Frequency { get; set; }

        /// <summary>
        /// Checks to see if the Frequency property is set.
        /// </summary>
        internal bool IsSetFrequency() => this.Frequency != null;

        /// <summary>
        /// Gets and sets the property LeadTimeDays. Days before NotAfter that notifications start:
        /// 7, 30, 60, or 90. Defaults to 7.
        /// </summary>
        [AWSProperty(Min = 7, Max = 90)]
        public int? LeadTimeDays { get; set; }

        /// <summary>
        /// Checks to see if the LeadTimeDays property is set.
        /// </summary>
        internal bool IsSetLeadTimeDays() => this.LeadTimeDays.HasValue;

        /// <summary>
        /// Gets and sets the property TopicArn. The Amazon SNS topic to publish to. Set together
        /// with Channel.
        /// </summary>
        [AWSProperty(Min = 1, Max = 1024)]
        public string TopicArn { get; set; }

        /// <summary>
        /// Checks to see if the TopicArn property is set.
        /// </summary>
        internal bool IsSetTopicArn() => this.TopicArn != null;
    }
}
