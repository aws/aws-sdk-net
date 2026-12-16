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

namespace Amazon.MediaTailor.Model
{
    /// <summary>
    /// Container for SCTE-35 marker configuration on a program or alternate media item. Markers
    /// are emitted only when <c>ProgramStartEndMarkers</c> is specified.
    /// </summary>
    public partial class Scte35Markers
    {
        /// <summary>
        /// Gets and sets the property ProgramStartEndMarkers. 
        /// <para>
        /// The configuration for program start and end boundary markers. When specified, Channel
        /// Assembly emits SCTE-35 segmentation descriptors with a <c>segmentation_type_id</c>
        /// of <c>0x10</c> (program start) and <c>0x11</c> (program end) at the content boundaries.
        /// </para>
        /// </summary>
        public ProgramStartEndMarkers ProgramStartEndMarkers { get; set; }

        /// <summary>
        /// Checks to see if the ProgramStartEndMarkers property is set.
        /// </summary>
        internal bool IsSetProgramStartEndMarkers() => this.ProgramStartEndMarkers != null;
    }
}
