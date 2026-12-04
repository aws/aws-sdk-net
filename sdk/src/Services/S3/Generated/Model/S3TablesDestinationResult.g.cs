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

namespace Amazon.S3.Model
{
    /// <summary>
    /// The destination information for a V1 S3 Metadata configuration. The destination table
    /// bucket must be in the same Region and Amazon Web Services account as the general purpose
    /// bucket. The specified metadata table name must be unique within the <c>aws_s3_metadata</c>
    /// namespace in the destination table bucket. 
    /// 
    ///  <note> 
    /// <para>
    /// If you created your S3 Metadata configuration before July 15, 2025, we recommend that
    /// you delete and re-create your configuration by using <a href="https://docs.aws.amazon.com/AmazonS3/latest/API/API_CreateBucketMetadataConfiguration.html">CreateBucketMetadataConfiguration</a>
    /// so that you can expire journal table records and create a live inventory table.
    /// </para>
    ///  </note>
    /// </summary>
    public partial class S3TablesDestinationResult
    {
        /// <summary>
        /// Gets and sets the property TableArn. 
        /// <para>
        ///  The Amazon Resource Name (ARN) for the metadata table in the metadata table configuration.
        /// The specified metadata table name must be unique within the <c>aws_s3_metadata</c>
        /// namespace in the destination table bucket. 
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string TableArn { get; set; }

        /// <summary>
        /// Checks to see if the TableArn property is set.
        /// </summary>
        internal bool IsSetTableArn() => this.TableArn != null;

        /// <summary>
        /// Gets and sets the property TableBucketArn. 
        /// <para>
        ///  The Amazon Resource Name (ARN) for the table bucket that's specified as the destination
        /// in the metadata table configuration. The destination table bucket must be in the same
        /// Region and Amazon Web Services account as the general purpose bucket. 
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string TableBucketArn { get; set; }

        /// <summary>
        /// Checks to see if the TableBucketArn property is set.
        /// </summary>
        internal bool IsSetTableBucketArn() => this.TableBucketArn != null;

        /// <summary>
        /// Gets and sets the property TableName. 
        /// <para>
        ///  The name for the metadata table in your metadata table configuration. The specified
        /// metadata table name must be unique within the <c>aws_s3_metadata</c> namespace in
        /// the destination table bucket. 
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string TableName { get; set; }

        /// <summary>
        /// Checks to see if the TableName property is set.
        /// </summary>
        internal bool IsSetTableName() => this.TableName != null;

        /// <summary>
        /// Gets and sets the property TableNamespace. 
        /// <para>
        ///  The table bucket namespace for the metadata table in your metadata table configuration.
        /// This value is always <c>aws_s3_metadata</c>. 
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string TableNamespace { get; set; }

        /// <summary>
        /// Checks to see if the TableNamespace property is set.
        /// </summary>
        internal bool IsSetTableNamespace() => this.TableNamespace != null;
    }
}
