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
    /// What AWS Private Certificate Authority (AWS Private CA) DescribeCertificateAuthority
    /// reported for a certificate authority when the inventory read it. Members keep the
    /// names AWS Private CA uses in CertificateAuthority. A member is absent when AWS Private
    /// CA did not report it in that read.
    /// </summary>
    public partial class PrivateCaMetadataCertificateAuthority
    {
        /// <summary>
        /// Gets and sets the property CreatedAt. AWS Private CA CreatedAt: when the certificate
        /// authority was created.
        /// </summary>
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Checks to see if the CreatedAt property is set.
        /// </summary>
        internal bool IsSetCreatedAt() => this.CreatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property KeyStorageSecurityStandard. AWS Private CA KeyStorageSecurityStandard:
        /// how the certificate authority's private key is stored.
        /// </summary>
        public PrivateCaKeyStorageSecurityStandard KeyStorageSecurityStandard { get; set; }

        /// <summary>
        /// Checks to see if the KeyStorageSecurityStandard property is set.
        /// </summary>
        internal bool IsSetKeyStorageSecurityStandard() => this.KeyStorageSecurityStandard != null;

        /// <summary>
        /// Gets and sets the property LastStateChangeAt. AWS Private CA LastStateChangeAt: when
        /// the certificate authority's Status last changed.
        /// </summary>
        public DateTime? LastStateChangeAt { get; set; }

        /// <summary>
        /// Checks to see if the LastStateChangeAt property is set.
        /// </summary>
        internal bool IsSetLastStateChangeAt() => this.LastStateChangeAt.HasValue;

        /// <summary>
        /// Gets and sets the property NotAfter. AWS Private CA NotAfter: the end of the validity
        /// period of the certificate authority's certificate.
        /// </summary>
        public DateTime? NotAfter { get; set; }

        /// <summary>
        /// Checks to see if the NotAfter property is set.
        /// </summary>
        internal bool IsSetNotAfter() => this.NotAfter.HasValue;

        /// <summary>
        /// Gets and sets the property NotBefore. AWS Private CA NotBefore: the start of the validity
        /// period of the certificate authority's certificate.
        /// </summary>
        public DateTime? NotBefore { get; set; }

        /// <summary>
        /// Checks to see if the NotBefore property is set.
        /// </summary>
        internal bool IsSetNotBefore() => this.NotBefore.HasValue;

        /// <summary>
        /// Gets and sets the property RestorableUntil. AWS Private CA RestorableUntil: until
        /// when a deleted certificate authority can be restored. Present only when Status is
        /// DELETED.
        /// </summary>
        public DateTime? RestorableUntil { get; set; }

        /// <summary>
        /// Checks to see if the RestorableUntil property is set.
        /// </summary>
        internal bool IsSetRestorableUntil() => this.RestorableUntil.HasValue;

        /// <summary>
        /// Gets and sets the property Serial. AWS Private CA Serial: the serial number of the
        /// certificate authority's certificate, as AWS Private CA reports it.
        /// </summary>
        [AWSProperty(Min = 1, Max = 128)]
        public string Serial { get; set; }

        /// <summary>
        /// Checks to see if the Serial property is set.
        /// </summary>
        internal bool IsSetSerial() => this.Serial != null;

        /// <summary>
        /// Gets and sets the property Status. AWS Private CA Status: where the certificate authority
        /// is in its lifecycle. Some values might never appear here, because the inventory records
        /// only the certificate authorities it tracks.
        /// </summary>
        public PrivateCaMetadataCertificateAuthorityStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property Type. AWS Private CA Type: root or subordinate.
        /// </summary>
        public PrivateCaCertificateAuthorityType Type { get; set; }

        /// <summary>
        /// Checks to see if the Type property is set.
        /// </summary>
        internal bool IsSetType() => this.Type != null;

        /// <summary>
        /// Gets and sets the property UpdatedAt. When the inventory last read this from AWS Private
        /// CA, in UTC. This is the inventory's time, not a time AWS Private CA reports.
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Checks to see if the UpdatedAt property is set.
        /// </summary>
        internal bool IsSetUpdatedAt() => this.UpdatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property UsageMode. AWS Private CA UsageMode: what certificates
        /// the certificate authority issues.
        /// </summary>
        public PrivateCaCertificateAuthorityUsageMode UsageMode { get; set; }

        /// <summary>
        /// Checks to see if the UsageMode property is set.
        /// </summary>
        internal bool IsSetUsageMode() => this.UsageMode != null;
    }
}
