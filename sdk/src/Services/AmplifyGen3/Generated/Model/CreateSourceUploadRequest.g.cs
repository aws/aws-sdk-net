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
    /// Container for the parameters to the CreateSourceUpload operation. Creates a source
    /// upload and returns a presigned URL for uploading application source artifacts from
    /// .zip files.
    /// </summary>
    public partial class CreateSourceUploadRequest : AmazonAmplifyGen3Request
    {
        /// <summary>
        /// Gets and sets the property ZipUpload. 
        /// <para>
        /// The .zip file to upload as the source.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public ZipUploadRequest ZipUpload { get; set; }

        /// <summary>
        /// Checks to see if the ZipUpload property is set.
        /// </summary>
        internal bool IsSetZipUpload() => this.ZipUpload != null;
    }
}
