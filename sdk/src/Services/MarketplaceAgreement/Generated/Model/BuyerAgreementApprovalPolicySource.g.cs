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

namespace Amazon.MarketplaceAgreement.Model
{
    /// <summary>
    /// The approval policy, and the approval rules in it that matched the agreement request,
    /// that require an approval plan. One approval plan can come from several matched rules.
    /// Rules that use the same approval chain share one approval plan.
    /// </summary>
    public partial class BuyerAgreementApprovalPolicySource
    {
        /// <summary>
        /// Gets and sets the property ApprovalPolicyId. 
        /// <para>
        /// The identifier of the approval policy, a <c>ProcurementPolicy</c> entity in the AWS
        /// Marketplace Catalog API.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string ApprovalPolicyId { get; set; }

        /// <summary>
        /// Checks to see if the ApprovalPolicyId property is set.
        /// </summary>
        internal bool IsSetApprovalPolicyId() => this.ApprovalPolicyId != null;

        /// <summary>
        /// Gets and sets the property ApprovalPolicyRevision. 
        /// <para>
        /// The revision of the approval policy that was evaluated for the agreement request.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1)]
        public long? ApprovalPolicyRevision { get; set; }

        /// <summary>
        /// Checks to see if the ApprovalPolicyRevision property is set.
        /// </summary>
        internal bool IsSetApprovalPolicyRevision() => this.ApprovalPolicyRevision.HasValue;

        /// <summary>
        /// Gets and sets the property MatchedRules. 
        /// <para>
        /// The approval rules in the approval policy that matched the agreement request and require
        /// this approval plan.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 10)]
        public List<BuyerAgreementApprovalPolicyRule> MatchedRules { get; set; } = AWSConfigs.InitializeCollections ? new List<BuyerAgreementApprovalPolicyRule>() : null;

        /// <summary>
        /// Checks to see if the MatchedRules property is set.
        /// </summary>
        internal bool IsSetMatchedRules() => this.MatchedRules != null && (this.MatchedRules.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
