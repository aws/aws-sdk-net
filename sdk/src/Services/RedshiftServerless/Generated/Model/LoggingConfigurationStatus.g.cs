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

namespace Amazon.RedshiftServerless.Model
{
    /// <summary>
    /// The current logging configuration of Amazon Redshift Serverless with express configuration.
    /// </summary>
    public partial class LoggingConfigurationStatus
    {
        /// <summary>
        /// Gets and sets the property LogExports. 
        /// <para>
        /// The types of logs exported to Amazon CloudWatch for Amazon Redshift Serverless with
        /// express configuration. An empty list means no logs are exported.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 16)]
        public List<string> LogExports { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the LogExports property is set.
        /// </summary>
        internal bool IsSetLogExports() => this.LogExports != null && (this.LogExports.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property S3TablePublishStatus. 
        /// <para>
        /// The current status of publishing system tables to Amazon S3 Tables. This field is
        /// present only when publishing to S3 Tables is configured. An <c>UpdateExpressConfiguration</c>
        /// response includes it only when the request enables publishing to S3 Tables. To read
        /// the status after any other update, call <c>GetExpressConfiguration</c>.
        /// </para>
        /// </summary>
        public ExpressS3TablePublishStatus S3TablePublishStatus { get; set; }

        /// <summary>
        /// Checks to see if the S3TablePublishStatus property is set.
        /// </summary>
        internal bool IsSetS3TablePublishStatus() => this.S3TablePublishStatus != null;
    }
}
