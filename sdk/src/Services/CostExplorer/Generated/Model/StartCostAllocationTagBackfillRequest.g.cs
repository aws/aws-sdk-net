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

namespace Amazon.CostExplorer.Model
{
    /// <summary>
    /// Container for the parameters to the StartCostAllocationTagBackfill operation. Backfills
    /// the activation status (either <c>active</c> or <c>inactive</c>) of all tag keys from
    /// <c>BackfillFrom</c> up to the time that you make this request, so that cost data for
    /// those months uses each tag key's current status. You can request a backfill once every
    /// 24 hours, and only when no other backfill is in progress. Otherwise, the request fails
    /// with a <c>BackfillLimitExceededException</c>.
    /// </summary>
    public partial class StartCostAllocationTagBackfillRequest : AmazonCostExplorerRequest
    {
        /// <summary>
        /// Gets and sets the property BackfillFrom. 
        /// <para>
        ///  The date you want the backfill to start from. The date must be the first day of a
        /// month at 00:00:00 UTC, for example <c>2024-02-01T00:00:00Z</c>. You can choose the
        /// current month or any of the previous 12 months. You can't choose a future month.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 20, Max = 25)]
        public string BackfillFrom { get; set; }

        /// <summary>
        /// Checks to see if the BackfillFrom property is set.
        /// </summary>
        internal bool IsSetBackfillFrom() => this.BackfillFrom != null;
    }
}
