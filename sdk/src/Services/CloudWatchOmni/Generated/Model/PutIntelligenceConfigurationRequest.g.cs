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
    /// Container for the parameters to the PutIntelligenceConfiguration operation. Creates
    /// or updates the intelligence configuration for the calling account in the current Region.
    /// The account is the account of the caller's credentials; the request does not name
    /// it. Set intelligenceEnabled to true to enable Observations, or to false to disable
    /// it. A request that sets no setting fails with ValidationException. Each setting that
    /// the request sends replaces the stored value, and each setting that it omits stays
    /// unchanged. An automatic-investigation entry for the stored integration sent without
    /// minimumSeverity keeps the stored minimumSeverity. The service does not check whether
    /// the configuration changed after the caller last read it. The request carries no version,
    /// so a request based on an earlier GetIntelligenceConfiguration response replaces any
    /// change saved after that read, and no error is returned. One exception is a notification
    /// target sent with a targetId that is no longer stored, for example because another
    /// save removed it, which fails with ValidationException. ConflictException means only
    /// that another update was saved while this request was being processed, after the service
    /// read the configuration for this request and before it saved the result. The service
    /// checks for such a change to the notification targets when the request carries notificationTargets,
    /// to the automatic-investigation entries when it carries autoInvestigations, and to
    /// the KMS key when it sets a new key or removes the key. A request that adds a notification
    /// target or changes its filter also fails with ConflictException if Observations is
    /// turned off while the request is being processed. Other updates saved while the request
    /// is being processed can also cause ConflictException. When the request fails with ConflictException,
    /// nothing is saved. To lower the chance of replacing another caller's change, call GetIntelligenceConfiguration
    /// right before saving, and omit each setting that you do not mean to change. The service
    /// does not use clientToken to recognize a retry, so a retried request is processed again
    /// like a new one (see clientToken).
    /// </summary>
    public partial class PutIntelligenceConfigurationRequest : AmazonCloudWatchOmniRequest
    {
        /// <summary>
        /// Gets and sets the property AutoInvestigations. The automatic-investigation entries
        /// for the account in this Region. Omit it to leave the stored entries unchanged, send
        /// an empty list to turn automatic investigations off, and send any other list to replace
        /// the stored entries in full. An entry for the stored integration sent without minimumSeverity
        /// keeps the stored minimumSeverity. Each entry names the ARN of an active AWS DevOps
        /// Agent integration in the account and Region. For each entry that the request adds,
        /// or whose integration or effective minimumSeverity it changes, the caller needs permission
        /// to view and to invoke that integration. At most one entry is accepted, and it covers
        /// the entire account. If any check fails, the request fails and nothing is stored. If
        /// the stored entries change while the request is being saved, the request fails with
        /// ConflictException and nothing is stored, so the caller reads the configuration again
        /// and retries. There is no version member to send for these entries: the service compares
        /// against the entries it read for this request. Observations is in preview release and
        /// is subject to change.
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
        /// Gets and sets the property ClientToken. A token that identifies the request: 1 to
        /// 64 printable ASCII characters, with no spaces. For this operation, the token does
        /// not make a retry safe: the service checks only its format, and does not store the
        /// token or compare it with earlier requests, so a request sent again with the same token
        /// is processed again as a new request, not answered with the first result. Sending the
        /// same settings again saves them again, and a notification target sent without a targetId
        /// is added again with a new targetId. A retry fails with ConflictException only if another
        /// update of the configuration is saved while the retry is being processed. To find out
        /// whether an earlier attempt was saved, call GetIntelligenceConfiguration.
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string ClientToken { get; set; }

        /// <summary>
        /// Checks to see if the ClientToken property is set.
        /// </summary>
        internal bool IsSetClientToken() => this.ClientToken != null;

        /// <summary>
        /// Gets and sets the property IntelligenceEnabled. Whether to enable Observations, which
        /// detects anomalies and correlates them into observations, for the calling account.
        /// Set it to true to enable and to false to disable. Observations is in preview release
        /// and is subject to change.
        /// </summary>
        public bool? IntelligenceEnabled { get; set; }

        /// <summary>
        /// Checks to see if the IntelligenceEnabled property is set.
        /// </summary>
        internal bool IsSetIntelligenceEnabled() => this.IntelligenceEnabled.HasValue;

        /// <summary>
        /// Gets and sets the property KmsKeyArn. Optional KMS key ARN to configure customer-managed
        /// encryption for anomaly data. The key must be in the calling account and in the current
        /// Region. A key in another account or another Region fails with ValidationException
        /// and nothing is saved.
        /// </summary>
        [AWSProperty(Min = 1, Max = 2048)]
        public string KmsKeyArn { get; set; }

        /// <summary>
        /// Checks to see if the KmsKeyArn property is set.
        /// </summary>
        internal bool IsSetKmsKeyArn() => this.KmsKeyArn != null;

        /// <summary>
        /// Gets and sets the property NotificationTargets. The destinations Intelligence notifications
        /// are sent to. Omit it to leave the stored targets unchanged, send an empty list to
        /// remove all targets, and send any other list to replace the stored list in full. Send
        /// a new entry without a targetId; the service assigns one. For an existing entry, echo
        /// its targetId and its target, including metadata, unchanged; its filter may change.
        /// Every write that changes the list re-validates all of its targets, and if any target
        /// fails, the request fails with ValidationException and nothing is stored. A save that
        /// adds a target, or changes the filter of a stored target, needs Intelligence already
        /// enabled on the account and not turned off by the same request, permission to view
        /// observations (cloudwatch:ListObservations), and kms:Decrypt on the configuration's
        /// customer managed key when one is set. A save that adds a slack or pagerduty target,
        /// or changes its filter, also needs cloudwatch:InvokeIntegration on its integration.
        /// A save that adds an sns target also needs sns:GetTopicAttributes on its topic. Removing
        /// targets and sending an empty list need none of these. The list replaces the targets
        /// stored when the service reads the configuration for this request, so of two requests
        /// that change the targets one after the other, the later one replaces the list the earlier
        /// one saved. If the stored targets change while the request is being saved, the request
        /// fails with ConflictException and nothing is stored, so the caller reads the configuration
        /// again and retries. There is no version member to send for the targets: the service
        /// compares against the targets it read for this request. Observations is in preview
        /// release and is subject to change.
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
        /// Gets and sets the property RemoveKmsKey. Set to true to disassociate the configured
        /// KMS key. Mutually exclusive with kmsKeyArn; the service returns ValidationException
        /// if both are provided.
        /// </summary>
        public bool? RemoveKmsKey { get; set; }

        /// <summary>
        /// Checks to see if the RemoveKmsKey property is set.
        /// </summary>
        internal bool IsSetRemoveKmsKey() => this.RemoveKmsKey.HasValue;
    }
}
