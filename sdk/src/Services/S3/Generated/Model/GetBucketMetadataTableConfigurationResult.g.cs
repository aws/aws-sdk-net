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
    /// The V1 S3 Metadata configuration for a general purpose bucket. 
    /// 
    ///  <note> 
    /// <para>
    /// If you created your S3 Metadata configuration before July 15, 2025, we recommend that
    /// you delete and re-create your configuration by using <a href="https://docs.aws.amazon.com/AmazonS3/latest/API/API_CreateBucketMetadataConfiguration.html">CreateBucketMetadataConfiguration</a>
    /// so that you can expire journal table records and create a live inventory table.
    /// </para>
    ///  </note>
    /// </summary>
    public partial class GetBucketMetadataTableConfigurationResult
    {
        /// <summary>
        /// Gets and sets the property Error. 
        /// <para>
        ///  If the <c>CreateBucketMetadataTableConfiguration</c> request succeeds, but S3 Metadata
        /// was unable to create the table, this structure contains the error code and error message.
        /// 
        /// </para>
        /// </summary>
        public ErrorDetails Error { get; set; }

        /// <summary>
        /// Checks to see if the Error property is set.
        /// </summary>
        internal bool IsSetError() => this.Error != null;

        /// <summary>
        /// Gets and sets the property MetadataTableConfigurationResult. 
        /// <para>
        ///  The V1 S3 Metadata configuration for a general purpose bucket. 
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public MetadataTableConfigurationResult MetadataTableConfigurationResult { get; set; }

        /// <summary>
        /// Checks to see if the MetadataTableConfigurationResult property is set.
        /// </summary>
        internal bool IsSetMetadataTableConfigurationResult() => this.MetadataTableConfigurationResult != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        ///  The status of the metadata table. The status values are: 
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>CREATING</c> - The metadata table is in the process of being created in the specified
        /// table bucket.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>ACTIVE</c> - The metadata table has been created successfully, and records are
        /// being delivered to the table. 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>FAILED</c> - Amazon S3 is unable to create the metadata table, or Amazon S3 is
        /// unable to deliver records. See <c>ErrorDetails</c> for details.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true)]
        public string Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;
    }
}
