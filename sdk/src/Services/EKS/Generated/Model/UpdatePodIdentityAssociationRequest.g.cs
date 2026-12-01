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

namespace Amazon.EKS.Model
{
    /// <summary>
    /// Container for the parameters to the UpdatePodIdentityAssociation operation. Updates
    /// a EKS Pod Identity association. In an update, you can change the IAM role, the target
    /// IAM role, <c>disableSessionTags</c>, or <c>workloadIdentityConfig</c>. You must change
    /// at least one of these in an update. An association can't be moved between clusters,
    /// namespaces, or service accounts. If you need to edit the namespace or service account,
    /// you need to delete the association and then create a new association with your desired
    /// settings. <para> Similar to Amazon Web Services IAM behavior, EKS Pod Identity associations
    /// are eventually consistent, and may take several seconds to be effective after the
    /// initial API call returns successfully. You must design your applications to account
    /// for these potential delays. We recommend that you don’t include association create/updates
    /// in the critical, high-availability code paths of your application. Instead, make changes
    /// in a separate initialization or setup routine that you run less frequently. </para>
    /// <para> You can set a <i>target IAM role</i> in the same or a different account for
    /// advanced scenarios. With a target role, EKS Pod Identity automatically performs two
    /// role assumptions in sequence: first assuming the role in the association that is in
    /// this account, then using those credentials to assume the target IAM role. This process
    /// provides your Pod with temporary credentials that have the permissions defined in
    /// the target role, allowing secure access to resources in another Amazon Web Services
    /// account. </para>
    /// </summary>
    public partial class UpdatePodIdentityAssociationRequest : AmazonEKSRequest
    {
        /// <summary>
        /// Gets and sets the property AssociationId. 
        /// <para>
        /// The ID of the association to be updated.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string AssociationId { get; set; }

        /// <summary>
        /// Checks to see if the AssociationId property is set.
        /// </summary>
        internal bool IsSetAssociationId() => this.AssociationId != null;

        /// <summary>
        /// Gets and sets the property ClientRequestToken. 
        /// <para>
        /// A unique, case-sensitive identifier that you provide to ensure the idempotency of
        /// the request.
        /// </para>
        /// </summary>
        public string ClientRequestToken { get; set; }

        /// <summary>
        /// Checks to see if the ClientRequestToken property is set.
        /// </summary>
        internal bool IsSetClientRequestToken() => this.ClientRequestToken != null;

        /// <summary>
        /// Gets and sets the property ClusterName. 
        /// <para>
        /// The name of the cluster that you want to update the association in.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string ClusterName { get; set; }

        /// <summary>
        /// Checks to see if the ClusterName property is set.
        /// </summary>
        internal bool IsSetClusterName() => this.ClusterName != null;

        /// <summary>
        /// Gets and sets the property DisableSessionTags. 
        /// <para>
        /// Disable the automatic sessions tags that are appended by EKS Pod Identity.
        /// </para>
        ///  
        /// <para>
        /// EKS Pod Identity adds a pre-defined set of session tags when it assumes the role.
        /// You can use these tags to author a single role that can work across resources by allowing
        /// access to Amazon Web Services resources based on matching tags. By default, EKS Pod
        /// Identity attaches six tags, including tags for cluster name, namespace, and service
        /// account name. For the list of tags added by EKS Pod Identity, see <a href="https://docs.aws.amazon.com/eks/latest/userguide/pod-id-abac.html#pod-id-abac-tags">List
        /// of session tags added by EKS Pod Identity</a> in the <i>Amazon EKS User Guide</i>.
        /// </para>
        ///  
        /// <para>
        /// Amazon Web Services compresses inline session policies, managed policy ARNs, and session
        /// tags into a packed binary format that has a separate limit. If you receive a <c>PackedPolicyTooLarge</c>
        /// error indicating the packed binary format has exceeded the size limit, you can attempt
        /// to reduce the size by disabling the session tags added by EKS Pod Identity.
        /// </para>
        /// </summary>
        public bool? DisableSessionTags { get; set; }

        /// <summary>
        /// Checks to see if the DisableSessionTags property is set.
        /// </summary>
        internal bool IsSetDisableSessionTags() => this.DisableSessionTags.HasValue;

        /// <summary>
        /// Gets and sets the property Policy. 
        /// <para>
        /// An optional IAM policy in JSON format (as an escaped string) that applies additional
        /// restrictions to this pod identity association beyond the IAM policies attached to
        /// the IAM role. This policy is applied as the intersection of the role's policies and
        /// this policy, allowing you to reduce the permissions that applications in the pods
        /// can use. Use this policy to enforce least privilege access while still leveraging
        /// a shared IAM role across multiple applications.
        /// </para>
        ///  
        /// <para>
        ///  <b>Important considerations</b> 
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <b>Session tags:</b> When using this policy, <c>disableSessionTags</c> must be set
        /// to <c>true</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <b>Target role permissions:</b> If you specify both a <c>TargetRoleArn</c> and a
        /// policy, the policy restrictions apply only to the target role's permissions, not to
        /// the initial role used for assuming the target role.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public string Policy { get; set; }

        /// <summary>
        /// Checks to see if the Policy property is set.
        /// </summary>
        internal bool IsSetPolicy() => this.Policy != null;

        /// <summary>
        /// Gets and sets the property RoleArn. 
        /// <para>
        /// The new IAM role to change in the association.
        /// </para>
        /// </summary>
        public string RoleArn { get; set; }

        /// <summary>
        /// Checks to see if the RoleArn property is set.
        /// </summary>
        internal bool IsSetRoleArn() => this.RoleArn != null;

        /// <summary>
        /// Gets and sets the property TargetRoleArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the target IAM role to associate with the service
        /// account. This role is assumed by using the EKS Pod Identity association role, then
        /// the credentials for this role are injected into the Pod.
        /// </para>
        ///  
        /// <para>
        /// When you run applications on Amazon EKS, your application might need to access Amazon
        /// Web Services resources from a different role that exists in the same or different
        /// Amazon Web Services account. For example, your application running in “Account A”
        /// might need to access resources, such as buckets in “Account B” or within “Account
        /// A” itself. You can create a association to access Amazon Web Services resources in
        /// “Account B” by creating two IAM roles: a role in “Account A” and a role in “Account
        /// B” (which can be the same or different account), each with the necessary trust and
        /// permission policies. After you provide these roles in the <i>IAM role</i> and <i>Target
        /// IAM role</i> fields, EKS will perform role chaining to ensure your application gets
        /// the required permissions. This means Role A will assume Role B, allowing your Pods
        /// to securely access resources like S3 buckets in the target account.
        /// </para>
        /// </summary>
        public string TargetRoleArn { get; set; }

        /// <summary>
        /// Checks to see if the TargetRoleArn property is set.
        /// </summary>
        internal bool IsSetTargetRoleArn() => this.TargetRoleArn != null;

        /// <summary>
        /// Gets and sets the property WorkloadIdentityConfig. 
        /// <para>
        /// The workload identity configuration to change on the association. Omit a member to
        /// keep its current value. To change the template or provider, provide both ARNs, even
        /// if only one changes. Changing the ARNs doesn't change <c>enabled</c>.
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <b>Enable:</b> Set <c>enabled</c> to <c>true</c>. Provide <c>templateArn</c> and
        /// <c>providerArn</c> unless the association already has them. The trust policy of the
        /// IAM role must allow <c>sts:SetContext</c>. Workload identity applies only to Pods
        /// that are created after it's enabled. Recreate existing Pods to have them receive the
        /// identity.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <b>Disable:</b> Set <c>enabled</c> to <c>false</c>. The association keeps its ARNs,
        /// so you can enable workload identity again without providing them.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <b>Clear the ARNs:</b> Set <c>templateArn</c> and <c>providerArn</c> to an empty
        /// string. You can do this only while workload identity is disabled, or in the same request
        /// that disables it.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// You can't use <c>targetRoleArn</c> while workload identity is enabled. To switch to
        /// workload identity, set <c>enabled</c> to <c>true</c> and clear <c>targetRoleArn</c>
        /// in the same request. To switch back, set <c>enabled</c> to <c>false</c> and set <c>targetRoleArn</c>
        /// in the same request.
        /// </para>
        ///  
        /// <para>
        /// Changes to workload identity can take several hours to take effect. Workloads that
        /// are already running might continue to receive new workload identities until their
        /// current session expires, and identities that were already issued remain valid until
        /// they expire.
        /// </para>
        /// </summary>
        public WorkloadIdentityConfigRequest WorkloadIdentityConfig { get; set; }

        /// <summary>
        /// Checks to see if the WorkloadIdentityConfig property is set.
        /// </summary>
        internal bool IsSetWorkloadIdentityConfig() => this.WorkloadIdentityConfig != null;
    }
}
