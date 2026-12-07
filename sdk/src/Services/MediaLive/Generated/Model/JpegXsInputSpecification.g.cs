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
    /// Specification of the JPEG XS (TR-07) input for a channel. Use this specification instead
    /// of InputSpecification for a channel that ingests JPEG XS video in an MPEG-2 transport
    /// stream from MEDIACONNECT or MEDIACONNECT_ROUTER inputs. All three fields are required,
    /// and each field has one valid value.
    /// </summary>
    public partial class JpegXsInputSpecification
    {
        /// <summary>
        /// Gets and sets the property Codec. The input codec. The only valid value is JPEGXS.
        /// </summary>
        public InputCodec Codec { get; set; }

        /// <summary>
        /// Checks to see if the Codec property is set.
        /// </summary>
        internal bool IsSetCodec() => this.Codec != null;

        /// <summary>
        /// Gets and sets the property MaximumBitrate. The maximum input bitrate. The only valid
        /// value is MAX_500_MBPS.
        /// </summary>
        public JpegXsInputMaximumBitrate MaximumBitrate { get; set; }

        /// <summary>
        /// Checks to see if the MaximumBitrate property is set.
        /// </summary>
        internal bool IsSetMaximumBitrate() => this.MaximumBitrate != null;

        /// <summary>
        /// Gets and sets the property Resolution. The maximum input resolution. The only valid
        /// value is HD.
        /// </summary>
        public JpegXsInputResolution Resolution { get; set; }

        /// <summary>
        /// Checks to see if the Resolution property is set.
        /// </summary>
        internal bool IsSetResolution() => this.Resolution != null;
    }
}
