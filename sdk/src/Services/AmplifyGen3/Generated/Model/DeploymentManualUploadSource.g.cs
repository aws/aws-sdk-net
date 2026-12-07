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
    /// The manually uploaded source information for a deployment.
    /// </summary>
    public partial class DeploymentManualUploadSource
    {
        /// <summary>
        /// Gets and sets the property SourceType. 
        /// <para>
        /// The type of source, such as source code or a prebuilt artifact. If you use PREBUILT_ARTIFACT,
        /// Amplify Gen 3 uploads your source as-is; however, when you deploy your app, Amplify
        /// Gen 3 still optimizes artifacts for performance.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public SourceType SourceType { get; set; }

        /// <summary>
        /// Checks to see if the SourceType property is set.
        /// </summary>
        internal bool IsSetSourceType() => this.SourceType != null;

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
    }
}
