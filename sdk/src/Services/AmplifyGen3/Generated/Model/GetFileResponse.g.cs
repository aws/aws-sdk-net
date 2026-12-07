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
    /// This is the response object from the GetFile operation.
    /// </summary>
    public partial class GetFileResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property Content. 
        /// <para>
        /// The contents of the file.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public MemoryStream Content { get; set; }

        /// <summary>
        /// Checks to see if the Content property is set.
        /// </summary>
        internal bool IsSetContent() => this.Content != null;

        /// <summary>
        /// Gets and sets the property FilePath. 
        /// <para>
        /// The path of the file that was returned.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string FilePath { get; set; }

        /// <summary>
        /// Checks to see if the FilePath property is set.
        /// </summary>
        internal bool IsSetFilePath() => this.FilePath != null;

        /// <summary>
        /// Gets and sets the property Sha. 
        /// <para>
        /// The Git object ID (blob SHA) of the file's contents. It changes whenever the file's
        /// contents change.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string Sha { get; set; }

        /// <summary>
        /// Checks to see if the Sha property is set.
        /// </summary>
        internal bool IsSetSha() => this.Sha != null;

        /// <summary>
        /// Gets and sets the property Size. 
        /// <para>
        /// The size of the file, in bytes.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public long? Size { get; set; }

        /// <summary>
        /// Checks to see if the Size property is set.
        /// </summary>
        internal bool IsSetSize() => this.Size.HasValue;
    }
}
