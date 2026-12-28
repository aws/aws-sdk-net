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

namespace Amazon.MediaConvert.Model
{
    /// <summary>
    /// Settings related to your CMAF output package. For more information, see https://docs.aws.amazon.com/mediaconvert/latest/ug/outputs-file-ABR.html.
    /// </summary>
    public partial class CmafGroupSettings
    {
        /// <summary>
        /// Gets and sets the property AdditionalManifests. By default, the service creates one
        /// top-level .m3u8 HLS manifest and one top -level .mpd DASH manifest for each CMAF output
        /// group in your job. These default manifests reference every output in the output group.
        /// To create additional top-level manifests that reference a subset of the outputs in
        /// the output group, specify a list of them here. For each additional manifest that you
        /// specify, the service creates one HLS manifest and one DASH manifest.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<CmafAdditionalManifest> AdditionalManifests { get; set; } = AWSConfigs.InitializeCollections ? new List<CmafAdditionalManifest>() : null;

        /// <summary>
        /// Checks to see if the AdditionalManifests property is set.
        /// </summary>
        internal bool IsSetAdditionalManifests() => this.AdditionalManifests != null && (this.AdditionalManifests.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property BaseUrl. A partial URI prefix that will be put in the manifest
        /// file at the top level BaseURL element. Can be used if streams are delivered from a
        /// different URL than the manifest file.
        /// </summary>
        public string BaseUrl { get; set; }

        /// <summary>
        /// Checks to see if the BaseUrl property is set.
        /// </summary>
        internal bool IsSetBaseUrl() => this.BaseUrl != null;

        /// <summary>
        /// Gets and sets the property ClientCache. Disable this setting only when your workflow
        /// requires the #EXT-X-ALLOW-CACHE:no tag. Otherwise, keep the default value Enabled
        /// and control caching in your video distribution set up. For example, use the Cache-Control
        /// http header.
        /// </summary>
        public CmafClientCache ClientCache { get; set; }

        /// <summary>
        /// Checks to see if the ClientCache property is set.
        /// </summary>
        internal bool IsSetClientCache() => this.ClientCache != null;

        /// <summary>
        /// Gets and sets the property CodecSpecification. Specification to use (RFC-6381 or the
        /// default RFC-4281) during m3u8 playlist generation.
        /// </summary>
        public CmafCodecSpecification CodecSpecification { get; set; }

        /// <summary>
        /// Checks to see if the CodecSpecification property is set.
        /// </summary>
        internal bool IsSetCodecSpecification() => this.CodecSpecification != null;

        /// <summary>
        /// Gets and sets the property DashAdaptationSetGrouping. Specify additional criteria
        /// for partitioning video outputs into separate AdaptationSets. These criteria are applied
        /// on top of the grouping produced by DashManifestStyle.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<string> DashAdaptationSetGrouping { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the DashAdaptationSetGrouping property is set.
        /// </summary>
        internal bool IsSetDashAdaptationSetGrouping() => this.DashAdaptationSetGrouping != null && (this.DashAdaptationSetGrouping.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property DashIFrameTrickPlayNameModifier. Specify whether MediaConvert
        /// generates I-frame only video segments for DASH trick play, also known as trick mode.
        /// When specified, the I-frame only video segments are included within an additional
        /// AdaptationSet in your DASH output manifest. To generate I-frame only video segments:
        /// Enter a name as a text string, up to 256 character long. This name is appended to
        /// the end of this output group's base filename, that you specify as part of your destination
        /// URI, and used for the I-frame only video segment files. You may also include format
        /// identifiers. For more information, see: https://docs.aws.amazon.com/mediaconvert/latest/ug/using-variables-in-your-job-settings.html#using-settings-variables-with-streaming-outputs
        /// To not generate I-frame only video segments: Leave blank.
        /// </summary>
        [AWSProperty(Min = 1, Max = 256)]
        public string DashIFrameTrickPlayNameModifier { get; set; }

        /// <summary>
        /// Checks to see if the DashIFrameTrickPlayNameModifier property is set.
        /// </summary>
        internal bool IsSetDashIFrameTrickPlayNameModifier() => this.DashIFrameTrickPlayNameModifier != null;

        /// <summary>
        /// Gets and sets the property DashManifestStyle. Specify how MediaConvert writes SegmentTimeline
        /// in your output DASH manifest. To write a SegmentTimeline for outputs that you also
        /// specify a Name modifier for: Keep the default value, Basic. Note that if you do not
        /// specify a name modifier for an output, MediaConvert will not write a SegmentTimeline
        /// for it. To write a common SegmentTimeline in the video AdaptationSet: Choose Compact.
        /// Note that MediaConvert will still write a SegmentTimeline in any Representation that
        /// does not share a common timeline. To write a video AdaptationSet for each different
        /// output framerate, and a common SegmentTimeline in each AdaptationSet: Choose Distinct.
        /// To write a SegmentTimeline in each AdaptationSet: Choose Full.
        /// </summary>
        public DashManifestStyle DashManifestStyle { get; set; }

        /// <summary>
        /// Checks to see if the DashManifestStyle property is set.
        /// </summary>
        internal bool IsSetDashManifestStyle() => this.DashManifestStyle != null;

        /// <summary>
        /// Gets and sets the property Destination. Use Destination to specify the S3 output location
        /// and the output filename base. Destination accepts format identifiers. If you do not
        /// specify the base filename in the URI, the service will use the filename of the input
        /// file. If your job has multiple inputs, the service uses the filename of the first
        /// input file.
        /// </summary>
        public string Destination { get; set; }

        /// <summary>
        /// Checks to see if the Destination property is set.
        /// </summary>
        internal bool IsSetDestination() => this.Destination != null;

        /// <summary>
        /// Gets and sets the property DestinationSettings. Settings associated with the destination.
        /// Will vary based on the type of destination
        /// </summary>
        public DestinationSettings DestinationSettings { get; set; }

        /// <summary>
        /// Checks to see if the DestinationSettings property is set.
        /// </summary>
        internal bool IsSetDestinationSettings() => this.DestinationSettings != null;

        /// <summary>
        /// Gets and sets the property Encryption. DRM settings.
        /// </summary>
        public CmafEncryptionSettings Encryption { get; set; }

        /// <summary>
        /// Checks to see if the Encryption property is set.
        /// </summary>
        internal bool IsSetEncryption() => this.Encryption != null;

        /// <summary>
        /// Gets and sets the property FinalSegmentFill. Specify what MediaConvert does when your
        /// input ends partway through a segment, so that the final segment of each output in
        /// this output group would be shorter than the others. To write the final segment even
        /// when it is shorter: Keep the default value, Disabled. To make every segment the same
        /// length: Choose Black. MediaConvert completes the final segment of each output in this
        /// output group with black video, so every segment has the full segment length and your
        /// outputs can be longer than your input by up to one segment length. To also complete
        /// the audio with silence, set Audio duration to Match video duration for your audio
        /// outputs. Captions end where your input ends. If your input is shorter than one segment,
        /// MediaConvert writes one full segment. When your input ends exactly at the end of a
        /// segment, MediaConvert doesn't add a segment. To make every segment the same length
        /// with a still picture: Choose Last frame. MediaConvert completes the final segment
        /// of each output in this output group by repeating the last picture of your input, so
        /// every segment has the full segment length and your outputs can be longer than your
        /// input by up to one segment length. To also complete the audio with silence, set Audio
        /// duration to Match video duration for your audio outputs. Captions end where your input
        /// ends. If your input is shorter than one segment, MediaConvert writes one full segment.
        /// When your input ends exactly at the end of a segment, MediaConvert doesn't add a segment.
        /// Black and Last frame have the following requirements: - Segment length control: Choose
        /// Exact. - Segment control: Choose Segmented files. - Minimum final segment length:
        /// Leave blank. - Segment length: MediaConvert rounds your segment length up to a whole
        /// number of fragments. - Video outputs: Include at least one video output. Use AVC (H.264)
        /// or HEVC (H.265) for every video output. Video passthrough and Dolby Vision aren't
        /// supported. - GOP structure: For every video output, set GOP mode control to Specified
        /// frames or Specified seconds, and choose a GOP size that divides evenly into your fragment
        /// length. Set Closed GOP cadence to 1. Set Scene change detection to Disabled. - Frame
        /// rates: Choose output frame rates that give the same segment duration, such as 30 and
        /// 15, or 25 and 50. 29.97 and 59.94 give the same segment duration only when your fragment
        /// length is 16 seconds or less. - Captions: Sidecar caption outputs aren't supported.
        /// Embedded and burn-in captions are supported. - Several inputs: MediaConvert completes
        /// the final segment after the last input ends. Your inputs play as they do without Final
        /// segment fill. - Output groups: You can choose a different value for Final segment
        /// fill in each output group of your job. Output groups that keep the default value,
        /// Disabled, are not changed. - Accelerated transcoding isn't supported. Automated ABR
        /// isn't supported.
        /// </summary>
        public CmafFinalSegmentFill FinalSegmentFill { get; set; }

        /// <summary>
        /// Checks to see if the FinalSegmentFill property is set.
        /// </summary>
        internal bool IsSetFinalSegmentFill() => this.FinalSegmentFill != null;

        /// <summary>
        /// Gets and sets the property FragmentLength. Specify the length, in whole seconds, of
        /// the mp4 fragments. When you don't specify a value, MediaConvert defaults to 2. Related
        /// setting: Use Fragment length control to specify whether the encoder enforces this
        /// value strictly.
        /// </summary>
        [AWSProperty(Min = 1, Max = 2147483647)]
        public int? FragmentLength { get; set; }

        /// <summary>
        /// Checks to see if the FragmentLength property is set.
        /// </summary>
        internal bool IsSetFragmentLength() => this.FragmentLength.HasValue;

        /// <summary>
        /// Gets and sets the property ImageBasedTrickPlay. Specify whether MediaConvert generates
        /// images for trick play. Keep the default value, None, to not generate any images. Choose
        /// Thumbnail to generate tiled thumbnails. Choose Thumbnail and full frame to generate
        /// tiled thumbnails and full-resolution images of single frames. Choose Advanced to customize
        /// thumbnail and tile settings for a single trick play variant. Choose Variants to specify
        /// multiple trick play variants, each with its own thumbnail and tile settings. When
        /// you enable Write HLS manifest, MediaConvert creates a child manifest for each set
        /// of images that you generate and adds corresponding entries to the parent manifest.
        /// When you enable Write DASH manifest, MediaConvert adds an entry in the .mpd manifest
        /// for each set of images that you generate. A common application for these images is
        /// Roku trick mode. The thumbnails and full-frame images that MediaConvert creates with
        /// this feature are compatible with this Roku specification: https://developer.roku.com/docs/developer-program/media-playback/trick-mode/hls-and-dash.md
        /// </summary>
        public CmafImageBasedTrickPlay ImageBasedTrickPlay { get; set; }

        /// <summary>
        /// Checks to see if the ImageBasedTrickPlay property is set.
        /// </summary>
        internal bool IsSetImageBasedTrickPlay() => this.ImageBasedTrickPlay != null;

        /// <summary>
        /// Gets and sets the property ImageBasedTrickPlaySettings. Tile and thumbnail settings
        /// applicable when imageBasedTrickPlay is ADVANCED
        /// </summary>
        public CmafImageBasedTrickPlaySettings ImageBasedTrickPlaySettings { get; set; }

        /// <summary>
        /// Checks to see if the ImageBasedTrickPlaySettings property is set.
        /// </summary>
        internal bool IsSetImageBasedTrickPlaySettings() => this.ImageBasedTrickPlaySettings != null;

        /// <summary>
        /// Gets and sets the property ImageBasedTrickPlayVariants. Specify multiple image-based
        /// trick play variants. Each entry creates a separate set of JPEG tile images with its
        /// own resolution, tile layout, and cadence settings. Set imageBasedTrickPlay to VARIANTS
        /// when using this setting.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<CmafImageBasedTrickPlayVariant> ImageBasedTrickPlayVariants { get; set; } = AWSConfigs.InitializeCollections ? new List<CmafImageBasedTrickPlayVariant>() : null;

        /// <summary>
        /// Checks to see if the ImageBasedTrickPlayVariants property is set.
        /// </summary>
        internal bool IsSetImageBasedTrickPlayVariants() => this.ImageBasedTrickPlayVariants != null && (this.ImageBasedTrickPlayVariants.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property ManifestCompression. When set to GZIP, compresses HLS playlist.
        /// </summary>
        public CmafManifestCompression ManifestCompression { get; set; }

        /// <summary>
        /// Checks to see if the ManifestCompression property is set.
        /// </summary>
        internal bool IsSetManifestCompression() => this.ManifestCompression != null;

        /// <summary>
        /// Gets and sets the property ManifestDurationFormat. Indicates whether the output manifest
        /// should use floating point values for segment duration.
        /// </summary>
        public CmafManifestDurationFormat ManifestDurationFormat { get; set; }

        /// <summary>
        /// Checks to see if the ManifestDurationFormat property is set.
        /// </summary>
        internal bool IsSetManifestDurationFormat() => this.ManifestDurationFormat != null;

        /// <summary>
        /// Gets and sets the property MinBufferTime. Minimum time of initially buffered media
        /// that is needed to ensure smooth playout.
        /// </summary>
        [AWSProperty(Min = 0, Max = 2147483647)]
        public int? MinBufferTime { get; set; }

        /// <summary>
        /// Checks to see if the MinBufferTime property is set.
        /// </summary>
        internal bool IsSetMinBufferTime() => this.MinBufferTime.HasValue;

        /// <summary>
        /// Gets and sets the property MinFinalSegmentLength. Keep this setting at the default
        /// value of 0, unless you are troubleshooting a problem with how devices play back the
        /// end of your video asset. If you know that player devices are hanging on the final
        /// segment of your video because the length of your final segment is too short, use this
        /// setting to specify a minimum final segment length, in seconds. Choose a value that
        /// is greater than or equal to 1 and less than your segment length. When you specify
        /// a value for this setting, the encoder will combine any final segment that is shorter
        /// than the length that you specify with the previous segment. For example, your segment
        /// length is 3 seconds and your final segment is .5 seconds without a minimum final segment
        /// length; when you set the minimum final segment length to 1, your final segment is
        /// 3.5 seconds.
        /// </summary>
        public double? MinFinalSegmentLength { get; set; }

        /// <summary>
        /// Checks to see if the MinFinalSegmentLength property is set.
        /// </summary>
        internal bool IsSetMinFinalSegmentLength() => this.MinFinalSegmentLength.HasValue;

        /// <summary>
        /// Gets and sets the property MpdManifestBandwidthType. Specify how the value for bandwidth
        /// is determined for each video Representation in your output MPD manifest. We recommend
        /// that you choose a MPD manifest bandwidth type that is compatible with your downstream
        /// player configuration. Max: Use the same value that you specify for Max bitrate in
        /// the video output, in bits per second. Average: Use the calculated average bitrate
        /// of the encoded video output, in bits per second.
        /// </summary>
        public CmafMpdManifestBandwidthType MpdManifestBandwidthType { get; set; }

        /// <summary>
        /// Checks to see if the MpdManifestBandwidthType property is set.
        /// </summary>
        internal bool IsSetMpdManifestBandwidthType() => this.MpdManifestBandwidthType != null;

        /// <summary>
        /// Gets and sets the property MpdProfile. Specify whether your DASH profile is on-demand
        /// or main. When you choose Main profile, the service signals urn:mpeg:dash:profile:isoff-main:2011
        /// in your .mpd DASH manifest. When you choose On-demand, the service signals urn:mpeg:dash:profile:isoff-on-demand:2011
        /// in your .mpd. When you choose On-demand, you must also set the output group setting
        /// Segment control to Single file.
        /// </summary>
        public CmafMpdProfile MpdProfile { get; set; }

        /// <summary>
        /// Checks to see if the MpdProfile property is set.
        /// </summary>
        internal bool IsSetMpdProfile() => this.MpdProfile != null;

        /// <summary>
        /// Gets and sets the property PtsOffsetHandlingForBFrames. Use this setting only when
        /// your output video stream has B-frames, which causes the initial presentation time
        /// stamp (PTS) to be offset from the initial decode time stamp (DTS). Specify how MediaConvert
        /// handles PTS when writing time stamps in output DASH manifests. Choose Match initial
        /// PTS when you want MediaConvert to use the initial PTS as the first time stamp in the
        /// manifest. Choose Zero-based to have MediaConvert ignore the initial PTS in the video
        /// stream and instead write the initial time stamp as zero in the manifest. For outputs
        /// that don't have B-frames, the time stamps in your DASH manifests start at zero regardless
        /// of your choice here.
        /// </summary>
        public CmafPtsOffsetHandlingForBFrames PtsOffsetHandlingForBFrames { get; set; }

        /// <summary>
        /// Checks to see if the PtsOffsetHandlingForBFrames property is set.
        /// </summary>
        internal bool IsSetPtsOffsetHandlingForBFrames() => this.PtsOffsetHandlingForBFrames != null;

        /// <summary>
        /// Gets and sets the property SegmentControl. When set to SINGLE_FILE, a single output
        /// file is generated, which is internally segmented using the Fragment Length and Segment
        /// Length. When set to SEGMENTED_FILES, separate segment files will be created.
        /// </summary>
        public CmafSegmentControl SegmentControl { get; set; }

        /// <summary>
        /// Checks to see if the SegmentControl property is set.
        /// </summary>
        internal bool IsSetSegmentControl() => this.SegmentControl != null;

        /// <summary>
        /// Gets and sets the property SegmentLength. Specify the length, in whole seconds, of
        /// each segment. When you don't specify a value, MediaConvert defaults to 10. Related
        /// settings: Use Segment length control to specify whether the encoder enforces this
        /// value strictly. Use Segment control to specify whether MediaConvert creates separate
        /// segment files or one content file that has metadata to mark the segment boundaries.
        /// </summary>
        [AWSProperty(Min = 1, Max = 2147483647)]
        public int? SegmentLength { get; set; }

        /// <summary>
        /// Checks to see if the SegmentLength property is set.
        /// </summary>
        internal bool IsSetSegmentLength() => this.SegmentLength.HasValue;

        /// <summary>
        /// Gets and sets the property SegmentLengthControl. Specify how you want MediaConvert
        /// to determine segment lengths in this output group. To use the exact value that you
        /// specify under Segment length: Choose Exact. Note that this might result in additional
        /// I-frames in the output GOP. To create segment lengths that are a multiple of the GOP:
        /// Choose Multiple of GOP. MediaConvert will round up the segment lengths to match the
        /// next GOP boundary. To have MediaConvert automatically determine a segment duration
        /// that is a multiple of both the audio packets and the frame rates: Choose Match. When
        /// you do, also specify a target segment duration under Segment length. This is useful
        /// for some ad-insertion or segment replacement workflows. Note that Match has the following
        /// requirements: - Output containers: Include at least one video output and at least
        /// one audio output. Audio-only outputs are not supported. - Output frame rate: Follow
        /// source is not supported. - Multiple output frame rates: When you specify multiple
        /// outputs, we recommend they share a similar frame rate (as in X/3, X/2, X, or 2X).
        /// For example: 5, 15, 30 and 60. Or: 25 and 50. (Outputs must share an integer multiple.)
        /// - Output audio codec: Specify Advanced Audio Coding (AAC). - Output sample rate: Choose
        /// 48kHz.
        /// </summary>
        public CmafSegmentLengthControl SegmentLengthControl { get; set; }

        /// <summary>
        /// Checks to see if the SegmentLengthControl property is set.
        /// </summary>
        internal bool IsSetSegmentLengthControl() => this.SegmentLengthControl != null;

        /// <summary>
        /// Gets and sets the property StreamInfResolution. Include or exclude RESOLUTION attribute
        /// for video in EXT-X-STREAM-INF tag of variant manifest.
        /// </summary>
        public CmafStreamInfResolution StreamInfResolution { get; set; }

        /// <summary>
        /// Checks to see if the StreamInfResolution property is set.
        /// </summary>
        internal bool IsSetStreamInfResolution() => this.StreamInfResolution != null;

        /// <summary>
        /// Gets and sets the property TargetDurationCompatibilityMode. When set to LEGACY, the
        /// segment target duration is always rounded up to the nearest integer value above its
        /// current value in seconds. When set to SPEC\\_COMPLIANT, the segment target duration
        /// is rounded up to the nearest integer value if fraction seconds are greater than or
        /// equal to 0.5 (>= 0.5) and rounded down if less than 0.5 (&lt; 0.5). You may need to
        /// use LEGACY if your client needs to ensure that the target duration is always longer
        /// than the actual duration of the segment. Some older players may experience interrupted
        /// playback when the actual duration of a track in a segment is longer than the target
        /// duration.
        /// </summary>
        public CmafTargetDurationCompatibilityMode TargetDurationCompatibilityMode { get; set; }

        /// <summary>
        /// Checks to see if the TargetDurationCompatibilityMode property is set.
        /// </summary>
        internal bool IsSetTargetDurationCompatibilityMode() => this.TargetDurationCompatibilityMode != null;

        /// <summary>
        /// Gets and sets the property VideoCompositionOffsets. Specify the video sample composition
        /// time offset mode in the output fMP4 TRUN box. For wider player compatibility, set
        /// Video composition offsets to Unsigned or leave blank. The earliest presentation time
        /// may be greater than zero, and sample composition time offsets will increment using
        /// unsigned integers. For strict fMP4 video and audio timing, set Video composition offsets
        /// to Signed. The earliest presentation time will be equal to zero, and sample composition
        /// time offsets will increment using signed integers.
        /// </summary>
        public CmafVideoCompositionOffsets VideoCompositionOffsets { get; set; }

        /// <summary>
        /// Checks to see if the VideoCompositionOffsets property is set.
        /// </summary>
        internal bool IsSetVideoCompositionOffsets() => this.VideoCompositionOffsets != null;

        /// <summary>
        /// Gets and sets the property WriteDashManifest. When set to ENABLED, a DASH MPD manifest
        /// will be generated for this output.
        /// </summary>
        public CmafWriteDASHManifest WriteDashManifest { get; set; }

        /// <summary>
        /// Checks to see if the WriteDashManifest property is set.
        /// </summary>
        internal bool IsSetWriteDashManifest() => this.WriteDashManifest != null;

        /// <summary>
        /// Gets and sets the property WriteHlsManifest. When set to ENABLED, an Apple HLS manifest
        /// will be generated for this output.
        /// </summary>
        public CmafWriteHLSManifest WriteHlsManifest { get; set; }

        /// <summary>
        /// Checks to see if the WriteHlsManifest property is set.
        /// </summary>
        internal bool IsSetWriteHlsManifest() => this.WriteHlsManifest != null;

        /// <summary>
        /// Gets and sets the property WriteSegmentTimelineInRepresentation. When you enable Precise
        /// segment duration in DASH manifests, your DASH manifest shows precise segment durations.
        /// The segment duration information appears inside the SegmentTimeline element, inside
        /// SegmentTemplate at the Representation level. When this feature isn't enabled, the
        /// segment durations in your DASH manifest are approximate. The segment duration information
        /// appears in the duration attribute of the SegmentTemplate element.
        /// </summary>
        public CmafWriteSegmentTimelineInRepresentation WriteSegmentTimelineInRepresentation { get; set; }

        /// <summary>
        /// Checks to see if the WriteSegmentTimelineInRepresentation property is set.
        /// </summary>
        internal bool IsSetWriteSegmentTimelineInRepresentation() => this.WriteSegmentTimelineInRepresentation != null;
    }
}
