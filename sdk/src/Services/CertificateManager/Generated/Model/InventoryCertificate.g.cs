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
    /// One certificate observed in the organization's accounts. This is a record of what
    /// was observed, not an AWS resource.
    /// </summary>
    public partial class InventoryCertificate
    {
        /// <summary>
        /// Gets and sets the property FindingCounts. Counts of open findings by severity. Absent
        /// until findings have been evaluated for this certificate.
        /// </summary>
        public FindingCounts FindingCounts { get; set; }

        /// <summary>
        /// Checks to see if the FindingCounts property is set.
        /// </summary>
        internal bool IsSetFindingCounts() => this.FindingCounts != null;

        /// <summary>
        /// Gets and sets the property HighestFindingSeverity. The certificate's health. CRITICAL
        /// to INFORMATIONAL is the highest severity among the open findings of the series in
        /// which the certificate is a current certificate. HEALTHY means rules apply and none
        /// has an open finding. NOT_APPLICABLE means no rule applies to the certificate. NOT_EVALUATED
        /// means its findings have not been evaluated yet. SearchInventory returns it for every
        /// certificate.
        /// </summary>
        public CertificateHealthSeverity HighestFindingSeverity { get; set; }

        /// <summary>
        /// Checks to see if the HighestFindingSeverity property is set.
        /// </summary>
        internal bool IsSetHighestFindingSeverity() => this.HighestFindingSeverity != null;

        /// <summary>
        /// Gets and sets the property Identifier. The certificate's identifier in the inventory.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string Identifier { get; set; }

        /// <summary>
        /// Checks to see if the Identifier property is set.
        /// </summary>
        internal bool IsSetIdentifier() => this.Identifier != null;

        /// <summary>
        /// Gets and sets the property Identity. Who or what the certificate identifies.
        /// </summary>
        [AWSProperty(Required = true)]
        public InventoryCertificateIdentity Identity { get; set; }

        /// <summary>
        /// Checks to see if the Identity property is set.
        /// </summary>
        internal bool IsSetIdentity() => this.Identity != null;

        /// <summary>
        /// Gets and sets the property MaterialType. The kind of certificate.
        /// </summary>
        [AWSProperty(Required = true)]
        public MaterialType MaterialType { get; set; }

        /// <summary>
        /// Checks to see if the MaterialType property is set.
        /// </summary>
        internal bool IsSetMaterialType() => this.MaterialType != null;

        /// <summary>
        /// Gets and sets the property RelatedResourceCount. How many related resources the certificate
        /// has. These are the ACM certificates, AWS Private Certificate Authority (AWS Private
        /// CA) certificates, and AWS Private CA certificate authorities that ListInventoryRelatedResources
        /// lists for it. It is a whole number, 0 or more, with no upper bound. 0 means the certificate
        /// has none. It is counted each time the inventory updates the certificate, so it can
        /// lag the TotalCount of ListInventoryRelatedResources until the next update. Absent
        /// when it has not been counted for this certificate.
        /// </summary>
        [AWSProperty(Min = 0)]
        public long? RelatedResourceCount { get; set; }

        /// <summary>
        /// Checks to see if the RelatedResourceCount property is set.
        /// </summary>
        internal bool IsSetRelatedResourceCount() => this.RelatedResourceCount.HasValue;

        /// <summary>
        /// Gets and sets the property UsageCount. How many places the certificate was observed
        /// in use, counted when the certificate was last collected. It can lag the TotalCount
        /// of ListInventoryUsages. It can also differ from InUseByCount in a related ACM certificate's
        /// metadata. InUseByCount is the length of the InUseBy list in ACM when the inventory
        /// last read it, not what the inventory observed.
        /// </summary>
        [AWSProperty(Required = true)]
        public long? UsageCount { get; set; }

        /// <summary>
        /// Checks to see if the UsageCount property is set.
        /// </summary>
        internal bool IsSetUsageCount() => this.UsageCount.HasValue;

        /// <summary>
        /// Gets and sets the property Validity. When the certificate is valid.
        /// </summary>
        [AWSProperty(Required = true)]
        public ValidityWindow Validity { get; set; }

        /// <summary>
        /// Checks to see if the Validity property is set.
        /// </summary>
        internal bool IsSetValidity() => this.Validity != null;

        /// <summary>
        /// Gets and sets the property X509Details. Details of an X.509 certificate. Present when
        /// MaterialType is X509_CERTIFICATE.
        /// </summary>
        public InventoryX509Details X509Details { get; set; }

        /// <summary>
        /// Checks to see if the X509Details property is set.
        /// </summary>
        internal bool IsSetX509Details() => this.X509Details != null;
    }
}
