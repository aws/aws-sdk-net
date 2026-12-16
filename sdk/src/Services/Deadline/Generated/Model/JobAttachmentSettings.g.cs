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

namespace Amazon.Deadline.Model
{
    /// <summary>
    /// The job attachment settings. These are the Amazon S3 bucket name and the Amazon S3
    /// prefix.
    /// </summary>
    public partial class JobAttachmentSettings
    {
        /// <summary>
        /// Gets and sets the property MultiRegionSettings. The job attachment storage for additional
        /// Amazon Web Services Regions when the queue is associated with a multi-Region fleet.
        /// Workers in each additional Region read job attachments data from the bucket configured
        /// for that Region instead of accessing the home Region's bucket. If not provided, the
        /// queue has no additional-Region job attachment storage and can't be associated with
        /// a multi-Region fleet.
        /// </summary>
        public MultiRegionJobAttachmentSettings MultiRegionSettings { get; set; }

        /// <summary>
        /// Checks to see if the MultiRegionSettings property is set.
        /// </summary>
        internal bool IsSetMultiRegionSettings() => this.MultiRegionSettings != null;

        /// <summary>
        /// Gets and sets the property RootPrefix. The root prefix.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 63)]
        public string RootPrefix { get; set; }

        /// <summary>
        /// Checks to see if the RootPrefix property is set.
        /// </summary>
        internal bool IsSetRootPrefix() => this.RootPrefix != null;

        /// <summary>
        /// Gets and sets the property S3BucketName. The Amazon S3 bucket name.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 255)]
        public string S3BucketName { get; set; }

        /// <summary>
        /// Checks to see if the S3BucketName property is set.
        /// </summary>
        internal bool IsSetS3BucketName() => this.S3BucketName != null;
    }
}
