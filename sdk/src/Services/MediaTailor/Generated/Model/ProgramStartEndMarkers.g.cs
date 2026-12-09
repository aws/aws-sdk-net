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
    /// Configuration for SCTE-35 segmentation descriptors with a <c>segmentation_type_id</c>
    /// of <c>0x10</c> (program start) and <c>0x11</c> (program end). Both <c>SegmentationUpidType</c>
    /// and <c>SegmentationUpid</c> are required.
    /// </summary>
    public partial class ProgramStartEndMarkers
    {
        /// <summary>
        /// Gets and sets the property SegmentationUpid. 
        /// <para>
        /// The Unique Program Identifier (UPID) value in the SCTE-35 segmentation descriptor.
        /// The format depends on <c>SegmentationUpidType</c>. The value can be up to 255 bytes
        /// and can contain only printable ASCII characters. If <c>SegmentationUpidType</c> is
        /// 0, specify an empty string.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Max = 255)]
        public string SegmentationUpid { get; set; }

        /// <summary>
        /// Checks to see if the SegmentationUpid property is set.
        /// </summary>
        internal bool IsSetSegmentationUpid() => this.SegmentationUpid != null;

        /// <summary>
        /// Gets and sets the property SegmentationUpidType. 
        /// <para>
        /// An integer from 0 to 17 that identifies the format of the Unique Program Identifier
        /// (UPID), as defined in Table 20 of the SCTE-35 specification. If you specify 0 (not
        /// used), <c>SegmentationUpid</c> must be an empty string.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 0, Max = 17)]
        public int? SegmentationUpidType { get; set; }

        /// <summary>
        /// Checks to see if the SegmentationUpidType property is set.
        /// </summary>
        internal bool IsSetSegmentationUpidType() => this.SegmentationUpidType.HasValue;
    }
}
