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
    /// Container for the parameters to the GetExtension operation. Retrieves a released extension
    /// by its id. By default returns the latest version; use the version parameter to retrieve
    /// a specific release.
    /// </summary>
    public partial class GetExtensionRequest : AmazonCloudExtensionsRequest
    {
        /// <summary>
        /// Gets and sets the property ExtensionVersion. The version to retrieve. Omit it to retrieve
        /// the latest release.
        /// </summary>
        public string ExtensionVersion { get; set; }

        /// <summary>
        /// Checks to see if the ExtensionVersion property is set.
        /// </summary>
        internal bool IsSetExtensionVersion() => this.ExtensionVersion != null;

        /// <summary>
        /// Gets and sets the property Identifier. The id of the extension, such as aws:secretsmanager.
        /// </summary>
        [AWSProperty(Required = true, Min = 6, Max = 49)]
        public string Identifier { get; set; }

        /// <summary>
        /// Checks to see if the Identifier property is set.
        /// </summary>
        internal bool IsSetIdentifier() => this.Identifier != null;
    }
}
