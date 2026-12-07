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
    /// The delivery settings to apply to an environment's database logs. If you omit a destination,
    /// its stored settings are unchanged. For an environment of an app with a backend, delivery
    /// to CloudWatch Logs is enabled at 100% by default, and delivery to Amazon S3 isn't
    /// set.
    /// </summary>
    public partial class DatabaseLogConfigRequest
    {
        /// <summary>
        /// Gets and sets the property CloudWatchLogsConfig. 
        /// <para>
        /// The Amazon CloudWatch Logs delivery settings.
        /// </para>
        /// </summary>
        public DatabaseCloudWatchLogsDeliveryConfigRequest CloudWatchLogsConfig { get; set; }

        /// <summary>
        /// Checks to see if the CloudWatchLogsConfig property is set.
        /// </summary>
        internal bool IsSetCloudWatchLogsConfig() => this.CloudWatchLogsConfig != null;

        /// <summary>
        /// Gets and sets the property S3Config. 
        /// <para>
        /// The Amazon S3 delivery settings.
        /// </para>
        /// </summary>
        public DatabaseS3DeliveryConfigRequest S3Config { get; set; }

        /// <summary>
        /// Checks to see if the S3Config property is set.
        /// </summary>
        internal bool IsSetS3Config() => this.S3Config != null;
    }
}
