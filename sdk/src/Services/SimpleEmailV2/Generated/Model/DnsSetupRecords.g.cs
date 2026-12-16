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
    /// The outcome for each requested record set. There is one entry for each block supplied
    /// in the request.
    /// </summary>
    public partial class DnsSetupRecords
    {
        /// <summary>
        /// Gets and sets the property Bimi. 
        /// <para>
        /// The outcome for the BIMI record set. This entry is present only when you request BIMI.
        /// The value can be one of the following:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>INCLUDED</c> – No BIMI record exists at <c>default._bimi</c> below the identity
        /// or inherited from its organizational domain.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>SKIPPED</c> with the reason <c>EXISTING_RECORD</c> – A BIMI record already exists
        /// there.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>SKIPPED</c> with the reason <c>CONFLICT</c> – Amazon SES can't resolve the DNS
        /// name.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public DnsSetupRecordsResult Bimi { get; set; }

        /// <summary>
        /// Checks to see if the Bimi property is set.
        /// </summary>
        internal bool IsSetBimi() => this.Bimi != null;

        /// <summary>
        /// Gets and sets the property Dkim. 
        /// <para>
        /// The outcome for the Easy DKIM record set. This entry is present only when you request
        /// DKIM. The value can be one of the following:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>INCLUDED</c> – The identity uses Easy DKIM.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>SKIPPED</c> with the reason <c>EXTERNAL_KEY</c> – The identity doesn't use Easy
        /// DKIM for signing.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>SKIPPED</c> with the reason <c>NOT_CONFIGURED</c> – The identity has no DKIM configured.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public DnsSetupRecordsResult Dkim { get; set; }

        /// <summary>
        /// Checks to see if the Dkim property is set.
        /// </summary>
        internal bool IsSetDkim() => this.Dkim != null;

        /// <summary>
        /// Gets and sets the property Dmarc. 
        /// <para>
        /// The outcome for the DMARC record set. This entry is present only when you request
        /// DMARC. The value can be one of the following:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>INCLUDED</c> – No DMARC record exists at the identity, or at a parent domain whose
        /// DMARC policy a receiver would apply.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>SKIPPED</c> with the reason <c>EXISTING_RECORD</c> – A DMARC record already exists
        /// there.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>SKIPPED</c> with the reason <c>CONFLICT</c> – Amazon SES can't resolve the DNS
        /// name.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public DnsSetupRecordsResult Dmarc { get; set; }

        /// <summary>
        /// Checks to see if the Dmarc property is set.
        /// </summary>
        internal bool IsSetDmarc() => this.Dmarc != null;

        /// <summary>
        /// Gets and sets the property MailFrom. 
        /// <para>
        /// The outcome for the custom MAIL FROM record set. This entry is present only when you
        /// request MAIL FROM. The value can be one of the following:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>INCLUDED</c> – The identity has a custom MAIL FROM domain below the identity.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>SKIPPED</c> with the reason <c>NOT_CONFIGURED</c> – The identity has no custom
        /// MAIL FROM domain.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>SKIPPED</c> with the reason <c>CONFLICT</c> – The custom MAIL FROM domain isn't
        /// below the identity.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public DnsSetupRecordsResult MailFrom { get; set; }

        /// <summary>
        /// Checks to see if the MailFrom property is set.
        /// </summary>
        internal bool IsSetMailFrom() => this.MailFrom != null;

        /// <summary>
        /// Gets and sets the property Tracking. 
        /// <para>
        /// The outcome for the open and click tracking record set. This entry is present only
        /// when you request tracking. The value can be one of the following:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>INCLUDED</c> – The tracking subdomain holds no record.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>SKIPPED</c> with the reason <c>EXISTING_RECORD</c> – The tracking subdomain already
        /// holds a record.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>SKIPPED</c> with the reason <c>CONFLICT</c> – The tracking subdomain is the same
        /// as the custom MAIL FROM domain, or Amazon SES can't resolve the DNS name.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public DnsSetupRecordsResult Tracking { get; set; }

        /// <summary>
        /// Checks to see if the Tracking property is set.
        /// </summary>
        internal bool IsSetTracking() => this.Tracking != null;
    }
}
