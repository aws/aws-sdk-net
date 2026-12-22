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
    /// Container for the parameters to the PutMpaConfiguration operation. Enables multi-party
    /// approval for the calling management account, or changes its approval team. The operation
    /// starts the required approval sessions and returns an HTTP 202 response. The change
    /// takes effect only after every session is approved. <para> To enable multi-party approval,
    /// the new team must approve. To change the team, both the new team and the currently
    /// associated team must approve. </para> <para> Each approval session lasts 24 hours.
    /// If a session is rejected or expires, the configuration doesn't change. The account
    /// can have only one pending configuration request at a time. </para> <para> When multi-party
    /// approval isn't yet enabled, the request must come from the root user of the management
    /// account. </para>
    /// </summary>
    public partial class PutMpaConfigurationRequest : AmazonAccountRequest
    {
        /// <summary>
        /// Gets and sets the property ClientToken. 
        /// <para>
        /// A unique, case-sensitive identifier that you provide to ensure the idempotency of
        /// the request. If you retry a request with the same client token and the same parameters,
        /// the operation returns the result of the original request without an error and doesn't
        /// start new approval sessions. If you use the same client token with different parameters,
        /// the operation returns a <c>ConflictException</c>. Amazon Web Services SDKs generate
        /// a client token for you if you don't specify one.
        /// </para>
        /// </summary>
        public string ClientToken { get; set; }

        /// <summary>
        /// Checks to see if the ClientToken property is set.
        /// </summary>
        internal bool IsSetClientToken() => this.ClientToken != null;

        /// <summary>
        /// Gets and sets the property MpaApprovalTeamArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the multi-party approval team to associate with
        /// the account. The team must be an <c>AWS::MPA::ApprovalTeam</c> in the calling account,
        /// must be active, and must not be pending deletion. It must be different from the team
        /// that is currently associated with the account.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 20, Max = 2048)]
        public string MpaApprovalTeamArn { get; set; }

        /// <summary>
        /// Checks to see if the MpaApprovalTeamArn property is set.
        /// </summary>
        internal bool IsSetMpaApprovalTeamArn() => this.MpaApprovalTeamArn != null;

        /// <summary>
        /// Gets and sets the property ProtectedActionsVersion. 
        /// <para>
        /// The version of protected actions to apply to the account. When you enable multi-party
        /// approval, including when you re-enable it after removing it, you must specify the
        /// newest version (<c>V1</c>). When you change an existing configuration, you can keep
        /// the current version or move to a newer version. You can't move to an older version.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public ProtectedActionsVersion ProtectedActionsVersion { get; set; }

        /// <summary>
        /// Checks to see if the ProtectedActionsVersion property is set.
        /// </summary>
        internal bool IsSetProtectedActionsVersion() => this.ProtectedActionsVersion != null;

        /// <summary>
        /// Gets and sets the property RequesterComment. 
        /// <para>
        /// An optional comment, up to 200 characters, that the approvers see with the approval
        /// request. Use it to explain why you're making the change.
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
