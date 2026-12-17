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

namespace Amazon.CloudFront.Model
{
    /// <summary>
    /// The details about the domain result.
    /// </summary>
    public partial class DomainResult
    {
        /// <summary>
        /// Gets and sets the property Domain. 
        /// <para>
        /// The specified domain.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string Domain { get; set; }

        /// <summary>
        /// Checks to see if the Domain property is set.
        /// </summary>
        internal bool IsSetDomain() => this.Domain != null;

        /// <summary>
        /// Gets and sets the property ServeOn. 
        /// <para>
        /// Specifies which requests for this domain CloudFront routes to the distribution tenant.
        /// Valid values are:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>any</c> – CloudFront routes requests for this domain to the distribution tenant
        /// regardless of the IP address that they arrive on. This is the default if you don't
        /// specify a value.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>anycast-ip-list-only</c> – CloudFront routes requests for this domain to the distribution
        /// tenant only when they arrive on the Anycast static IPs of the distribution tenant's
        /// connection group. CloudFront treats requests that arrive on other IP addresses as
        /// requests for an unknown domain.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public ServeOn ServeOn { get; set; }

        /// <summary>
        /// Checks to see if the ServeOn property is set.
        /// </summary>
        internal bool IsSetServeOn() => this.ServeOn != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// Whether the domain is active or inactive.
        /// </para>
        /// </summary>
        public DomainStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property StatusReason. 
        /// <para>
        /// Explains the reason for the domain's status.
        /// </para>
        /// </summary>
        public string StatusReason { get; set; }

        /// <summary>
        /// Checks to see if the StatusReason property is set.
        /// </summary>
        internal bool IsSetStatusReason() => this.StatusReason != null;

        /// <summary>
        /// Gets and sets the property StatusReasonCode. 
        /// <para>
        /// The reason for the domain's status. CloudFront evaluates the reason when the distribution
        /// tenant is created or updated. Valid values are:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>https-tenant-certificate</c> – The domain is active, and a valid certificate on
        /// the distribution tenant covers it. CloudFront uses that certificate for HTTPS requests
        /// for the domain.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>https-distribution-certificate</c> – The domain is active, and a valid certificate
        /// on the multi-tenant distribution covers it. The distribution tenant doesn't have a
        /// valid certificate that covers the domain. CloudFront uses the multi-tenant distribution's
        /// certificate for HTTPS requests for the domain.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>http-only-expired-tenant-certificate</c> – The domain is active, but the certificate
        /// on the distribution tenant that covers it has expired, and no valid certificate on
        /// the multi-tenant distribution covers it. CloudFront serves the domain only over HTTP,
        /// and only if the cache behaviors of the multi-tenant distribution allow HTTP.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>http-only-expired-distribution-certificate</c> – The domain is active, but the
        /// certificate on the multi-tenant distribution that covers it has expired, and no certificate
        /// on the distribution tenant covers it. CloudFront serves the domain only over HTTP,
        /// and only if the cache behaviors of the multi-tenant distribution allow HTTP.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>http-only-no-covering-certificate</c> – The domain is active, but no certificate
        /// on the distribution tenant or the multi-tenant distribution covers it. CloudFront
        /// serves the domain only over HTTP, and only if the cache behaviors of the multi-tenant
        /// distribution allow HTTP.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>domain-control-not-established</c> – The domain is inactive because CloudFront
        /// couldn't validate that you control it. CloudFront doesn't respond to viewer requests
        /// for the domain.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>not-evaluated</c> – CloudFront hasn't evaluated a reason for the domain's status.
        /// For example, the distribution tenant hasn't been updated since CloudFront started
        /// to report status reasons.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public StatusReasonCode StatusReasonCode { get; set; }

        /// <summary>
        /// Checks to see if the StatusReasonCode property is set.
        /// </summary>
        internal bool IsSetStatusReasonCode() => this.StatusReasonCode != null;
    }
}
