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
    /// Specifies a change to the logging configuration of Amazon Redshift Serverless with
    /// express configuration. <c>logDestinationType</c> selects the destination. When it
    /// is <c>s3table</c>, the S3 Tables members apply. Omit <c>logExports</c> in this case.
    /// When it is <c>cloudwatch</c> or omitted, <c>logExports</c> is required. Omit the S3
    /// Tables members in this case.
    /// </summary>
    public partial class LoggingConfiguration
    {
        /// <summary>
        /// Gets and sets the property LogDestinationType. 
        /// <para>
        /// The destination for the log data. Valid values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>cloudwatch</c> - Exports audit logs to Amazon CloudWatch. This is the default.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>s3table</c> - Publishes system tables to Amazon S3 Tables.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public LogDestinationType LogDestinationType { get; set; }

        /// <summary>
        /// Checks to see if the LogDestinationType property is set.
        /// </summary>
        internal bool IsSetLogDestinationType() => this.LogDestinationType != null;

        /// <summary>
        /// Gets and sets the property LogExports. 
        /// <para>
        /// The types of logs to export to Amazon CloudWatch. Available export types are <c>userlog</c>,
        /// <c>connectionlog</c>, and <c>useractivitylog</c>. Specify an empty list to stop exporting
        /// logs. Required when <c>logDestinationType</c> is <c>cloudwatch</c> or omitted. Can't
        /// be specified when <c>logDestinationType</c> is <c>s3table</c>.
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
        /// Gets and sets the property S3TableAction. 
        /// <para>
        /// Whether to enable or disable publishing system tables to Amazon S3 Tables. Valid values
        /// are <c>Enable</c> and <c>Disable</c>, and they are case-sensitive. When omitted, defaults
        /// to <c>Enable</c>. Valid only when <c>logDestinationType</c> is <c>s3table</c>.
        /// </para>
        /// </summary>
        public S3TableAction S3TableAction { get; set; }

        /// <summary>
        /// Checks to see if the S3TableAction property is set.
        /// </summary>
        internal bool IsSetS3TableAction() => this.S3TableAction != null;

        /// <summary>
        /// Gets and sets the property S3TableGranularity. 
        /// <para>
        /// The scope of the Amazon S3 Tables destination. Valid only when <c>logDestinationType</c>
        /// is <c>s3table</c>. Valid values are case-sensitive:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>workgroup</c> - Scopes the published tables to Amazon Redshift Serverless with
        /// express configuration. This is the default.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>account</c> - Scopes the published tables to the Amazon Web Services account.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public ExpressS3TableGranularity S3TableGranularity { get; set; }

        /// <summary>
        /// Checks to see if the S3TableGranularity property is set.
        /// </summary>
        internal bool IsSetS3TableGranularity() => this.S3TableGranularity != null;

        /// <summary>
        /// Gets and sets the property S3TableKmsKeyId. 
        /// <para>
        /// The identifier of the Key Management Service key used to encrypt the published Amazon
        /// S3 Tables data. When omitted, the data is encrypted with SSE-S3 (Amazon S3 managed
        /// keys). Valid only when <c>logDestinationType</c> is <c>s3table</c>.
        /// </para>
        /// </summary>
        public string S3TableKmsKeyId { get; set; }

        /// <summary>
        /// Checks to see if the S3TableKmsKeyId property is set.
        /// </summary>
        internal bool IsSetS3TableKmsKeyId() => this.S3TableKmsKeyId != null;

        /// <summary>
        /// Gets and sets the property S3TableNames. 
        /// <para>
        /// The system tables to publish (on enable) or to stop publishing (on disable). Each
        /// value is either a system table view name that begins with <c>sys_</c> or the keyword
        /// <c>all</c>, in lowercase. Omitting this field, passing an empty list, or including
        /// <c>all</c> each select every current and future system table. Each name must be 1-128
        /// characters, and the list can contain up to 256 names. Valid only when <c>logDestinationType</c>
        /// is <c>s3table</c>.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 256)]
        public List<string> S3TableNames { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the S3TableNames property is set.
        /// </summary>
        internal bool IsSetS3TableNames() => this.S3TableNames != null && (this.S3TableNames.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
