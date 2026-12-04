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

namespace Amazon.MarketplaceReporting.Model
{
    /// <summary>
    /// This is the response object from the GetDataSubscription operation.
    /// </summary>
    public partial class GetDataSubscriptionResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property CreateTimestamp. When the subscription was created.
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? CreateTimestamp { get; set; }

        /// <summary>
        /// Checks to see if the CreateTimestamp property is set.
        /// </summary>
        internal bool IsSetCreateTimestamp() => this.CreateTimestamp.HasValue;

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
        /// Gets and sets the property DatasetIdentifier.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 1023)]
        public string DatasetIdentifier { get; set; }

        /// <summary>
        /// Checks to see if the DatasetIdentifier property is set.
        /// </summary>
        internal bool IsSetDatasetIdentifier() => this.DatasetIdentifier != null;

        /// <summary>
        /// Gets and sets the property DeleteTimestamp. When the subscription was deleted. Present
        /// only on deleted subscriptions.
        /// </summary>
        public DateTime? DeleteTimestamp { get; set; }

        /// <summary>
        /// Checks to see if the DeleteTimestamp property is set.
        /// </summary>
        internal bool IsSetDeleteTimestamp() => this.DeleteTimestamp.HasValue;

        /// <summary>
        /// Gets and sets the property DeliveryCompleteness. The extract date through which data
        /// has been delivered. Absent until the first successful delivery.
        /// </summary>
        public DateTime? DeliveryCompleteness { get; set; }

        /// <summary>
        /// Checks to see if the DeliveryCompleteness property is set.
        /// </summary>
        internal bool IsSetDeliveryCompleteness() => this.DeliveryCompleteness.HasValue;

        /// <summary>
        /// Gets and sets the property DeliveryMethod.
        /// </summary>
        [AWSProperty(Required = true)]
        public DeliveryMethod DeliveryMethod { get; set; }

        /// <summary>
        /// Checks to see if the DeliveryMethod property is set.
        /// </summary>
        internal bool IsSetDeliveryMethod() => this.DeliveryMethod != null;

        /// <summary>
        /// Gets and sets the property DeliveryStatus. The lifecycle state of the subscription.
        /// </summary>
        [AWSProperty(Required = true)]
        public DeliveryStatus DeliveryStatus { get; set; }

        /// <summary>
        /// Checks to see if the DeliveryStatus property is set.
        /// </summary>
        internal bool IsSetDeliveryStatus() => this.DeliveryStatus != null;

        /// <summary>
        /// Gets and sets the property DeliveryStatusMessage. Additional detail about the delivery
        /// status, when available.
        /// </summary>
        [AWSProperty(Max = 2048)]
        public string DeliveryStatusMessage { get; set; }

        /// <summary>
        /// Checks to see if the DeliveryStatusMessage property is set.
        /// </summary>
        internal bool IsSetDeliveryStatusMessage() => this.DeliveryStatusMessage != null;

        /// <summary>
        /// Gets and sets the property KmsKeyArn.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 2048)]
        public string KmsKeyArn { get; set; }

        /// <summary>
        /// Checks to see if the KmsKeyArn property is set.
        /// </summary>
        internal bool IsSetKmsKeyArn() => this.KmsKeyArn != null;

        /// <summary>
        /// Gets and sets the property S3Arn.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 2048)]
        public string S3Arn { get; set; }

        /// <summary>
        /// Checks to see if the S3Arn property is set.
        /// </summary>
        internal bool IsSetS3Arn() => this.S3Arn != null;
    }
}
