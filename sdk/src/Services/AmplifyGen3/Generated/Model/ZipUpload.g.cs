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
    /// The .zip file upload information for a source upload.
    /// </summary>
    public partial class ZipUpload
    {
        /// <summary>
        /// Gets and sets the property Digest. 
        /// <para>
        /// The digest of the uploaded .zip file.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 256)]
        public string Digest { get; set; }

        /// <summary>
        /// Checks to see if the Digest property is set.
        /// </summary>
        internal bool IsSetDigest() => this.Digest != null;

        /// <summary>
        /// Gets and sets the property UploadUrl. 
        /// <para>
        /// The presigned URL to upload the .zip file to.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true, Min = 1, Max = 2048)]
        public string UploadUrl { get; set; }

        /// <summary>
        /// Checks to see if the UploadUrl property is set.
        /// </summary>
        internal bool IsSetUploadUrl() => this.UploadUrl != null;

        /// <summary>
        /// Gets and sets the property UrlExpiresAt. 
        /// <para>
        /// The time at which the URL expires. The value is in ISO-8601 format.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? UrlExpiresAt { get; set; }

        /// <summary>
        /// Checks to see if the UrlExpiresAt property is set.
        /// </summary>
        internal bool IsSetUrlExpiresAt() => this.UrlExpiresAt.HasValue;
    }
}
