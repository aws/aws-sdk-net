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

namespace Amazon.Context.Model
{
    /// <summary>
    /// How often AWS Context re-syncs metadata from a third-party source. Applies to DATABRICKS
    /// and SNOWFLAKE. For GLUE_DATA_CATALOG and BEDROCK_KNOWLEDGE_BASE, which are event-driven,
    /// it fails with ValidationException. Specify exactly one member: a fixed cadence or
    /// an exact cron expression.
    /// </summary>
    public partial class SyncSchedule
    {
        /// <summary>
        /// Gets and sets the property CronExpression. 
        /// <para>
        /// Not supported. Catalog synchronization doesn't support cron schedules, so publishing
        /// a connection with this member returns <c>ValidationException</c>. Use <c>frequency</c>
        /// instead.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 13, Max = 256)]
        public string CronExpression { get; set; }

        /// <summary>
        /// Checks to see if the CronExpression property is set.
        /// </summary>
        internal bool IsSetCronExpression() => this.CronExpression != null;

        /// <summary>
        /// Gets and sets the property Frequency. 
        /// <para>
        /// How often catalog synchronization runs. AWS Glue determines the schedule's start time.
        /// Valid values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>HOURLY</c> - Every 60 minutes.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>DAILY</c> - Every 1,440 minutes.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>WEEKLY</c> - Not supported. You can save this value on a connection created with
        /// <c>publish</c> set to <c>false</c>, but publishing the connection with this value
        /// returns <c>ValidationException</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>MONTHLY</c> - Not supported. You can save this value on a connection created with
        /// <c>publish</c> set to <c>false</c>, but publishing the connection with this value
        /// returns <c>ValidationException</c>.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public SyncFrequency Frequency { get; set; }

        /// <summary>
        /// Checks to see if the Frequency property is set.
        /// </summary>
        internal bool IsSetFrequency() => this.Frequency != null;
    }
}
