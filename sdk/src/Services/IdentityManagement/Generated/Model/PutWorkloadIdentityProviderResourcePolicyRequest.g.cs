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
    /// Container for the parameters to the PutWorkloadIdentityProviderResourcePolicy operation.
    /// Attaches a resource policy to a workload identity provider, or replaces the one attached.
    /// A provider carries at most one resource policy, and the policy is a property of the
    /// provider rather than a resource of its own. <para> A member account binding to an
    /// organization-scoped provider needs a matching <c>Allow</c> here for <c>iam:AssociateWorkloadIdentityTemplate</c>
    /// or <c>iam:DisassociateWorkloadIdentityTemplate</c>, in addition to its own identity
    /// policy. </para>
    /// </summary>
    public partial class PutWorkloadIdentityProviderResourcePolicyRequest : AmazonIdentityManagementServiceRequest
    {
        /// <summary>
        /// Gets and sets the property PolicyDocument. 
        /// <para>
        /// The resource policy to attach, written whole.
        /// </para>
        ///  
        /// <para>
        /// Application-level quotas can bind sooner than the length constraint shown here, in
        /// which case the request returns <c>LimitExceededException</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 131072)]
        public string PolicyDocument { get; set; }

        /// <summary>
        /// Checks to see if the PolicyDocument property is set.
        /// </summary>
        internal bool IsSetPolicyDocument() => this.PolicyDocument != null;

        /// <summary>
        /// Gets and sets the property WorkloadIdentityProviderArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the provider to attach the policy to.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 20, Max = 2048)]
        public string WorkloadIdentityProviderArn { get; set; }

        /// <summary>
        /// Checks to see if the WorkloadIdentityProviderArn property is set.
        /// </summary>
        internal bool IsSetWorkloadIdentityProviderArn() => this.WorkloadIdentityProviderArn != null;
    }
}
