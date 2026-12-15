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
    /// Container for the parameters to the EnableSecurityHubV2 operation. Enables the service
    /// in account for the current Amazon Web Services Region or specified Amazon Web Services
    /// Region.
    /// </summary>
    public partial class EnableSecurityHubV2Request : AmazonSecurityHubRequest
    {
        /// <summary>
        /// Gets and sets the property SecurityHubPlan. 
        /// <para>
        /// The Security Hub plan to enable for the account in the current Amazon Web Services
        /// Region. Valid values are the following:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>SECURITYHUB</c> - The standard Security Hub plan.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>SECURITYHUB_ESSENTIALS</c> - The Security Hub Essentials plan, which includes
        /// opt-in capabilities you can use, such as network scanning (<c>NETWORK_SCANNING</c>),
        /// that aren't available with the <c>SECURITYHUB</c> plan.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// If you omit this parameter, the default is <c>SECURITYHUB_ESSENTIALS</c>.
        /// </para>
        ///  
        /// <para>
        /// If Security Hub is already enabled with a different plan, the request fails with a
        /// <c>ConflictException</c>. To change the plan of an enabled account, use <c>UpdateSecurityHubV2</c>.
        /// If an organization policy sets a plan for the account in the current Amazon Web Services
        /// Region, the plan that you specify must match it.
        /// </para>
        /// </summary>
        public SecurityHubPlan SecurityHubPlan { get; set; }

        /// <summary>
        /// Checks to see if the SecurityHubPlan property is set.
        /// </summary>
        internal bool IsSetSecurityHubPlan() => this.SecurityHubPlan != null;

        /// <summary>
        /// Gets and sets the property Tags. 
        /// <para>
        /// The tags to add to the hub V2 resource when you enable Security Hub.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 50)]
        public Dictionary<string, string> Tags { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, string>() : null;

        /// <summary>
        /// Checks to see if the Tags property is set.
        /// </summary>
        internal bool IsSetTags() => this.Tags != null && (this.Tags.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
