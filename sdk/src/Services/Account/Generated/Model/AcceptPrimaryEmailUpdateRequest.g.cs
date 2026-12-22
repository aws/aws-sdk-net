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

namespace Amazon.Account.Model
{
    /// <summary>
    /// Container for the parameters to the AcceptPrimaryEmailUpdate operation. Accepts the
    /// request that originated from <a>StartPrimaryEmailUpdate</a> to update the primary
    /// email address (also known as the root user email address) for the specified account.
    /// </summary>
    public partial class AcceptPrimaryEmailUpdateRequest : AmazonAccountRequest
    {
        /// <summary>
        /// Gets and sets the property AccountId. 
        /// <para>
        /// Specifies the 12-digit account ID number of the Amazon Web Services account that you
        /// want to access or modify with this operation. To use this parameter, the caller must
        /// be an identity in the <a href="https://docs.aws.amazon.com/organizations/latest/userguide/orgs_getting-started_concepts.html#account">organization's
        /// management account</a> or a delegated administrator account. The specified account
        /// ID must be a member account in the same organization. The organization must have <a
        /// href="https://docs.aws.amazon.com/organizations/latest/userguide/orgs_manage_org_support-all-features.html">all
        /// features enabled</a>, and the organization must have <a href="https://docs.aws.amazon.com/organizations/latest/userguide/orgs_integrate_services.html">trusted
        /// access</a> enabled for the Account Management service, and optionally a <a href="https://docs.aws.amazon.com/organizations/latest/userguide/orgs_getting-started_concepts.html#delegated-admin">delegated
        /// admin</a> account assigned.
        /// </para>
        ///  
        /// <para>
        /// This operation can only be called from the management account or the delegated administrator
        /// account of an organization for a member account.
        /// </para>
        ///  
        /// <para>
        /// The <c>AccountId</c> is optional. If you omit it, the operation applies to the calling
        /// account. Omitting <c>AccountId</c> is supported when the caller is the management
        /// account of an organization that has multi-party approval enabled.
        /// </para>
        ///  <note> 
        /// <para>
        /// The management account can't specify its own <c>AccountId</c>.
        /// </para>
        ///  </note>
        /// </summary>
        public string AccountId { get; set; }

        /// <summary>
        /// Checks to see if the AccountId property is set.
        /// </summary>
        internal bool IsSetAccountId() => this.AccountId != null;

        /// <summary>
        /// Gets and sets the property Otp. 
        /// <para>
        /// The OTP code sent to the <c>PrimaryEmail</c> specified on the <c>StartPrimaryEmailUpdate</c>
        /// API call.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true)]
        public string Otp { get; set; }

        /// <summary>
        /// Checks to see if the Otp property is set.
        /// </summary>
        internal bool IsSetOtp() => this.Otp != null;

        /// <summary>
        /// Gets and sets the property PrimaryEmail. 
        /// <para>
        /// The new primary email address for use with the specified account. This must match
        /// the <c>PrimaryEmail</c> from the <c>StartPrimaryEmailUpdate</c> API call.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true, Min = 5, Max = 64)]
        public string PrimaryEmail { get; set; }

        /// <summary>
        /// Checks to see if the PrimaryEmail property is set.
        /// </summary>
        internal bool IsSetPrimaryEmail() => this.PrimaryEmail != null;

        /// <summary>
        /// Gets and sets the property RequesterComment. 
        /// <para>
        /// An optional comment, up to 200 characters. When multi-party approval protects the
        /// account, accepting the update starts an approval session for the associated team,
        /// and the approvers see this comment with the approval request.
        /// </para>
        /// </summary>
        [AWSProperty(Sensitive = true, Max = 200)]
        public string RequesterComment { get; set; }

        /// <summary>
        /// Checks to see if the RequesterComment property is set.
        /// </summary>
        internal bool IsSetRequesterComment() => this.RequesterComment != null;
    }
}
