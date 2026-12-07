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
    /// An AWS Certificate Manager or AWS Private Certificate Authority (AWS Private CA) resource
    /// that a certificate maps to.
    /// </summary>
    public partial class InventoryRelatedResource
    {
        /// <summary>
        /// Gets and sets the property AssociationStatus. Whether the ACM certificate still holds
        /// this certificate. Present only for ACM_CERTIFICATE.
        /// </summary>
        public InventoryAssociationStatus AssociationStatus { get; set; }

        /// <summary>
        /// Checks to see if the AssociationStatus property is set.
        /// </summary>
        internal bool IsSetAssociationStatus() => this.AssociationStatus != null;

        /// <summary>
        /// Gets and sets the property IssuanceType. How AWS Certificate Manager holds the certificate.
        /// Present only for ACM_CERTIFICATE.
        /// </summary>
        public IssuanceType IssuanceType { get; set; }

        /// <summary>
        /// Checks to see if the IssuanceType property is set.
        /// </summary>
        internal bool IsSetIssuanceType() => this.IssuanceType != null;

        /// <summary>
        /// Gets and sets the property Metadata. What AWS Certificate Manager (ACM) or AWS Private
        /// Certificate Authority (AWS Private CA) reported for the resource named by ResourceArn,
        /// when the inventory last read it. The metadata's UpdatedAt says when. It describes
        /// that resource, not necessarily this certificate. After a renewal or reimport (AssociationStatus
        /// REPLACED), an ACM certificate's metadata describes the certificate it holds now. It
        /// is a stored copy, not a live read, and can be as old as the inventory's last read
        /// of the resource. Before you act on it, read ACM or AWS Private CA in the owning account.
        /// Absent when the inventory holds no read of the resource. Always absent for PCA_CERTIFICATE.
        /// </summary>
        public InventoryRelatedResourceMetadata Metadata { get; set; }

        /// <summary>
        /// Checks to see if the Metadata property is set.
        /// </summary>
        internal bool IsSetMetadata() => this.Metadata != null;

        /// <summary>
        /// Gets and sets the property ResourceArn. The resource's ARN.
        /// </summary>
        [AWSProperty(Required = true, Min = 11, Max = 2048)]
        public string ResourceArn { get; set; }

        /// <summary>
        /// Checks to see if the ResourceArn property is set.
        /// </summary>
        internal bool IsSetResourceArn() => this.ResourceArn != null;

        /// <summary>
        /// Gets and sets the property ResourceType. The type of the resource.
        /// </summary>
        [AWSProperty(Required = true)]
        public RelatedResourceType ResourceType { get; set; }

        /// <summary>
        /// Checks to see if the ResourceType property is set.
        /// </summary>
        internal bool IsSetResourceType() => this.ResourceType != null;
    }
}
