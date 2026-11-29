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
    /// Container for the parameters to the PutInventoryConfiguration operation. Sets the
    /// organization's configuration for Certificate inventory for organizations, and returns
    /// it. The certificate inventory is the set of certificates observed in the organization's
    /// accounts. The first call with Status ENABLED creates the configuration. The Region
    /// of that call becomes the home Region, and later calls must be made there. Setup in
    /// the organization's accounts continues after the call returns. To follow it, read ProvisioningStatus
    /// with GetInventoryConfiguration. The caller must be the organization's management account
    /// or its delegated administrator in AWS Organizations. Otherwise, the operation returns
    /// AccessDeniedException. The first call starts the organization's AWS Certificate Manager
    /// (ACM) plan (Essentials or Pro), so only the management account can make it. A delegated
    /// administrator can make later calls as soon as it is registered. The call does not
    /// require that AWS Organizations trusted access is on, that all features are enabled
    /// in the organization, or that a delegated administrator is registered. Setup requires
    /// them. If a requirement is not met, GetInventoryConfiguration shows ProvisioningStatus
    /// FAILED, with a reason code and a message. The operation returns ConflictException
    /// for these calls: - A first call with Status DISABLED. - A call from a Region other
    /// than the home Region. - A call while a previous change is still being set up, unless
    /// it repeats the stored configuration. DataRetentionDays is not kept when you omit it.
    /// A call without it sets retention to 90 days, even if a different value is stored.
    /// LifecycleManagement turns Certificate actions for organizations on or off. Certificate
    /// actions are the operations that act on certificates and certificate authorities in
    /// the organization's member accounts. Omit LifecycleManagement to keep the stored value.
    /// The first call can turn certificate actions on, and no registered delegated administrator
    /// is needed. Status DISABLED also turns certificate actions off. Turning them on while
    /// Status is DISABLED returns ValidationException. To follow setup in the member accounts,
    /// read LifecycleManagement.ProvisioningStatus with GetInventoryConfiguration. ExpiryNotification
    /// sets certificate expiry notifications. Omit it to keep the stored setting, or set
    /// Enabled to false to turn notifications off. With Enabled true, Channel and TopicArn
    /// are required. The topic must be a standard (non-FIFO) Amazon SNS topic in the management
    /// account and the home Region. It must also be in the partition of the endpoint you
    /// call. Otherwise, the operation returns ValidationException. Each save with Enabled
    /// true verifies the topic again after the call returns. To follow it, read LastDeliveryStatus
    /// with GetInventoryConfiguration. A call that repeats the stored configuration returns
    /// it, even while a previous change is still being set up. To retry a failed setup, repeat
    /// the call with Status ENABLED after ProvisioningStatus is FAILED. With ExpiryNotification
    /// Enabled true, a repeated call also verifies the topic again. InventoryTier names the
    /// organization's ACM plan: Essentials or Pro. It is optional. Omit it to keep the current
    /// plan. While the organization has no plan, such as on the first call, a call with Status
    /// ENABLED must name one. Otherwise, it returns ValidationException. With Status ENABLED,
    /// the named plan is the plan to subscribe to. The first plan and a higher plan take
    /// effect immediately. A lower plan takes effect at the end of the billing period. With
    /// Status DISABLED, InventoryTier is ignored. Certificate actions turn off immediately.
    /// The plan ends at the end of the billing period, and collection stays on until then.
    /// Repeating the DISABLED call before then does not change the plan again. If the organization
    /// has no plan, a DISABLED call turns collection off immediately. Until the plan ends,
    /// a Status ENABLED call that omits InventoryTier leaves the end in place. To read the
    /// scheduled end, use InventoryTierConfiguration.ScheduledChange in GetInventoryConfiguration.
    /// A call that names the ending plan returns ConflictException. A call that names the
    /// other plan replaces the scheduled end with that plan. A scheduled downgrade cannot
    /// be taken back either. While one is scheduled, a call that names the plan in effect
    /// returns ConflictException. Only the management account can start, change, or end the
    /// plan. A delegated administrator call that would do so returns AccessDeniedException.
    /// A delegated administrator call succeeds when it omits InventoryTier or names the plan
    /// last requested. While the plan is scheduled to end, there is no requested plan, so
    /// a delegated administrator call that names any plan returns AccessDeniedException.
    /// The response does not include the plan. Read InventoryTierConfiguration with GetInventoryConfiguration,
    /// which can take a few seconds to show a change.
    /// </summary>
    public partial class PutInventoryConfigurationRequest : AmazonCertificateManagerRequest
    {
        /// <summary>
        /// Gets and sets the property AccountScope. The accounts to collect from.
        /// </summary>
        [AWSProperty(Required = true)]
        public AccountScope AccountScope { get; set; }

        /// <summary>
        /// Checks to see if the AccountScope property is set.
        /// </summary>
        internal bool IsSetAccountScope() => this.AccountScope != null;

        /// <summary>
        /// Gets and sets the property DataRetentionDays. How many days inventory data is kept,
        /// 90 to 365. When omitted, retention is set to 90 days, even if a different value is
        /// stored.
        /// </summary>
        [AWSProperty(Min = 90, Max = 365)]
        public int? DataRetentionDays { get; set; }

        /// <summary>
        /// Checks to see if the DataRetentionDays property is set.
        /// </summary>
        internal bool IsSetDataRetentionDays() => this.DataRetentionDays.HasValue;

        /// <summary>
        /// Gets and sets the property ExpiryNotification. Certificate expiry notifications. Omit
        /// it to keep the stored setting. Set Enabled to false to turn notifications off. Members
        /// you leave out of ExpiryNotification take their defaults.
        /// </summary>
        public InventoryExpiryNotification ExpiryNotification { get; set; }

        /// <summary>
        /// Checks to see if the ExpiryNotification property is set.
        /// </summary>
        internal bool IsSetExpiryNotification() => this.ExpiryNotification != null;

        /// <summary>
        /// Gets and sets the property InventoryTier. The organization's ACM plan: Essentials
        /// or Pro. This API calls the ACM plan the inventory tier. Omit it to keep the current
        /// plan. With Status ENABLED, this is the plan to subscribe to. While the organization
        /// has no plan, such as on the first call, a call with Status ENABLED must name one.
        /// Otherwise, it returns ValidationException. With Status DISABLED, it is ignored, and
        /// the plan ends at the end of the billing period. Only the organization's management
        /// account can start, change, or end the plan. A delegated administrator call that would
        /// do so returns AccessDeniedException, even when its IAM policy allows the action. PutInventoryConfiguration
        /// never returns the plan. A template or script that always sends the same plan undoes
        /// a plan set another way. For example, it changes an upgrade made in the console back
        /// to the plan it sends. To leave the plan as it is, omit InventoryTier.
        /// </summary>
        public InventoryTier InventoryTier { get; set; }

        /// <summary>
        /// Checks to see if the InventoryTier property is set.
        /// </summary>
        internal bool IsSetInventoryTier() => this.InventoryTier != null;

        /// <summary>
        /// Gets and sets the property LifecycleManagement. Turns Certificate actions for organizations
        /// on or off. Certificate actions are the operations that act on certificates and certificate
        /// authorities in the organization's member accounts, such as RenewMemberCertificate.
        /// Omit it to keep the stored value.
        /// </summary>
        public LifecycleManagement LifecycleManagement { get; set; }

        /// <summary>
        /// Checks to see if the LifecycleManagement property is set.
        /// </summary>
        internal bool IsSetLifecycleManagement() => this.LifecycleManagement != null;

        /// <summary>
        /// Gets and sets the property RegionalScope. The Regions to collect from.
        /// </summary>
        [AWSProperty(Required = true)]
        public RegionalScope RegionalScope { get; set; }

        /// <summary>
        /// Checks to see if the RegionalScope property is set.
        /// </summary>
        internal bool IsSetRegionalScope() => this.RegionalScope != null;

        /// <summary>
        /// Gets and sets the property Status. ENABLED turns collection on. DISABLED turns collection
        /// off and keeps an existing configuration. If the organization has an ACM plan, DISABLED
        /// instead ends the plan at the end of the billing period. Collection stays on until
        /// then, and the configuration's Status stays ENABLED. To see when the plan ends, read
        /// InventoryTierConfiguration.ScheduledChange with GetInventoryConfiguration. Certificate
        /// actions for organizations still turn off immediately. Without a plan, DISABLED turns
        /// collection off immediately. DISABLED cannot create the organization's first configuration.
        /// </summary>
        [AWSProperty(Required = true)]
        public InventoryStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;
    }
}
