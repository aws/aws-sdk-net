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

namespace Amazon.Context.Model
{
    /// <summary>
    /// A single selector: an ordered path of <c>{level, id}</c> segments identifying a node
    /// in the data source's resource hierarchy. On a GLUE_DATA_CATALOG connection the path
    /// can also name at most one <c>glueService</c> segment, which selects a service rather
    /// than a node (see <c>DataSourceScope</c>).
    /// </summary>
    public partial class ResourceSelector
    {
        /// <summary>
        /// Gets and sets the property Path. 
        /// <para>
        /// Ordered hierarchy path from the root to the selected resource. Must be non-empty.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 0, Max = 100)]
        public List<PathSegment> Path { get; set; } = AWSConfigs.InitializeCollections ? new List<PathSegment>() : null;

        /// <summary>
        /// Checks to see if the Path property is set.
        /// </summary>
        internal bool IsSetPath() => this.Path != null && (this.Path.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
