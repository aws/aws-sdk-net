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

namespace Amazon.CODA.Model
{
    /// <summary>
    /// Specific organizational units (OUs) within a customer organization in Organizations.
    /// The delegation covers every account in the specified OUs and in any OUs nested beneath
    /// them. The organization's management account is not covered, even if it belongs to
    /// one of those OUs. Accounts that later move into or out of those OUs gain or lose coverage.
    /// IAM CODA does not create capability grants for accounts that are suspended or closed.
    /// </summary>
    public partial class OrganizationalUnitsTarget
    {
        /// <summary>
        /// Gets and sets the property ManagementAccountId. 
        /// <para>
        /// The account ID of the organization's management account. The delegation can be accepted
        /// only from this account.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 12, Max = 12)]
        public string ManagementAccountId { get; set; }

        /// <summary>
        /// Checks to see if the ManagementAccountId property is set.
        /// </summary>
        internal bool IsSetManagementAccountId() => this.ManagementAccountId != null;

        /// <summary>
        /// Gets and sets the property OrganizationalUnitIds. 
        /// <para>
        /// The IDs of the organizational units (OUs) that the delegation targets. Specify at
        /// least one, each only once. Every OU must belong to the organization whose management
        /// account is <c>ManagementAccountId</c>; otherwise, the delegation cannot be accepted.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Max = 100)]
        public List<string> OrganizationalUnitIds { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the OrganizationalUnitIds property is set.
        /// </summary>
        internal bool IsSetOrganizationalUnitIds() => this.OrganizationalUnitIds != null && (this.OrganizationalUnitIds.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
