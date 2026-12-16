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

namespace Amazon.CODA.Model
{
    /// <summary>
    /// Container for the parameters to the ListDelegations operation. Lists the delegations
    /// that you offered (<c>OUTGOING</c>) or that target your account (<c>INCOMING</c>).
    /// </summary>
    public partial class ListDelegationsRequest : AmazonCODARequest
    {
        /// <summary>
        /// Gets and sets the property Direction. 
        /// <para>
        /// The direction of the listing. <c>OUTGOING</c> lists delegations that you offered.
        /// <c>INCOMING</c> lists delegations whose <c>TargetAccountId</c> is your account; member
        /// accounts of a targeted organization do not see the delegation. If you do not specify
        /// this parameter, the default is <c>OUTGOING</c>.
        /// </para>
        /// </summary>
        public DelegationDirection Direction { get; set; }

        /// <summary>
        /// Checks to see if the Direction property is set.
        /// </summary>
        internal bool IsSetDirection() => this.Direction != null;

        /// <summary>
        /// Gets and sets the property MaxResults. 
        /// <para>
        /// The maximum number of results to return per page. If you do not specify this parameter,
        /// the default is 50. A page can contain fewer results, or none, when more are available.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 100)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// Checks to see if the MaxResults property is set.
        /// </summary>
        internal bool IsSetMaxResults() => this.MaxResults.HasValue;

        /// <summary>
        /// Gets and sets the property NextToken. 
        /// <para>
        /// The pagination token returned by a previous request. Use it with the same request
        /// parameters. If the token is expired or not valid, the request fails.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 2048)]
        public string NextToken { get; set; }

        /// <summary>
        /// Checks to see if the NextToken property is set.
        /// </summary>
        internal bool IsSetNextToken() => this.NextToken != null;

        /// <summary>
        /// Gets and sets the property RenewalStatus. 
        /// <para>
        /// A filter that returns only delegations with the specified renewal status. You can
        /// combine this filter with <c>Status</c>, which remains <c>ACCEPTED</c> throughout a
        /// renewal. This filter accepts the <c>EQUALS</c> comparison.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 1)]
        public List<RenewalStatusFilter> RenewalStatus { get; set; } = AWSConfigs.InitializeCollections ? new List<RenewalStatusFilter>() : null;

        /// <summary>
        /// Checks to see if the RenewalStatus property is set.
        /// </summary>
        internal bool IsSetRenewalStatus() => this.RenewalStatus != null && (this.RenewalStatus.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// A filter that returns only delegations with the specified status. This filter accepts
        /// the <c>EQUALS</c> comparison.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 1)]
        public List<DelegationStatusFilter> Status { get; set; } = AWSConfigs.InitializeCollections ? new List<DelegationStatusFilter>() : null;

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null && (this.Status.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property TargetAccountId. 
        /// <para>
        /// A filter that returns only delegations that target the specified Amazon Web Services
        /// account. For a delegation that targets an organization or organizational units (OUs),
        /// this is the organization's management account, not a member account. If <c>Direction</c>
        /// is <c>INCOMING</c>, the request fails. This filter accepts the <c>EQUALS</c> comparison.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 1)]
        public List<StringFilter> TargetAccountId { get; set; } = AWSConfigs.InitializeCollections ? new List<StringFilter>() : null;

        /// <summary>
        /// Checks to see if the TargetAccountId property is set.
        /// </summary>
        internal bool IsSetTargetAccountId() => this.TargetAccountId != null && (this.TargetAccountId.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
