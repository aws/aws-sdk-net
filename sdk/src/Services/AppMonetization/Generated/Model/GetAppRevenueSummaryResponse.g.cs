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

namespace Amazon.AppMonetization.Model
{
    /// <summary>
    /// This is the response object from the GetAppRevenueSummary operation.
    /// </summary>
    public partial class GetAppRevenueSummaryResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property AppId. The ID of the app.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string AppId { get; set; }

        /// <summary>
        /// Checks to see if the AppId property is set.
        /// </summary>
        internal bool IsSetAppId() => this.AppId != null;

        /// <summary>
        /// Gets and sets the property Currency. The ISO 4217 currency code of the revenue amounts.
        /// </summary>
        [AWSProperty(Required = true)]
        public Currency Currency { get; set; }

        /// <summary>
        /// Checks to see if the Currency property is set.
        /// </summary>
        internal bool IsSetCurrency() => this.Currency != null;

        /// <summary>
        /// Gets and sets the property GroupBy. The dimension that the summary is grouped by.
        /// </summary>
        [AWSProperty(Required = true)]
        public RevenueSummaryDimension GroupBy { get; set; }

        /// <summary>
        /// Checks to see if the GroupBy property is set.
        /// </summary>
        internal bool IsSetGroupBy() => this.GroupBy != null;

        /// <summary>
        /// Gets and sets the property Groups. One row per value of the groupBy dimension (revenue
        /// per plan).
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Max = 1000)]
        public List<RevenueGroup> Groups { get; set; } = AWSConfigs.InitializeCollections ? new List<RevenueGroup>() : null;

        /// <summary>
        /// Checks to see if the Groups property is set.
        /// </summary>
        internal bool IsSetGroups() => this.Groups != null && (this.Groups.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Period. The billing period, in "YYYY-MM" form, that the
        /// summary covers.
        /// </summary>
        [AWSProperty(Required = true, Min = 7, Max = 7)]
        public string Period { get; set; }

        /// <summary>
        /// Checks to see if the Period property is set.
        /// </summary>
        internal bool IsSetPeriod() => this.Period != null;

        /// <summary>
        /// Gets and sets the property SubscriptionRevenue. The subscription revenue for the period.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 32)]
        public string SubscriptionRevenue { get; set; }

        /// <summary>
        /// Checks to see if the SubscriptionRevenue property is set.
        /// </summary>
        internal bool IsSetSubscriptionRevenue() => this.SubscriptionRevenue != null;

        /// <summary>
        /// Gets and sets the property TotalRevenue. The total revenue for the period, as the
        /// sum of subscription and usage revenue.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 32)]
        public string TotalRevenue { get; set; }

        /// <summary>
        /// Checks to see if the TotalRevenue property is set.
        /// </summary>
        internal bool IsSetTotalRevenue() => this.TotalRevenue != null;

        /// <summary>
        /// Gets and sets the property UpdatedAt. The time the summary was last updated.
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Checks to see if the UpdatedAt property is set.
        /// </summary>
        internal bool IsSetUpdatedAt() => this.UpdatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property UsageRevenue. The usage-based revenue for the period.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 32)]
        public string UsageRevenue { get; set; }

        /// <summary>
        /// Checks to see if the UsageRevenue property is set.
        /// </summary>
        internal bool IsSetUsageRevenue() => this.UsageRevenue != null;
    }
}
