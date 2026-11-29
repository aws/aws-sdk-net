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
    /// What DescribeCertificate in AWS Certificate Manager (ACM) reported for an ACM certificate
    /// when the inventory read it. Members keep the names ACM uses in CertificateDetail.
    /// A member is absent when ACM did not report it in that read. Three members are named
    /// UpdatedAt. This structure's UpdatedAt is when the inventory read it. RenewalSummary.UpdatedAt
    /// and UpdateSummary.UpdatedAt are the times ACM reports for the renewal and the update.
    /// </summary>
    public partial class AcmMetadataCertificate
    {
        /// <summary>
        /// Gets and sets the property AcmeAccountId. The ACME account that requested the certificate,
        /// when ACM issued it through ACME. Absent otherwise.
        /// </summary>
        [AWSProperty(Min = 1, Max = 256)]
        public string AcmeAccountId { get; set; }

        /// <summary>
        /// Checks to see if the AcmeAccountId property is set.
        /// </summary>
        internal bool IsSetAcmeAccountId() => this.AcmeAccountId != null;

        /// <summary>
        /// Gets and sets the property AcmeEndpointArn. The ACME endpoint ARN the certificate
        /// was issued through, when ACM issued it through ACME. Absent otherwise.
        /// </summary>
        [AWSProperty(Min = 1, Max = 2048)]
        public string AcmeEndpointArn { get; set; }

        /// <summary>
        /// Checks to see if the AcmeEndpointArn property is set.
        /// </summary>
        internal bool IsSetAcmeEndpointArn() => this.AcmeEndpointArn != null;

        /// <summary>
        /// Gets and sets the property CertificateAuthorityArn. ACM CertificateAuthorityArn: the
        /// AWS Private Certificate Authority (AWS Private CA) certificate authority that issued
        /// the certificate. Present only when Type is PRIVATE.
        /// </summary>
        [AWSProperty(Min = 5, Max = 200)]
        public string CertificateAuthorityArn { get; set; }

        /// <summary>
        /// Checks to see if the CertificateAuthorityArn property is set.
        /// </summary>
        internal bool IsSetCertificateAuthorityArn() => this.CertificateAuthorityArn != null;

        /// <summary>
        /// Gets and sets the property CertificateKeyPairOrigin. ACM CertificateKeyPairOrigin:
        /// where the certificate's key pair came from.
        /// </summary>
        public AcmCertificateKeyPairOrigin CertificateKeyPairOrigin { get; set; }

        /// <summary>
        /// Checks to see if the CertificateKeyPairOrigin property is set.
        /// </summary>
        internal bool IsSetCertificateKeyPairOrigin() => this.CertificateKeyPairOrigin != null;

        /// <summary>
        /// Gets and sets the property CreatedAt. ACM CreatedAt: when the certificate was requested
        /// from ACM. Absent when ACM did not return it.
        /// </summary>
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Checks to see if the CreatedAt property is set.
        /// </summary>
        internal bool IsSetCreatedAt() => this.CreatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property DomainName. ACM DomainName: the certificate's primary domain
        /// name.
        /// </summary>
        [AWSProperty(Min = 1, Max = 253)]
        public string DomainName { get; set; }

        /// <summary>
        /// Checks to see if the DomainName property is set.
        /// </summary>
        internal bool IsSetDomainName() => this.DomainName != null;

        /// <summary>
        /// Gets and sets the property ImportedAt. ACM ImportedAt: when the certificate was imported.
        /// Present only when Type is IMPORTED.
        /// </summary>
        public DateTime? ImportedAt { get; set; }

        /// <summary>
        /// Checks to see if the ImportedAt property is set.
        /// </summary>
        internal bool IsSetImportedAt() => this.ImportedAt.HasValue;

        /// <summary>
        /// Gets and sets the property InUseByCount. The number of AWS resources in the InUseBy
        /// list in ACM for this certificate, when the inventory last read it (see UpdatedAt).
        /// For the resources the inventory observed, use ListInventoryUsages. The two can differ.
        /// </summary>
        [AWSProperty(Min = 0)]
        public long? InUseByCount { get; set; }

        /// <summary>
        /// Checks to see if the InUseByCount property is set.
        /// </summary>
        internal bool IsSetInUseByCount() => this.InUseByCount.HasValue;

        /// <summary>
        /// Gets and sets the property IssuedAt. ACM IssuedAt: when ACM issued the certificate.
        /// Present only when Type is AMAZON_ISSUED.
        /// </summary>
        public DateTime? IssuedAt { get; set; }

        /// <summary>
        /// Checks to see if the IssuedAt property is set.
        /// </summary>
        internal bool IsSetIssuedAt() => this.IssuedAt.HasValue;

        /// <summary>
        /// Gets and sets the property ManagedBy. ACM ManagedBy: the service that manages the
        /// certificate. Absent when no service manages it.
        /// </summary>
        public AcmCertificateManagedBy ManagedBy { get; set; }

        /// <summary>
        /// Checks to see if the ManagedBy property is set.
        /// </summary>
        internal bool IsSetManagedBy() => this.ManagedBy != null;

        /// <summary>
        /// Gets and sets the property NotAfter. ACM NotAfter: the end of the validity period
        /// of the certificate the ACM certificate holds.
        /// </summary>
        public DateTime? NotAfter { get; set; }

        /// <summary>
        /// Checks to see if the NotAfter property is set.
        /// </summary>
        internal bool IsSetNotAfter() => this.NotAfter.HasValue;

        /// <summary>
        /// Gets and sets the property Options. ACM Options: the export and validation options.
        /// </summary>
        public AcmMetadataCertificateOptions Options { get; set; }

        /// <summary>
        /// Checks to see if the Options property is set.
        /// </summary>
        internal bool IsSetOptions() => this.Options != null;

        /// <summary>
        /// Gets and sets the property RenewalEligibility. ACM RenewalEligibility: whether ACM
        /// can renew the certificate.
        /// </summary>
        public AcmRenewalEligibility RenewalEligibility { get; set; }

        /// <summary>
        /// Checks to see if the RenewalEligibility property is set.
        /// </summary>
        internal bool IsSetRenewalEligibility() => this.RenewalEligibility != null;

        /// <summary>
        /// Gets and sets the property RenewalSummary. ACM RenewalSummary, without its domain
        /// validation details. Present only when ACM reports a renewal.
        /// </summary>
        public AcmRenewalSummary RenewalSummary { get; set; }

        /// <summary>
        /// Checks to see if the RenewalSummary property is set.
        /// </summary>
        internal bool IsSetRenewalSummary() => this.RenewalSummary != null;

        /// <summary>
        /// Gets and sets the property RevocationReason. ACM RevocationReason. Present only when
        /// Status is REVOKED.
        /// </summary>
        public AcmMetadataRevocationReason RevocationReason { get; set; }

        /// <summary>
        /// Checks to see if the RevocationReason property is set.
        /// </summary>
        internal bool IsSetRevocationReason() => this.RevocationReason != null;

        /// <summary>
        /// Gets and sets the property RevokedAt. ACM RevokedAt: when the certificate was revoked.
        /// Present only when Status is REVOKED.
        /// </summary>
        public DateTime? RevokedAt { get; set; }

        /// <summary>
        /// Checks to see if the RevokedAt property is set.
        /// </summary>
        internal bool IsSetRevokedAt() => this.RevokedAt.HasValue;

        /// <summary>
        /// Gets and sets the property Serial. ACM Serial: the serial number of the certificate
        /// the ACM certificate holds.
        /// </summary>
        [AWSProperty(Min = 0, Max = 128)]
        public string Serial { get; set; }

        /// <summary>
        /// Checks to see if the Serial property is set.
        /// </summary>
        internal bool IsSetSerial() => this.Serial != null;

        /// <summary>
        /// Gets and sets the property Status. ACM Status: where the certificate is in its lifecycle.
        /// Some values might never appear here, because the inventory records only the certificates
        /// it tracks.
        /// </summary>
        public AcmCertificateStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property Type. ACM Type: how ACM holds the certificate.
        /// </summary>
        public AcmCertificateType Type { get; set; }

        /// <summary>
        /// Checks to see if the Type property is set.
        /// </summary>
        internal bool IsSetType() => this.Type != null;

        /// <summary>
        /// Gets and sets the property UpdateSummary. ACM UpdateSummary, without its domain validation
        /// details. It is the last requested change to the certificate, such as a new validation
        /// method. Present only when ACM reports one.
        /// </summary>
        public AcmUpdateSummary UpdateSummary { get; set; }

        /// <summary>
        /// Checks to see if the UpdateSummary property is set.
        /// </summary>
        internal bool IsSetUpdateSummary() => this.UpdateSummary != null;

        /// <summary>
        /// Gets and sets the property UpdatedAt. When the inventory last read this from ACM,
        /// in UTC. This is the inventory's time, not a time ACM reports. The UpdatedAt members
        /// of RenewalSummary and UpdateSummary are times ACM reports.
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Checks to see if the UpdatedAt property is set.
        /// </summary>
        internal bool IsSetUpdatedAt() => this.UpdatedAt.HasValue;
    }
}
