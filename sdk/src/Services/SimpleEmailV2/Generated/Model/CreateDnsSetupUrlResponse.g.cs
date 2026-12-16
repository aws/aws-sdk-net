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
    /// This is the response object from the CreateDnsSetupUrl operation.
    /// </summary>
    public partial class CreateDnsSetupUrlResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property DnsProvider. 
        /// <para>
        /// This field contains the name of the DNS provider that Amazon SES identified for the
        /// domain.
        /// </para>
        /// </summary>
        public string DnsProvider { get; set; }

        /// <summary>
        /// Checks to see if the DnsProvider property is set.
        /// </summary>
        internal bool IsSetDnsProvider() => this.DnsProvider != null;

        /// <summary>
        /// Gets and sets the property SetupRecords. 
        /// <para>
        /// The outcome for each requested record set. There is one entry for each block that
        /// you supplied in the request.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DnsSetupRecords SetupRecords { get; set; }

        /// <summary>
        /// Checks to see if the SetupRecords property is set.
        /// </summary>
        internal bool IsSetSetupRecords() => this.SetupRecords != null;

        /// <summary>
        /// Gets and sets the property SetupUrl. 
        /// <para>
        /// The setup URL to open at the DNS provider to approve the record updates. This field
        /// is present only when at least one requested record set is <c>INCLUDED</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 1, Max = 8000)]
        public string SetupUrl { get; set; }

        /// <summary>
        /// Checks to see if the SetupUrl property is set.
        /// </summary>
        internal bool IsSetSetupUrl() => this.SetupUrl != null;
    }
}
