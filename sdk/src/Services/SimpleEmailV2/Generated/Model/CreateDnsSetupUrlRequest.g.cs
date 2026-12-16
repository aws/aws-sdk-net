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

namespace Amazon.SimpleEmailV2.Model
{
    /// <summary>
    /// Container for the parameters to the CreateDnsSetupUrl operation. Returns a DNS setup
    /// URL that you open at the DNS provider of a domain identity to review and approve the
    /// DNS records that Amazon SES recommends. Amazon SES doesn't write any DNS records itself.
    /// Your DNS provider publishes them only after you approve them there. <para> To choose
    /// which record sets to request, supply the matching block in the request. You can request
    /// the following record sets: </para> <ul> <li> <para> <c>Dkim</c> – Easy DKIM. </para>
    /// </li> <li> <para> <c>MailFrom</c> – A custom MAIL FROM domain. </para> </li> <li>
    /// <para> <c>Dmarc</c> – Domain-based Message Authentication, Reporting, and Conformance
    /// (DMARC). </para> </li> <li> <para> <c>Tracking</c> – Open and click tracking. </para>
    /// </li> <li> <para> <c>Bimi</c> – Brand Indicators for Message Identification (BIMI).
    /// </para> </li> </ul> <para> You must supply at least one of these blocks. If you don't,
    /// the request returns a <c>BadRequestException</c>. </para> <para> For each record set
    /// that you request, the <c>SetupRecords</c> field in the response reports whether that
    /// set was <c>INCLUDED</c> in the URL or <c>SKIPPED</c>. When a set is skipped, the field
    /// also reports the reason. </para> <para> Amazon SES skips a record set for one of the
    /// following reasons: </para> <ul> <li> <para> The records already exist, and Amazon
    /// SES keeps them. </para> </li> <li> <para> The records would conflict with records
    /// that Amazon SES manages, or Amazon SES can't resolve the DNS name. </para> </li> <li>
    /// <para> The identity has nothing to publish for the set. </para> </li> <li> <para>
    /// The identity doesn't use Easy DKIM for signing. </para> </li> </ul> <para> The response
    /// includes <c>SetupUrl</c> only when at least one requested record set is <c>INCLUDED</c>.
    /// When no record set is included, the response omits <c>SetupUrl</c> and reports the
    /// outcome for each requested set. For manual setup, get the DKIM tokens and MAIL FROM
    /// domain from <c>GetEmailIdentity</c>. </para> <para> The <c>EmailIdentity</c> that
    /// you specify must be a domain identity in your account. If you specify an email address
    /// identity, the request returns a <c>BadRequestException</c>. If the domain identity
    /// doesn't exist in your account, the request returns a <c>NotFoundException</c>. </para>
    /// <para> If the domain's DNS provider doesn't support automatic setup, the request returns
    /// a <c>DnsSetupNotSupportedException</c>. </para>
    /// </summary>
    public partial class CreateDnsSetupUrlRequest : AmazonSimpleEmailServiceV2Request
    {
        /// <summary>
        /// Gets and sets the property Bimi. 
        /// <para>
        /// Include this block to request a Brand Indicators for Message Identification (BIMI)
        /// record for the identity, at <c>default._bimi</c> below the domain identity. Amazon
        /// SES leaves this record out when a BIMI record already exists there, or is inherited
        /// from the identity's organizational domain.
        /// </para>
        /// </summary>
        public DnsSetupBimi Bimi { get; set; }

        /// <summary>
        /// Checks to see if the Bimi property is set.
        /// </summary>
        internal bool IsSetBimi() => this.Bimi != null;

        /// <summary>
        /// Gets and sets the property Dkim. 
        /// <para>
        /// Include this block to request the Easy DKIM CNAME records for the identity.
        /// </para>
        /// </summary>
        public DnsSetupDkim Dkim { get; set; }

        /// <summary>
        /// Checks to see if the Dkim property is set.
        /// </summary>
        internal bool IsSetDkim() => this.Dkim != null;

        /// <summary>
        /// Gets and sets the property Dmarc. 
        /// <para>
        /// Include this block to request a Domain-based Message Authentication, Reporting, and
        /// Conformance (DMARC) record for the identity. Amazon SES leaves this record out when
        /// a DMARC record already exists at the identity, or at a parent domain whose DMARC policy
        /// a receiver would apply.
        /// </para>
        /// </summary>
        public DnsSetupDmarc Dmarc { get; set; }

        /// <summary>
        /// Checks to see if the Dmarc property is set.
        /// </summary>
        internal bool IsSetDmarc() => this.Dmarc != null;

        /// <summary>
        /// Gets and sets the property EmailIdentity. 
        /// <para>
        /// The domain identity that the DNS records apply to. This must be a domain identity
        /// in your account.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1)]
        public string EmailIdentity { get; set; }

        /// <summary>
        /// Checks to see if the EmailIdentity property is set.
        /// </summary>
        internal bool IsSetEmailIdentity() => this.EmailIdentity != null;

        /// <summary>
        /// Gets and sets the property MailFrom. 
        /// <para>
        /// Include this block to request the MX and Sender Policy Framework (SPF) records for
        /// the identity's custom MAIL FROM domain.
        /// </para>
        /// </summary>
        public DnsSetupMailFrom MailFrom { get; set; }

        /// <summary>
        /// Checks to see if the MailFrom property is set.
        /// </summary>
        internal bool IsSetMailFrom() => this.MailFrom != null;

        /// <summary>
        /// Gets and sets the property Tracking. 
        /// <para>
        /// Include this block to request the open and click tracking CNAME record for the identity,
        /// at the subdomain that you specify.
        /// </para>
        /// </summary>
        public DnsSetupTracking Tracking { get; set; }

        /// <summary>
        /// Checks to see if the Tracking property is set.
        /// </summary>
        internal bool IsSetTracking() => this.Tracking != null;
    }
}
