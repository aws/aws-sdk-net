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

namespace Amazon.PartnerCentralAnalytics.Model
{
    /// <summary>
    /// A summary of a data subscription.
    /// </summary>
    public partial class DataSubscriptionSummary
    {
        /// <summary>
        /// Gets and sets the property DataSubscriptionIdentifier.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 1023)]
        public string DataSubscriptionIdentifier { get; set; }

        /// <summary>
        /// Checks to see if the DataSubscriptionIdentifier property is set.
        /// </summary>
        internal bool IsSetDataSubscriptionIdentifier() => this.DataSubscriptionIdentifier != null;

        /// <summary>
        /// Gets and sets the property DatasetName.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 256)]
        public string DatasetName { get; set; }

        /// <summary>
        /// Checks to see if the DatasetName property is set.
        /// </summary>
        internal bool IsSetDatasetName() => this.DatasetName != null;

        /// <summary>
        /// Gets and sets the property DeliveredThrough. The extract date through which data has
        /// been delivered to your bucket. Same value as deliveryCompleteness; prefer this member.
        /// Absent until the first successful delivery.
        /// </summary>
        public DateTime? DeliveredThrough { get; set; }

        /// <summary>
        /// Checks to see if the DeliveredThrough property is set.
        /// </summary>
        internal bool IsSetDeliveredThrough() => this.DeliveredThrough.HasValue;

        /// <summary>
        /// Gets and sets the property DeliveryState. The delivery state of the subscription,
        /// summarizing whether data is arriving in your bucket as expected. See DeliveryState
        /// for what each value means. Absent when the service cannot determine it.
        /// </summary>
        public DeliveryState DeliveryState { get; set; }

        /// <summary>
        /// Checks to see if the DeliveryState property is set.
        /// </summary>
        internal bool IsSetDeliveryState() => this.DeliveryState != null;

        /// <summary>
        /// Gets and sets the property DeliveryStateMessage. A message that explains the delivery
        /// state. Present when deliveryState is ACTION_NEEDED, where it describes why the last
        /// write to your bucket was refused so you can fix the bucket policy or KMS key.
        /// </summary>
        [AWSProperty(Max = 2048)]
        public string DeliveryStateMessage { get; set; }

        /// <summary>
        /// Checks to see if the DeliveryStateMessage property is set.
        /// </summary>
        internal bool IsSetDeliveryStateMessage() => this.DeliveryStateMessage != null;

        /// <summary>
        /// Gets and sets the property InitialDeliveryProgress. How far the first fill of the
        /// dataset's history has progressed. Present only when deliveryState is INITIAL_DELIVERY.
        /// </summary>
        public InitialDeliveryProgress InitialDeliveryProgress { get; set; }

        /// <summary>
        /// Checks to see if the InitialDeliveryProgress property is set.
        /// </summary>
        internal bool IsSetInitialDeliveryProgress() => this.InitialDeliveryProgress != null;

        /// <summary>
        /// Gets and sets the property LastDeliveryTime. When the most recent delivery cycle finished.
        /// Absent until a delivery cycle has finished.
        /// </summary>
        public DateTime? LastDeliveryTime { get; set; }

        /// <summary>
        /// Checks to see if the LastDeliveryTime property is set.
        /// </summary>
        internal bool IsSetLastDeliveryTime() => this.LastDeliveryTime.HasValue;
    }
}
