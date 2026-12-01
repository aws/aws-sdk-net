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
    /// The Amazon S3 delivery settings for database logs. Amplify delivers the logs to an
    /// S3 bucket in your account.
    /// </summary>
    public partial class DatabaseS3DeliveryConfig
    {
        /// <summary>
        /// Gets and sets the property BucketArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the S3 bucket that receives the database logs. The
        /// bucket is kept while delivery is DISABLED.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 2048)]
        public string BucketArn { get; set; }

        /// <summary>
        /// Checks to see if the BucketArn property is set.
        /// </summary>
        internal bool IsSetBucketArn() => this.BucketArn != null;

        /// <summary>
        /// Gets and sets the property SamplingRate. 
        /// <para>
        /// The percentage of database log lines that are delivered to Amazon S3, from 0 to 100.
        /// Absent when no rate is stored, in which case 100% of the lines are delivered.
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
        /// Specifies whether database logs are delivered to Amazon S3.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DatabaseS3DeliveryStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;
    }
}
