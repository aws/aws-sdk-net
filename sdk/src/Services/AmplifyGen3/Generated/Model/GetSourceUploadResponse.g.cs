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
    /// This is the response object from the GetSourceUpload operation.
    /// </summary>
    public partial class GetSourceUploadResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property CreatedAt. 
        /// <para>
        /// The time at which the source upload was created. The value is in ISO-8601 format.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Checks to see if the CreatedAt property is set.
        /// </summary>
        internal bool IsSetCreatedAt() => this.CreatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property SizeInBytes. 
        /// <para>
        /// The size of the source upload, in bytes.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 0)]
        public long? SizeInBytes { get; set; }

        /// <summary>
        /// Checks to see if the SizeInBytes property is set.
        /// </summary>
        internal bool IsSetSizeInBytes() => this.SizeInBytes.HasValue;

        /// <summary>
        /// Gets and sets the property SourceUploadId. 
        /// <para>
        /// The ID of the source upload.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 128)]
        public string SourceUploadId { get; set; }

        /// <summary>
        /// Checks to see if the SourceUploadId property is set.
        /// </summary>
        internal bool IsSetSourceUploadId() => this.SourceUploadId != null;

        /// <summary>
        /// Gets and sets the property UploadExpiresAt. 
        /// <para>
        /// The time at which the upload expires. The value is in ISO-8601 format.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? UploadExpiresAt { get; set; }

        /// <summary>
        /// Checks to see if the UploadExpiresAt property is set.
        /// </summary>
        internal bool IsSetUploadExpiresAt() => this.UploadExpiresAt.HasValue;

        /// <summary>
        /// Gets and sets the property ZipUpload. 
        /// <para>
        /// The .zip file upload information.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public ZipUpload ZipUpload { get; set; }

        /// <summary>
        /// Checks to see if the ZipUpload property is set.
        /// </summary>
        internal bool IsSetZipUpload() => this.ZipUpload != null;
    }
}
