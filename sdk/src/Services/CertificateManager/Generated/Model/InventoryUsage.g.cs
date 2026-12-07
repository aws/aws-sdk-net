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
    /// One place where a certificate was observed in use. This is a record of what was observed,
    /// not an AWS resource.
    /// </summary>
    public partial class InventoryUsage
    {
        /// <summary>
        /// Gets and sets the property AccountId. The account that holds the target. Absent when
        /// it is not known.
        /// </summary>
        [AWSProperty(Min = 12, Max = 12)]
        public string AccountId { get; set; }

        /// <summary>
        /// Checks to see if the AccountId property is set.
        /// </summary>
        internal bool IsSetAccountId() => this.AccountId != null;

        /// <summary>
        /// Gets and sets the property AgentReported. Detail about a usage that a provider reported.
        /// Absent for a usage that AWS Certificate Manager (ACM) reports.
        /// </summary>
        public AgentUsageDetail AgentReported { get; set; }

        /// <summary>
        /// Checks to see if the AgentReported property is set.
        /// </summary>
        internal bool IsSetAgentReported() => this.AgentReported != null;

        /// <summary>
        /// Gets and sets the property CertificateIdentifier. The identifier of the certificate
        /// in use.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string CertificateIdentifier { get; set; }

        /// <summary>
        /// Checks to see if the CertificateIdentifier property is set.
        /// </summary>
        internal bool IsSetCertificateIdentifier() => this.CertificateIdentifier != null;

        /// <summary>
        /// Gets and sets the property LastObservedAt. When the certificate was last observed
        /// at the target, to the second.
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? LastObservedAt { get; set; }

        /// <summary>
        /// Checks to see if the LastObservedAt property is set.
        /// </summary>
        internal bool IsSetLastObservedAt() => this.LastObservedAt.HasValue;

        /// <summary>
        /// Gets and sets the property Region. The Region of the target. Absent for a global resource,
        /// such as an Amazon CloudFront distribution, and when it is not known.
        /// </summary>
        [AWSProperty(Min = 6, Max = 32)]
        public string Region { get; set; }

        /// <summary>
        /// Checks to see if the Region property is set.
        /// </summary>
        internal bool IsSetRegion() => this.Region != null;

        /// <summary>
        /// Gets and sets the property Target. Where the certificate is used.
        /// </summary>
        [AWSProperty(Required = true)]
        public UsageTarget Target { get; set; }

        /// <summary>
        /// Checks to see if the Target property is set.
        /// </summary>
        internal bool IsSetTarget() => this.Target != null;
    }
}
