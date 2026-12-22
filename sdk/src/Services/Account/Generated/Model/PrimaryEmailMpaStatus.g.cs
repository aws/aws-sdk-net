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
    /// Describes the multi-party approval status of a primary email update. This structure
    /// is present only when the update required multi-party approval.
    /// </summary>
    public partial class PrimaryEmailMpaStatus
    {
        /// <summary>
        /// Gets and sets the property SessionArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the approval session.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 20, Max = 2048)]
        public string SessionArn { get; set; }

        /// <summary>
        /// Checks to see if the SessionArn property is set.
        /// </summary>
        internal bool IsSetSessionArn() => this.SessionArn != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The status of the approval session. Valid values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>PENDING_APPROVAL</c>: The approval session is waiting for a decision from the
        /// account's multi-party approval team.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>APPROVED</c>: The approval session ended with the team's approval.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>CANCELLED</c>: The approval session was canceled.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>FAILED</c>: The approval session failed.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public PrimaryEmailMpaSessionStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;
    }
}
