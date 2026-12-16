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

namespace Amazon.Continuum.Model
{
    /// <summary>
    /// This is the response object from the CreateTargetDomain operation.
    /// </summary>
    public partial class CreateTargetDomainResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property CreatedAt. 
        /// <para>
        /// Timestamp when the target domain was registered.
        /// </para>
        /// </summary>
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Checks to see if the CreatedAt property is set.
        /// </summary>
        internal bool IsSetCreatedAt() => this.CreatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property DomainName. 
        /// <para>
        /// Name of the created target domain.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string DomainName { get; set; }

        /// <summary>
        /// Checks to see if the DomainName property is set.
        /// </summary>
        internal bool IsSetDomainName() => this.DomainName != null;

        /// <summary>
        /// Gets and sets the property TargetDomainId. 
        /// <para>
        /// Unique identifier of the created target domain.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string TargetDomainId { get; set; }

        /// <summary>
        /// Checks to see if the TargetDomainId property is set.
        /// </summary>
        internal bool IsSetTargetDomainId() => this.TargetDomainId != null;

        /// <summary>
        /// Gets and sets the property VerificationDetails. 
        /// <para>
        /// Verification details to verify registered target domain.
        /// </para>
        /// </summary>
        public TargetDomainVerificationDetails VerificationDetails { get; set; }

        /// <summary>
        /// Checks to see if the VerificationDetails property is set.
        /// </summary>
        internal bool IsSetVerificationDetails() => this.VerificationDetails != null;

        /// <summary>
        /// Gets and sets the property VerificationStatus. 
        /// <para>
        /// Current verification status of the registered target domain.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public TargetDomainStatus VerificationStatus { get; set; }

        /// <summary>
        /// Checks to see if the VerificationStatus property is set.
        /// </summary>
        internal bool IsSetVerificationStatus() => this.VerificationStatus != null;

        /// <summary>
        /// Gets and sets the property VerificationStatusReason. 
        /// <para>
        /// Reason for the current target domain verification status.
        /// </para>
        /// </summary>
        public string VerificationStatusReason { get; set; }

        /// <summary>
        /// Checks to see if the VerificationStatusReason property is set.
        /// </summary>
        internal bool IsSetVerificationStatusReason() => this.VerificationStatusReason != null;

        /// <summary>
        /// Gets and sets the property VerifiedAt. 
        /// <para>
        /// Timestamp when the target domain was last successfully verified.
        /// </para>
        /// </summary>
        public DateTime? VerifiedAt { get; set; }

        /// <summary>
        /// Checks to see if the VerifiedAt property is set.
        /// </summary>
        internal bool IsSetVerifiedAt() => this.VerifiedAt.HasValue;
    }
}
