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
    /// Choose this profile when watermark robustness and detectability are your top priority.
    /// Provides direct control over embedding strength (PSNR) and frequency.
    /// </summary>
    public partial class AbWatermarkingCustomProfile
    {
        /// <summary>
        /// Gets and sets the property EmbeddingFrequency. The frequency at which watermarks will
        /// be embedded When frequencyMode is milliseconds, this field represents milliseconds
        /// When frequencyMode is frames or periodical, this field represents a frame count When
        /// frequencyMode is none, watermarking is disabled and this field will have no effect
        /// See the documentation for frequencyMode for more detail about how these values are
        /// used. It is recommended that this setting results in at least one watermarked frame
        /// per GOP.
        /// </summary>
        [AWSProperty(Required = true)]
        public double? EmbeddingFrequency { get; set; }

        /// <summary>
        /// Checks to see if the EmbeddingFrequency property is set.
        /// </summary>
        internal bool IsSetEmbeddingFrequency() => this.EmbeddingFrequency.HasValue;

        /// <summary>
        /// Gets and sets the property FrequencyMode. The frequency mode to use with the embeddingFrequency
        /// and initialOffset parameters. Default is milliseconds. 'none' - Periodic watermarking
        /// is disabled 'periodical' - The embeddingFrequency parameter specifies a regular distance
        /// (in frames) between embedded watermarks. It guarantees that each Nth frame is watermarked
        /// 'frames' - The embeddingFrequency parameter specifies the maximum interval between
        /// embedded watermarks in frames. At least one frame will be watermarked during the specified
        /// period. 'milliseconds' - The embeddingFrequency parameter specifies the maximum interval
        /// between embedded watermarks in milliseconds. At least one frame will be watermarked
        /// during the specified period.
        /// </summary>
        public AbWatermarkingFrequencyMode FrequencyMode { get; set; }

        /// <summary>
        /// Checks to see if the FrequencyMode property is set.
        /// </summary>
        internal bool IsSetFrequencyMode() => this.FrequencyMode != null;

        /// <summary>
        /// Gets and sets the property InitialOffset. The initial offset for the first embedded
        /// watermark (in frames). This parameter is used for periodic watermarking only when
        /// frequencyMode is either "periodical" or "frames". The offset value cannot exceed the
        /// value of the embeddingFrequency parameter. Set this parameter to -1 if there are no
        /// particular preferences.
        /// </summary>
        public int? InitialOffset { get; set; }

        /// <summary>
        /// Checks to see if the InitialOffset property is set.
        /// </summary>
        internal bool IsSetInitialOffset() => this.InitialOffset.HasValue;

        /// <summary>
        /// Gets and sets the property SceneCut. The number of frames after scene-cut to embed
        /// the watermark. Set to -1 to disable watermarking by scene-cut detection.
        /// </summary>
        [AWSProperty(Required = true)]
        public double? SceneCut { get; set; }

        /// <summary>
        /// Checks to see if the SceneCut property is set.
        /// </summary>
        internal bool IsSetSceneCut() => this.SceneCut.HasValue;

        /// <summary>
        /// Gets and sets the property TargetPsnr. The target PSNR of the watermarked frame
        /// </summary>
        [AWSProperty(Required = true)]
        public double? TargetPsnr { get; set; }

        /// <summary>
        /// Checks to see if the TargetPsnr property is set.
        /// </summary>
        internal bool IsSetTargetPsnr() => this.TargetPsnr.HasValue;
    }
}
