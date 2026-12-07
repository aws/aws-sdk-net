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
    /// Details of an X.509 certificate.
    /// </summary>
    public partial class InventoryX509Details
    {
        /// <summary>
        /// Gets and sets the property IssuanceType. How the certificate was issued or brought
        /// into AWS.
        /// </summary>
        [AWSProperty(Required = true)]
        public IssuanceType IssuanceType { get; set; }

        /// <summary>
        /// Checks to see if the IssuanceType property is set.
        /// </summary>
        internal bool IsSetIssuanceType() => this.IssuanceType != null;

        /// <summary>
        /// Gets and sets the property Issuer. The issuer distinguished name, exactly as in the
        /// certificate.
        /// </summary>
        [AWSProperty(Required = true)]
        public string Issuer { get; set; }

        /// <summary>
        /// Checks to see if the Issuer property is set.
        /// </summary>
        internal bool IsSetIssuer() => this.Issuer != null;

        /// <summary>
        /// Gets and sets the property KeyAlgorithm. The algorithm of the certificate's public
        /// key.
        /// </summary>
        [AWSProperty(Required = true)]
        public InventoryKeyAlgorithm KeyAlgorithm { get; set; }

        /// <summary>
        /// Checks to see if the KeyAlgorithm property is set.
        /// </summary>
        internal bool IsSetKeyAlgorithm() => this.KeyAlgorithm != null;

        /// <summary>
        /// Gets and sets the property KeySizeBits. The size of the public key in bits.
        /// </summary>
        [AWSProperty(Min = 1)]
        public int? KeySizeBits { get; set; }

        /// <summary>
        /// Checks to see if the KeySizeBits property is set.
        /// </summary>
        internal bool IsSetKeySizeBits() => this.KeySizeBits.HasValue;

        /// <summary>
        /// Gets and sets the property NotAfter. The end of the validity period.
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? NotAfter { get; set; }

        /// <summary>
        /// Checks to see if the NotAfter property is set.
        /// </summary>
        internal bool IsSetNotAfter() => this.NotAfter.HasValue;

        /// <summary>
        /// Gets and sets the property NotBefore. The start of the validity period.
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? NotBefore { get; set; }

        /// <summary>
        /// Checks to see if the NotBefore property is set.
        /// </summary>
        internal bool IsSetNotBefore() => this.NotBefore.HasValue;

        /// <summary>
        /// Gets and sets the property SerialNumber. The serial number. Its format is not guaranteed:
        /// compare it, but do not parse it. Its format can differ from the format ACM or AWS
        /// Private CA reports for the same certificate.
        /// </summary>
        [AWSProperty(Required = true)]
        public string SerialNumber { get; set; }

        /// <summary>
        /// Checks to see if the SerialNumber property is set.
        /// </summary>
        internal bool IsSetSerialNumber() => this.SerialNumber != null;

        /// <summary>
        /// Gets and sets the property SignatureAlgorithm. The algorithm the issuer used to sign
        /// the certificate, as read from the certificate, such as SHA256WITHRSA or SHA384WITHECDSA.
        /// The values are not a closed list. Certificates from any issuer can use any signature
        /// algorithm, and new algorithms are added over time. Absent when the algorithm was not
        /// recorded.
        /// </summary>
        public string SignatureAlgorithm { get; set; }

        /// <summary>
        /// Checks to see if the SignatureAlgorithm property is set.
        /// </summary>
        internal bool IsSetSignatureAlgorithm() => this.SignatureAlgorithm != null;

        /// <summary>
        /// Gets and sets the property SubjectAlternativeNames. The subject alternative names.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Max = 1000)]
        public List<string> SubjectAlternativeNames { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the SubjectAlternativeNames property is set.
        /// </summary>
        internal bool IsSetSubjectAlternativeNames() => this.SubjectAlternativeNames != null && (this.SubjectAlternativeNames.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
