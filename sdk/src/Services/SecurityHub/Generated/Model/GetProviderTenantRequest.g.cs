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
    /// Container for the parameters to the GetProviderTenant operation. Returns the details
    /// of a provider tenant, including the tenant data. <para> The Security Hub delegated
    /// administrator account that owns the tenant can call this operation. The provider of
    /// the product can also call it through the tenant access role. For more information,
    /// see <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/securityhub-v2-extended-plan-deployment-prereqs.html">Prerequisites
    /// for auto deployment of Extended plan products</a> in the <i>Security Hub User Guide</i>.
    /// </para> <para> If the customer managed key that encrypts the tenant data is disabled,
    /// scheduled for deletion, or deleted, this operation returns a <c>ConflictException</c>.
    /// For how to restore access, see <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/securityhub-v2-extended-plan-deployment-key-policy.html#securityhub-v2-extended-plan-deployment-key-policy-availability">Key
    /// availability</a> in the <i>Security Hub User Guide</i>. </para>
    /// </summary>
    public partial class GetProviderTenantRequest : AmazonSecurityHubRequest
    {
        /// <summary>
        /// Gets and sets the property TenantId. 
        /// <para>
        /// The identifier of the provider tenant to retrieve.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string TenantId { get; set; }

        /// <summary>
        /// Checks to see if the TenantId property is set.
        /// </summary>
        internal bool IsSetTenantId() => this.TenantId != null;
    }
}
