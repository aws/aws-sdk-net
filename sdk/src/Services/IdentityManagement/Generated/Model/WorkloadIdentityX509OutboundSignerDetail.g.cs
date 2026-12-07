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

namespace Amazon.IdentityManagement.Model
{
    /// <summary>
    /// Contains the read-only form of one X.509 outbound signer, as reported in the <c>X509</c>
    /// member of a <a href="https://docs.aws.amazon.com/IAM/latest/APIReference/API_WorkloadIdentityOutboundSigners.html">WorkloadIdentityOutboundSigners</a>
    /// object.
    /// 
    ///  
    /// <para>
    /// The times and the status say the same thing two ways. The times are authoritative,
    /// so you can always reconstruct the state by comparing them to the current time. <c>Status</c>
    /// is IAM's own reading of those times, so the common question of whether a signer is
    /// signing does not require the arithmetic.
    /// </para>
    /// </summary>
    public partial class WorkloadIdentityX509OutboundSignerDetail
    {
        /// <summary>
        /// Gets and sets the property Configuration. 
        /// <para>
        /// The certificate authority that you attached, read back.
        /// </para>
        /// </summary>
        public WorkloadIdentityPrivateCa Configuration { get; set; }

        /// <summary>
        /// Checks to see if the Configuration property is set.
        /// </summary>
        internal bool IsSetConfiguration() => this.Configuration != null;

        /// <summary>
        /// Gets and sets the property DiscoveryExpirationTime. 
        /// <para>
        /// The date and time, in ISO 8601 date-time format, when the signer's trust material
        /// stops being published. Absent while the trust material stays published. Once set,
        /// it is later than <c>EndSigningTime</c>, because the trust material outlives the signing
        /// window so that credentials the signer already issued keep verifying until they expire.
        /// </para>
        /// </summary>
        public DateTime? DiscoveryExpirationTime { get; set; }

        /// <summary>
        /// Checks to see if the DiscoveryExpirationTime property is set.
        /// </summary>
        internal bool IsSetDiscoveryExpirationTime() => this.DiscoveryExpirationTime.HasValue;

        /// <summary>
        /// Gets and sets the property EndSigningTime. 
        /// <para>
        /// The date and time, in ISO 8601 date-time format, when the signer stops or stopped
        /// signing. Absent while the signer has no scheduled end, which is the steady state.
        /// It is set once a rotation, a disable or a delete takes the signer out of service.
        /// </para>
        /// </summary>
        public DateTime? EndSigningTime { get; set; }

        /// <summary>
        /// Checks to see if the EndSigningTime property is set.
        /// </summary>
        internal bool IsSetEndSigningTime() => this.EndSigningTime.HasValue;

        /// <summary>
        /// Gets and sets the property StartSigningTime. 
        /// <para>
        /// The date and time, in ISO 8601 date-time format, when the signer begins or began signing.
        /// </para>
        /// </summary>
        public DateTime? StartSigningTime { get; set; }

        /// <summary>
        /// Checks to see if the StartSigningTime property is set.
        /// </summary>
        internal bool IsSetStartSigningTime() => this.StartSigningTime.HasValue;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The signer's status, which IAM derives from the signer's times rather than storing.
        /// For what each value means, see <a href="https://docs.aws.amazon.com/IAM/latest/APIReference/API_WorkloadIdentityOutboundSignerSummary.html">WorkloadIdentityOutboundSignerSummary</a>.
        /// </para>
        /// </summary>
        public WorkloadIdentityOutboundSignerStatusType Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;
    }
}
