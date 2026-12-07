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

namespace Amazon.S3Tables.Model
{
    /// <summary>
    /// Contains details about an S3 Storage Lens configuration.
    /// </summary>
    public partial class StorageLensConfigurationSummary
    {
        /// <summary>
        /// Gets and sets the property HomeRegion. 
        /// <para>
        /// The home Region of the S3 Storage Lens configuration. S3 Storage Lens stores the configuration's
        /// metrics in this Region.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 5, Max = 30)]
        public string HomeRegion { get; set; }

        /// <summary>
        /// Checks to see if the HomeRegion property is set.
        /// </summary>
        internal bool IsSetHomeRegion() => this.HomeRegion != null;

        /// <summary>
        /// Gets and sets the property Id. 
        /// <para>
        /// The ID of the S3 Storage Lens configuration.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string Id { get; set; }

        /// <summary>
        /// Checks to see if the Id property is set.
        /// </summary>
        internal bool IsSetId() => this.Id != null;

        /// <summary>
        /// Gets and sets the property IsEnabled. 
        /// <para>
        /// Specifies whether the S3 Storage Lens configuration is enabled.
        /// </para>
        /// </summary>
        public bool? IsEnabled { get; set; }

        /// <summary>
        /// Checks to see if the IsEnabled property is set.
        /// </summary>
        internal bool IsSetIsEnabled() => this.IsEnabled.HasValue;

        /// <summary>
        /// Gets and sets the property StorageLensArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the S3 Storage Lens configuration.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 4, Max = 1024)]
        public string StorageLensArn { get; set; }

        /// <summary>
        /// Checks to see if the StorageLensArn property is set.
        /// </summary>
        internal bool IsSetStorageLensArn() => this.StorageLensArn != null;
    }
}
