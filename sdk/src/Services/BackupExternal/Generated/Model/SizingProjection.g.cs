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

namespace Amazon.BackupExternal.Model
{
    /// <summary>
    /// Contains the recommended node count and storage capacity for one year of a sizing
    /// projection.
    /// </summary>
    public partial class SizingProjection
    {
        /// <summary>
        /// Gets and sets the property DataStorageSizeTiBPerNode. The recommended data storage
        /// capacity per node, in tebibytes (TiB).
        /// </summary>
        [AWSProperty(Required = true)]
        public double? DataStorageSizeTiBPerNode { get; set; }

        /// <summary>
        /// Checks to see if the DataStorageSizeTiBPerNode property is set.
        /// </summary>
        internal bool IsSetDataStorageSizeTiBPerNode() => this.DataStorageSizeTiBPerNode.HasValue;

        /// <summary>
        /// Gets and sets the property MetadataStorageSizeTiBPerNode. The recommended metadata
        /// storage capacity per node, in tebibytes (TiB).
        /// </summary>
        [AWSProperty(Required = true)]
        public double? MetadataStorageSizeTiBPerNode { get; set; }

        /// <summary>
        /// Checks to see if the MetadataStorageSizeTiBPerNode property is set.
        /// </summary>
        internal bool IsSetMetadataStorageSizeTiBPerNode() => this.MetadataStorageSizeTiBPerNode.HasValue;

        /// <summary>
        /// Gets and sets the property RequiredNodeCount. The recommended number of appliance
        /// nodes for the projection year.
        /// </summary>
        [AWSProperty(Required = true)]
        public long? RequiredNodeCount { get; set; }

        /// <summary>
        /// Checks to see if the RequiredNodeCount property is set.
        /// </summary>
        internal bool IsSetRequiredNodeCount() => this.RequiredNodeCount.HasValue;

        /// <summary>
        /// Gets and sets the property Year. The year of the projection period that this projection
        /// describes, numbered from 1 to the value of `ProjectionYears`.
        /// </summary>
        [AWSProperty(Required = true)]
        public int? Year { get; set; }

        /// <summary>
        /// Checks to see if the Year property is set.
        /// </summary>
        internal bool IsSetYear() => this.Year.HasValue;
    }
}
