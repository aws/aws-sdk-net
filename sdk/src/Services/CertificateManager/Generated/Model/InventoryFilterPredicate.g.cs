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
    /// One condition on a certificate. Set exactly one member.
    /// </summary>
    public partial class InventoryFilterPredicate
    {
        /// <summary>
        /// Gets and sets the property AccountId. Matches certificates with a related resource
        /// in this account. An account outside the organization matches nothing. When you combine
        /// it with Region, the account and the Region can come from different related resources.
        /// </summary>
        [AWSProperty(Min = 12, Max = 12)]
        public string AccountId { get; set; }

        /// <summary>
        /// Checks to see if the AccountId property is set.
        /// </summary>
        internal bool IsSetAccountId() => this.AccountId != null;

        /// <summary>
        /// Gets and sets the property AcmCertificateArn. Matches certificates by the ARN of a
        /// related ACM certificate. It can match the certificate the ACM certificate holds now,
        /// or every certificate it has held. The ARN is compared exactly, case included, as ACM
        /// reports it.
        /// </summary>
        public AcmCertificateArnPredicate AcmCertificateArn { get; set; }

        /// <summary>
        /// Checks to see if the AcmCertificateArn property is set.
        /// </summary>
        internal bool IsSetAcmCertificateArn() => this.AcmCertificateArn != null;

        /// <summary>
        /// Gets and sets the property Domain. Matches the certificate's DNS subject alternative
        /// names and subject common name, without regard to case.
        /// </summary>
        public DomainPredicate Domain { get; set; }

        /// <summary>
        /// Checks to see if the Domain property is set.
        /// </summary>
        internal bool IsSetDomain() => this.Domain != null;

        /// <summary>
        /// Gets and sets the property HighestFindingSeverity. Matches the certificate's HighestFindingSeverity.
        /// NOT_EVALUATED matches exactly the certificates whose findings have not been evaluated
        /// yet.
        /// </summary>
        public CertificateHealthSeverity HighestFindingSeverity { get; set; }

        /// <summary>
        /// Checks to see if the HighestFindingSeverity property is set.
        /// </summary>
        internal bool IsSetHighestFindingSeverity() => this.HighestFindingSeverity != null;

        /// <summary>
        /// Gets and sets the property Identifier. Matches one certificate by its identifier.
        /// Used alone, it looks up a single certificate.
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string Identifier { get; set; }

        /// <summary>
        /// Checks to see if the Identifier property is set.
        /// </summary>
        internal bool IsSetIdentifier() => this.Identifier != null;

        /// <summary>
        /// Gets and sets the property IssuanceType. Matches the certificate's X509Details.IssuanceType,
        /// not the issuance type of a related resource.
        /// </summary>
        public IssuanceType IssuanceType { get; set; }

        /// <summary>
        /// Checks to see if the IssuanceType property is set.
        /// </summary>
        internal bool IsSetIssuanceType() => this.IssuanceType != null;

        /// <summary>
        /// Gets and sets the property Issuer. Matches the certificate's X509Details.Issuer distinguished
        /// name exactly, including case. It does not match a certificate authority ARN. To match
        /// part of the name, use IssuerWords.
        /// </summary>
        [AWSProperty(Min = 1, Max = 1024)]
        public string Issuer { get; set; }

        /// <summary>
        /// Checks to see if the Issuer property is set.
        /// </summary>
        internal bool IsSetIssuer() => this.Issuer != null;

        /// <summary>
        /// Gets and sets the property IssuerWords. Matches certificates whose X509Details.Issuer
        /// distinguished name contains every word of the value. Words can be in any order, and
        /// case does not matter. Words are split the same way the inventory splits the issuer
        /// name: at spaces and at punctuation, such as commas, equals signs, and hyphens. Letters
        /// joined by a period, a colon, or an apostrophe stay one word, such as example.com,
        /// x:y, or l'exemple. Each Chinese, Japanese, or Korean (CJK) ideograph is a separate
        /// word. Each word must match a whole word of the name. For example, amazon rsa and O=Amazon
        /// both match CN=Amazon RSA 2048 M03,O=Amazon,C=US, but amaz does not. The value must
        /// hold at least one letter or digit, and at most 64 words. The IssuerWords values of
        /// one filter can hold at most 512 words in total. Some characters, such as emoji, symbols,
        /// and ideographs, each count as one word toward these limits. IssuerWords does not match
        /// a certificate authority ARN.
        /// </summary>
        [AWSProperty(Min = 1, Max = 1024)]
        public string IssuerWords { get; set; }

        /// <summary>
        /// Checks to see if the IssuerWords property is set.
        /// </summary>
        internal bool IsSetIssuerWords() => this.IssuerWords != null;

        /// <summary>
        /// Gets and sets the property KeyAlgorithm. Matches the certificate's key algorithm.
        /// </summary>
        public InventoryKeyAlgorithm KeyAlgorithm { get; set; }

        /// <summary>
        /// Checks to see if the KeyAlgorithm property is set.
        /// </summary>
        internal bool IsSetKeyAlgorithm() => this.KeyAlgorithm != null;

        /// <summary>
        /// Gets and sets the property MaterialType. Matches the certificate's material type.
        /// </summary>
        public MaterialType MaterialType { get; set; }

        /// <summary>
        /// Checks to see if the MaterialType property is set.
        /// </summary>
        internal bool IsSetMaterialType() => this.MaterialType != null;

        /// <summary>
        /// Gets and sets the property NotAfter. Matches certificates whose NotAfter falls in
        /// the range.
        /// </summary>
        public InventoryTimeRange NotAfter { get; set; }

        /// <summary>
        /// Checks to see if the NotAfter property is set.
        /// </summary>
        internal bool IsSetNotAfter() => this.NotAfter != null;

        /// <summary>
        /// Gets and sets the property PcaCertificateArn. Matches the certificate that AWS Private
        /// Certificate Authority (AWS Private CA) issued with this certificate ARN. The ARN is
        /// compared exactly, case included, as AWS Private CA reports it.
        /// </summary>
        [AWSProperty(Min = 5, Max = 200)]
        public string PcaCertificateArn { get; set; }

        /// <summary>
        /// Checks to see if the PcaCertificateArn property is set.
        /// </summary>
        internal bool IsSetPcaCertificateArn() => this.PcaCertificateArn != null;

        /// <summary>
        /// Gets and sets the property PcaCertificateAuthorityArn. Matches certificates by the
        /// ARN of a related AWS Private CA certificate authority. It can match the certificates
        /// the certificate authority issued, or its own certificate. The ARN is compared exactly,
        /// case included, as AWS Private CA reports it.
        /// </summary>
        public PrivateCaCertificateAuthorityArnPredicate PcaCertificateAuthorityArn { get; set; }

        /// <summary>
        /// Checks to see if the PcaCertificateAuthorityArn property is set.
        /// </summary>
        internal bool IsSetPcaCertificateAuthorityArn() => this.PcaCertificateAuthorityArn != null;

        /// <summary>
        /// Gets and sets the property Region. Matches certificates with a related resource in
        /// this Region. When you combine it with AccountId, the account and the Region can come
        /// from different related resources.
        /// </summary>
        [AWSProperty(Min = 1, Max = 32)]
        public string Region { get; set; }

        /// <summary>
        /// Checks to see if the Region property is set.
        /// </summary>
        internal bool IsSetRegion() => this.Region != null;

        /// <summary>
        /// Gets and sets the property RelatedResourceType. Matches certificates with a related
        /// resource of this type. Usage targets, such as load balancers, are not related resources.
        /// </summary>
        public RelatedResourceType RelatedResourceType { get; set; }

        /// <summary>
        /// Checks to see if the RelatedResourceType property is set.
        /// </summary>
        internal bool IsSetRelatedResourceType() => this.RelatedResourceType != null;

        /// <summary>
        /// Gets and sets the property SignatureAlgorithm. Matches the certificate's X509Details.SignatureAlgorithm,
        /// such as SHA256WITHRSA. The value is a free string, not a closed list. It is compared
        /// in uppercase as a whole value, so sha256WithRSA matches SHA256WITHRSA, but SHA256
        /// matches nothing. Leading and trailing whitespace is ignored. A certificate with no
        /// recorded signature algorithm matches no value.
        /// </summary>
        [AWSProperty(Min = 1, Max = 128)]
        public string SignatureAlgorithm { get; set; }

        /// <summary>
        /// Checks to see if the SignatureAlgorithm property is set.
        /// </summary>
        internal bool IsSetSignatureAlgorithm() => this.SignatureAlgorithm != null;

        /// <summary>
        /// Gets and sets the property UsageStatus. IN_USE matches certificates observed in use;
        /// NOT_IN_USE matches certificates with no observed usages.
        /// </summary>
        public InventoryUsageStatus UsageStatus { get; set; }

        /// <summary>
        /// Checks to see if the UsageStatus property is set.
        /// </summary>
        internal bool IsSetUsageStatus() => this.UsageStatus != null;
    }
}
