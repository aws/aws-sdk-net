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

namespace Amazon.S3.Model
{
    /// <summary>
    /// This is the response object from the GetBucketNotification operation.
    /// </summary>
    public partial class GetBucketNotificationResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property EventBridgeConfiguration. 
        /// <para>
        /// Enables delivery of events to Amazon EventBridge.
        /// </para>
        /// </summary>
        public EventBridgeConfiguration EventBridgeConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the EventBridgeConfiguration property is set.
        /// </summary>
        internal bool IsSetEventBridgeConfiguration() => this.EventBridgeConfiguration != null;

        /// <summary>
        /// Gets and sets the property LambdaFunctionConfigurations. 
        /// <para>
        /// Describes the Lambda functions to invoke and the events for which to invoke them.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<LambdaFunctionConfiguration> LambdaFunctionConfigurations { get; set; } = AWSConfigs.InitializeCollections ? new List<LambdaFunctionConfiguration>() : null;

        /// <summary>
        /// Checks to see if the LambdaFunctionConfigurations property is set.
        /// </summary>
        internal bool IsSetLambdaFunctionConfigurations() => this.LambdaFunctionConfigurations != null && (this.LambdaFunctionConfigurations.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property QueueConfigurations. 
        /// <para>
        /// The Amazon Simple Queue Service queues to publish messages to and the events for which
        /// to publish messages.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<QueueConfiguration> QueueConfigurations { get; set; } = AWSConfigs.InitializeCollections ? new List<QueueConfiguration>() : null;

        /// <summary>
        /// Checks to see if the QueueConfigurations property is set.
        /// </summary>
        internal bool IsSetQueueConfigurations() => this.QueueConfigurations != null && (this.QueueConfigurations.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property TopicConfigurations. 
        /// <para>
        /// The topic to which notifications are sent and the events for which notifications are
        /// generated.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<TopicConfiguration> TopicConfigurations { get; set; } = AWSConfigs.InitializeCollections ? new List<TopicConfiguration>() : null;

        /// <summary>
        /// Checks to see if the TopicConfigurations property is set.
        /// </summary>
        internal bool IsSetTopicConfigurations() => this.TopicConfigurations != null && (this.TopicConfigurations.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
