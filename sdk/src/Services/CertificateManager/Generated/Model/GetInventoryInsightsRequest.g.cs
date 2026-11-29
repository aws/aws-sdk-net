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
    /// Container for the parameters to the GetInventoryInsights operation. Returns certificate
    /// counts from Certificate inventory for organizations, broken down by the requested
    /// aggregates. The certificate inventory is the set of certificates observed in the organization's
    /// accounts. An aggregate groups the count by one property, such as Region or key algorithm.
    /// Every aggregate except EXPIRY_WINDOW is ranked: it lists groups largest first and
    /// omits empty groups. The counts are precomputed, so the response and each aggregate
    /// result carry their own UpdatedAt, which can be earlier than the request. For a count
    /// under any other filter, use SearchInventory, whose TotalCount is computed at query
    /// time. Each aggregate is computed on its own, so one aggregate can be FAILED while
    /// the others are COMPLETE. Before the first PutInventoryConfiguration call, and while
    /// ProvisioningStatus is ENABLING, the counts might not be computed yet. Until they are,
    /// CertificateCount is 0 and UpdatedAt is absent. Ranked aggregates are COMPLETE with
    /// an empty Groups list. EXPIRY_WINDOW is FAILED until the first daily EXPIRY_WINDOW
    /// computation has run. While Status is DISABLED, retained data is served until retention
    /// removes it. The caller must be the organization's management account or its delegated
    /// administrator. If the caller's account is not in an organization, or the caller is
    /// neither of these accounts, the operation returns AccessDeniedException. The message
    /// names the unmet condition. GetInventoryInsights does not return ResourceNotFoundException.
    /// Before the first PutInventoryConfiguration call, only the management account can call
    /// it; a delegated administrator receives AccessDeniedException. A repeated aggregate
    /// returns ValidationException. An entry that selects no aggregate, or more than one,
    /// also returns ValidationException.
    /// </summary>
    public partial class GetInventoryInsightsRequest : AmazonCertificateManagerRequest
    {
        /// <summary>
        /// Gets and sets the property RequestedAggregates. The aggregates to return, 0 to 25
        /// entries. CertificateCount is always returned and needs no entry, so an empty list
        /// returns CertificateCount with an empty Aggregates list. Each aggregate can appear
        /// at most once. A repeated aggregate, or an aggregate the service does not support,
        /// returns ValidationException.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 0, Max = 25)]
        public List<InventoryAggregateRequest> RequestedAggregates { get; set; } = AWSConfigs.InitializeCollections ? new List<InventoryAggregateRequest>() : null;

        /// <summary>
        /// Checks to see if the RequestedAggregates property is set.
        /// </summary>
        internal bool IsSetRequestedAggregates() => this.RequestedAggregates != null && (this.RequestedAggregates.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
