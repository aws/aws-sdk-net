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
    /// The HIGHEST_FINDING_SEVERITY groups of one certificate type. They are ranked like
    /// the aggregate's own groups. Groups with a count of 0 are omitted, and the rest are
    /// ordered by Count, descending, and then by Value, ascending. The NOT_EVALUATED group
    /// counts this type's certificates whose findings have not been evaluated yet. This is
    /// CertificateCount minus the type's evaluated groups, so the groups sum to CertificateCount.
    /// </summary>
    public partial class InventoryCertificateTypeGroup
    {
        /// <summary>
        /// Gets and sets the property CertificateCount. The number of certificates of this type
        /// in the organization's inventory, evaluated or not. It comes from the same precomputed
        /// counts as GetInventoryInsightsOutput.CertificateCount.
        /// </summary>
        [AWSProperty(Required = true)]
        public long? CertificateCount { get; set; }

        /// <summary>
        /// Checks to see if the CertificateCount property is set.
        /// </summary>
        internal bool IsSetCertificateCount() => this.CertificateCount.HasValue;

        /// <summary>
        /// Gets and sets the property CertificateType. The certificate type these groups count.
        /// </summary>
        [AWSProperty(Required = true)]
        public InventoryCertificateType CertificateType { get; set; }

        /// <summary>
        /// Checks to see if the CertificateType property is set.
        /// </summary>
        internal bool IsSetCertificateType() => this.CertificateType != null;

        /// <summary>
        /// Gets and sets the property Groups. The severity groups of this certificate type, with
        /// the CertificateHealthSeverity value as each group's Value.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Max = 100)]
        public List<InventoryAggregateGroup> Groups { get; set; } = AWSConfigs.InitializeCollections ? new List<InventoryAggregateGroup>() : null;

        /// <summary>
        /// Checks to see if the Groups property is set.
        /// </summary>
        internal bool IsSetGroups() => this.Groups != null && (this.Groups.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
