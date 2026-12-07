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

namespace Amazon.Invoicing.Model
{
    /// <summary>
    /// Represents the Amazon Web Services Marketplace PunchOut configuration for a procurement
    /// portal preference.
    /// </summary>
    public partial class MarketplacePunchOutPreference
    {
        /// <summary>
        /// Gets and sets the property ApprovalRequestRedirectUrl. 
        /// <para>
        /// The URL that buyers are redirected to for approval requests in the procurement portal.
        /// This is only supported for Coupa. When provided together with the procurement portal
        /// instance endpoint, its host must match the host of that endpoint.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 1024)]
        public string ApprovalRequestRedirectUrl { get; set; }

        /// <summary>
        /// Checks to see if the ApprovalRequestRedirectUrl property is set.
        /// </summary>
        internal bool IsSetApprovalRequestRedirectUrl() => this.ApprovalRequestRedirectUrl != null;
    }
}
