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
    /// This is the response object from the PutIntelligenceConfiguration operation.
    /// </summary>
    public partial class PutIntelligenceConfigurationResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property AccountId. The AWS account ID this configuration applies
        /// to.
        /// </summary>
        [AWSProperty(Required = true, Min = 12, Max = 12)]
        public string AccountId { get; set; }

        /// <summary>
        /// Checks to see if the AccountId property is set.
        /// </summary>
        internal bool IsSetAccountId() => this.AccountId != null;

        /// <summary>
        /// Gets and sets the property AutoInvestigations. The automatic-investigation entries
        /// for the account in this Region. Absent or empty means automatic investigations are
        /// off. Observations is in preview release and is subject to change.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 1)]
        public List<AutoInvestigationEntry> AutoInvestigations { get; set; } = AWSConfigs.InitializeCollections ? new List<AutoInvestigationEntry>() : null;

        /// <summary>
        /// Checks to see if the AutoInvestigations property is set.
        /// </summary>
        internal bool IsSetAutoInvestigations() => this.AutoInvestigations != null && (this.AutoInvestigations.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property CreatedAt. ISO-8601 timestamp of initial creation.
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Checks to see if the CreatedAt property is set.
        /// </summary>
        internal bool IsSetCreatedAt() => this.CreatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property IntelligenceEnabled. Whether Observations, which detects
        /// anomalies and correlates them into observations, is enabled for the account. It is
        /// false when the account has not enabled it. Observations is in preview release and
        /// is subject to change.
        /// </summary>
        public bool? IntelligenceEnabled { get; set; }

        /// <summary>
        /// Checks to see if the IntelligenceEnabled property is set.
        /// </summary>
        internal bool IsSetIntelligenceEnabled() => this.IntelligenceEnabled.HasValue;

        /// <summary>
        /// Gets and sets the property KmsKeyArn. The currently active KMS key ARN for customer-managed
        /// encryption, if configured.
        /// </summary>
        [AWSProperty(Min = 1, Max = 2048)]
        public string KmsKeyArn { get; set; }

        /// <summary>
        /// Checks to see if the KmsKeyArn property is set.
        /// </summary>
        internal bool IsSetKmsKeyArn() => this.KmsKeyArn != null;

        /// <summary>
        /// Gets and sets the property NotificationTargets. The destinations Intelligence notifications
        /// are sent to. Every entry carries its service-assigned targetId. Observations is in
        /// preview release and is subject to change.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 10)]
        public List<IntelligenceNotificationTargetEntry> NotificationTargets { get; set; } = AWSConfigs.InitializeCollections ? new List<IntelligenceNotificationTargetEntry>() : null;

        /// <summary>
        /// Checks to see if the NotificationTargets property is set.
        /// </summary>
        internal bool IsSetNotificationTargets() => this.NotificationTargets != null && (this.NotificationTargets.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property UpdatedAt. ISO-8601 timestamp of the last update.
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Checks to see if the UpdatedAt property is set.
        /// </summary>
        internal bool IsSetUpdatedAt() => this.UpdatedAt.HasValue;
    }
}
