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
    /// How a certificate authority publishes revocation information, as in the RevocationConfiguration
    /// type of AWS Private Certificate Authority (AWS Private CA). For details, see RevocationConfiguration
    /// in the AWS Private CA API Reference.
    /// </summary>
    public partial class PrivateCaRevocationConfiguration
    {
        /// <summary>
        /// Gets and sets the property CrlConfiguration. The certificate revocation list (CRL)
        /// the certificate authority maintains, if any.
        /// </summary>
        public PrivateCaCrlConfiguration CrlConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the CrlConfiguration property is set.
        /// </summary>
        internal bool IsSetCrlConfiguration() => this.CrlConfiguration != null;

        /// <summary>
        /// Gets and sets the property OcspConfiguration. The Online Certificate Status Protocol
        /// (OCSP) support the certificate authority provides, if any.
        /// </summary>
        public PrivateCaOcspConfiguration OcspConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the OcspConfiguration property is set.
        /// </summary>
        internal bool IsSetOcspConfiguration() => this.OcspConfiguration != null;
    }
}
