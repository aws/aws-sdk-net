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

namespace Amazon.CloudWatchOmni.Model
{
    /// <summary>
    /// This data type is part of Observations, which is in preview release for Amazon CloudWatch
    /// Omni and is subject to change. A destination for Intelligence notifications.
    /// </summary>
    public partial class IntelligenceNotificationTarget
    {
        /// <summary>
        /// Gets and sets the property Arn. For slack and pagerduty, the ARN of the connected
        /// integration, as returned by ListIntegrations, in the account and Region of the configuration.
        /// This is the integration ARN, not a channel or service ARN. For sns, the ARN of a standard
        /// SNS topic in the same partition and Region, in any account. At most 1011 characters,
        /// the AWS-wide ARN limit.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 1011)]
        public string Arn { get; set; }

        /// <summary>
        /// Checks to see if the Arn property is set.
        /// </summary>
        internal bool IsSetArn() => this.Arn != null;

        /// <summary>
        /// Gets and sets the property Metadata. Target-specific metadata. The accepted keys depend
        /// on type, and any other key is rejected with ValidationException. - slack: channel
        /// (required), the Slack channel name, and channelId (optional), the Slack channel identifier.
        /// When a target is added, the service resolves the channel name to its identifier and
        /// stores it as channelId, and notifications are posted to that identifier, so renaming
        /// the channel does not break the target. A channel the integration's app cannot see
        /// is rejected. A channelId sent with a new target must identify the named channel. No
        /// other key is accepted. - pagerduty: service_name (required), the exact, case-sensitive
        /// name of the PagerDuty service or event orchestration to page, and the optional keys
        /// serviceId (the PagerDuty service identifier), class, group, and component. No other
        /// key is accepted. - sns: absent or empty. No key is accepted.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 20)]
        public Dictionary<string, string> Metadata { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, string>() : null;

        /// <summary>
        /// Checks to see if the Metadata property is set.
        /// </summary>
        internal bool IsSetMetadata() => this.Metadata != null && (this.Metadata.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Type. The kind of destination.
        /// </summary>
        [AWSProperty(Required = true)]
        public IntelligenceNotificationTargetType Type { get; set; }

        /// <summary>
        /// Checks to see if the Type property is set.
        /// </summary>
        internal bool IsSetType() => this.Type != null;
    }
}
