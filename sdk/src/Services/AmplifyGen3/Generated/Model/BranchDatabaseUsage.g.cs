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
    /// The usage of a branch's database, sampled once per sampling window of a few minutes.
    /// Sampling stops while the backend is paused. A member is absent when its value isn't
    /// reported.
    /// </summary>
    public partial class BranchDatabaseUsage
    {
        /// <summary>
        /// Gets and sets the property Connections. 
        /// <para>
        /// The number of sessions, including idle sessions, that were connected to the database
        /// at the time of SampledAt.
        /// </para>
        /// </summary>
        public int? Connections { get; set; }

        /// <summary>
        /// Checks to see if the Connections property is set.
        /// </summary>
        internal bool IsSetConnections() => this.Connections.HasValue;

        /// <summary>
        /// Gets and sets the property LastUsedAt. 
        /// <para>
        /// The end of the most recent sampling window in which the database was used, either
        /// by a new connection or by load on an existing connection. The value is in ISO-8601
        /// format.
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
        /// The backend capacity unit hours (BCU-hours) that the branch's database used in the
        /// current calendar month (UTC). This value is the branch's share of the backend's MonthlyBackendCapacityUnitHours
        /// and is counted the same way. The value is 0 when the database used none this month,
        /// resets to 0 at 00:00 UTC on the first day of each month, and lags actual use by about
        /// one hour. It is absent when the value can't be read.
        /// </para>
        /// </summary>
        public double? MonthlyBackendCapacityUnitHours { get; set; }

        /// <summary>
        /// Checks to see if the MonthlyBackendCapacityUnitHours property is set.
        /// </summary>
        internal bool IsSetMonthlyBackendCapacityUnitHours() => this.MonthlyBackendCapacityUnitHours.HasValue;

        /// <summary>
        /// Gets and sets the property SampledAt. 
        /// <para>
        /// The end of the most recent sampling window in which one of these values changed. For
        /// a branch with steady usage, this time can be old even though the values are current.
        /// The value is in ISO-8601 format.
        /// </para>
        /// </summary>
        public DateTime? SampledAt { get; set; }

        /// <summary>
        /// Checks to see if the SampledAt property is set.
        /// </summary>
        internal bool IsSetSampledAt() => this.SampledAt.HasValue;

        /// <summary>
        /// Gets and sets the property StorageBytes. 
        /// <para>
        /// The size of the database, in bytes. The database's storage limit applies to this size.
        /// </para>
        /// </summary>
        public long? StorageBytes { get; set; }

        /// <summary>
        /// Checks to see if the StorageBytes property is set.
        /// </summary>
        internal bool IsSetStorageBytes() => this.StorageBytes.HasValue;
    }
}
