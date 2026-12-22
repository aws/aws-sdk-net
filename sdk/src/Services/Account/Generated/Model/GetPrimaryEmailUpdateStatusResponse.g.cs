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
    /// This is the response object from the GetPrimaryEmailUpdateStatus operation.
    /// </summary>
    public partial class GetPrimaryEmailUpdateStatusResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property MpaStatus. 
        /// <para>
        /// The approval session for the primary email update, with its Amazon Resource Name (ARN)
        /// and status. This member is present only when the update required multi-party approval.
        /// </para>
        /// </summary>
        public PrimaryEmailMpaStatus MpaStatus { get; set; }

        /// <summary>
        /// Checks to see if the MpaStatus property is set.
        /// </summary>
        internal bool IsSetMpaStatus() => this.MpaStatus != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The status of the most recent primary email update request. A status of <c>PENDING_APPROVAL</c>
        /// means the update is waiting for approval from the account's multi-party approval team.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public PrimaryEmailUpdateStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property UpdatedAt. 
        /// <para>
        /// The date and time that the most recent primary email update status was last changed.
        /// </para>
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Checks to see if the UpdatedAt property is set.
        /// </summary>
        internal bool IsSetUpdatedAt() => this.UpdatedAt.HasValue;
    }
}
