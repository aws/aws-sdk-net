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
    /// Turns Certificate actions for organizations on or off. Certificate actions are the
    /// operations that act on certificates and certificate authorities in the organization's
    /// member accounts. To turn them on, inventory Status must be ENABLED. Turning them on
    /// starts setting up the access the service needs in every member account. Setup requires
    /// AWS Organizations trusted access; if it is off, setup fails and LifecycleManagement.ProvisioningStatus
    /// is FAILED.
    /// </summary>
    public partial class LifecycleManagement
    {
        /// <summary>
        /// Gets and sets the property Status. ENABLED turns Certificate actions for organizations
        /// on. DISABLED turns them off.
        /// </summary>
        [AWSProperty(Required = true)]
        public LifecycleManagementStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;
    }
}
