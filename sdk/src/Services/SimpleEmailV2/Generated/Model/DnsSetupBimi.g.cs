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
    /// Requests a BIMI record for the identity, that Amazon SES recommends at <c>default._bimi</c>
    /// below the domain identity.
    /// </summary>
    public partial class DnsSetupBimi
    {
        /// <summary>
        /// Gets and sets the property CertificateUrl. 
        /// <para>
        /// The HTTPS URL of the Verified Mark Certificate (VMC) to reference in the BIMI record.
        /// This value is optional.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 512)]
        public string CertificateUrl { get; set; }

        /// <summary>
        /// Checks to see if the CertificateUrl property is set.
        /// </summary>
        internal bool IsSetCertificateUrl() => this.CertificateUrl != null;

        /// <summary>
        /// Gets and sets the property LogoUrl. 
        /// <para>
        /// The HTTPS URL of the brand logo to reference in the BIMI record. This value is required
        /// when you request a BIMI record.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 512)]
        public string LogoUrl { get; set; }

        /// <summary>
        /// Checks to see if the LogoUrl property is set.
        /// </summary>
        internal bool IsSetLogoUrl() => this.LogoUrl != null;
    }
}
