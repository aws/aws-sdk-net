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
    /// Container for the parameters to the CreateDelegation operation. Offers a package of
    /// capabilities to a customer account, or to an organization or organizational units
    /// (OUs) in Organizations. Your account must have an eligible Amazon Web Services Support
    /// plan; otherwise, the operation fails with <c>AccessDeniedException</c>. The delegation
    /// starts in <c>REQUESTED</c> status. If the customer does not accept or reject it within
    /// 7 days, it moves to <c>REQUEST_EXPIRED</c>. If the request would exceed your quota
    /// for pending delegations, or for the rate of delegations offered to the same target
    /// account, the operation fails with <c>ServiceQuotaExceededException</c>.
    /// </summary>
    public partial class CreateDelegationRequest : AmazonCODARequest
    {
        /// <summary>
        /// Gets and sets the property CapabilityParameters. 
        /// <para>
        /// Per-capability inputs for the package's capabilities, one entry per capability, keyed
        /// by capability ARN. An entry can set parameter values and a <c>RoleName</c> to use
        /// for the capability in place of its <c>DefaultRoleName</c>. An entry that sets neither
        /// has no effect.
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
        /// Gets and sets the property DefaultAccessGroupArn. 
        /// <para>
        /// The ARN of the access group that capability grants are associated with when the delegation
        /// is accepted. You must own the access group.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 1011)]
        public string DefaultAccessGroupArn { get; set; }

        /// <summary>
        /// Checks to see if the DefaultAccessGroupArn property is set.
        /// </summary>
        internal bool IsSetDefaultAccessGroupArn() => this.DefaultAccessGroupArn != null;

        /// <summary>
        /// Gets and sets the property Description. 
        /// <para>
        /// A description of the delegation, shown to the customer.
        /// </para>
        /// </summary>
        [AWSProperty(Max = 1024)]
        public string Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

        /// <summary>
        /// Gets and sets the property ExpiresAt. 
        /// <para>
        /// The date and time when the delegation and its grants expire. The value must be at
        /// least 8 days after the request and no later than 23:59:59 UTC on the date 3 calendar
        /// years after the UTC date of the request (February 28 for a request on February 29).
        /// Both bounds are inclusive.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? ExpiresAt { get; set; }

        /// <summary>
        /// Checks to see if the ExpiresAt property is set.
        /// </summary>
        internal bool IsSetExpiresAt() => this.ExpiresAt.HasValue;

        /// <summary>
        /// Gets and sets the property Message. 
        /// <para>
        /// A message delivered to the customer with the offer.
        /// </para>
        /// </summary>
        [AWSProperty(Sensitive = true, Max = 4096)]
        public string Message { get; set; }

        /// <summary>
        /// Checks to see if the Message property is set.
        /// </summary>
        internal bool IsSetMessage() => this.Message != null;

        /// <summary>
        /// Gets and sets the property PackageArn. 
        /// <para>
        /// The ARN of the package to delegate. You must own the package.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 1011)]
        public string PackageArn { get; set; }

        /// <summary>
        /// Checks to see if the PackageArn property is set.
        /// </summary>
        internal bool IsSetPackageArn() => this.PackageArn != null;

        /// <summary>
        /// Gets and sets the property RoleTags. 
        /// <para>
        /// The tags to apply to the IAM roles provisioned in linked accounts. Tag keys cannot
        /// begin with <c>aws:</c> or <c>coda:</c>.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 25)]
        public Dictionary<string, string> RoleTags { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, string>() : null;

        /// <summary>
        /// Checks to see if the RoleTags property is set.
        /// </summary>
        internal bool IsSetRoleTags() => this.RoleTags != null && (this.RoleTags.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Tags. 
        /// <para>
        /// The tags to attach to the delegation.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 50)]
        public Dictionary<string, string> Tags { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, string>() : null;

        /// <summary>
        /// Checks to see if the Tags property is set.
        /// </summary>
        internal bool IsSetTags() => this.Tags != null && (this.Tags.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Target. 
        /// <para>
        /// The customer target: a single account, an entire organization, or specific organizational
        /// units (OUs). The target account, or the management account of the target organization,
        /// cannot be your account.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DelegationTarget Target { get; set; }

        /// <summary>
        /// Checks to see if the Target property is set.
        /// </summary>
        internal bool IsSetTarget() => this.Target != null;

        /// <summary>
        /// Gets and sets the property TargetName. 
        /// <para>
        /// A label that you assign to the delegation's target, such as the customer's name. It
        /// cannot be changed after creation.
        /// </para>
        /// </summary>
        [AWSProperty(Sensitive = true, Max = 256)]
        public string TargetName { get; set; }

        /// <summary>
        /// Checks to see if the TargetName property is set.
        /// </summary>
        internal bool IsSetTargetName() => this.TargetName != null;
    }
}
