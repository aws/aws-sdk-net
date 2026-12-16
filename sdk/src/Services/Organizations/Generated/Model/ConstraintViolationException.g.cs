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

namespace Amazon.Organizations.Model
{
    /// <summary>
    /// Performing this operation violates a minimum or maximum value limit. For example,
    /// attempting to remove the last service control policy (SCP) from an OU or root, inviting
    /// or creating too many accounts to the organization, or attaching too many policies
    /// to an account, OU, or root. This exception includes a reason that contains additional
    /// information about the violated limit:
    /// 
    ///  <note> 
    /// <para>
    /// Some of the reasons in the following list might not be applicable to this specific
    /// API or operation.
    /// </para>
    ///  </note> <ul> <li> 
    /// <para>
    /// ACCOUNT_CANNOT_LEAVE_ORGANIZATION: You attempted to remove the management account
    /// from the organization. You can't remove the management account. Instead, after you
    /// remove all member accounts, delete the organization itself.
    /// </para>
    ///  </li> <li> 
    /// <para>
    /// ACCOUNT_CANNOT_LEAVE_WITHOUT_PHONE_VERIFICATION: You attempted to remove an account
    /// from the organization that doesn't yet have enough information to exist as a standalone
    /// account. This account requires you to first complete phone verification. Follow the
    /// steps at <a href="https://docs.aws.amazon.com/organizations/latest/userguide/orgs_manage_accounts_remove.html#orgs_manage_accounts_remove-from-master">Removing
    /// a member account from your organization</a> in the <i>Organizations User Guide</i>.
    /// </para>
    ///  </li> <li> 
    /// <para>
    /// ACCOUNT_CREATION_RATE_LIMIT_EXCEEDED: You attempted to exceed the number of accounts
    /// that can be in progress at a time.
    /// </para>
    ///  </li> <li> 
    /// <para>
    /// ACCOUNT_CREATION_NOT_COMPLETE: Your account setup isn't complete or your account isn't
    /// fully active. You must complete the account setup before you create an organization.
    /// </para>
    ///  </li> <li> 
    /// <para>
    /// ACCOUNT_NOT_ACTIVE_FOR_TRANSFER_RESPONSIBILITY: Your account setup isn't complete
    /// or your account isn't fully active to invite or accept a Billing Transfer invitation.
    /// </para>
    ///  </li> <li> 
    /// <para>
    /// ACTIVE_RESPONSIBILITY_TRANSFER_PROCESS: You cannot delete organization due to an ongoing
    /// responsibility transfer process. For example, a pending invitation or an in-progress
    /// transfer. To delete the organization, you must resolve the current transfer process.
    /// </para>
    ///  </li> <li> 
    /// <para>
    /// ACCOUNT_NUMBER_LIMIT_EXCEEDED: You attempted to exceed the limit on the number of
    /// accounts in an organization. If you need more accounts, contact <a href="https://console.aws.amazon.com/support/home#/">Amazon
    /// Web Services Support</a> to request an increase in your limit. 
    /// </para>
    ///  
    /// <para>
    /// Or the number of invitations that you tried to send would cause you to exceed the
    /// limit of accounts in your organization. Send fewer invitations or contact Amazon Web
    /// Services Support to request an increase in the number of accounts.
    /// </para>
    ///  <note> 
    /// <para>
    /// Deleted and closed accounts still count toward your limit.
    /// </para>
    ///  </note> <important> 
    /// <para>
    /// If you get this exception when running a command immediately after creating the organization,
    /// wait one hour and try again. After an hour, if the command continues to fail with
    /// this error, contact <a href="https://console.aws.amazon.com/support/home#/">Amazon
    /// Web Services Support</a>.
    /// </para>
    ///  </important> </li> <li> 
    /// <para>
    /// ALL_FEATURES_MIGRATION_ORGANIZATION_SIZE_LIMIT_EXCEEDED: Your organization has more
    /// than 5000 accounts, and you can only use the standard migration process for organizations
    /// with less than 5000 accounts. Use the assisted migration process to enable all features
    /// mode, or create a support case for assistance if you are unable to use assisted migration.
    /// </para>
    ///  </li> <li> 
    /// <para>
    /// CANNOT_REGISTER_SUSPENDED_ACCOUNT_AS_DELEGATED_ADMINISTRATOR: You cannot register
    /// a suspended account as a delegated administrator.
    /// </para>
    ///  </li> <li> 
    /// <para>
    /// CANNOT_REGISTER_MASTER_AS_DELEGATED_ADMINISTRATOR: You attempted to register the management
    /// account of the organization as a delegated administrator for an Amazon Web Services
    /// service integrated with Organizations. You can designate only a member account as
    /// a delegated administrator.
    /// </para>
    ///  </li> <li> 
    /// <para>
    /// CANNOT_CLOSE_MANAGEMENT_ACCOUNT: You attempted to close the management account. To
    /// close the management account for the organization, you must first either remove or
    /// close all member accounts in the organization. Follow standard account closure process
    /// using root credentials.​ 
    /// </para>
    ///  </li> <li> 
    /// <para>
    /// CANNOT_REMOVE_DELEGATED_ADMINISTRATOR_FROM_ORG: You attempted to remove an account
    /// that is registered as a delegated administrator for a service integrated with your
    /// organization. To complete this operation, you must first deregister this account as
    /// a delegated administrator. 
    /// </para>
    ///  </li> <li> 
    /// <para>
    /// CLOSE_ACCOUNT_QUOTA_EXCEEDED: You have exceeded close account quota for the past 30
    /// days. 
    /// </para>
    ///  </li> <li> 
    /// <para>
    /// CLOSE_ACCOUNT_REQUESTS_LIMIT_EXCEEDED: You attempted to exceed the number of accounts
    /// that you can close at a time. ​ 
    /// </para>
    ///  </li> <li> 
    /// <para>
    /// CREATE_ORGANIZATION_IN_BILLING_MODE_UNSUPPORTED_REGION: To create an organization
    /// in the specified region, you must enable all features mode.
    /// </para>
    ///  </li> <li> 
    /// <para>
    /// DELEGATED_ADMINISTRATOR_EXISTS_FOR_THIS_SERVICE: You attempted to register an Amazon
    /// Web Services account as a delegated administrator for an Amazon Web Services service
    /// that already has a delegated administrator. To complete this operation, you must first
    /// deregister any existing delegated administrators for this service.
    /// </para>
    ///  </li> <li> 
    /// <para>
    /// EMAIL_VERIFICATION_CODE_EXPIRED: The email verification code is only valid for a limited
    /// period of time. You must resubmit the request and generate a new verification code.
    /// </para>
    ///  </li> <li> 
    /// <para>
    /// HANDSHAKE_RATE_LIMIT_EXCEEDED: You attempted to exceed the number of handshakes that
    /// you can send in one day.
    /// </para>
    ///  </li> <li> 
    /// <para>
    /// INVALID_PAYMENT_INSTRUMENT: You cannot remove an account because no supported payment
    /// method is associated with the account. Amazon Web Services does not support cards
    /// issued by financial institutions in Russia or Belarus. For more information, see <a
    /// href="https://docs.aws.amazon.com/awsaccountbilling/latest/aboutv2/manage-general.html">Managing
    /// your Amazon Web Services payments</a>.
    /// </para>
    ///  </li> <li> 
    /// <para>
    /// INVALID_RESOURCE_STATE: The resource isn't in a valid state for this request. For
    /// example, you can't request a one-time passcode for a handshake that isn't in the OPEN
    /// state.
    /// </para>
    ///  </li> <li> 
    /// <para>
    /// MASTER_ACCOUNT_ADDRESS_DOES_NOT_MATCH_MARKETPLACE: To create an account in this organization,
    /// you first must migrate the organization's management account to the marketplace that
    /// corresponds to the management account's address. All accounts in an organization must
    /// be associated with the same marketplace.
    /// </para>
    ///  </li> <li> 
    /// <para>
    /// MASTER_ACCOUNT_MISSING_BUSINESS_LICENSE: Applies only to the Amazon Web Services Regions
    /// in China. To create an organization, the master must have a valid business license.
    /// For more information, contact customer support.
    /// </para>
    ///  </li> <li> 
    /// <para>
    /// MASTER_ACCOUNT_MISSING_CONTACT_INFO: To complete this operation, you must first provide
    /// a valid contact address and phone number for the management account. Then try the
    /// operation again.
    /// </para>
    ///  </li> <li> 
    /// <para>
    /// MASTER_ACCOUNT_NOT_GOVCLOUD_ENABLED: To complete this operation, the management account
    /// must have an associated account in the Amazon Web Services GovCloud (US-West) Region.
    /// For more information, see <a href="https://docs.aws.amazon.com/govcloud-us/latest/UserGuide/govcloud-organizations.html">Organizations</a>
    /// in the <i>Amazon Web Services GovCloud User Guide</i>.
    /// </para>
    ///  </li> <li> 
    /// <para>
    /// MASTER_ACCOUNT_PAYMENT_INSTRUMENT_REQUIRED: To create an organization with this management
    /// account, you first must associate a valid payment instrument, such as a credit card,
    /// with the account. For more information, see <a href="https://docs.aws.amazon.com/organizations/latest/userguide/orgs_manage_account-before-remove.html">Considerations
    /// before removing an account from an organization</a> in the <i>Organizations User Guide</i>.
    /// </para>
    ///  </li> <li> 
    /// <para>
    /// MAX_DELEGATED_ADMINISTRATORS_FOR_SERVICE_LIMIT_EXCEEDED: You attempted to register
    /// more delegated administrators than allowed for the service principal. 
    /// </para>
    ///  </li> <li> 
    /// <para>
    /// MAX_POLICY_TYPE_ATTACHMENT_LIMIT_EXCEEDED: You attempted to exceed the number of policies
    /// of a certain type that can be attached to an entity at one time.
    /// </para>
    ///  </li> <li> 
    /// <para>
    /// MAX_TAG_LIMIT_EXCEEDED: You have exceeded the number of tags allowed on this resource.
    /// 
    /// </para>
    ///  </li> <li> 
    /// <para>
    /// MEMBER_ACCOUNT_PAYMENT_INSTRUMENT_REQUIRED: To complete this operation with this member
    /// account, you first must associate a valid payment instrument, such as a credit card,
    /// with the account. For more information, see <a href="https://docs.aws.amazon.com/organizations/latest/userguide/orgs_manage_account-before-remove.html">Considerations
    /// before removing an account from an organization</a> in the <i>Organizations User Guide</i>.
    /// </para>
    ///  </li> <li> 
    /// <para>
    /// MIN_POLICY_TYPE_ATTACHMENT_LIMIT_EXCEEDED: You attempted to detach a policy from an
    /// entity that would cause the entity to have fewer than the minimum number of policies
    /// of a certain type required.
    /// </para>
    ///  </li> <li> 
    /// <para>
    /// ONE_TIME_PASSCODE_ATTEMPTS_EXCEEDED: Too many incorrect one-time passcode attempts.
    /// Request a new passcode with <c>ResendOneTimePasscode</c>, and then try again.
    /// </para>
    ///  </li> <li> 
    /// <para>
    /// ONE_TIME_PASSCODE_EXPIRED: The one-time passcode expired. A passcode is valid for
    /// 15 minutes. Request a new passcode with <c>ResendOneTimePasscode</c>, and then try
    /// again.
    /// </para>
    ///  </li> <li> 
    /// <para>
    /// ONE_TIME_PASSCODE_INVALID: The one-time passcode doesn't match. Check the passcode
    /// in the most recent email, and then try again.
    /// </para>
    ///  </li> <li> 
    /// <para>
    /// ONE_TIME_PASSCODE_NOT_APPLICABLE: One-time passcodes don't apply to this resource.
    /// </para>
    ///  </li> <li> 
    /// <para>
    /// ONE_TIME_PASSCODE_REQUIRED: This operation requires a one-time passcode. In the <c>OneTimePasscode</c>
    /// parameter, specify the passcode that we sent to the primary email address of the account.
    /// </para>
    ///  </li> <li> 
    /// <para>
    /// ONE_TIME_PASSCODE_RESEND_LIMIT_EXCEEDED: You requested the maximum number of new one-time
    /// passcodes for this resource. For next steps, see the <i>Organizations User Guide</i>.
    /// </para>
    ///  </li> <li> 
    /// <para>
    /// ORGANIZATION_NOT_IN_ALL_FEATURES_MODE: You attempted to perform an operation that
    /// requires the organization to be configured to support all features. An organization
    /// that supports only consolidated billing features can't perform this operation.
    /// </para>
    ///  </li> <li> 
    /// <para>
    /// OU_DEPTH_LIMIT_EXCEEDED: You attempted to create an OU tree that is too many levels
    /// deep.
    /// </para>
    ///  </li> <li> 
    /// <para>
    /// OU_NUMBER_LIMIT_EXCEEDED: You attempted to exceed the number of OUs that you can have
    /// in an organization.
    /// </para>
    ///  </li> <li> 
    /// <para>
    /// POLICY_CONTENT_LIMIT_EXCEEDED: You attempted to create a policy that is larger than
    /// the maximum size.
    /// </para>
    ///  </li> <li> 
    /// <para>
    /// POLICY_NUMBER_LIMIT_EXCEEDED: You attempted to exceed the number of policies that
    /// you can have in an organization.
    /// </para>
    ///  </li> <li> 
    /// <para>
    /// POLICY_TYPE_ENABLED_FOR_THIS_SERVICE: You attempted to disable service access before
    /// you disabled the policy type (for example, SECURITYHUB_POLICY). To complete this operation,
    /// you must first disable the policy type.
    /// </para>
    ///  </li> <li> 
    /// <para>
    /// RESPONSIBILITY_TRANSFER_MAX_INBOUND_QUOTA_VIOLATION: You have exceeded your inbound
    /// transfers limit.
    /// </para>
    ///  </li> <li> 
    /// <para>
    /// RESPONSIBILITY_TRANSFER_MAX_LEVEL_VIOLATION: You have exceeded the maximum length
    /// of your transfer chain.
    /// </para>
    ///  </li> <li> 
    /// <para>
    /// RESPONSIBILITY_TRANSFER_MAX_OUTBOUND_QUOTA_VIOLATION: You have exceeded your outbound
    /// transfers limit.
    /// </para>
    ///  </li> <li> 
    /// <para>
    /// RESPONSIBILITY_TRANSFER_MAX_TRANSFERS_QUOTA_VIOLATION: You have exceeded the maximum
    /// number of inbound transfers allowed in a transfer chain.
    /// </para>
    ///  </li> <li> 
    /// <para>
    /// SERVICE_ACCESS_NOT_ENABLED:
    /// </para>
    ///  <ul> <li> 
    /// <para>
    /// You attempted to register a delegated administrator before you enabled service access.
    /// Call the <c>EnableAWSServiceAccess</c> API first.
    /// </para>
    ///  </li> <li> 
    /// <para>
    /// You attempted to enable a policy type before you enabled service access. Call the
    /// <c>EnableAWSServiceAccess</c> API first.
    /// </para>
    ///  </li> </ul> </li> <li> 
    /// <para>
    /// TAG_POLICY_VIOLATION: You attempted to create or update a resource with tags that
    /// are not compliant with the tag policy requirements for this account.
    /// </para>
    ///  </li> <li> 
    /// <para>
    /// TRANSFER_RESPONSIBILITY_SOURCE_DELETION_IN_PROGRESS: The source organization cannot
    /// accept this transfer invitation because it is marked for deletion.
    /// </para>
    ///  </li> <li> 
    /// <para>
    /// TRANSFER_RESPONSIBILITY_TARGET_DELETION_IN_PROGRESS: The source organization cannot
    /// accept this transfer invitation because target organization is marked for deletion.
    /// </para>
    ///  </li> <li> 
    /// <para>
    /// TRANSFER_RESPONSIBILITY_UPDATE_NOT_ALLOWED: You cannot update this transfer because
    /// it is no longer active. Transfers that have been withdrawn, declined, expired, or
    /// cancelled cannot be modified.
    /// </para>
    ///  </li> <li> 
    /// <para>
    /// UNMET_BILLING_PREREQUISITE: Your current billing configuration is unsupported. Contact
    /// Amazon Web Services Support for assistance.
    /// </para>
    ///  </li> <li> 
    /// <para>
    /// UNSUPPORTED_PRICING: Ineligible for Billing Transfer. Your organization is subject
    /// to a pricing agreement with Amazon Web Services that Billing Transfer does not support.
    /// </para>
    ///  </li> <li> 
    /// <para>
    /// WAIT_PERIOD_ACTIVE: After you create an Amazon Web Services account, you must wait
    /// until at least four days after the account was created. Invited accounts aren't subject
    /// to this waiting period.
    /// </para>
    ///  </li> </ul>
    /// </summary>
#if !NETSTANDARD
    [Serializable]
#endif
    public partial class ConstraintViolationException : AmazonOrganizationsException
    {
        /// <summary>
        /// Default constructor for ConstraintViolationException
        /// message.
        /// </summary>
        public ConstraintViolationException() : base() { }

        /// <summary>
        /// Constructs a new ConstraintViolationException with the specified error
        /// message.
        /// </summary>
        /// <param name="message">
        /// Describes the error encountered.
        /// </param>
        public ConstraintViolationException(string message) : base(message) { }

        /// <summary>
        /// Construct instance of ConstraintViolationException
        /// </summary>
        public ConstraintViolationException(string message, Exception innerException) : base(message, innerException) { }

        /// <summary>
        /// Construct instance of ConstraintViolationException
        /// </summary>
        public ConstraintViolationException(Exception innerException) : base(innerException) { }

        /// <summary>
        /// Construct instance of ConstraintViolationException
        /// </summary>
        public ConstraintViolationException(string message, Exception innerException, Amazon.Runtime.ErrorType errorType, string errorCode, string requestId, HttpStatusCode statusCode) : base(message, innerException, errorType, errorCode, requestId, statusCode) { }

        /// <summary>
        /// Construct instance of ConstraintViolationException
        /// </summary>
        public ConstraintViolationException(string message, Amazon.Runtime.ErrorType errorType, string errorCode, string requestId, HttpStatusCode statusCode) : base(message, errorType, errorCode, requestId, statusCode) { }

        /// <summary>
        /// Gets and sets the property Reason.
        /// </summary>
        public ConstraintViolationExceptionReason Reason { get; set; }

        /// <summary>
        /// Checks to see if the Reason property is set.
        /// </summary>
        internal bool IsSetReason() => this.Reason != null;

#if !NETSTANDARD
        /// <summary>
        /// Constructs a new instance of the ConstraintViolationException class with serialized data.
        /// </summary>
        /// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data about the exception being thrown.</param>
        /// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual information about the source or destination.</param>
        /// <exception cref="T:System.ArgumentNullException">The <paramref name="info" /> parameter is null. </exception>
        /// <exception cref="T:System.Runtime.Serialization.SerializationException">The class name is null or <see cref="P:System.Exception.HResult" /> is zero (0). </exception>
        protected ConstraintViolationException(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context)
            : base(info, context)
        {
            this.Reason = (ConstraintViolationExceptionReason)info.GetValue("Reason", typeof(ConstraintViolationExceptionReason));
        }

        /// <summary>
        /// Sets the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> with information about the exception.
        /// </summary>
        /// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data about the exception being thrown.</param>
        /// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual information about the source or destination.</param>
        /// <exception cref="T:System.ArgumentNullException">The <paramref name="info" /> parameter is a null reference (Nothing in Visual Basic). </exception>
        [System.Security.SecurityCritical]
        public override void GetObjectData(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context)
        {
            base.GetObjectData(info, context);
            info.AddValue("Reason", this.Reason);
        }
#endif
    }
}
