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

namespace Amazon.IdentityManagement.Model
{
    /// <summary>
    /// Container for the parameters to the DisableOrganizationLevelResources operation. Disables
    /// your organization's ability to create organization-level resources. An organization-level
    /// resource is an IAM resource that your organization owns instead of an individual Amazon
    /// Web Services account owning it. After you disable this capability, your organization
    /// returns to its default state and cannot create organization-level resources until
    /// the management account enables the capability again. <para> The organization-level
    /// resources that this capability governs include workload identity providers and workload
    /// identity templates that you create with a <c>ResourceScope</c> of <c>ORGANIZATION</c>.
    /// </para> <para> Delete your organization's organization-level resources before you
    /// call this operation. If any organization-level resource still exists, IAM rejects
    /// the request with <c>OrganizationLevelResourcesExistException</c>. To delete an organization-scoped
    /// workload identity provider or workload identity template, see <a href="https://docs.aws.amazon.com/IAM/latest/APIReference/API_DeleteWorkloadIdentityProvider.html">DeleteWorkloadIdentityProvider</a>
    /// and <a href="https://docs.aws.amazon.com/IAM/latest/APIReference/API_DeleteWorkloadIdentityTemplate.html">DeleteWorkloadIdentityTemplate</a>.
    /// </para> <para> This operation acts on the organization that the calling account belongs
    /// to. Only the management account of that organization can call this operation. A delegated
    /// administrator for IAM cannot call it. </para>
    /// </summary>
    public partial class DisableOrganizationLevelResourcesRequest : AmazonIdentityManagementServiceRequest
    {
    }
}
