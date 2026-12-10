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

namespace Amazon.DSQL.Model
{
    /// <summary>
    /// Contains a cluster's point-in-time recovery settings and recovery window. You can
    /// recover a cluster to any point from <c>earliestRecoverableTime</c> to the current
    /// time. After you delete a cluster, you can recover it until <c>recoverableUntil</c>.
    /// </summary>
    public partial class RecoveryDetails
    {
        /// <summary>
        /// Gets and sets the property EarliestRecoverableTime. 
        /// <para>
        /// The earliest point in time that you can recover the cluster to. Absent when <c>recoveryPeriodInDays</c>
        /// is 0.
        /// </para>
        /// </summary>
        public DateTime? EarliestRecoverableTime { get; set; }

        /// <summary>
        /// Checks to see if the EarliestRecoverableTime property is set.
        /// </summary>
        internal bool IsSetEarliestRecoverableTime() => this.EarliestRecoverableTime.HasValue;

        /// <summary>
        /// Gets and sets the property RecoverableUntil. 
        /// <para>
        /// The time when the recovery window of a deleted cluster closes: its deletion time plus
        /// its recovery period. After this time, you can no longer recover the cluster. Present
        /// only when the status is <c>DELETED</c>.
        /// </para>
        /// </summary>
        public DateTime? RecoverableUntil { get; set; }

        /// <summary>
        /// Checks to see if the RecoverableUntil property is set.
        /// </summary>
        internal bool IsSetRecoverableUntil() => this.RecoverableUntil.HasValue;

        /// <summary>
        /// Gets and sets the property RecoveryPeriodInDays. 
        /// <para>
        /// The number of days that you can recover the cluster to an earlier point in time. A
        /// value of 0 means that the cluster is opted out of point-in-time recovery.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 0, Max = 35)]
        public int? RecoveryPeriodInDays { get; set; }

        /// <summary>
        /// Checks to see if the RecoveryPeriodInDays property is set.
        /// </summary>
        internal bool IsSetRecoveryPeriodInDays() => this.RecoveryPeriodInDays.HasValue;
    }
}
