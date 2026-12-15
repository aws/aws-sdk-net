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
    /// Container for the parameters to the AcceptDelegation operation. Accepts a delegation
    /// that was offered to your account or organization. Only the customer that the delegation
    /// targets can call this operation, and only while the delegation is <c>REQUESTED</c>.
    /// If the delegation is already <c>ACCEPTED</c>, the operation returns it unchanged.
    /// For any other status, the operation fails with <c>ConflictException</c>. <para> You
    /// must have permission to create and view CloudFormation stacks and stack sets and to
    /// create the IAM CODA service-linked role in the target account. For an organization
    /// or OU target, you must call from the organization's management account and have permission
    /// to view the organization, list the accounts in each OU, and activate trusted access
    /// for CloudFormation StackSets, which this operation activates if it is not active.
    /// If provisioning cannot start, the operation fails with <c>ValidationException</c>
    /// or <c>ConflictException</c>. If acceptance would exceed the service provider's quota
    /// for active delegations, the operation fails with <c>ServiceQuotaExceededException</c>.
    /// In all cases, the delegation remains <c>REQUESTED</c>. </para> <para> After acceptance,
    /// IAM CODA creates a capability grant for each capability in the delegated package in
    /// each account that the delegation covers, and associates the grants with the delegation's
    /// default access group. </para>
    /// </summary>
    public partial class AcceptDelegationRequest : AmazonCODARequest
    {
        /// <summary>
        /// Gets and sets the property Acknowledgments. 
        /// <para>
        /// The acknowledgments that you make when accepting the delegation. The list must contain
        /// <c>POLICY_AND_SCOPE_REVIEWED</c>; otherwise, the request fails. By providing this
        /// value, you confirm that you have reviewed the request description and the underlying
        /// policies, and that you understand the scope of access being granted. You understand
        /// that you are responsible for all actions taken by the delegated party using credentials
        /// issued under this delegation.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 10)]
        public List<string> Acknowledgments { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the Acknowledgments property is set.
        /// </summary>
        internal bool IsSetAcknowledgments() => this.Acknowledgments != null && (this.Acknowledgments.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property CapabilityParameters. 
        /// <para>
        /// Per-capability inputs, keyed by capability ARN. You can set only <c>RoleName</c>,
        /// which replaces the role name set on CreateDelegation. <c>RoleName</c> is required
        /// for a capability that provisions an IAM role and has no role name set, and is not
        /// allowed for a capability that provisions no IAM role. If an entry sets <c>Parameters</c>
        /// or sets neither member, the request fails.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 50)]
        public List<DelegationCapabilityParameter> CapabilityParameters { get; set; } = AWSConfigs.InitializeCollections ? new List<DelegationCapabilityParameter>() : null;

        /// <summary>
        /// Checks to see if the CapabilityParameters property is set.
        /// </summary>
        internal bool IsSetCapabilityParameters() => this.CapabilityParameters != null && (this.CapabilityParameters.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property ClientToken. 
        /// <para>
        /// A unique, case-sensitive identifier that you provide to ensure the idempotency of
        /// the request.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string ClientToken { get; set; }

        /// <summary>
        /// Checks to see if the ClientToken property is set.
        /// </summary>
        internal bool IsSetClientToken() => this.ClientToken != null;

        /// <summary>
        /// Gets and sets the property DelegationArn. 
        /// <para>
        /// The ARN of the delegation to accept.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 1011)]
        public string DelegationArn { get; set; }

        /// <summary>
        /// Checks to see if the DelegationArn property is set.
        /// </summary>
        internal bool IsSetDelegationArn() => this.DelegationArn != null;
    }
}
