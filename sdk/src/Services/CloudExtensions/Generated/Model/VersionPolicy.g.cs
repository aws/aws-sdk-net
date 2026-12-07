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
    /// Specifies how a profile entry selects which extension version to use.
    /// </summary>
    public partial class VersionPolicy
    {
        /// <summary>
        /// Gets and sets the property UpdateStrategy. The update strategy to use when a new extension
        /// version is available.
        /// </summary>
        public UpdateStrategy UpdateStrategy { get; set; }

        /// <summary>
        /// Checks to see if the UpdateStrategy property is set.
        /// </summary>
        internal bool IsSetUpdateStrategy() => this.UpdateStrategy != null;

        /// <summary>
        /// Gets and sets the property VersionSelector. An optional version selector that constrains
        /// which versions are eligible. If the strategy is AUTOMATIC, this allows limiting updates
        /// to patches within a minor version. When MANUAL, the value must correspond to a specific
        /// Extension version
        /// </summary>
        public string VersionSelector { get; set; }

        /// <summary>
        /// Checks to see if the VersionSelector property is set.
        /// </summary>
        internal bool IsSetVersionSelector() => this.VersionSelector != null;
    }
}
