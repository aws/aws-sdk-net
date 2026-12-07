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
    /// The Amazon CloudWatch Logs delivery settings to apply to database logs. Amplify delivers
    /// the logs to a log group that it creates in your account, named /aws/amplifygen3/app-name/environment-name/database-logs.
    /// </summary>
    public partial class DatabaseCloudWatchLogsDeliveryConfigRequest
    {
        /// <summary>
        /// Gets and sets the property SamplingRate. 
        /// <para>
        /// The percentage of database log lines to deliver to CloudWatch Logs. When Status is
        /// ENABLED, specify a value from 1 to 100. When Status is DISABLED, omit this or specify
        /// 0. If you omit this, the stored rate is used, or 100 if no rate is stored.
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
        /// Specifies whether to deliver database logs to CloudWatch Logs.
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
