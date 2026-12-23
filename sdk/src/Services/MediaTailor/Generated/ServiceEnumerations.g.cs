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
using Amazon.Runtime;

namespace Amazon.MediaTailor
{
    /// <summary>
    /// Constants used for properties of type AccessType.
    /// </summary>
    public class AccessType : ConstantClass
    {
        /// <summary>
        /// Constant AUTODETECT_SIGV4 for AccessType
        /// </summary>
        public static readonly AccessType AUTODETECT_SIGV4 = new AccessType("AUTODETECT_SIGV4");

        /// <summary>
        /// Constant S3_SIGV4 for AccessType
        /// </summary>
        public static readonly AccessType S3_SIGV4 = new AccessType("S3_SIGV4");

        /// <summary>
        /// Constant SECRETS_MANAGER_ACCESS_TOKEN for AccessType
        /// </summary>
        public static readonly AccessType SECRETS_MANAGER_ACCESS_TOKEN = new AccessType("SECRETS_MANAGER_ACCESS_TOKEN");

        /// <summary>
        /// Constructs a custom AccessType for a value not among the defined constants.
        /// </summary>
        public AccessType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AccessType FindValue(string value)
        {
            return FindValue<AccessType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AccessType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AdMarkupType.
    /// </summary>
    public class AdMarkupType : ConstantClass
    {
        /// <summary>
        /// Constant DATERANGE for AdMarkupType
        /// </summary>
        public static readonly AdMarkupType DATERANGE = new AdMarkupType("DATERANGE");

        /// <summary>
        /// Constant SCTE35_ENHANCED for AdMarkupType
        /// </summary>
        public static readonly AdMarkupType SCTE35_ENHANCED = new AdMarkupType("SCTE35_ENHANCED");

        /// <summary>
        /// Constructs a custom AdMarkupType for a value not among the defined constants.
        /// </summary>
        public AdMarkupType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AdMarkupType FindValue(string value)
        {
            return FindValue<AdMarkupType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AdMarkupType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AdSequencingMode.
    /// </summary>
    public class AdSequencingMode : ConstantClass
    {
        /// <summary>
        /// Constant FOLLOW_AD_SEQUENCE for AdSequencingMode
        /// </summary>
        public static readonly AdSequencingMode FOLLOW_AD_SEQUENCE = new AdSequencingMode("FOLLOW_AD_SEQUENCE");

        /// <summary>
        /// Constant FOLLOW_AD_SEQUENCE_ONLY_LIVE for AdSequencingMode
        /// </summary>
        public static readonly AdSequencingMode FOLLOW_AD_SEQUENCE_ONLY_LIVE = new AdSequencingMode("FOLLOW_AD_SEQUENCE_ONLY_LIVE");

        /// <summary>
        /// Constant FOLLOW_AD_SEQUENCE_ONLY_VOD for AdSequencingMode
        /// </summary>
        public static readonly AdSequencingMode FOLLOW_AD_SEQUENCE_ONLY_VOD = new AdSequencingMode("FOLLOW_AD_SEQUENCE_ONLY_VOD");

        /// <summary>
        /// Constant IGNORE_AD_SEQUENCE for AdSequencingMode
        /// </summary>
        public static readonly AdSequencingMode IGNORE_AD_SEQUENCE = new AdSequencingMode("IGNORE_AD_SEQUENCE");

        /// <summary>
        /// Constructs a custom AdSequencingMode for a value not among the defined constants.
        /// </summary>
        public AdSequencingMode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AdSequencingMode FindValue(string value)
        {
            return FindValue<AdSequencingMode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AdSequencingMode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AdsInteractionExcludeEventType.
    /// </summary>
    public class AdsInteractionExcludeEventType : ConstantClass
    {
        /// <summary>
        /// Constant AD_MARKER_FOUND for AdsInteractionExcludeEventType
        /// </summary>
        public static readonly AdsInteractionExcludeEventType AD_MARKER_FOUND = new AdsInteractionExcludeEventType("AD_MARKER_FOUND");

        /// <summary>
        /// Constant BEACON_FIRED for AdsInteractionExcludeEventType
        /// </summary>
        public static readonly AdsInteractionExcludeEventType BEACON_FIRED = new AdsInteractionExcludeEventType("BEACON_FIRED");

        /// <summary>
        /// Constant BEACON_RECEIVED for AdsInteractionExcludeEventType
        /// </summary>
        public static readonly AdsInteractionExcludeEventType BEACON_RECEIVED = new AdsInteractionExcludeEventType("BEACON_RECEIVED");

        /// <summary>
        /// Constant EMPTY_VAST_RESPONSE for AdsInteractionExcludeEventType
        /// </summary>
        public static readonly AdsInteractionExcludeEventType EMPTY_VAST_RESPONSE = new AdsInteractionExcludeEventType("EMPTY_VAST_RESPONSE");

        /// <summary>
        /// Constant EMPTY_VMAP_RESPONSE for AdsInteractionExcludeEventType
        /// </summary>
        public static readonly AdsInteractionExcludeEventType EMPTY_VMAP_RESPONSE = new AdsInteractionExcludeEventType("EMPTY_VMAP_RESPONSE");

        /// <summary>
        /// Constant ERROR_ADS_INVALID_RESPONSE for AdsInteractionExcludeEventType
        /// </summary>
        public static readonly AdsInteractionExcludeEventType ERROR_ADS_INVALID_RESPONSE = new AdsInteractionExcludeEventType("ERROR_ADS_INVALID_RESPONSE");

        /// <summary>
        /// Constant ERROR_ADS_IO for AdsInteractionExcludeEventType
        /// </summary>
        public static readonly AdsInteractionExcludeEventType ERROR_ADS_IO = new AdsInteractionExcludeEventType("ERROR_ADS_IO");

        /// <summary>
        /// Constant ERROR_ADS_RESPONSE_PARSE for AdsInteractionExcludeEventType
        /// </summary>
        public static readonly AdsInteractionExcludeEventType ERROR_ADS_RESPONSE_PARSE = new AdsInteractionExcludeEventType("ERROR_ADS_RESPONSE_PARSE");

        /// <summary>
        /// Constant ERROR_ADS_RESPONSE_UNKNOWN_ROOT_ELEMENT for AdsInteractionExcludeEventType
        /// </summary>
        public static readonly AdsInteractionExcludeEventType ERROR_ADS_RESPONSE_UNKNOWN_ROOT_ELEMENT = new AdsInteractionExcludeEventType("ERROR_ADS_RESPONSE_UNKNOWN_ROOT_ELEMENT");

        /// <summary>
        /// Constant ERROR_ADS_TIMEOUT for AdsInteractionExcludeEventType
        /// </summary>
        public static readonly AdsInteractionExcludeEventType ERROR_ADS_TIMEOUT = new AdsInteractionExcludeEventType("ERROR_ADS_TIMEOUT");

        /// <summary>
        /// Constant ERROR_DISALLOWED_HOST for AdsInteractionExcludeEventType
        /// </summary>
        public static readonly AdsInteractionExcludeEventType ERROR_DISALLOWED_HOST = new AdsInteractionExcludeEventType("ERROR_DISALLOWED_HOST");

        /// <summary>
        /// Constant ERROR_FIRING_BEACON_FAILED for AdsInteractionExcludeEventType
        /// </summary>
        public static readonly AdsInteractionExcludeEventType ERROR_FIRING_BEACON_FAILED = new AdsInteractionExcludeEventType("ERROR_FIRING_BEACON_FAILED");

        /// <summary>
        /// Constant ERROR_PERSONALIZATION_DISABLED for AdsInteractionExcludeEventType
        /// </summary>
        public static readonly AdsInteractionExcludeEventType ERROR_PERSONALIZATION_DISABLED = new AdsInteractionExcludeEventType("ERROR_PERSONALIZATION_DISABLED");

        /// <summary>
        /// Constant ERROR_UNKNOWN for AdsInteractionExcludeEventType
        /// </summary>
        public static readonly AdsInteractionExcludeEventType ERROR_UNKNOWN = new AdsInteractionExcludeEventType("ERROR_UNKNOWN");

        /// <summary>
        /// Constant ERROR_UNKNOWN_HOST for AdsInteractionExcludeEventType
        /// </summary>
        public static readonly AdsInteractionExcludeEventType ERROR_UNKNOWN_HOST = new AdsInteractionExcludeEventType("ERROR_UNKNOWN_HOST");

        /// <summary>
        /// Constant ERROR_VAST_INVALID_MEDIA_FILE for AdsInteractionExcludeEventType
        /// </summary>
        public static readonly AdsInteractionExcludeEventType ERROR_VAST_INVALID_MEDIA_FILE = new AdsInteractionExcludeEventType("ERROR_VAST_INVALID_MEDIA_FILE");

        /// <summary>
        /// Constant ERROR_VAST_INVALID_VAST_AD_TAG_URI for AdsInteractionExcludeEventType
        /// </summary>
        public static readonly AdsInteractionExcludeEventType ERROR_VAST_INVALID_VAST_AD_TAG_URI = new AdsInteractionExcludeEventType("ERROR_VAST_INVALID_VAST_AD_TAG_URI");

        /// <summary>
        /// Constant ERROR_VAST_MISSING_CREATIVES for AdsInteractionExcludeEventType
        /// </summary>
        public static readonly AdsInteractionExcludeEventType ERROR_VAST_MISSING_CREATIVES = new AdsInteractionExcludeEventType("ERROR_VAST_MISSING_CREATIVES");

        /// <summary>
        /// Constant ERROR_VAST_MISSING_IMPRESSION for AdsInteractionExcludeEventType
        /// </summary>
        public static readonly AdsInteractionExcludeEventType ERROR_VAST_MISSING_IMPRESSION = new AdsInteractionExcludeEventType("ERROR_VAST_MISSING_IMPRESSION");

        /// <summary>
        /// Constant ERROR_VAST_MISSING_MEDIAFILES for AdsInteractionExcludeEventType
        /// </summary>
        public static readonly AdsInteractionExcludeEventType ERROR_VAST_MISSING_MEDIAFILES = new AdsInteractionExcludeEventType("ERROR_VAST_MISSING_MEDIAFILES");

        /// <summary>
        /// Constant ERROR_VAST_MISSING_OVERLAYS for AdsInteractionExcludeEventType
        /// </summary>
        public static readonly AdsInteractionExcludeEventType ERROR_VAST_MISSING_OVERLAYS = new AdsInteractionExcludeEventType("ERROR_VAST_MISSING_OVERLAYS");

        /// <summary>
        /// Constant ERROR_VAST_MULTIPLE_LINEAR for AdsInteractionExcludeEventType
        /// </summary>
        public static readonly AdsInteractionExcludeEventType ERROR_VAST_MULTIPLE_LINEAR = new AdsInteractionExcludeEventType("ERROR_VAST_MULTIPLE_LINEAR");

        /// <summary>
        /// Constant ERROR_VAST_MULTIPLE_TRACKING_EVENTS for AdsInteractionExcludeEventType
        /// </summary>
        public static readonly AdsInteractionExcludeEventType ERROR_VAST_MULTIPLE_TRACKING_EVENTS = new AdsInteractionExcludeEventType("ERROR_VAST_MULTIPLE_TRACKING_EVENTS");

        /// <summary>
        /// Constant ERROR_VAST_REDIRECT_EMPTY_RESPONSE for AdsInteractionExcludeEventType
        /// </summary>
        public static readonly AdsInteractionExcludeEventType ERROR_VAST_REDIRECT_EMPTY_RESPONSE = new AdsInteractionExcludeEventType("ERROR_VAST_REDIRECT_EMPTY_RESPONSE");

        /// <summary>
        /// Constant ERROR_VAST_REDIRECT_FAILED for AdsInteractionExcludeEventType
        /// </summary>
        public static readonly AdsInteractionExcludeEventType ERROR_VAST_REDIRECT_FAILED = new AdsInteractionExcludeEventType("ERROR_VAST_REDIRECT_FAILED");

        /// <summary>
        /// Constant ERROR_VAST_REDIRECT_MULTIPLE_VAST for AdsInteractionExcludeEventType
        /// </summary>
        public static readonly AdsInteractionExcludeEventType ERROR_VAST_REDIRECT_MULTIPLE_VAST = new AdsInteractionExcludeEventType("ERROR_VAST_REDIRECT_MULTIPLE_VAST");

        /// <summary>
        /// Constant FILLED_AVAIL for AdsInteractionExcludeEventType
        /// </summary>
        public static readonly AdsInteractionExcludeEventType FILLED_AVAIL = new AdsInteractionExcludeEventType("FILLED_AVAIL");

        /// <summary>
        /// Constant FILLED_OVERLAY_AVAIL for AdsInteractionExcludeEventType
        /// </summary>
        public static readonly AdsInteractionExcludeEventType FILLED_OVERLAY_AVAIL = new AdsInteractionExcludeEventType("FILLED_OVERLAY_AVAIL");

        /// <summary>
        /// Constant INTERSTITIAL_VOD_FAILURE for AdsInteractionExcludeEventType
        /// </summary>
        public static readonly AdsInteractionExcludeEventType INTERSTITIAL_VOD_FAILURE = new AdsInteractionExcludeEventType("INTERSTITIAL_VOD_FAILURE");

        /// <summary>
        /// Constant INTERSTITIAL_VOD_SUCCESS for AdsInteractionExcludeEventType
        /// </summary>
        public static readonly AdsInteractionExcludeEventType INTERSTITIAL_VOD_SUCCESS = new AdsInteractionExcludeEventType("INTERSTITIAL_VOD_SUCCESS");

        /// <summary>
        /// Constant MAKING_ADS_REQUEST for AdsInteractionExcludeEventType
        /// </summary>
        public static readonly AdsInteractionExcludeEventType MAKING_ADS_REQUEST = new AdsInteractionExcludeEventType("MAKING_ADS_REQUEST");

        /// <summary>
        /// Constant MODIFIED_TARGET_URL for AdsInteractionExcludeEventType
        /// </summary>
        public static readonly AdsInteractionExcludeEventType MODIFIED_TARGET_URL = new AdsInteractionExcludeEventType("MODIFIED_TARGET_URL");

        /// <summary>
        /// Constant NON_AD_MARKER_FOUND for AdsInteractionExcludeEventType
        /// </summary>
        public static readonly AdsInteractionExcludeEventType NON_AD_MARKER_FOUND = new AdsInteractionExcludeEventType("NON_AD_MARKER_FOUND");

        /// <summary>
        /// Constant POST_ADS_RESPONSE_FUNCTION_ERROR for AdsInteractionExcludeEventType
        /// </summary>
        public static readonly AdsInteractionExcludeEventType POST_ADS_RESPONSE_FUNCTION_ERROR = new AdsInteractionExcludeEventType("POST_ADS_RESPONSE_FUNCTION_ERROR");

        /// <summary>
        /// Constant POST_ADS_RESPONSE_HOOK_ERROR for AdsInteractionExcludeEventType
        /// </summary>
        public static readonly AdsInteractionExcludeEventType POST_ADS_RESPONSE_HOOK_ERROR = new AdsInteractionExcludeEventType("POST_ADS_RESPONSE_HOOK_ERROR");

        /// <summary>
        /// Constant PRE_ADS_REQUEST_FUNCTION_ERROR for AdsInteractionExcludeEventType
        /// </summary>
        public static readonly AdsInteractionExcludeEventType PRE_ADS_REQUEST_FUNCTION_ERROR = new AdsInteractionExcludeEventType("PRE_ADS_REQUEST_FUNCTION_ERROR");

        /// <summary>
        /// Constant PRE_ADS_REQUEST_HOOK_ERROR for AdsInteractionExcludeEventType
        /// </summary>
        public static readonly AdsInteractionExcludeEventType PRE_ADS_REQUEST_HOOK_ERROR = new AdsInteractionExcludeEventType("PRE_ADS_REQUEST_HOOK_ERROR");

        /// <summary>
        /// Constant PRE_MANIFEST_INSERTION_FUNCTION_ERROR for AdsInteractionExcludeEventType
        /// </summary>
        public static readonly AdsInteractionExcludeEventType PRE_MANIFEST_INSERTION_FUNCTION_ERROR = new AdsInteractionExcludeEventType("PRE_MANIFEST_INSERTION_FUNCTION_ERROR");

        /// <summary>
        /// Constant PRE_MANIFEST_INSERTION_HOOK_ERROR for AdsInteractionExcludeEventType
        /// </summary>
        public static readonly AdsInteractionExcludeEventType PRE_MANIFEST_INSERTION_HOOK_ERROR = new AdsInteractionExcludeEventType("PRE_MANIFEST_INSERTION_HOOK_ERROR");

        /// <summary>
        /// Constant REDIRECTED_VAST_RESPONSE for AdsInteractionExcludeEventType
        /// </summary>
        public static readonly AdsInteractionExcludeEventType REDIRECTED_VAST_RESPONSE = new AdsInteractionExcludeEventType("REDIRECTED_VAST_RESPONSE");

        /// <summary>
        /// Constant VAST_REDIRECT for AdsInteractionExcludeEventType
        /// </summary>
        public static readonly AdsInteractionExcludeEventType VAST_REDIRECT = new AdsInteractionExcludeEventType("VAST_REDIRECT");

        /// <summary>
        /// Constant VAST_RESPONSE for AdsInteractionExcludeEventType
        /// </summary>
        public static readonly AdsInteractionExcludeEventType VAST_RESPONSE = new AdsInteractionExcludeEventType("VAST_RESPONSE");

        /// <summary>
        /// Constant VOD_TIME_BASED_AVAIL_PLAN_SUCCESS for AdsInteractionExcludeEventType
        /// </summary>
        public static readonly AdsInteractionExcludeEventType VOD_TIME_BASED_AVAIL_PLAN_SUCCESS = new AdsInteractionExcludeEventType("VOD_TIME_BASED_AVAIL_PLAN_SUCCESS");

        /// <summary>
        /// Constant VOD_TIME_BASED_AVAIL_PLAN_VAST_RESPONSE_FOR_OFFSET for AdsInteractionExcludeEventType
        /// </summary>
        public static readonly AdsInteractionExcludeEventType VOD_TIME_BASED_AVAIL_PLAN_VAST_RESPONSE_FOR_OFFSET = new AdsInteractionExcludeEventType("VOD_TIME_BASED_AVAIL_PLAN_VAST_RESPONSE_FOR_OFFSET");

        /// <summary>
        /// Constant VOD_TIME_BASED_AVAIL_PLAN_WARNING_NO_ADVERTISEMENTS for AdsInteractionExcludeEventType
        /// </summary>
        public static readonly AdsInteractionExcludeEventType VOD_TIME_BASED_AVAIL_PLAN_WARNING_NO_ADVERTISEMENTS = new AdsInteractionExcludeEventType("VOD_TIME_BASED_AVAIL_PLAN_WARNING_NO_ADVERTISEMENTS");

        /// <summary>
        /// Constant WARNING_NO_ADVERTISEMENTS for AdsInteractionExcludeEventType
        /// </summary>
        public static readonly AdsInteractionExcludeEventType WARNING_NO_ADVERTISEMENTS = new AdsInteractionExcludeEventType("WARNING_NO_ADVERTISEMENTS");

        /// <summary>
        /// Constant WARNING_URL_VARIABLE_SUBSTITUTION_FAILED for AdsInteractionExcludeEventType
        /// </summary>
        public static readonly AdsInteractionExcludeEventType WARNING_URL_VARIABLE_SUBSTITUTION_FAILED = new AdsInteractionExcludeEventType("WARNING_URL_VARIABLE_SUBSTITUTION_FAILED");

        /// <summary>
        /// Constant WARNING_VPAID_AD_DROPPED for AdsInteractionExcludeEventType
        /// </summary>
        public static readonly AdsInteractionExcludeEventType WARNING_VPAID_AD_DROPPED = new AdsInteractionExcludeEventType("WARNING_VPAID_AD_DROPPED");

        /// <summary>
        /// Constructs a custom AdsInteractionExcludeEventType for a value not among the defined constants.
        /// </summary>
        public AdsInteractionExcludeEventType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AdsInteractionExcludeEventType FindValue(string value)
        {
            return FindValue<AdsInteractionExcludeEventType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AdsInteractionExcludeEventType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AdsInteractionPublishOptInEventType.
    /// </summary>
    public class AdsInteractionPublishOptInEventType : ConstantClass
    {
        /// <summary>
        /// Constant POST_ADS_RESPONSE_FUNCTION_COMPLETED for AdsInteractionPublishOptInEventType
        /// </summary>
        public static readonly AdsInteractionPublishOptInEventType POST_ADS_RESPONSE_FUNCTION_COMPLETED = new AdsInteractionPublishOptInEventType("POST_ADS_RESPONSE_FUNCTION_COMPLETED");

        /// <summary>
        /// Constant POST_ADS_RESPONSE_HOOK_SUMMARY for AdsInteractionPublishOptInEventType
        /// </summary>
        public static readonly AdsInteractionPublishOptInEventType POST_ADS_RESPONSE_HOOK_SUMMARY = new AdsInteractionPublishOptInEventType("POST_ADS_RESPONSE_HOOK_SUMMARY");

        /// <summary>
        /// Constant PRE_ADS_REQUEST_FUNCTION_COMPLETED for AdsInteractionPublishOptInEventType
        /// </summary>
        public static readonly AdsInteractionPublishOptInEventType PRE_ADS_REQUEST_FUNCTION_COMPLETED = new AdsInteractionPublishOptInEventType("PRE_ADS_REQUEST_FUNCTION_COMPLETED");

        /// <summary>
        /// Constant PRE_ADS_REQUEST_HOOK_SUMMARY for AdsInteractionPublishOptInEventType
        /// </summary>
        public static readonly AdsInteractionPublishOptInEventType PRE_ADS_REQUEST_HOOK_SUMMARY = new AdsInteractionPublishOptInEventType("PRE_ADS_REQUEST_HOOK_SUMMARY");

        /// <summary>
        /// Constant PRE_MANIFEST_INSERTION_FUNCTION_COMPLETED for AdsInteractionPublishOptInEventType
        /// </summary>
        public static readonly AdsInteractionPublishOptInEventType PRE_MANIFEST_INSERTION_FUNCTION_COMPLETED = new AdsInteractionPublishOptInEventType("PRE_MANIFEST_INSERTION_FUNCTION_COMPLETED");

        /// <summary>
        /// Constant PRE_MANIFEST_INSERTION_HOOK_SUMMARY for AdsInteractionPublishOptInEventType
        /// </summary>
        public static readonly AdsInteractionPublishOptInEventType PRE_MANIFEST_INSERTION_HOOK_SUMMARY = new AdsInteractionPublishOptInEventType("PRE_MANIFEST_INSERTION_HOOK_SUMMARY");

        /// <summary>
        /// Constant RAW_ADS_REQUEST for AdsInteractionPublishOptInEventType
        /// </summary>
        public static readonly AdsInteractionPublishOptInEventType RAW_ADS_REQUEST = new AdsInteractionPublishOptInEventType("RAW_ADS_REQUEST");

        /// <summary>
        /// Constant RAW_ADS_RESPONSE for AdsInteractionPublishOptInEventType
        /// </summary>
        public static readonly AdsInteractionPublishOptInEventType RAW_ADS_RESPONSE = new AdsInteractionPublishOptInEventType("RAW_ADS_RESPONSE");

        /// <summary>
        /// Constant RAW_BID_REQUEST for AdsInteractionPublishOptInEventType
        /// </summary>
        public static readonly AdsInteractionPublishOptInEventType RAW_BID_REQUEST = new AdsInteractionPublishOptInEventType("RAW_BID_REQUEST");

        /// <summary>
        /// Constant RAW_BID_RESPONSE for AdsInteractionPublishOptInEventType
        /// </summary>
        public static readonly AdsInteractionPublishOptInEventType RAW_BID_RESPONSE = new AdsInteractionPublishOptInEventType("RAW_BID_RESPONSE");

        /// <summary>
        /// Constructs a custom AdsInteractionPublishOptInEventType for a value not among the defined constants.
        /// </summary>
        public AdsInteractionPublishOptInEventType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AdsInteractionPublishOptInEventType FindValue(string value)
        {
            return FindValue<AdsInteractionPublishOptInEventType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AdsInteractionPublishOptInEventType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AlertCategory.
    /// </summary>
    public class AlertCategory : ConstantClass
    {
        /// <summary>
        /// Constant INFO for AlertCategory
        /// </summary>
        public static readonly AlertCategory INFO = new AlertCategory("INFO");

        /// <summary>
        /// Constant PLAYBACK_WARNING for AlertCategory
        /// </summary>
        public static readonly AlertCategory PLAYBACK_WARNING = new AlertCategory("PLAYBACK_WARNING");

        /// <summary>
        /// Constant SCHEDULING_ERROR for AlertCategory
        /// </summary>
        public static readonly AlertCategory SCHEDULING_ERROR = new AlertCategory("SCHEDULING_ERROR");

        /// <summary>
        /// Constructs a custom AlertCategory for a value not among the defined constants.
        /// </summary>
        public AlertCategory(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AlertCategory FindValue(string value)
        {
            return FindValue<AlertCategory>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AlertCategory(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ApsRegion.
    /// </summary>
    public class ApsRegion : ConstantClass
    {
        /// <summary>
        /// Constant AMERICAS for ApsRegion
        /// </summary>
        public static readonly ApsRegion AMERICAS = new ApsRegion("AMERICAS");

        /// <summary>
        /// Constant ASIA_PACIFIC for ApsRegion
        /// </summary>
        public static readonly ApsRegion ASIA_PACIFIC = new ApsRegion("ASIA_PACIFIC");

        /// <summary>
        /// Constant EUROPE for ApsRegion
        /// </summary>
        public static readonly ApsRegion EUROPE = new ApsRegion("EUROPE");

        /// <summary>
        /// Constructs a custom ApsRegion for a value not among the defined constants.
        /// </summary>
        public ApsRegion(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ApsRegion FindValue(string value)
        {
            return FindValue<ApsRegion>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ApsRegion(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type BeaconEventType.
    /// </summary>
    public class BeaconEventType : ConstantClass
    {
        /// <summary>
        /// Constant MUTE for BeaconEventType
        /// </summary>
        public static readonly BeaconEventType MUTE = new BeaconEventType("MUTE");

        /// <summary>
        /// Constant PAUSE for BeaconEventType
        /// </summary>
        public static readonly BeaconEventType PAUSE = new BeaconEventType("PAUSE");

        /// <summary>
        /// Constant SKIP for BeaconEventType
        /// </summary>
        public static readonly BeaconEventType SKIP = new BeaconEventType("SKIP");

        /// <summary>
        /// Constant UNMUTE for BeaconEventType
        /// </summary>
        public static readonly BeaconEventType UNMUTE = new BeaconEventType("UNMUTE");

        /// <summary>
        /// Constructs a custom BeaconEventType for a value not among the defined constants.
        /// </summary>
        public BeaconEventType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static BeaconEventType FindValue(string value)
        {
            return FindValue<BeaconEventType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator BeaconEventType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ChannelState.
    /// </summary>
    public class ChannelState : ConstantClass
    {
        /// <summary>
        /// Constant RUNNING for ChannelState
        /// </summary>
        public static readonly ChannelState RUNNING = new ChannelState("RUNNING");

        /// <summary>
        /// Constant STOPPED for ChannelState
        /// </summary>
        public static readonly ChannelState STOPPED = new ChannelState("STOPPED");

        /// <summary>
        /// Constructs a custom ChannelState for a value not among the defined constants.
        /// </summary>
        public ChannelState(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ChannelState FindValue(string value)
        {
            return FindValue<ChannelState>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ChannelState(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ClientSideBeaconingMode.
    /// </summary>
    public class ClientSideBeaconingMode : ConstantClass
    {
        /// <summary>
        /// Constant DISABLED for ClientSideBeaconingMode
        /// </summary>
        public static readonly ClientSideBeaconingMode DISABLED = new ClientSideBeaconingMode("DISABLED");

        /// <summary>
        /// Constant INSIGHTS for ClientSideBeaconingMode
        /// </summary>
        public static readonly ClientSideBeaconingMode INSIGHTS = new ClientSideBeaconingMode("INSIGHTS");

        /// <summary>
        /// Constructs a custom ClientSideBeaconingMode for a value not among the defined constants.
        /// </summary>
        public ClientSideBeaconingMode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ClientSideBeaconingMode FindValue(string value)
        {
            return FindValue<ClientSideBeaconingMode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ClientSideBeaconingMode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type CompressionMethod.
    /// </summary>
    public class CompressionMethod : ConstantClass
    {
        /// <summary>
        /// Constant GZIP for CompressionMethod
        /// </summary>
        public static readonly CompressionMethod GZIP = new CompressionMethod("GZIP");

        /// <summary>
        /// Constant NONE for CompressionMethod
        /// </summary>
        public static readonly CompressionMethod NONE = new CompressionMethod("NONE");

        /// <summary>
        /// Constructs a custom CompressionMethod for a value not among the defined constants.
        /// </summary>
        public CompressionMethod(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static CompressionMethod FindValue(string value)
        {
            return FindValue<CompressionMethod>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator CompressionMethod(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DashNodeFilter.
    /// </summary>
    public class DashNodeFilter : ConstantClass
    {
        /// <summary>
        /// Constant EVENT_SCTE_35_BINARY for DashNodeFilter
        /// </summary>
        public static readonly DashNodeFilter EVENT_SCTE_35_BINARY = new DashNodeFilter("EVENT_SCTE_35_BINARY");

        /// <summary>
        /// Constant EVENT_SCTE_35_SPLICE_INFO for DashNodeFilter
        /// </summary>
        public static readonly DashNodeFilter EVENT_SCTE_35_SPLICE_INFO = new DashNodeFilter("EVENT_SCTE_35_SPLICE_INFO");

        /// <summary>
        /// Constructs a custom DashNodeFilter for a value not among the defined constants.
        /// </summary>
        public DashNodeFilter(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DashNodeFilter FindValue(string value)
        {
            return FindValue<DashNodeFilter>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DashNodeFilter(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type EventName.
    /// </summary>
    public class EventName : ConstantClass
    {
        /// <summary>
        /// Constant POST_ADS_RESPONSE for EventName
        /// </summary>
        public static readonly EventName POST_ADS_RESPONSE = new EventName("POST_ADS_RESPONSE");

        /// <summary>
        /// Constant POST_ORIGIN_RESPONSE for EventName
        /// </summary>
        public static readonly EventName POST_ORIGIN_RESPONSE = new EventName("POST_ORIGIN_RESPONSE");

        /// <summary>
        /// Constant PRE_ADS_REQUEST for EventName
        /// </summary>
        public static readonly EventName PRE_ADS_REQUEST = new EventName("PRE_ADS_REQUEST");

        /// <summary>
        /// Constant PRE_MANIFEST_INSERTION for EventName
        /// </summary>
        public static readonly EventName PRE_MANIFEST_INSERTION = new EventName("PRE_MANIFEST_INSERTION");

        /// <summary>
        /// Constant PRE_SESSION_INITIALIZATION for EventName
        /// </summary>
        public static readonly EventName PRE_SESSION_INITIALIZATION = new EventName("PRE_SESSION_INITIALIZATION");

        /// <summary>
        /// Constructs a custom EventName for a value not among the defined constants.
        /// </summary>
        public EventName(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static EventName FindValue(string value)
        {
            return FindValue<EventName>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator EventName(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type FillPolicy.
    /// </summary>
    public class FillPolicy : ConstantClass
    {
        /// <summary>
        /// Constant FULL_AVAIL_ONLY for FillPolicy
        /// </summary>
        public static readonly FillPolicy FULL_AVAIL_ONLY = new FillPolicy("FULL_AVAIL_ONLY");

        /// <summary>
        /// Constant PARTIAL_AVAIL for FillPolicy
        /// </summary>
        public static readonly FillPolicy PARTIAL_AVAIL = new FillPolicy("PARTIAL_AVAIL");

        /// <summary>
        /// Constructs a custom FillPolicy for a value not among the defined constants.
        /// </summary>
        public FillPolicy(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static FillPolicy FindValue(string value)
        {
            return FindValue<FillPolicy>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator FillPolicy(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type FunctionType.
    /// </summary>
    public class FunctionType : ConstantClass
    {
        /// <summary>
        /// Constant AWS_SERVICE_REQUEST for FunctionType
        /// </summary>
        public static readonly FunctionType AWS_SERVICE_REQUEST = new FunctionType("AWS_SERVICE_REQUEST");

        /// <summary>
        /// Constant CONCURRENT_EXECUTOR for FunctionType
        /// </summary>
        public static readonly FunctionType CONCURRENT_EXECUTOR = new FunctionType("CONCURRENT_EXECUTOR");

        /// <summary>
        /// Constant CUSTOM_OUTPUT for FunctionType
        /// </summary>
        public static readonly FunctionType CUSTOM_OUTPUT = new FunctionType("CUSTOM_OUTPUT");

        /// <summary>
        /// Constant DASH_NODE_PROCESSOR for FunctionType
        /// </summary>
        public static readonly FunctionType DASH_NODE_PROCESSOR = new FunctionType("DASH_NODE_PROCESSOR");

        /// <summary>
        /// Constant HLS_TAG_PROCESSOR for FunctionType
        /// </summary>
        public static readonly FunctionType HLS_TAG_PROCESSOR = new FunctionType("HLS_TAG_PROCESSOR");

        /// <summary>
        /// Constant HTTP_REQUEST for FunctionType
        /// </summary>
        public static readonly FunctionType HTTP_REQUEST = new FunctionType("HTTP_REQUEST");

        /// <summary>
        /// Constant SEQUENTIAL_EXECUTOR for FunctionType
        /// </summary>
        public static readonly FunctionType SEQUENTIAL_EXECUTOR = new FunctionType("SEQUENTIAL_EXECUTOR");

        /// <summary>
        /// Constant VAST_REQUEST for FunctionType
        /// </summary>
        public static readonly FunctionType VAST_REQUEST = new FunctionType("VAST_REQUEST");

        /// <summary>
        /// Constructs a custom FunctionType for a value not among the defined constants.
        /// </summary>
        public FunctionType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static FunctionType FindValue(string value)
        {
            return FindValue<FunctionType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator FunctionType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type HlsTagName.
    /// </summary>
    public class HlsTagName : ConstantClass
    {
        /// <summary>
        /// Constant EXTXDATERANGE for HlsTagName
        /// </summary>
        public static readonly HlsTagName EXTXDATERANGE = new HlsTagName("EXT-X-DATERANGE");

        /// <summary>
        /// Constructs a custom HlsTagName for a value not among the defined constants.
        /// </summary>
        public HlsTagName(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static HlsTagName FindValue(string value)
        {
            return FindValue<HlsTagName>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator HlsTagName(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type InsertionMode.
    /// </summary>
    public class InsertionMode : ConstantClass
    {
        /// <summary>
        /// Constant PLAYER_SELECT for InsertionMode
        /// </summary>
        public static readonly InsertionMode PLAYER_SELECT = new InsertionMode("PLAYER_SELECT");

        /// <summary>
        /// Constant STITCHED_ONLY for InsertionMode
        /// </summary>
        public static readonly InsertionMode STITCHED_ONLY = new InsertionMode("STITCHED_ONLY");

        /// <summary>
        /// Constructs a custom InsertionMode for a value not among the defined constants.
        /// </summary>
        public InsertionMode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static InsertionMode FindValue(string value)
        {
            return FindValue<InsertionMode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator InsertionMode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ListPrefetchScheduleType.
    /// </summary>
    public class ListPrefetchScheduleType : ConstantClass
    {
        /// <summary>
        /// Constant ALL for ListPrefetchScheduleType
        /// </summary>
        public static readonly ListPrefetchScheduleType ALL = new ListPrefetchScheduleType("ALL");

        /// <summary>
        /// Constant RECURRING for ListPrefetchScheduleType
        /// </summary>
        public static readonly ListPrefetchScheduleType RECURRING = new ListPrefetchScheduleType("RECURRING");

        /// <summary>
        /// Constant SINGLE for ListPrefetchScheduleType
        /// </summary>
        public static readonly ListPrefetchScheduleType SINGLE = new ListPrefetchScheduleType("SINGLE");

        /// <summary>
        /// Constructs a custom ListPrefetchScheduleType for a value not among the defined constants.
        /// </summary>
        public ListPrefetchScheduleType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ListPrefetchScheduleType FindValue(string value)
        {
            return FindValue<ListPrefetchScheduleType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ListPrefetchScheduleType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type LogType.
    /// </summary>
    public class LogType : ConstantClass
    {
        /// <summary>
        /// Constant AS_RUN for LogType
        /// </summary>
        public static readonly LogType AS_RUN = new LogType("AS_RUN");

        /// <summary>
        /// Constructs a custom LogType for a value not among the defined constants.
        /// </summary>
        public LogType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static LogType FindValue(string value)
        {
            return FindValue<LogType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator LogType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type LoggingStrategy.
    /// </summary>
    public class LoggingStrategy : ConstantClass
    {
        /// <summary>
        /// Constant LEGACY_CLOUDWATCH for LoggingStrategy
        /// </summary>
        public static readonly LoggingStrategy LEGACY_CLOUDWATCH = new LoggingStrategy("LEGACY_CLOUDWATCH");

        /// <summary>
        /// Constant VENDED_LOGS for LoggingStrategy
        /// </summary>
        public static readonly LoggingStrategy VENDED_LOGS = new LoggingStrategy("VENDED_LOGS");

        /// <summary>
        /// Constructs a custom LoggingStrategy for a value not among the defined constants.
        /// </summary>
        public LoggingStrategy(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static LoggingStrategy FindValue(string value)
        {
            return FindValue<LoggingStrategy>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator LoggingStrategy(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ManifestServiceExcludeEventType.
    /// </summary>
    public class ManifestServiceExcludeEventType : ConstantClass
    {
        /// <summary>
        /// Constant CONFIG_SECURITY_ERROR for ManifestServiceExcludeEventType
        /// </summary>
        public static readonly ManifestServiceExcludeEventType CONFIG_SECURITY_ERROR = new ManifestServiceExcludeEventType("CONFIG_SECURITY_ERROR");

        /// <summary>
        /// Constant CONFIG_SYNTAX_ERROR for ManifestServiceExcludeEventType
        /// </summary>
        public static readonly ManifestServiceExcludeEventType CONFIG_SYNTAX_ERROR = new ManifestServiceExcludeEventType("CONFIG_SYNTAX_ERROR");

        /// <summary>
        /// Constant CONNECTION_ERROR for ManifestServiceExcludeEventType
        /// </summary>
        public static readonly ManifestServiceExcludeEventType CONNECTION_ERROR = new ManifestServiceExcludeEventType("CONNECTION_ERROR");

        /// <summary>
        /// Constant ERROR_ADS_INTERPOLATION for ManifestServiceExcludeEventType
        /// </summary>
        public static readonly ManifestServiceExcludeEventType ERROR_ADS_INTERPOLATION = new ManifestServiceExcludeEventType("ERROR_ADS_INTERPOLATION");

        /// <summary>
        /// Constant ERROR_BUMPER_END_INTERPOLATION for ManifestServiceExcludeEventType
        /// </summary>
        public static readonly ManifestServiceExcludeEventType ERROR_BUMPER_END_INTERPOLATION = new ManifestServiceExcludeEventType("ERROR_BUMPER_END_INTERPOLATION");

        /// <summary>
        /// Constant ERROR_BUMPER_START_INTERPOLATION for ManifestServiceExcludeEventType
        /// </summary>
        public static readonly ManifestServiceExcludeEventType ERROR_BUMPER_START_INTERPOLATION = new ManifestServiceExcludeEventType("ERROR_BUMPER_START_INTERPOLATION");

        /// <summary>
        /// Constant ERROR_CDN_AD_SEGMENT_INTERPOLATION for ManifestServiceExcludeEventType
        /// </summary>
        public static readonly ManifestServiceExcludeEventType ERROR_CDN_AD_SEGMENT_INTERPOLATION = new ManifestServiceExcludeEventType("ERROR_CDN_AD_SEGMENT_INTERPOLATION");

        /// <summary>
        /// Constant ERROR_CDN_CONTENT_SEGMENT_INTERPOLATION for ManifestServiceExcludeEventType
        /// </summary>
        public static readonly ManifestServiceExcludeEventType ERROR_CDN_CONTENT_SEGMENT_INTERPOLATION = new ManifestServiceExcludeEventType("ERROR_CDN_CONTENT_SEGMENT_INTERPOLATION");

        /// <summary>
        /// Constant ERROR_LIVE_PRE_ROLL_ADS_INTERPOLATION for ManifestServiceExcludeEventType
        /// </summary>
        public static readonly ManifestServiceExcludeEventType ERROR_LIVE_PRE_ROLL_ADS_INTERPOLATION = new ManifestServiceExcludeEventType("ERROR_LIVE_PRE_ROLL_ADS_INTERPOLATION");

        /// <summary>
        /// Constant ERROR_ORIGIN_PREFIX_INTERPOLATION for ManifestServiceExcludeEventType
        /// </summary>
        public static readonly ManifestServiceExcludeEventType ERROR_ORIGIN_PREFIX_INTERPOLATION = new ManifestServiceExcludeEventType("ERROR_ORIGIN_PREFIX_INTERPOLATION");

        /// <summary>
        /// Constant ERROR_PROFILE_NAME_INTERPOLATION for ManifestServiceExcludeEventType
        /// </summary>
        public static readonly ManifestServiceExcludeEventType ERROR_PROFILE_NAME_INTERPOLATION = new ManifestServiceExcludeEventType("ERROR_PROFILE_NAME_INTERPOLATION");

        /// <summary>
        /// Constant ERROR_SLATE_AD_URL_INTERPOLATION for ManifestServiceExcludeEventType
        /// </summary>
        public static readonly ManifestServiceExcludeEventType ERROR_SLATE_AD_URL_INTERPOLATION = new ManifestServiceExcludeEventType("ERROR_SLATE_AD_URL_INTERPOLATION");

        /// <summary>
        /// Constant GENERATED_MANIFEST for ManifestServiceExcludeEventType
        /// </summary>
        public static readonly ManifestServiceExcludeEventType GENERATED_MANIFEST = new ManifestServiceExcludeEventType("GENERATED_MANIFEST");

        /// <summary>
        /// Constant HOST_DISALLOWED for ManifestServiceExcludeEventType
        /// </summary>
        public static readonly ManifestServiceExcludeEventType HOST_DISALLOWED = new ManifestServiceExcludeEventType("HOST_DISALLOWED");

        /// <summary>
        /// Constant INCOMPATIBLE_HLS_VERSION for ManifestServiceExcludeEventType
        /// </summary>
        public static readonly ManifestServiceExcludeEventType INCOMPATIBLE_HLS_VERSION = new ManifestServiceExcludeEventType("INCOMPATIBLE_HLS_VERSION");

        /// <summary>
        /// Constant INVALID_SINGLE_PERIOD_DASH_MANIFEST for ManifestServiceExcludeEventType
        /// </summary>
        public static readonly ManifestServiceExcludeEventType INVALID_SINGLE_PERIOD_DASH_MANIFEST = new ManifestServiceExcludeEventType("INVALID_SINGLE_PERIOD_DASH_MANIFEST");

        /// <summary>
        /// Constant IO_ERROR for ManifestServiceExcludeEventType
        /// </summary>
        public static readonly ManifestServiceExcludeEventType IO_ERROR = new ManifestServiceExcludeEventType("IO_ERROR");

        /// <summary>
        /// Constant LAST_PERIOD_MISSING_AUDIO for ManifestServiceExcludeEventType
        /// </summary>
        public static readonly ManifestServiceExcludeEventType LAST_PERIOD_MISSING_AUDIO = new ManifestServiceExcludeEventType("LAST_PERIOD_MISSING_AUDIO");

        /// <summary>
        /// Constant LAST_PERIOD_MISSING_AUDIO_WARNING for ManifestServiceExcludeEventType
        /// </summary>
        public static readonly ManifestServiceExcludeEventType LAST_PERIOD_MISSING_AUDIO_WARNING = new ManifestServiceExcludeEventType("LAST_PERIOD_MISSING_AUDIO_WARNING");

        /// <summary>
        /// Constant MANIFEST_ERROR for ManifestServiceExcludeEventType
        /// </summary>
        public static readonly ManifestServiceExcludeEventType MANIFEST_ERROR = new ManifestServiceExcludeEventType("MANIFEST_ERROR");

        /// <summary>
        /// Constant NO_MASTER_OR_MEDIA_PLAYLIST for ManifestServiceExcludeEventType
        /// </summary>
        public static readonly ManifestServiceExcludeEventType NO_MASTER_OR_MEDIA_PLAYLIST = new ManifestServiceExcludeEventType("NO_MASTER_OR_MEDIA_PLAYLIST");

        /// <summary>
        /// Constant NO_MASTER_PLAYLIST for ManifestServiceExcludeEventType
        /// </summary>
        public static readonly ManifestServiceExcludeEventType NO_MASTER_PLAYLIST = new ManifestServiceExcludeEventType("NO_MASTER_PLAYLIST");

        /// <summary>
        /// Constant NO_MEDIA_PLAYLIST for ManifestServiceExcludeEventType
        /// </summary>
        public static readonly ManifestServiceExcludeEventType NO_MEDIA_PLAYLIST = new ManifestServiceExcludeEventType("NO_MEDIA_PLAYLIST");

        /// <summary>
        /// Constant ORIGIN_MANIFEST for ManifestServiceExcludeEventType
        /// </summary>
        public static readonly ManifestServiceExcludeEventType ORIGIN_MANIFEST = new ManifestServiceExcludeEventType("ORIGIN_MANIFEST");

        /// <summary>
        /// Constant PARSING_ERROR for ManifestServiceExcludeEventType
        /// </summary>
        public static readonly ManifestServiceExcludeEventType PARSING_ERROR = new ManifestServiceExcludeEventType("PARSING_ERROR");

        /// <summary>
        /// Constant POST_ORIGIN_RESPONSE_FUNCTION_ERROR for ManifestServiceExcludeEventType
        /// </summary>
        public static readonly ManifestServiceExcludeEventType POST_ORIGIN_RESPONSE_FUNCTION_ERROR = new ManifestServiceExcludeEventType("POST_ORIGIN_RESPONSE_FUNCTION_ERROR");

        /// <summary>
        /// Constant POST_ORIGIN_RESPONSE_HOOK_ERROR for ManifestServiceExcludeEventType
        /// </summary>
        public static readonly ManifestServiceExcludeEventType POST_ORIGIN_RESPONSE_HOOK_ERROR = new ManifestServiceExcludeEventType("POST_ORIGIN_RESPONSE_HOOK_ERROR");

        /// <summary>
        /// Constant PRE_SESSION_INIT_FUNCTION_ERROR for ManifestServiceExcludeEventType
        /// </summary>
        public static readonly ManifestServiceExcludeEventType PRE_SESSION_INIT_FUNCTION_ERROR = new ManifestServiceExcludeEventType("PRE_SESSION_INIT_FUNCTION_ERROR");

        /// <summary>
        /// Constant PRE_SESSION_INIT_HOOK_ERROR for ManifestServiceExcludeEventType
        /// </summary>
        public static readonly ManifestServiceExcludeEventType PRE_SESSION_INIT_HOOK_ERROR = new ManifestServiceExcludeEventType("PRE_SESSION_INIT_HOOK_ERROR");

        /// <summary>
        /// Constant SCTE35_PARSING_ERROR for ManifestServiceExcludeEventType
        /// </summary>
        public static readonly ManifestServiceExcludeEventType SCTE35_PARSING_ERROR = new ManifestServiceExcludeEventType("SCTE35_PARSING_ERROR");

        /// <summary>
        /// Constant SESSION_INITIALIZED for ManifestServiceExcludeEventType
        /// </summary>
        public static readonly ManifestServiceExcludeEventType SESSION_INITIALIZED = new ManifestServiceExcludeEventType("SESSION_INITIALIZED");

        /// <summary>
        /// Constant TIMEOUT_ERROR for ManifestServiceExcludeEventType
        /// </summary>
        public static readonly ManifestServiceExcludeEventType TIMEOUT_ERROR = new ManifestServiceExcludeEventType("TIMEOUT_ERROR");

        /// <summary>
        /// Constant TRACKING_RESPONSE for ManifestServiceExcludeEventType
        /// </summary>
        public static readonly ManifestServiceExcludeEventType TRACKING_RESPONSE = new ManifestServiceExcludeEventType("TRACKING_RESPONSE");

        /// <summary>
        /// Constant UNKNOWN_ERROR for ManifestServiceExcludeEventType
        /// </summary>
        public static readonly ManifestServiceExcludeEventType UNKNOWN_ERROR = new ManifestServiceExcludeEventType("UNKNOWN_ERROR");

        /// <summary>
        /// Constant UNKNOWN_HOST for ManifestServiceExcludeEventType
        /// </summary>
        public static readonly ManifestServiceExcludeEventType UNKNOWN_HOST = new ManifestServiceExcludeEventType("UNKNOWN_HOST");

        /// <summary>
        /// Constant UNSUPPORTED_SINGLE_PERIOD_DASH_MANIFEST for ManifestServiceExcludeEventType
        /// </summary>
        public static readonly ManifestServiceExcludeEventType UNSUPPORTED_SINGLE_PERIOD_DASH_MANIFEST = new ManifestServiceExcludeEventType("UNSUPPORTED_SINGLE_PERIOD_DASH_MANIFEST");

        /// <summary>
        /// Constructs a custom ManifestServiceExcludeEventType for a value not among the defined constants.
        /// </summary>
        public ManifestServiceExcludeEventType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ManifestServiceExcludeEventType FindValue(string value)
        {
            return FindValue<ManifestServiceExcludeEventType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ManifestServiceExcludeEventType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ManifestServicePublishOptInEventType.
    /// </summary>
    public class ManifestServicePublishOptInEventType : ConstantClass
    {
        /// <summary>
        /// Constant POST_ORIGIN_RESPONSE_FUNCTION_COMPLETED for ManifestServicePublishOptInEventType
        /// </summary>
        public static readonly ManifestServicePublishOptInEventType POST_ORIGIN_RESPONSE_FUNCTION_COMPLETED = new ManifestServicePublishOptInEventType("POST_ORIGIN_RESPONSE_FUNCTION_COMPLETED");

        /// <summary>
        /// Constant POST_ORIGIN_RESPONSE_HOOK_SUMMARY for ManifestServicePublishOptInEventType
        /// </summary>
        public static readonly ManifestServicePublishOptInEventType POST_ORIGIN_RESPONSE_HOOK_SUMMARY = new ManifestServicePublishOptInEventType("POST_ORIGIN_RESPONSE_HOOK_SUMMARY");

        /// <summary>
        /// Constant PRE_SESSION_INIT_FUNCTION_COMPLETED for ManifestServicePublishOptInEventType
        /// </summary>
        public static readonly ManifestServicePublishOptInEventType PRE_SESSION_INIT_FUNCTION_COMPLETED = new ManifestServicePublishOptInEventType("PRE_SESSION_INIT_FUNCTION_COMPLETED");

        /// <summary>
        /// Constant PRE_SESSION_INIT_HOOK_SUMMARY for ManifestServicePublishOptInEventType
        /// </summary>
        public static readonly ManifestServicePublishOptInEventType PRE_SESSION_INIT_HOOK_SUMMARY = new ManifestServicePublishOptInEventType("PRE_SESSION_INIT_HOOK_SUMMARY");

        /// <summary>
        /// Constructs a custom ManifestServicePublishOptInEventType for a value not among the defined constants.
        /// </summary>
        public ManifestServicePublishOptInEventType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ManifestServicePublishOptInEventType FindValue(string value)
        {
            return FindValue<ManifestServicePublishOptInEventType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ManifestServicePublishOptInEventType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type MessageType.
    /// </summary>
    public class MessageType : ConstantClass
    {
        /// <summary>
        /// Constant SPLICE_INSERT for MessageType
        /// </summary>
        public static readonly MessageType SPLICE_INSERT = new MessageType("SPLICE_INSERT");

        /// <summary>
        /// Constant TIME_SIGNAL for MessageType
        /// </summary>
        public static readonly MessageType TIME_SIGNAL = new MessageType("TIME_SIGNAL");

        /// <summary>
        /// Constructs a custom MessageType for a value not among the defined constants.
        /// </summary>
        public MessageType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static MessageType FindValue(string value)
        {
            return FindValue<MessageType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator MessageType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type Method.
    /// </summary>
    public class Method : ConstantClass
    {
        /// <summary>
        /// Constant GET for Method
        /// </summary>
        public static readonly Method GET = new Method("GET");

        /// <summary>
        /// Constant POST for Method
        /// </summary>
        public static readonly Method POST = new Method("POST");

        /// <summary>
        /// Constructs a custom Method for a value not among the defined constants.
        /// </summary>
        public Method(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static Method FindValue(string value)
        {
            return FindValue<Method>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator Method(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type MethodType.
    /// </summary>
    public class MethodType : ConstantClass
    {
        /// <summary>
        /// Constant GET for MethodType
        /// </summary>
        public static readonly MethodType GET = new MethodType("GET");

        /// <summary>
        /// Constant POST for MethodType
        /// </summary>
        public static readonly MethodType POST = new MethodType("POST");

        /// <summary>
        /// Constructs a custom MethodType for a value not among the defined constants.
        /// </summary>
        public MethodType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static MethodType FindValue(string value)
        {
            return FindValue<MethodType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator MethodType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type Mode.
    /// </summary>
    public class Mode : ConstantClass
    {
        /// <summary>
        /// Constant AFTER_LIVE_EDGE for Mode
        /// </summary>
        public static readonly Mode AFTER_LIVE_EDGE = new Mode("AFTER_LIVE_EDGE");

        /// <summary>
        /// Constant BEHIND_LIVE_EDGE for Mode
        /// </summary>
        public static readonly Mode BEHIND_LIVE_EDGE = new Mode("BEHIND_LIVE_EDGE");

        /// <summary>
        /// Constant OFF for Mode
        /// </summary>
        public static readonly Mode OFF = new Mode("OFF");

        /// <summary>
        /// Constructs a custom Mode for a value not among the defined constants.
        /// </summary>
        public Mode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static Mode FindValue(string value)
        {
            return FindValue<Mode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator Mode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type Operator.
    /// </summary>
    public class Operator : ConstantClass
    {
        /// <summary>
        /// Constant EQUALS for Operator
        /// </summary>
        public static readonly Operator EQUALS = new Operator("EQUALS");

        /// <summary>
        /// Constructs a custom Operator for a value not among the defined constants.
        /// </summary>
        public Operator(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static Operator FindValue(string value)
        {
            return FindValue<Operator>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator Operator(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type OriginManifestType.
    /// </summary>
    public class OriginManifestType : ConstantClass
    {
        /// <summary>
        /// Constant MULTI_PERIOD for OriginManifestType
        /// </summary>
        public static readonly OriginManifestType MULTI_PERIOD = new OriginManifestType("MULTI_PERIOD");

        /// <summary>
        /// Constant SINGLE_PERIOD for OriginManifestType
        /// </summary>
        public static readonly OriginManifestType SINGLE_PERIOD = new OriginManifestType("SINGLE_PERIOD");

        /// <summary>
        /// Constructs a custom OriginManifestType for a value not among the defined constants.
        /// </summary>
        public OriginManifestType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static OriginManifestType FindValue(string value)
        {
            return FindValue<OriginManifestType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator OriginManifestType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PlaybackMode.
    /// </summary>
    public class PlaybackMode : ConstantClass
    {
        /// <summary>
        /// Constant LINEAR for PlaybackMode
        /// </summary>
        public static readonly PlaybackMode LINEAR = new PlaybackMode("LINEAR");

        /// <summary>
        /// Constant LOOP for PlaybackMode
        /// </summary>
        public static readonly PlaybackMode LOOP = new PlaybackMode("LOOP");

        /// <summary>
        /// Constructs a custom PlaybackMode for a value not among the defined constants.
        /// </summary>
        public PlaybackMode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PlaybackMode FindValue(string value)
        {
            return FindValue<PlaybackMode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PlaybackMode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PreRollAdSequencingMode.
    /// </summary>
    public class PreRollAdSequencingMode : ConstantClass
    {
        /// <summary>
        /// Constant FOLLOW_AD_SEQUENCE for PreRollAdSequencingMode
        /// </summary>
        public static readonly PreRollAdSequencingMode FOLLOW_AD_SEQUENCE = new PreRollAdSequencingMode("FOLLOW_AD_SEQUENCE");

        /// <summary>
        /// Constant IGNORE_AD_SEQUENCE for PreRollAdSequencingMode
        /// </summary>
        public static readonly PreRollAdSequencingMode IGNORE_AD_SEQUENCE = new PreRollAdSequencingMode("IGNORE_AD_SEQUENCE");

        /// <summary>
        /// Constructs a custom PreRollAdSequencingMode for a value not among the defined constants.
        /// </summary>
        public PreRollAdSequencingMode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PreRollAdSequencingMode FindValue(string value)
        {
            return FindValue<PreRollAdSequencingMode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PreRollAdSequencingMode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PrefetchScheduleType.
    /// </summary>
    public class PrefetchScheduleType : ConstantClass
    {
        /// <summary>
        /// Constant RECURRING for PrefetchScheduleType
        /// </summary>
        public static readonly PrefetchScheduleType RECURRING = new PrefetchScheduleType("RECURRING");

        /// <summary>
        /// Constant SINGLE for PrefetchScheduleType
        /// </summary>
        public static readonly PrefetchScheduleType SINGLE = new PrefetchScheduleType("SINGLE");

        /// <summary>
        /// Constructs a custom PrefetchScheduleType for a value not among the defined constants.
        /// </summary>
        public PrefetchScheduleType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PrefetchScheduleType FindValue(string value)
        {
            return FindValue<PrefetchScheduleType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PrefetchScheduleType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type RelativePosition.
    /// </summary>
    public class RelativePosition : ConstantClass
    {
        /// <summary>
        /// Constant AFTER_PROGRAM for RelativePosition
        /// </summary>
        public static readonly RelativePosition AFTER_PROGRAM = new RelativePosition("AFTER_PROGRAM");

        /// <summary>
        /// Constant BEFORE_PROGRAM for RelativePosition
        /// </summary>
        public static readonly RelativePosition BEFORE_PROGRAM = new RelativePosition("BEFORE_PROGRAM");

        /// <summary>
        /// Constructs a custom RelativePosition for a value not among the defined constants.
        /// </summary>
        public RelativePosition(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RelativePosition FindValue(string value)
        {
            return FindValue<RelativePosition>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RelativePosition(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type RuntimeType.
    /// </summary>
    public class RuntimeType : ConstantClass
    {
        /// <summary>
        /// Constant JSONATA for RuntimeType
        /// </summary>
        public static readonly RuntimeType JSONATA = new RuntimeType("JSONATA");

        /// <summary>
        /// Constructs a custom RuntimeType for a value not among the defined constants.
        /// </summary>
        public RuntimeType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RuntimeType FindValue(string value)
        {
            return FindValue<RuntimeType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RuntimeType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ScheduleEntryType.
    /// </summary>
    public class ScheduleEntryType : ConstantClass
    {
        /// <summary>
        /// Constant ALTERNATE_MEDIA for ScheduleEntryType
        /// </summary>
        public static readonly ScheduleEntryType ALTERNATE_MEDIA = new ScheduleEntryType("ALTERNATE_MEDIA");

        /// <summary>
        /// Constant FILLER_SLATE for ScheduleEntryType
        /// </summary>
        public static readonly ScheduleEntryType FILLER_SLATE = new ScheduleEntryType("FILLER_SLATE");

        /// <summary>
        /// Constant PROGRAM for ScheduleEntryType
        /// </summary>
        public static readonly ScheduleEntryType PROGRAM = new ScheduleEntryType("PROGRAM");

        /// <summary>
        /// Constructs a custom ScheduleEntryType for a value not among the defined constants.
        /// </summary>
        public ScheduleEntryType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ScheduleEntryType FindValue(string value)
        {
            return FindValue<ScheduleEntryType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ScheduleEntryType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type StreamingMediaFileConditioning.
    /// </summary>
    public class StreamingMediaFileConditioning : ConstantClass
    {
        /// <summary>
        /// Constant NONE for StreamingMediaFileConditioning
        /// </summary>
        public static readonly StreamingMediaFileConditioning NONE = new StreamingMediaFileConditioning("NONE");

        /// <summary>
        /// Constant TRANSCODE for StreamingMediaFileConditioning
        /// </summary>
        public static readonly StreamingMediaFileConditioning TRANSCODE = new StreamingMediaFileConditioning("TRANSCODE");

        /// <summary>
        /// Constructs a custom StreamingMediaFileConditioning for a value not among the defined constants.
        /// </summary>
        public StreamingMediaFileConditioning(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static StreamingMediaFileConditioning FindValue(string value)
        {
            return FindValue<StreamingMediaFileConditioning>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator StreamingMediaFileConditioning(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type Tier.
    /// </summary>
    public class Tier : ConstantClass
    {
        /// <summary>
        /// Constant BASIC for Tier
        /// </summary>
        public static readonly Tier BASIC = new Tier("BASIC");

        /// <summary>
        /// Constant STANDARD for Tier
        /// </summary>
        public static readonly Tier STANDARD = new Tier("STANDARD");

        /// <summary>
        /// Constructs a custom Tier for a value not among the defined constants.
        /// </summary>
        public Tier(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static Tier FindValue(string value)
        {
            return FindValue<Tier>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator Tier(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type TrafficShapingType.
    /// </summary>
    public class TrafficShapingType : ConstantClass
    {
        /// <summary>
        /// Constant RETRIEVAL_WINDOW for TrafficShapingType
        /// </summary>
        public static readonly TrafficShapingType RETRIEVAL_WINDOW = new TrafficShapingType("RETRIEVAL_WINDOW");

        /// <summary>
        /// Constant TPS for TrafficShapingType
        /// </summary>
        public static readonly TrafficShapingType TPS = new TrafficShapingType("TPS");

        /// <summary>
        /// Constructs a custom TrafficShapingType for a value not among the defined constants.
        /// </summary>
        public TrafficShapingType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TrafficShapingType FindValue(string value)
        {
            return FindValue<TrafficShapingType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TrafficShapingType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type Type.
    /// </summary>
    public class Type : ConstantClass
    {
        /// <summary>
        /// Constant DASH for Type
        /// </summary>
        public static readonly Type DASH = new Type("DASH");

        /// <summary>
        /// Constant HLS for Type
        /// </summary>
        public static readonly Type HLS = new Type("HLS");

        /// <summary>
        /// Constructs a custom Type for a value not among the defined constants.
        /// </summary>
        public Type(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static Type FindValue(string value)
        {
            return FindValue<Type>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator Type(string value)
        {
            return FindValue(value);
        }
    }
}
