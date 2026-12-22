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
    /// Describes a request to change the multi-party approval configuration of an account.
    /// </summary>
    public partial class ConfigurationRequestDetails
    {
        /// <summary>
        /// Gets and sets the property CompletedAt. 
        /// <para>
        /// The date and time when the request ended, in ISO 8601 format. This member is omitted
        /// while the request is pending.
        /// </para>
        /// </summary>
        public DateTime? CompletedAt { get; set; }

        /// <summary>
        /// Checks to see if the CompletedAt property is set.
        /// </summary>
        internal bool IsSetCompletedAt() => this.CompletedAt.HasValue;

        /// <summary>
        /// Gets and sets the property CurrentTeamSessionArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the approval session for the team that was associated
        /// with the account when the request started. This member is omitted when the request
        /// enables multi-party approval.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 20, Max = 2048)]
        public string CurrentTeamSessionArn { get; set; }

        /// <summary>
        /// Checks to see if the CurrentTeamSessionArn property is set.
        /// </summary>
        internal bool IsSetCurrentTeamSessionArn() => this.CurrentTeamSessionArn != null;

        /// <summary>
        /// Gets and sets the property NewTeamSessionArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the approval session for the requested team. This
        /// member is omitted for <c>DeleteMpaConfiguration</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 20, Max = 2048)]
        public string NewTeamSessionArn { get; set; }

        /// <summary>
        /// Checks to see if the NewTeamSessionArn property is set.
        /// </summary>
        internal bool IsSetNewTeamSessionArn() => this.NewTeamSessionArn != null;

        /// <summary>
        /// Gets and sets the property Operation. 
        /// <para>
        /// The operation that created the request, either <c>PutMpaConfiguration</c> or <c>DeleteMpaConfiguration</c>.
        /// </para>
        /// </summary>
        public Operation Operation { get; set; }

        /// <summary>
        /// Checks to see if the Operation property is set.
        /// </summary>
        internal bool IsSetOperation() => this.Operation != null;

        /// <summary>
        /// Gets and sets the property RequestedProtectedActionsVersion. 
        /// <para>
        /// For <c>PutMpaConfiguration</c>, the version of protected actions that the request
        /// applies.
        /// </para>
        /// </summary>
        public ProtectedActionsVersion RequestedProtectedActionsVersion { get; set; }

        /// <summary>
        /// Checks to see if the RequestedProtectedActionsVersion property is set.
        /// </summary>
        internal bool IsSetRequestedProtectedActionsVersion() => this.RequestedProtectedActionsVersion != null;

        /// <summary>
        /// Gets and sets the property RequestedTeamArn. 
        /// <para>
        /// For <c>PutMpaConfiguration</c>, the Amazon Resource Name (ARN) of the team that the
        /// request associates with the account. This member is omitted for <c>DeleteMpaConfiguration</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 20, Max = 2048)]
        public string RequestedTeamArn { get; set; }

        /// <summary>
        /// Checks to see if the RequestedTeamArn property is set.
        /// </summary>
        internal bool IsSetRequestedTeamArn() => this.RequestedTeamArn != null;

        /// <summary>
        /// Gets and sets the property StartedAt. 
        /// <para>
        /// The date and time when the request started, in ISO 8601 format.
        /// </para>
        /// </summary>
        public DateTime? StartedAt { get; set; }

        /// <summary>
        /// Checks to see if the StartedAt property is set.
        /// </summary>
        internal bool IsSetStartedAt() => this.StartedAt.HasValue;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The status of the configuration request. Valid values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>PENDING</c>: The request is waiting for one or more approvals.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>APPROVED</c>: The request received every required approval, and the change took
        /// effect.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>FAILED</c> or <c>CANCELLED</c>: The request ended without the change taking effect.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public RequestStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;
    }
}
