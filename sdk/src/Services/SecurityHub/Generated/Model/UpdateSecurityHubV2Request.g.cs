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
    /// Container for the parameters to the UpdateSecurityHubV2 operation. Changes the Security
    /// Hub plan for your account in the current Amazon Web Services Region. To change the
    /// plan, you must first enable Security Hub by calling <c>EnableSecurityHubV2</c>. <para>
    /// The operation is idempotent: if the account already uses the plan that you specify,
    /// no change is made. If another request changes the plan at the same time, the request
    /// fails with a <c>ConflictException</c>, and you can retry it. After a successful request,
    /// <c>DescribeSecurityHubV2</c> can take a short time to return the new plan. </para>
    /// <para> If an organization policy sets a plan for your account in the current Amazon
    /// Web Services Region, you must specify that same plan. To use a different plan, update
    /// the organization policy. </para> <para> Some opt-in features, such as <c>NETWORK_SCANNING</c>,
    /// are available only with the <c>SECURITYHUB_ESSENTIALS</c> plan. When you change the
    /// plan to <c>SECURITYHUB</c>, Security Hub disables these features first, which requires
    /// permission to call the <c>DisableSecurityHubFeatureV2</c> operation; if a feature
    /// can't be disabled, for example because an organization policy manages it, the request
    /// fails with a <c>ConflictException</c> and the plan doesn't change. </para>
    /// </summary>
    public partial class UpdateSecurityHubV2Request : AmazonSecurityHubRequest
    {
        /// <summary>
        /// Gets and sets the property SecurityHubPlan. 
        /// <para>
        /// The Security Hub plan to use for the account in the current Amazon Web Services Region.
        /// Valid values are the following:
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
        /// </summary>
        [AWSProperty(Required = true)]
        public SecurityHubPlan SecurityHubPlan { get; set; }

        /// <summary>
        /// Checks to see if the SecurityHubPlan property is set.
        /// </summary>
        internal bool IsSetSecurityHubPlan() => this.SecurityHubPlan != null;
    }
}
