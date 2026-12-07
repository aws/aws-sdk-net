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

namespace Amazon.CloudExtensions.Model
{
    /// <summary>
    /// Requests access to the host filesystem. The extension can read from or write to specified
    /// paths.
    /// </summary>
    public partial class FileSystemCapability
    {
        /// <summary>
        /// Gets and sets the property AccessMode. The level of filesystem access requested.
        /// </summary>
        [AWSProperty(Required = true)]
        public AccessModeType AccessMode { get; set; }

        /// <summary>
        /// Checks to see if the AccessMode property is set.
        /// </summary>
        internal bool IsSetAccessMode() => this.AccessMode != null;

        /// <summary>
        /// Gets and sets the property CreateMode. Controls the visibility of files created by
        /// the extension. Required when accessMode is READ_WRITE.
        /// </summary>
        public CreateModeType CreateMode { get; set; }

        /// <summary>
        /// Checks to see if the CreateMode property is set.
        /// </summary>
        internal bool IsSetCreateMode() => this.CreateMode != null;

        /// <summary>
        /// Gets and sets the property Directory. A base directory path. If provided, grants access
        /// to this directory and its contents.
        /// </summary>
        [AWSProperty(Min = 0, Max = 255)]
        public string Directory { get; set; }

        /// <summary>
        /// Checks to see if the Directory property is set.
        /// </summary>
        internal bool IsSetDirectory() => this.Directory != null;

        /// <summary>
        /// Gets and sets the property Paths. Specific file paths to grant access to. Use when
        /// access to individual files is needed rather than an entire directory.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 10)]
        public List<string> Paths { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the Paths property is set.
        /// </summary>
        internal bool IsSetPaths() => this.Paths != null && (this.Paths.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
