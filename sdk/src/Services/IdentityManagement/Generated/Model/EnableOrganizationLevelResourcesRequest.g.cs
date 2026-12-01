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
    /// Container for the parameters to the EnableOrganizationLevelResources operation. Enables
    /// your organization to create organization-level resources. An organization-level resource
    /// is an IAM resource that your organization owns instead of an individual Amazon Web
    /// Services account owning it. <para> Creating organization-level resources is an opt-in
    /// capability. Your organization cannot create organization-level resources until the
    /// management account enables the capability by calling this operation. </para> <para>
    /// The organization-level resources that this capability governs include workload identity
    /// providers and workload identity templates that you create with a <c>ResourceScope</c>
    /// of <c>ORGANIZATION</c>. For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/APIReference/API_CreateWorkloadIdentityProvider.html">CreateWorkloadIdentityProvider</a>
    /// and <a href="https://docs.aws.amazon.com/IAM/latest/APIReference/API_CreateWorkloadIdentityTemplate.html">CreateWorkloadIdentityTemplate</a>.
    /// </para> <para> This operation acts on the organization that the calling account belongs
    /// to. Only the management account of that organization can call this operation. A delegated
    /// administrator for IAM cannot call it. </para> <para> Before you call this operation,
    /// your organization must be configured with the following settings: </para> <ul> <li>
    /// <para> You must manage your Amazon Web Services accounts in <a href="https://docs.aws.amazon.com/organizations/latest/userguide/orgs_introduction.html">Organizations</a>.
    /// </para> </li> <li> <para> Your organization must have All features enabled. For more
    /// information, see <a href="https://docs.aws.amazon.com/organizations/latest/userguide/orgs_getting-started_concepts.html#feature-set">Available
    /// feature sets</a> in the <i>Organizations User Guide</i>. </para> </li> <li> <para>
    /// Enable trusted access for Identity and Access Management in Organizations. For details,
    /// see <a href="https://docs.aws.amazon.com/organizations/latest/userguide/services-that-can-integrate-iam.html">IAM
    /// and Organizations</a> in the <i>Organizations User Guide</i>. </para> </li> </ul>
    /// </summary>
    public partial class EnableOrganizationLevelResourcesRequest : AmazonIdentityManagementServiceRequest
    {
    }
}
