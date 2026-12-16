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
    /// A service provider's offer to provision one or more capabilities in a customer account,
    /// or in an organization or organizational units (OUs) in Organizations.
    /// 
    ///  
    /// <para>
    /// A delegation in <c>REJECTED</c>, <c>CANCELLED</c>, <c>REQUEST_EXPIRED</c>, <c>EXPIRED</c>,
    /// or <c>REVOKED</c> status continues to appear in ListDelegations results.
    /// </para>
    /// </summary>
    public partial class DelegationDetail
    {
        /// <summary>
        /// Gets and sets the property AcceptanceAcknowledgments. 
        /// <para>
        /// The acknowledgments that the customer made when accepting the delegation.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 10)]
        public List<string> AcceptanceAcknowledgments { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the AcceptanceAcknowledgments property is set.
        /// </summary>
        internal bool IsSetAcceptanceAcknowledgments() => this.AcceptanceAcknowledgments != null && (this.AcceptanceAcknowledgments.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property AcceptedAt. 
        /// <para>
        /// The date and time when the delegation was accepted.
        /// </para>
        /// </summary>
        public DateTime? AcceptedAt { get; set; }

        /// <summary>
        /// Checks to see if the AcceptedAt property is set.
        /// </summary>
        internal bool IsSetAcceptedAt() => this.AcceptedAt.HasValue;

        /// <summary>
        /// Gets and sets the property CreatedAt. 
        /// <para>
        /// The date and time when the delegation was created.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Checks to see if the CreatedAt property is set.
        /// </summary>
        internal bool IsSetCreatedAt() => this.CreatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property DefaultAccessGroupArn. 
        /// <para>
        /// The ARN of the access group that capability grants are associated with when the delegation
        /// is accepted. This member is returned only to the service provider that created the
        /// delegation.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 1011)]
        public string DefaultAccessGroupArn { get; set; }

        /// <summary>
        /// Checks to see if the DefaultAccessGroupArn property is set.
        /// </summary>
        internal bool IsSetDefaultAccessGroupArn() => this.DefaultAccessGroupArn != null;

        /// <summary>
        /// Gets and sets the property DelegationArn. 
        /// <para>
        /// The ARN of the delegation.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 1011)]
        public string DelegationArn { get; set; }

        /// <summary>
        /// Checks to see if the DelegationArn property is set.
        /// </summary>
        internal bool IsSetDelegationArn() => this.DelegationArn != null;

        /// <summary>
        /// Gets and sets the property Description. 
        /// <para>
        /// A description of the delegation, set by the service provider and shown to the customer.
        /// It cannot be changed after creation.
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
        /// The date and time when the delegation and its grants expire.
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
        /// The message most recently delivered to the customer: from the original offer, or the
        /// latest renewal proposal.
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
        /// The ARN of the delegated package.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 1011)]
        public string PackageArn { get; set; }

        /// <summary>
        /// Checks to see if the PackageArn property is set.
        /// </summary>
        internal bool IsSetPackageArn() => this.PackageArn != null;

        /// <summary>
        /// Gets and sets the property ProposedExpiresAt. 
        /// <para>
        /// The expiration date and time that the service provider most recently proposed in a
        /// renewal. The proposal is pending only while <c>RenewalStatus</c> is <c>PENDING_RENEWAL</c>.
        /// After a rejection, this member keeps the rejected value. After an acceptance, this
        /// member is removed and <c>ExpiresAt</c> has the accepted value.
        /// </para>
        /// </summary>
        public DateTime? ProposedExpiresAt { get; set; }

        /// <summary>
        /// Checks to see if the ProposedExpiresAt property is set.
        /// </summary>
        internal bool IsSetProposedExpiresAt() => this.ProposedExpiresAt.HasValue;

        /// <summary>
        /// Gets and sets the property RenewalStatus. 
        /// <para>
        /// The status of the delegation's most recent renewal. <c>Status</c> remains <c>ACCEPTED</c>
        /// throughout a renewal.
        /// </para>
        /// </summary>
        public RenewalStatus RenewalStatus { get; set; }

        /// <summary>
        /// Checks to see if the RenewalStatus property is set.
        /// </summary>
        internal bool IsSetRenewalStatus() => this.RenewalStatus != null;

        /// <summary>
        /// Gets and sets the property RevokedAt. 
        /// <para>
        /// The date and time when the delegation was revoked.
        /// </para>
        /// </summary>
        public DateTime? RevokedAt { get; set; }

        /// <summary>
        /// Checks to see if the RevokedAt property is set.
        /// </summary>
        internal bool IsSetRevokedAt() => this.RevokedAt.HasValue;

        /// <summary>
        /// Gets and sets the property RoleTags. 
        /// <para>
        /// The tags applied to the IAM roles provisioned in linked accounts.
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
        /// Gets and sets the property Status. 
        /// <para>
        /// The status of the delegation.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DelegationStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property StatusReason. 
        /// <para>
        /// The reason most recently given when the delegation was rejected or revoked, or when
        /// a renewal was rejected.
        /// </para>
        /// </summary>
        [AWSProperty(Sensitive = true, Max = 1024)]
        public string StatusReason { get; set; }

        /// <summary>
        /// Checks to see if the StatusReason property is set.
        /// </summary>
        internal bool IsSetStatusReason() => this.StatusReason != null;

        /// <summary>
        /// Gets and sets the property Tags. 
        /// <para>
        /// The tags attached to the delegation. This member is returned only to the service provider
        /// that created the delegation.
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
        /// The target as the delegation was created: a single account, an entire organization,
        /// or specific organizational units (OUs).
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DelegationTarget Target { get; set; }

        /// <summary>
        /// Checks to see if the Target property is set.
        /// </summary>
        internal bool IsSetTarget() => this.Target != null;

        /// <summary>
        /// Gets and sets the property TargetAccountId. 
        /// <para>
        /// The account that the delegation is offered to and that accepts it: the target account,
        /// or the organization's management account for an organization or organizational unit
        /// (OU) target. An OU target does not cover this account. For the full scope, see the
        /// delegation's <c>Target</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 12, Max = 12)]
        public string TargetAccountId { get; set; }

        /// <summary>
        /// Checks to see if the TargetAccountId property is set.
        /// </summary>
        internal bool IsSetTargetAccountId() => this.TargetAccountId != null;

        /// <summary>
        /// Gets and sets the property TargetName. 
        /// <para>
        /// A label that the service provider assigns to the delegation's target, such as the
        /// customer's name. It is returned only to the service provider that created the delegation
        /// and cannot be changed after creation.
        /// </para>
        /// </summary>
        [AWSProperty(Sensitive = true, Max = 256)]
        public string TargetName { get; set; }

        /// <summary>
        /// Checks to see if the TargetName property is set.
        /// </summary>
        internal bool IsSetTargetName() => this.TargetName != null;

        /// <summary>
        /// Gets and sets the property UpdatedAt. 
        /// <para>
        /// The date and time when the delegation was last updated.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Checks to see if the UpdatedAt property is set.
        /// </summary>
        internal bool IsSetUpdatedAt() => this.UpdatedAt.HasValue;
    }
}
