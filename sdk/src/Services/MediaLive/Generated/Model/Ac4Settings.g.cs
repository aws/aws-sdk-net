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
    /// Ac4 Settings
    /// </summary>
    public partial class Ac4Settings
    {
        /// <summary>
        /// Gets and sets the property Bitrate. Average bitrate in bits/second. A single bitrate
        /// is shared across all presentations and must be valid for each presentation's coding
        /// mode. Leave blank to use the default bitrate for your configuration.
        /// </summary>
        public double? Bitrate { get; set; }

        /// <summary>
        /// Checks to see if the Bitrate property is set.
        /// </summary>
        internal bool IsSetBitrate() => this.Bitrate.HasValue;

        /// <summary>
        /// Gets and sets the property DialogueEnhancementMaxGain. Maximum gain that a decoder
        /// may apply for dialogue enhancement, in dB.
        /// </summary>
        public double? DialogueEnhancementMaxGain { get; set; }

        /// <summary>
        /// Checks to see if the DialogueEnhancementMaxGain property is set.
        /// </summary>
        internal bool IsSetDialogueEnhancementMaxGain() => this.DialogueEnhancementMaxGain.HasValue;

        /// <summary>
        /// Gets and sets the property DynamicRangeCompressionFlatPanelTv. Dolby dynamic range
        /// compression profile presented to flat-panel-TV playback devices.
        /// </summary>
        public Ac4DrcProfile DynamicRangeCompressionFlatPanelTv { get; set; }

        /// <summary>
        /// Checks to see if the DynamicRangeCompressionFlatPanelTv property is set.
        /// </summary>
        internal bool IsSetDynamicRangeCompressionFlatPanelTv() => this.DynamicRangeCompressionFlatPanelTv != null;

        /// <summary>
        /// Gets and sets the property DynamicRangeCompressionHomeTheater. Dolby dynamic range
        /// compression profile presented to home-theater playback devices.
        /// </summary>
        public Ac4DrcProfile DynamicRangeCompressionHomeTheater { get; set; }

        /// <summary>
        /// Checks to see if the DynamicRangeCompressionHomeTheater property is set.
        /// </summary>
        internal bool IsSetDynamicRangeCompressionHomeTheater() => this.DynamicRangeCompressionHomeTheater != null;

        /// <summary>
        /// Gets and sets the property DynamicRangeCompressionPortableHeadphones. Dolby dynamic
        /// range compression profile presented to portable-headphone playback devices.
        /// </summary>
        public Ac4DrcProfile DynamicRangeCompressionPortableHeadphones { get; set; }

        /// <summary>
        /// Checks to see if the DynamicRangeCompressionPortableHeadphones property is set.
        /// </summary>
        internal bool IsSetDynamicRangeCompressionPortableHeadphones() => this.DynamicRangeCompressionPortableHeadphones != null;

        /// <summary>
        /// Gets and sets the property DynamicRangeCompressionPortableSpeakers. Dolby dynamic
        /// range compression profile presented to portable-speaker playback devices.
        /// </summary>
        public Ac4DrcProfile DynamicRangeCompressionPortableSpeakers { get; set; }

        /// <summary>
        /// Checks to see if the DynamicRangeCompressionPortableSpeakers property is set.
        /// </summary>
        internal bool IsSetDynamicRangeCompressionPortableSpeakers() => this.DynamicRangeCompressionPortableSpeakers != null;

        /// <summary>
        /// Gets and sets the property HeightDownmixGain. Attenuation applied to the height channels
        /// when they are folded down, in dB.
        /// </summary>
        public Ac4HeightDownmixGain HeightDownmixGain { get; set; }

        /// <summary>
        /// Checks to see if the HeightDownmixGain property is set.
        /// </summary>
        internal bool IsSetHeightDownmixGain() => this.HeightDownmixGain != null;

        /// <summary>
        /// Gets and sets the property HeightDownmixTarget. Selects which channels the height
        /// content is folded into when downmixing.
        /// </summary>
        public Ac4HeightDownmixTarget HeightDownmixTarget { get; set; }

        /// <summary>
        /// Checks to see if the HeightDownmixTarget property is set.
        /// </summary>
        internal bool IsSetHeightDownmixTarget() => this.HeightDownmixTarget != null;

        /// <summary>
        /// Gets and sets the property LoRoCenterMixLevel. Left only/Right only center mix level,
        /// in dB.
        /// </summary>
        public Ac4CenterMixLevel LoRoCenterMixLevel { get; set; }

        /// <summary>
        /// Checks to see if the LoRoCenterMixLevel property is set.
        /// </summary>
        internal bool IsSetLoRoCenterMixLevel() => this.LoRoCenterMixLevel != null;

        /// <summary>
        /// Gets and sets the property LoRoSurroundMixLevel. Left only/Right only surround mix
        /// level, in dB.
        /// </summary>
        public Ac4SurroundMixLevel LoRoSurroundMixLevel { get; set; }

        /// <summary>
        /// Checks to see if the LoRoSurroundMixLevel property is set.
        /// </summary>
        internal bool IsSetLoRoSurroundMixLevel() => this.LoRoSurroundMixLevel != null;

        /// <summary>
        /// Gets and sets the property LtRtCenterMixLevel. Left total/Right total center mix level,
        /// in dB.
        /// </summary>
        public Ac4CenterMixLevel LtRtCenterMixLevel { get; set; }

        /// <summary>
        /// Checks to see if the LtRtCenterMixLevel property is set.
        /// </summary>
        internal bool IsSetLtRtCenterMixLevel() => this.LtRtCenterMixLevel != null;

        /// <summary>
        /// Gets and sets the property LtRtSurroundMixLevel. Left total/Right total surround mix
        /// level, in dB.
        /// </summary>
        public Ac4SurroundMixLevel LtRtSurroundMixLevel { get; set; }

        /// <summary>
        /// Checks to see if the LtRtSurroundMixLevel property is set.
        /// </summary>
        internal bool IsSetLtRtSurroundMixLevel() => this.LtRtSurroundMixLevel != null;

        /// <summary>
        /// Gets and sets the property Presentations. The AC-4 presentations. A presentation is
        /// the complete audio program that playback devices render; it is built on a bed, the
        /// program's channel-based audio whose coding mode determines the number and arrangement
        /// of channels. Exactly one presentation is supported.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<Ac4Presentation> Presentations { get; set; } = AWSConfigs.InitializeCollections ? new List<Ac4Presentation>() : null;

        /// <summary>
        /// Checks to see if the Presentations property is set.
        /// </summary>
        internal bool IsSetPresentations() => this.Presentations != null && (this.Presentations.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property StereoDownmix. Preferred stereo downmix mode.
        /// </summary>
        public Ac4StereoDownmix StereoDownmix { get; set; }

        /// <summary>
        /// Checks to see if the StereoDownmix property is set.
        /// </summary>
        internal bool IsSetStereoDownmix() => this.StereoDownmix != null;
    }
}
