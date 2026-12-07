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
    /// The usage across all of a backend's branch databases, including branches that were
    /// deleted.
    /// </summary>
    public partial class BackendDatabaseUsage
    {
        /// <summary>
        /// Gets and sets the property LastUsedAt. 
        /// <para>
        /// The time at which any of the backend's databases was last used, either by a new connection
        /// or by load on an existing connection. An open idle connection doesn't count as use.
        /// The value lags by a few minutes and is in ISO-8601 format. Absent when it isn't reported.
        /// </para>
        /// </summary>
        public DateTime? LastUsedAt { get; set; }

        /// <summary>
        /// Checks to see if the LastUsedAt property is set.
        /// </summary>
        internal bool IsSetLastUsedAt() => this.LastUsedAt.HasValue;

        /// <summary>
        /// Gets and sets the property MonthlyBackendCapacityUnitHours. 
        /// <para>
        /// The backend capacity unit hours (BCU-hours) that the backend's databases used in the
        /// current calendar month (UTC), across all branches. The value is 0 when the databases
        /// used none this month, resets to 0 at 00:00 UTC on the first day of each month, and
        /// lags actual use by about one hour. Only the Basic plan has a per-backend allowance
        /// that this value is compared with.
        /// </para>
        /// </summary>
        public double? MonthlyBackendCapacityUnitHours { get; set; }

        /// <summary>
        /// Checks to see if the MonthlyBackendCapacityUnitHours property is set.
        /// </summary>
        internal bool IsSetMonthlyBackendCapacityUnitHours() => this.MonthlyBackendCapacityUnitHours.HasValue;
    }
}
