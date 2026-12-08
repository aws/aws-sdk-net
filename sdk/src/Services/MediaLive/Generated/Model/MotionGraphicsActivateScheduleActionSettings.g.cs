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
    /// Settings to specify the rendering of motion graphics into the video stream.
    /// </summary>
    public partial class MotionGraphicsActivateScheduleActionSettings
    {
        /// <summary>
        /// Gets and sets the property Duration. Duration (in milliseconds) that motion graphics
        /// should render on to the video stream. Leaving out this property or setting to 0 will
        /// result in rendering continuing until a deactivate action is processed.
        /// </summary>
        public long? Duration { get; set; }

        /// <summary>
        /// Checks to see if the Duration property is set.
        /// </summary>
        internal bool IsSetDuration() => this.Duration.HasValue;

        /// <summary>
        /// Gets and sets the property Overlays. Content to render into each named motion graphics
        /// overlay configured on the channel. Each entry applies only to the overlay it names.
        /// The url, username and passwordParam properties of this action apply only to the main
        /// motion graphic of the channel. The url property is optional only when this list contains
        /// at least one entry.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<MotionGraphicsOverlayActivateSettings> Overlays { get; set; } = AWSConfigs.InitializeCollections ? new List<MotionGraphicsOverlayActivateSettings>() : null;

        /// <summary>
        /// Checks to see if the Overlays property is set.
        /// </summary>
        internal bool IsSetOverlays() => this.Overlays != null && (this.Overlays.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property PasswordParam. Key used to extract the password from EC2
        /// Parameter store
        /// </summary>
        public string PasswordParam { get; set; }

        /// <summary>
        /// Checks to see if the PasswordParam property is set.
        /// </summary>
        internal bool IsSetPasswordParam() => this.PasswordParam != null;

        /// <summary>
        /// Gets and sets the property Url. URI of the HTML5 content to be rendered into the live
        /// stream.
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// Checks to see if the Url property is set.
        /// </summary>
        internal bool IsSetUrl() => this.Url != null;

        /// <summary>
        /// Gets and sets the property Username. Documentation update needed
        /// </summary>
        public string Username { get; set; }

        /// <summary>
        /// Checks to see if the Username property is set.
        /// </summary>
        internal bool IsSetUsername() => this.Username != null;
    }
}
