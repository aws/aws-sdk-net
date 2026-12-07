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
    /// Metadata for a related resource. Exactly one member is set. The service sets the member
    /// that matches the resource's ResourceType: - AcmCertificate for ACM_CERTIFICATE. -
    /// PcaCertificateAuthority for PCA_CERTIFICATE_AUTHORITY. Members can be added; clients
    /// must accept members they do not know.
    /// </summary>
    public partial class InventoryRelatedResourceMetadata
    {
        /// <summary>
        /// Gets and sets the property AcmCertificate. Metadata of an ACM_CERTIFICATE, from ACM
        /// DescribeCertificate.
        /// </summary>
        public AcmMetadataCertificate AcmCertificate { get; set; }

        /// <summary>
        /// Checks to see if the AcmCertificate property is set.
        /// </summary>
        internal bool IsSetAcmCertificate() => this.AcmCertificate != null;

        /// <summary>
        /// Gets and sets the property PcaCertificateAuthority. Metadata of a PCA_CERTIFICATE_AUTHORITY,
        /// from AWS Private Certificate Authority (AWS Private CA) DescribeCertificateAuthority.
        /// </summary>
        public PrivateCaMetadataCertificateAuthority PcaCertificateAuthority { get; set; }

        /// <summary>
        /// Checks to see if the PcaCertificateAuthority property is set.
        /// </summary>
        internal bool IsSetPcaCertificateAuthority() => this.PcaCertificateAuthority != null;
    }
}
