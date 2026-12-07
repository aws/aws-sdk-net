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

namespace Amazon.ACMPCA.Model
{
    /// <summary>
    /// Describes a replica Region where a <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_BatchCreateCertificateAuthorityReplica.html">BatchCreateCertificateAuthorityReplica</a>
    /// request failed.
    /// </summary>
    public partial class FailedReplica
    {
        /// <summary>
        /// Gets and sets the property FailureReason. 
        /// <para>
        /// The reason Amazon Web Services Private CA could not create the replica. Valid values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>CONFLICT</c> – The Region already has a replica of the CA. You don't need to retry
        /// this Region.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>INVALID_TAG</c> – A tag for the replica is not valid. Fix the tag, and then retry
        /// the Region.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>LIMIT_EXCEEDED</c> – The Region is at its quota for CAs. Delete a CA in the Region
        /// or request a quota increase, and then retry the Region.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>OTHER</c> – The request failed for another reason. For details, see <c>Message</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>REQUEST_IN_PROGRESS</c> – An earlier request with the same idempotency token hasn't
        /// finished. Retry the Region later.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>REQUEST_TIMED_OUT</c> – The request for the Region didn't finish in time. Retry
        /// the Region.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true)]
        public ReplicaFailureReason FailureReason { get; set; }

        /// <summary>
        /// Checks to see if the FailureReason property is set.
        /// </summary>
        internal bool IsSetFailureReason() => this.FailureReason != null;

        /// <summary>
        /// Gets and sets the property Message. 
        /// <para>
        /// A description of the failure.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string Message { get; set; }

        /// <summary>
        /// Checks to see if the Message property is set.
        /// </summary>
        internal bool IsSetMessage() => this.Message != null;

        /// <summary>
        /// Gets and sets the property Region. 
        /// <para>
        /// The replica Region where the request failed.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string Region { get; set; }

        /// <summary>
        /// Checks to see if the Region property is set.
        /// </summary>
        internal bool IsSetRegion() => this.Region != null;
    }
}
