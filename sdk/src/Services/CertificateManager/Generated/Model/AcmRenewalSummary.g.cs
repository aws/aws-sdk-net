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

namespace Amazon.CertificateManager.Model
{
    /// <summary>
    /// ACM RenewalSummary, without its domain validation details.
    /// </summary>
    public partial class AcmRenewalSummary
    {
        /// <summary>
        /// Gets and sets the property RenewalStatus. ACM RenewalStatus: where the renewal is.
        /// </summary>
        [AWSProperty(Required = true)]
        public AcmRenewalStatus RenewalStatus { get; set; }

        /// <summary>
        /// Checks to see if the RenewalStatus property is set.
        /// </summary>
        internal bool IsSetRenewalStatus() => this.RenewalStatus != null;

        /// <summary>
        /// Gets and sets the property RenewalStatusReason. ACM RenewalStatusReason: why the renewal
        /// failed. Present only when ACM reports one.
        /// </summary>
        public AcmFailureReason RenewalStatusReason { get; set; }

        /// <summary>
        /// Checks to see if the RenewalStatusReason property is set.
        /// </summary>
        internal bool IsSetRenewalStatusReason() => this.RenewalStatusReason != null;

        /// <summary>
        /// Gets and sets the property UpdatedAt. ACM UpdatedAt: when the renewal status last
        /// changed, as ACM reports it. This is the time ACM reports, not when the inventory read
        /// it.
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Checks to see if the UpdatedAt property is set.
        /// </summary>
        internal bool IsSetUpdatedAt() => this.UpdatedAt.HasValue;
    }
}
