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

namespace Amazon.MediaPackageV2.Model
{
    /// <summary>
    /// These settings control the ID3 header of packed-audio segments, which contain only
    /// audio in transport stream (TS) format. They affect only packed-audio segments that
    /// MediaPackage encrypts with SAMPLE-AES. They have no effect on unencrypted or AES-128
    /// output, or on audio that is muxed into TS segments with video.
    /// </summary>
    public partial class TsId3Configuration
    {
        /// <summary>
        /// Gets and sets the property SampleAesAudioSetupInformationTag. 
        /// <para>
        /// Specifies which ID3 tag at the start of each SAMPLE-AES packed-audio segment carries
        /// the SAMPLE-AES audio setup information (the <c>com.apple.streaming.audioDescription</c>
        /// PRIV frame). The first ID3 tag always carries the transport stream timestamp (the
        /// <c>com.apple.streaming.transportStreamTimestamp</c> PRIV frame). MediaPackage doesn't
        /// change input ID3 tags that it passes through, or merge them into this tag.
        /// </para>
        ///  
        /// <para>
        /// The allowed values are:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>SEPARATE</c> – MediaPackage writes the audio setup information in its own ID3
        /// tag, after the tag that holds the transport stream timestamp. This is the default.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>COMBINED_WITH_TIMESTAMP</c> – MediaPackage writes the audio setup information
        /// in the same ID3 tag as the transport stream timestamp, after it. Use this value for
        /// players that read only the first ID3 tag of a segment.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// You can set <c>COMBINED_WITH_TIMESTAMP</c> only on origin endpoints with a <c>ContainerType</c>
        /// of <c>TS</c> on channels with an <c>InputType</c> of <c>HLS</c>. Otherwise, the request
        /// fails with a validation error. <c>SEPARATE</c> is accepted on any origin endpoint.
        /// </para>
        ///  
        /// <para>
        /// When you update this setting, segments that MediaPackage creates after the update
        /// takes effect use the new layout.
        /// </para>
        ///  
        /// <para>
        /// For more information, see <a href="https://docs.aws.amazon.com/mediapackage/latest/userguide/endpoints-create.html#endpoints-segment">Segment
        /// settings</a> in the <i>Elemental MediaPackage v2 User Guide</i>.
        /// </para>
        /// </summary>
        public SampleAesAudioSetupInformationTag SampleAesAudioSetupInformationTag { get; set; }

        /// <summary>
        /// Checks to see if the SampleAesAudioSetupInformationTag property is set.
        /// </summary>
        internal bool IsSetSampleAesAudioSetupInformationTag() => this.SampleAesAudioSetupInformationTag != null;
    }
}
