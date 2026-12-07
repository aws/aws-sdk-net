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
    /// Container for the parameters to the CreateDataSubscription operation. Creates a data
    /// subscription that delivers a partner analytics dataset to an S3 bucket in the caller's
    /// AWS account on a schedule. The delivery destination is validated before the subscription
    /// is created: the service performs a test write to the bucket as its delivery principal
    /// using the supplied KMS key. Subscriptions are immutable; delete and recreate to change
    /// one.
    /// </summary>
    public partial class CreateDataSubscriptionRequest : AmazonPartnerCentralAnalyticsRequest
    {
        /// <summary>
        /// Gets and sets the property Catalog. The catalog the subscription belongs to.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 250)]
        public string Catalog { get; set; }

        /// <summary>
        /// Checks to see if the Catalog property is set.
        /// </summary>
        internal bool IsSetCatalog() => this.Catalog != null;

        /// <summary>
        /// Gets and sets the property ClientToken. A unique, case-sensitive identifier that ensures
        /// the idempotency of the request. Reusing a token within 24 hours with the same parameters
        /// returns the original subscription; reusing it with different parameters is rejected.
        /// </summary>
        [AWSProperty(Min = 1, Max = 128)]
        public string ClientToken { get; set; }

        /// <summary>
        /// Checks to see if the ClientToken property is set.
        /// </summary>
        internal bool IsSetClientToken() => this.ClientToken != null;

        /// <summary>
        /// Gets and sets the property DatasetName. The name of the dataset to subscribe to.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 256)]
        public string DatasetName { get; set; }

        /// <summary>
        /// Checks to see if the DatasetName property is set.
        /// </summary>
        internal bool IsSetDatasetName() => this.DatasetName != null;

        /// <summary>
        /// Gets and sets the property DeliveryMethod. How the dataset is delivered.
        /// </summary>
        [AWSProperty(Required = true)]
        public DeliveryMethod DeliveryMethod { get; set; }

        /// <summary>
        /// Checks to see if the DeliveryMethod property is set.
        /// </summary>
        internal bool IsSetDeliveryMethod() => this.DeliveryMethod != null;

        /// <summary>
        /// Gets and sets the property KmsKeyArn. The ARN of the caller-owned KMS key used to
        /// encrypt delivered objects.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 2048)]
        public string KmsKeyArn { get; set; }

        /// <summary>
        /// Checks to see if the KmsKeyArn property is set.
        /// </summary>
        internal bool IsSetKmsKeyArn() => this.KmsKeyArn != null;

        /// <summary>
        /// Gets and sets the property S3Arn. The ARN of the S3 bucket in the caller's account
        /// that receives deliveries.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 2048)]
        public string S3Arn { get; set; }

        /// <summary>
        /// Checks to see if the S3Arn property is set.
        /// </summary>
        internal bool IsSetS3Arn() => this.S3Arn != null;

        /// <summary>
        /// Gets and sets the property Tags. Optional tags to apply to the subscription at creation
        /// (tag-on-create). Up to 50 tags; key length 1-128, value length 0-256; keys beginning
        /// with the reserved `aws:` prefix are rejected. The backend authorizes the tags (aws:RequestTag
        /// / aws:TagKeys) and registers them with Tagris as part of the create.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 50)]
        public Dictionary<string, string> Tags { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, string>() : null;

        /// <summary>
        /// Checks to see if the Tags property is set.
        /// </summary>
        internal bool IsSetTags() => this.Tags != null && (this.Tags.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
