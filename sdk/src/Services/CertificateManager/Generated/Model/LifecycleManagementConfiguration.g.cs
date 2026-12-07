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
    /// Whether Certificate actions for organizations are on, and how far their setup has
    /// progressed. Certificate actions are the operations that act on certificates and certificate
    /// authorities in the organization's member accounts, such as RenewMemberCertificate.
    /// </summary>
    public partial class LifecycleManagementConfiguration
    {
        /// <summary>
        /// Gets and sets the property ProvisioningStatus. How far setup of Certificate actions
        /// for organizations has progressed in the organization's member accounts.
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
        /// Gets and sets the property Status. Whether Certificate actions for organizations are
        /// on. Certificate actions are the operations that act on certificates and certificate
        /// authorities in the organization's member accounts, such as RenewMemberCertificate.
        /// DISABLED until they are first turned on.
        /// </summary>
        [AWSProperty(Required = true)]
        public LifecycleManagementStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;
    }
}
