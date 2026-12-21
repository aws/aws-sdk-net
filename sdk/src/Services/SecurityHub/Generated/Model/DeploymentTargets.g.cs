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

namespace Amazon.SecurityHub.Model
{
    /// <summary>
    /// The organizational units (OUs) or the organization root that a provider deployment
    /// targets.
    /// </summary>
    public partial class DeploymentTargets
    {
        /// <summary>
        /// Gets and sets the property OrganizationalUnitIds. 
        /// <para>
        /// The IDs of the target OUs, or the ID of the organization root. If <c>TargetType</c>
        /// is <c>ALL_ACCOUNTS</c>, specify only the ID of the organization root (<c>r-*</c>).
        /// If <c>TargetType</c> is <c>ORGANIZATIONAL_UNITS</c>, specify 1–50 OU IDs.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 50)]
        public List<string> OrganizationalUnitIds { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the OrganizationalUnitIds property is set.
        /// </summary>
        internal bool IsSetOrganizationalUnitIds() => this.OrganizationalUnitIds != null && (this.OrganizationalUnitIds.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property TargetType. 
        /// <para>
        /// The type of target. If the value is <c>ALL_ACCOUNTS</c>, the deployment targets all
        /// accounts in the organization. If the value is <c>ORGANIZATIONAL_UNITS</c>, the deployment
        /// targets the accounts in the OUs that you specify.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DeploymentTargetType TargetType { get; set; }

        /// <summary>
        /// Checks to see if the TargetType property is set.
        /// </summary>
        internal bool IsSetTargetType() => this.TargetType != null;
    }
}
