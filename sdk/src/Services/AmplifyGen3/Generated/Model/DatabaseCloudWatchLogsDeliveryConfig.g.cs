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
    /// The Amazon CloudWatch Logs delivery settings for database logs. Amplify delivers the
    /// logs to a log group that it creates in your account, named /aws/amplifygen3/app-name/environment-name/database-logs.
    /// </summary>
    public partial class DatabaseCloudWatchLogsDeliveryConfig
    {
        /// <summary>
        /// Gets and sets the property LogGroupArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the Amazon CloudWatch Logs log group that receives
        /// the database logs. Present while delivery is ENABLED.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 1011)]
        public string LogGroupArn { get; set; }

        /// <summary>
        /// Checks to see if the LogGroupArn property is set.
        /// </summary>
        internal bool IsSetLogGroupArn() => this.LogGroupArn != null;

        /// <summary>
        /// Gets and sets the property SamplingRate. 
        /// <para>
        /// The percentage of database log lines that are delivered to CloudWatch Logs, from 0
        /// to 100. Absent when no rate is stored, in which case 100% of the lines are delivered.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 100)]
        public int? SamplingRate { get; set; }

        /// <summary>
        /// Checks to see if the SamplingRate property is set.
        /// </summary>
        internal bool IsSetSamplingRate() => this.SamplingRate.HasValue;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// Specifies whether database logs are delivered to CloudWatch Logs.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DatabaseCloudWatchLogsDeliveryStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;
    }
}
