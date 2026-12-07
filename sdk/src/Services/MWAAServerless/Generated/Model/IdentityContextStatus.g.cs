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

namespace Amazon.MWAAServerless.Model
{
    /// <summary>
    /// Describes whether scheduled runs of a workflow version can still carry the identity
    /// context from the request that created that version. Amazon Managed Workflows for Apache
    /// Airflow Serverless returns this information only for workflows that have <c>OnBehalfOf</c>
    /// set to <c>ORIGIN_IDENTITY</c>.
    /// </summary>
    public partial class IdentityContextStatus
    {
        /// <summary>
        /// Gets and sets the property ExpiresAt. 
        /// <para>
        /// This value is the latest time that scheduled runs can carry the identity context,
        /// in ISO 8601 date-time format. Amazon Managed Workflows for Apache Airflow Serverless
        /// can't renew the identity context past this time. For IAM Identity Center users, the
        /// background session duration that you configure sets this limit. To extend it, update
        /// the workflow with <c>OnBehalfOf</c> set to <c>ORIGIN_IDENTITY</c> again.
        /// </para>
        /// </summary>
        public DateTime? ExpiresAt { get; set; }

        /// <summary>
        /// Checks to see if the ExpiresAt property is set.
        /// </summary>
        internal bool IsSetExpiresAt() => this.ExpiresAt.HasValue;

        /// <summary>
        /// Gets and sets the property Reason. 
        /// <para>
        /// This message explains why <c>Status</c> is <c>EXPIRED</c>, for example because the
        /// identity context reached its maximum lifetime or was revoked. Amazon Managed Workflows
        /// for Apache Airflow Serverless returns this field only when <c>Status</c> is <c>EXPIRED</c>.
        /// </para>
        /// </summary>
        public string Reason { get; set; }

        /// <summary>
        /// Checks to see if the Reason property is set.
        /// </summary>
        internal bool IsSetReason() => this.Reason != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The identity context has one of the following statuses:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>ACTIVE</c> – Scheduled runs can carry the identity context.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>EXPIRED</c> – Scheduled runs can't carry the identity context, and they fail until
        /// you update the workflow with <c>OnBehalfOf</c> set to <c>ORIGIN_IDENTITY</c> again.
        /// Sign the update request with credentials that include the identity context that you
        /// want scheduled runs to carry.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public IdentityContextStatusValue Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;
    }
}
