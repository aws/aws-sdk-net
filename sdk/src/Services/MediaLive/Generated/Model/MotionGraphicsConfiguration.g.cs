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

namespace Amazon.MediaLive.Model
{
    /// <summary>
    /// Motion Graphics Configuration
    /// </summary>
    public partial class MotionGraphicsConfiguration
    {
        /// <summary>
        /// Gets and sets the property MotionGraphicsInsertion.
        /// </summary>
        public MotionGraphicsInsertion MotionGraphicsInsertion { get; set; }

        /// <summary>
        /// Checks to see if the MotionGraphicsInsertion property is set.
        /// </summary>
        internal bool IsSetMotionGraphicsInsertion() => this.MotionGraphicsInsertion != null;

        /// <summary>
        /// Gets and sets the property MotionGraphicsOverlays. Named overlays composited onto
        /// specific video descriptions (for example Starfish smart-crop renditions). Each overlay
        /// is driven independently by schedule actions that reference it by name, alongside the
        /// regular full-frame overlay.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<MotionGraphicsOverlay> MotionGraphicsOverlays { get; set; } = AWSConfigs.InitializeCollections ? new List<MotionGraphicsOverlay>() : null;

        /// <summary>
        /// Checks to see if the MotionGraphicsOverlays property is set.
        /// </summary>
        internal bool IsSetMotionGraphicsOverlays() => this.MotionGraphicsOverlays != null && (this.MotionGraphicsOverlays.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property MotionGraphicsSettings. Motion Graphics Settings
        /// </summary>
        [AWSProperty(Required = true)]
        public MotionGraphicsSettings MotionGraphicsSettings { get; set; }

        /// <summary>
        /// Checks to see if the MotionGraphicsSettings property is set.
        /// </summary>
        internal bool IsSetMotionGraphicsSettings() => this.MotionGraphicsSettings != null;
    }
}
