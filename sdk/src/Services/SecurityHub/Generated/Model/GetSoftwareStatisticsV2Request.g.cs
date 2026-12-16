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

namespace Amazon.SecurityHub.Model
{
    /// <summary>
    /// Container for the parameters to the GetSoftwareStatisticsV2 operation. Retrieves aggregated
    /// counts of software packages installed on your resources, grouped by a field that you
    /// specify. For example, you can return the most common package types or the accounts
    /// with the most installed packages. <para> Each count is the number of package-to-resource
    /// pairs that match the grouping value. A package installed on three resources contributes
    /// three to the count. </para> <para> You can use the <c>Scopes</c> parameter to define
    /// the data boundary for the query. Currently, <c>Scopes</c> supports <c>AwsOrganizations</c>.
    /// With <c>AwsOrganizations</c>, you can aggregate software from your entire organization
    /// or from specific organizational units. Only the delegated administrator account can
    /// use <c>Scopes</c>. </para> <para> This operation doesn't paginate. Use <c>MaxStatisticResults</c>
    /// to control how many grouping values are returned. </para> <para> If the Security Hub
    /// Essentials plan isn't enabled for your account, this operation returns an <c>AccessDeniedException</c>.
    /// </para>
    /// </summary>
    public partial class GetSoftwareStatisticsV2Request : AmazonSecurityHubRequest
    {
        /// <summary>
        /// Gets and sets the property GroupByRules. 
        /// <para>
        /// How software statistics should be aggregated and organized in the response.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true)]
        public List<SoftwareGroupByRule> GroupByRules { get; set; } = AWSConfigs.InitializeCollections ? new List<SoftwareGroupByRule>() : null;

        /// <summary>
        /// Checks to see if the GroupByRules property is set.
        /// </summary>
        internal bool IsSetGroupByRules() => this.GroupByRules != null && (this.GroupByRules.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property MaxStatisticResults. 
        /// <para>
        /// The maximum number of grouping values to return. Valid values are 1–400. The default
        /// is 400.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 400)]
        public int? MaxStatisticResults { get; set; }

        /// <summary>
        /// Checks to see if the MaxStatisticResults property is set.
        /// </summary>
        internal bool IsSetMaxStatisticResults() => this.MaxStatisticResults.HasValue;

        /// <summary>
        /// Gets and sets the property Scopes. 
        /// <para>
        /// Limits the results to software on resources from specific organizational units or
        /// from the delegated administrator's organization. Only the delegated administrator
        /// account can use this parameter. Other accounts receive an <c>AccessDeniedException</c>.
        /// </para>
        ///  
        /// <para>
        /// This parameter is optional. If you omit it, the delegated administrator sees statistics
        /// from all accounts across the entire organization. Other accounts see only statistics
        /// for software on their own resources.
        /// </para>
        ///  
        /// <para>
        /// You can specify up to 10 entries in <c>Scopes.AwsOrganizations</c>. If multiple entries
        /// are specified, the entries are combined using OR logic.
        /// </para>
        /// </summary>
        public SoftwareScopes Scopes { get; set; }

        /// <summary>
        /// Checks to see if the Scopes property is set.
        /// </summary>
        internal bool IsSetScopes() => this.Scopes != null;

        /// <summary>
        /// Gets and sets the property SortOrder. 
        /// <para>
        /// Sorts aggregated statistics by count. The default is descending, which returns the
        /// values with the highest counts first.
        /// </para>
        /// </summary>
        public SortOrder SortOrder { get; set; }

        /// <summary>
        /// Checks to see if the SortOrder property is set.
        /// </summary>
        internal bool IsSetSortOrder() => this.SortOrder != null;
    }
}
