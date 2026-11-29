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
    /// The organization's inventory configuration.
    /// </summary>
    public partial class InventoryConfiguration
    {
        /// <summary>
        /// Gets and sets the property AccountScope. The accounts collected from.
        /// </summary>
        [AWSProperty(Required = true)]
        public AccountScope AccountScope { get; set; }

        /// <summary>
        /// Checks to see if the AccountScope property is set.
        /// </summary>
        internal bool IsSetAccountScope() => this.AccountScope != null;

        /// <summary>
        /// Gets and sets the property DataRetentionDays. How many days inventory data is kept.
        /// </summary>
        [AWSProperty(Required = true)]
        public int? DataRetentionDays { get; set; }

        /// <summary>
        /// Checks to see if the DataRetentionDays property is set.
        /// </summary>
        internal bool IsSetDataRetentionDays() => this.DataRetentionDays.HasValue;

        /// <summary>
        /// Gets and sets the property ExpiryNotification. Certificate expiry notifications as
        /// stored. Until they are configured, Enabled is false, LeadTimeDays is 7, and Frequency
        /// is ONCE.
        /// </summary>
        [AWSProperty(Required = true)]
        public InventoryExpiryNotification ExpiryNotification { get; set; }

        /// <summary>
        /// Checks to see if the ExpiryNotification property is set.
        /// </summary>
        internal bool IsSetExpiryNotification() => this.ExpiryNotification != null;

        /// <summary>
        /// Gets and sets the property HomeRegion. The home Region: the Region where the configuration
        /// is managed. It is the Region of the first PutInventoryConfiguration call.
        /// </summary>
        [AWSProperty(Required = true, Min = 6, Max = 32)]
        public string HomeRegion { get; set; }

        /// <summary>
        /// Checks to see if the HomeRegion property is set.
        /// </summary>
        internal bool IsSetHomeRegion() => this.HomeRegion != null;

        /// <summary>
        /// Gets and sets the property InventoryTierConfiguration. The organization's ACM plan.
        /// Present while the organization has a plan or one is being applied, and while a scheduled
        /// change is pending. Absent when the organization has no plan. Only GetInventoryConfiguration
        /// returns it. PutInventoryConfiguration never does.
        /// </summary>
        public InventoryTierConfiguration InventoryTierConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the InventoryTierConfiguration property is set.
        /// </summary>
        internal bool IsSetInventoryTierConfiguration() => this.InventoryTierConfiguration != null;

        /// <summary>
        /// Gets and sets the property LastDeliveryStatus. The latest verification or delivery
        /// outcome for ExpiryNotification. Absent while inventory Status is DISABLED or notifications
        /// are off.
        /// </summary>
        public InventoryNotificationDeliveryStatus LastDeliveryStatus { get; set; }

        /// <summary>
        /// Checks to see if the LastDeliveryStatus property is set.
        /// </summary>
        internal bool IsSetLastDeliveryStatus() => this.LastDeliveryStatus != null;

        /// <summary>
        /// Gets and sets the property LifecycleManagement. The state of Certificate actions for
        /// organizations. Certificate actions are the operations that act on certificates and
        /// certificate authorities in the organization's member accounts, such as RenewMemberCertificate.
        /// Status is DISABLED until certificate actions are first turned on.
        /// </summary>
        [AWSProperty(Required = true)]
        public LifecycleManagementConfiguration LifecycleManagement { get; set; }

        /// <summary>
        /// Checks to see if the LifecycleManagement property is set.
        /// </summary>
        internal bool IsSetLifecycleManagement() => this.LifecycleManagement != null;

        /// <summary>
        /// Gets and sets the property ProvisioningStatus. How far setup of the current configuration
        /// has progressed in the organization's accounts.
        /// </summary>
        [AWSProperty(Required = true)]
        public ProvisioningStatus ProvisioningStatus { get; set; }

        /// <summary>
        /// Checks to see if the ProvisioningStatus property is set.
        /// </summary>
        internal bool IsSetProvisioningStatus() => this.ProvisioningStatus != null;

        /// <summary>
        /// Gets and sets the property ProvisioningStatusReason. Why setup failed. Present only
        /// when ProvisioningStatus is FAILED.
        /// </summary>
        public ProvisioningStatusReason ProvisioningStatusReason { get; set; }

        /// <summary>
        /// Checks to see if the ProvisioningStatusReason property is set.
        /// </summary>
        internal bool IsSetProvisioningStatusReason() => this.ProvisioningStatusReason != null;

        /// <summary>
        /// Gets and sets the property RegionalScope. The Regions collected from.
        /// </summary>
        [AWSProperty(Required = true)]
        public RegionalScope RegionalScope { get; set; }

        /// <summary>
        /// Checks to see if the RegionalScope property is set.
        /// </summary>
        internal bool IsSetRegionalScope() => this.RegionalScope != null;

        /// <summary>
        /// Gets and sets the property Status. Whether collection is on. After a DISABLED request
        /// while the organization has an ACM plan, Status stays ENABLED until the plan ends at
        /// the end of the billing period.
        /// </summary>
        [AWSProperty(Required = true)]
        public InventoryStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;
    }
}
