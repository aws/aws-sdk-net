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
    /// One requested aggregate and its groups. EXPIRY_WINDOW always returns its six fixed
    /// groups, including groups with a count of 0. They are ordered from expired to 91 or
    /// more days. ISSUANCE_TYPE, REGION, IN_USE, KEY_ALGORITHM, and HIGHEST_FINDING_SEVERITY
    /// are ranked aggregates. A ranked aggregate omits groups with a count of 0. It orders
    /// groups by Count, descending, and then by Value, ascending. It returns at most 100
    /// groups, and OtherCount carries the remainder.
    /// </summary>
    public partial class InventoryAggregateResult
    {
        /// <summary>
        /// Gets and sets the property Aggregate. The aggregate this result reports.
        /// </summary>
        [AWSProperty(Required = true)]
        public InventoryAggregate Aggregate { get; set; }

        /// <summary>
        /// Checks to see if the Aggregate property is set.
        /// </summary>
        internal bool IsSetAggregate() => this.Aggregate != null;

        /// <summary>
        /// Gets and sets the property CertificateTypeGroups. The severity groups of each certificate
        /// type. Present only on a COMPLETE HIGHEST_FINDING_SEVERITY result requested with GroupBy
        /// CERTIFICATE_TYPE. Groups still holds the severity groups of all certificate types.
        /// A certificate type with no certificates is omitted. The rest are ordered alphabetically
        /// by CertificateType value.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 100)]
        public List<InventoryCertificateTypeGroup> CertificateTypeGroups { get; set; } = AWSConfigs.InitializeCollections ? new List<InventoryCertificateTypeGroup>() : null;

        /// <summary>
        /// Checks to see if the CertificateTypeGroups property is set.
        /// </summary>
        internal bool IsSetCertificateTypeGroups() => this.CertificateTypeGroups != null && (this.CertificateTypeGroups.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Groups. Present only when Status is COMPLETE. Can be empty
        /// for a ranked aggregate.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 100)]
        public List<InventoryAggregateGroup> Groups { get; set; } = AWSConfigs.InitializeCollections ? new List<InventoryAggregateGroup>() : null;

        /// <summary>
        /// Checks to see if the Groups property is set.
        /// </summary>
        internal bool IsSetGroups() => this.Groups != null && (this.Groups.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property OtherCount. The total count of certificates in ranked groups
        /// beyond the 100 returned. Absent when every group was returned.
        /// </summary>
        public long? OtherCount { get; set; }

        /// <summary>
        /// Checks to see if the OtherCount property is set.
        /// </summary>
        internal bool IsSetOtherCount() => this.OtherCount.HasValue;

        /// <summary>
        /// Gets and sets the property Status. COMPLETE results include Groups; FAILED results
        /// omit them.
        /// </summary>
        [AWSProperty(Required = true)]
        public InventoryAggregateStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property UpdatedAt. When this aggregate's counts were last recomputed,
        /// in UTC. EXPIRY_WINDOW measures days remaining from this time. Absent when Status is
        /// FAILED, or when the organization's counts have not been computed yet.
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Checks to see if the UpdatedAt property is set.
        /// </summary>
        internal bool IsSetUpdatedAt() => this.UpdatedAt.HasValue;
    }
}
