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
    /// This is the response object from the AcceptPrimaryEmailUpdate operation.
    /// </summary>
    public partial class AcceptPrimaryEmailUpdateResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property MpaSessionArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the approval session started for the associated
        /// team. This member is present only when the update requires approval. When the update
        /// requires approval, the <c>Status</c> is <c>PENDING_APPROVAL</c> and the primary email
        /// address changes only after the session is approved.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 20, Max = 2048)]
        public string MpaSessionArn { get; set; }

        /// <summary>
        /// Checks to see if the MpaSessionArn property is set.
        /// </summary>
        internal bool IsSetMpaSessionArn() => this.MpaSessionArn != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// Retrieves the status of the accepted primary email update request. When the account
        /// is protected by multi-party approval, accepting the update starts an approval session
        /// and the status is <c>PENDING_APPROVAL</c>, which means the update is waiting for approval
        /// from the account's multi-party approval team. The primary email address changes only
        /// after the approval session is approved.
        /// </para>
        /// </summary>
        public PrimaryEmailUpdateStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;
    }
}
