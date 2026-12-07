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

namespace Amazon.AmplifyGen3.Model
{
    /// <summary>
    /// This is the response object from the GetDomainAssociation operation.
    /// </summary>
    public partial class GetDomainAssociationResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property AppName. 
        /// <para>
        /// The name of the app.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 40)]
        public string AppName { get; set; }

        /// <summary>
        /// Checks to see if the AppName property is set.
        /// </summary>
        internal bool IsSetAppName() => this.AppName != null;

        /// <summary>
        /// Gets and sets the property CertificateStatus. 
        /// <para>
        /// The status of the domain's TLS certificate.
        /// </para>
        /// </summary>
        public CertificateStatus CertificateStatus { get; set; }

        /// <summary>
        /// Checks to see if the CertificateStatus property is set.
        /// </summary>
        internal bool IsSetCertificateStatus() => this.CertificateStatus != null;

        /// <summary>
        /// Gets and sets the property CreatedAt. 
        /// <para>
        /// The time at which the domain association was created. The value is in ISO-8601 format.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Checks to see if the CreatedAt property is set.
        /// </summary>
        internal bool IsSetCreatedAt() => this.CreatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property DnsManagementType. 
        /// <para>
        /// How DNS records for the domain are managed.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DnsManagementType DnsManagementType { get; set; }

        /// <summary>
        /// Checks to see if the DnsManagementType property is set.
        /// </summary>
        internal bool IsSetDnsManagementType() => this.DnsManagementType != null;

        /// <summary>
        /// Gets and sets the property DnsRecords. 
        /// <para>
        /// The DNS records that must be configured for the domain.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true)]
        public List<DnsRecord> DnsRecords { get; set; } = AWSConfigs.InitializeCollections ? new List<DnsRecord>() : null;

        /// <summary>
        /// Checks to see if the DnsRecords property is set.
        /// </summary>
        internal bool IsSetDnsRecords() => this.DnsRecords != null && (this.DnsRecords.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property DomainAssociationArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the domain association.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 512)]
        public string DomainAssociationArn { get; set; }

        /// <summary>
        /// Checks to see if the DomainAssociationArn property is set.
        /// </summary>
        internal bool IsSetDomainAssociationArn() => this.DomainAssociationArn != null;

        /// <summary>
        /// Gets and sets the property DomainName. 
        /// <para>
        /// The fully qualified domain name.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 4, Max = 64)]
        public string DomainName { get; set; }

        /// <summary>
        /// Checks to see if the DomainName property is set.
        /// </summary>
        internal bool IsSetDomainName() => this.DomainName != null;

        /// <summary>
        /// Gets and sets the property DomainStatus. 
        /// <para>
        /// The status of the domain association.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DomainAssociationStatus DomainStatus { get; set; }

        /// <summary>
        /// Checks to see if the DomainStatus property is set.
        /// </summary>
        internal bool IsSetDomainStatus() => this.DomainStatus != null;

        /// <summary>
        /// Gets and sets the property OwnershipVerificationStatus. 
        /// <para>
        /// The status of domain ownership verification.
        /// </para>
        /// </summary>
        public OwnershipVerificationStatus OwnershipVerificationStatus { get; set; }

        /// <summary>
        /// Checks to see if the OwnershipVerificationStatus property is set.
        /// </summary>
        internal bool IsSetOwnershipVerificationStatus() => this.OwnershipVerificationStatus != null;

        /// <summary>
        /// Gets and sets the property Routing. 
        /// <para>
        /// The routing configuration for the domain.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public Routing Routing { get; set; }

        /// <summary>
        /// Checks to see if the Routing property is set.
        /// </summary>
        internal bool IsSetRouting() => this.Routing != null;

        /// <summary>
        /// Gets and sets the property StatusMessage. 
        /// <para>
        /// A message describing the status.
        /// </para>
        /// </summary>
        public string StatusMessage { get; set; }

        /// <summary>
        /// Checks to see if the StatusMessage property is set.
        /// </summary>
        internal bool IsSetStatusMessage() => this.StatusMessage != null;

        /// <summary>
        /// Gets and sets the property StatusReasonCode. 
        /// <para>
        /// A code that identifies the reason for the status.
        /// </para>
        /// </summary>
        public DomainStatusReasonCode StatusReasonCode { get; set; }

        /// <summary>
        /// Checks to see if the StatusReasonCode property is set.
        /// </summary>
        internal bool IsSetStatusReasonCode() => this.StatusReasonCode != null;

        /// <summary>
        /// Gets and sets the property UpdatedAt. 
        /// <para>
        /// The time at which the domain association was last updated. The value is in ISO-8601
        /// format.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Checks to see if the UpdatedAt property is set.
        /// </summary>
        internal bool IsSetUpdatedAt() => this.UpdatedAt.HasValue;
    }
}
