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

namespace Amazon.ConnectContactLens
{
    /// <summary>
    /// Constants used for properties of type AutomatedInteractionSummaryFailureCode.
    /// </summary>
    public class AutomatedInteractionSummaryFailureCode : ConstantClass
    {
        /// <summary>
        /// Constant CRIS_ONLY_FEATURE for AutomatedInteractionSummaryFailureCode
        /// </summary>
        public static readonly AutomatedInteractionSummaryFailureCode CRIS_ONLY_FEATURE = new AutomatedInteractionSummaryFailureCode("CRIS_ONLY_FEATURE");

        /// <summary>
        /// Constant FAILED_SAFETY_GUIDELINES for AutomatedInteractionSummaryFailureCode
        /// </summary>
        public static readonly AutomatedInteractionSummaryFailureCode FAILED_SAFETY_GUIDELINES = new AutomatedInteractionSummaryFailureCode("FAILED_SAFETY_GUIDELINES");

        /// <summary>
        /// Constant INSUFFICIENT_CONVERSATION_CONTENT for AutomatedInteractionSummaryFailureCode
        /// </summary>
        public static readonly AutomatedInteractionSummaryFailureCode INSUFFICIENT_CONVERSATION_CONTENT = new AutomatedInteractionSummaryFailureCode("INSUFFICIENT_CONVERSATION_CONTENT");

        /// <summary>
        /// Constant INTERNAL_ERROR for AutomatedInteractionSummaryFailureCode
        /// </summary>
        public static readonly AutomatedInteractionSummaryFailureCode INTERNAL_ERROR = new AutomatedInteractionSummaryFailureCode("INTERNAL_ERROR");

        /// <summary>
        /// Constant INVALID_ANALYSIS_CONFIGURATION for AutomatedInteractionSummaryFailureCode
        /// </summary>
        public static readonly AutomatedInteractionSummaryFailureCode INVALID_ANALYSIS_CONFIGURATION = new AutomatedInteractionSummaryFailureCode("INVALID_ANALYSIS_CONFIGURATION");

        /// <summary>
        /// Constant QUOTA_EXCEEDED for AutomatedInteractionSummaryFailureCode
        /// </summary>
        public static readonly AutomatedInteractionSummaryFailureCode QUOTA_EXCEEDED = new AutomatedInteractionSummaryFailureCode("QUOTA_EXCEEDED");

        /// <summary>
        /// Constructs a custom AutomatedInteractionSummaryFailureCode for a value not among the defined constants.
        /// </summary>
        public AutomatedInteractionSummaryFailureCode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AutomatedInteractionSummaryFailureCode FindValue(string value)
        {
            return FindValue<AutomatedInteractionSummaryFailureCode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AutomatedInteractionSummaryFailureCode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AutomatedInteractionSummaryStatus.
    /// </summary>
    public class AutomatedInteractionSummaryStatus : ConstantClass
    {
        /// <summary>
        /// Constant COMPLETED for AutomatedInteractionSummaryStatus
        /// </summary>
        public static readonly AutomatedInteractionSummaryStatus COMPLETED = new AutomatedInteractionSummaryStatus("COMPLETED");

        /// <summary>
        /// Constant FAILED for AutomatedInteractionSummaryStatus
        /// </summary>
        public static readonly AutomatedInteractionSummaryStatus FAILED = new AutomatedInteractionSummaryStatus("FAILED");

        /// <summary>
        /// Constructs a custom AutomatedInteractionSummaryStatus for a value not among the defined constants.
        /// </summary>
        public AutomatedInteractionSummaryStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AutomatedInteractionSummaryStatus FindValue(string value)
        {
            return FindValue<AutomatedInteractionSummaryStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AutomatedInteractionSummaryStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ExtractedInformationFailureCode.
    /// </summary>
    public class ExtractedInformationFailureCode : ConstantClass
    {
        /// <summary>
        /// Constant FAILED_SAFETY_GUIDELINES for ExtractedInformationFailureCode
        /// </summary>
        public static readonly ExtractedInformationFailureCode FAILED_SAFETY_GUIDELINES = new ExtractedInformationFailureCode("FAILED_SAFETY_GUIDELINES");

        /// <summary>
        /// Constant INSUFFICIENT_CONVERSATION_CONTENT for ExtractedInformationFailureCode
        /// </summary>
        public static readonly ExtractedInformationFailureCode INSUFFICIENT_CONVERSATION_CONTENT = new ExtractedInformationFailureCode("INSUFFICIENT_CONVERSATION_CONTENT");

        /// <summary>
        /// Constant INTERNAL_ERROR for ExtractedInformationFailureCode
        /// </summary>
        public static readonly ExtractedInformationFailureCode INTERNAL_ERROR = new ExtractedInformationFailureCode("INTERNAL_ERROR");

        /// <summary>
        /// Constant MAX_PACKAGE_FEATURE_ONLY for ExtractedInformationFailureCode
        /// </summary>
        public static readonly ExtractedInformationFailureCode MAX_PACKAGE_FEATURE_ONLY = new ExtractedInformationFailureCode("MAX_PACKAGE_FEATURE_ONLY");

        /// <summary>
        /// Constant QUOTA_EXCEEDED for ExtractedInformationFailureCode
        /// </summary>
        public static readonly ExtractedInformationFailureCode QUOTA_EXCEEDED = new ExtractedInformationFailureCode("QUOTA_EXCEEDED");

        /// <summary>
        /// Constructs a custom ExtractedInformationFailureCode for a value not among the defined constants.
        /// </summary>
        public ExtractedInformationFailureCode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ExtractedInformationFailureCode FindValue(string value)
        {
            return FindValue<ExtractedInformationFailureCode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ExtractedInformationFailureCode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type InputType.
    /// </summary>
    public class InputType : ConstantClass
    {
        /// <summary>
        /// Constant DTMF for InputType
        /// </summary>
        public static readonly InputType DTMF = new InputType("DTMF");

        /// <summary>
        /// Constant VOICE for InputType
        /// </summary>
        public static readonly InputType VOICE = new InputType("VOICE");

        /// <summary>
        /// Constructs a custom InputType for a value not among the defined constants.
        /// </summary>
        public InputType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static InputType FindValue(string value)
        {
            return FindValue<InputType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator InputType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type InteractionStage.
    /// </summary>
    public class InteractionStage : ConstantClass
    {
        /// <summary>
        /// Constant AFTER_CONTACT_WORK for InteractionStage
        /// </summary>
        public static readonly InteractionStage AFTER_CONTACT_WORK = new InteractionStage("AFTER_CONTACT_WORK");

        /// <summary>
        /// Constant AGENT_INTERACTION for InteractionStage
        /// </summary>
        public static readonly InteractionStage AGENT_INTERACTION = new InteractionStage("AGENT_INTERACTION");

        /// <summary>
        /// Constant AUTOMATED_INTERACTION for InteractionStage
        /// </summary>
        public static readonly InteractionStage AUTOMATED_INTERACTION = new InteractionStage("AUTOMATED_INTERACTION");

        /// <summary>
        /// Constructs a custom InteractionStage for a value not among the defined constants.
        /// </summary>
        public InteractionStage(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static InteractionStage FindValue(string value)
        {
            return FindValue<InteractionStage>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator InteractionStage(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PostContactSummaryFailureCode.
    /// </summary>
    public class PostContactSummaryFailureCode : ConstantClass
    {
        /// <summary>
        /// Constant CRIS_ONLY_FEATURE for PostContactSummaryFailureCode
        /// </summary>
        public static readonly PostContactSummaryFailureCode CRIS_ONLY_FEATURE = new PostContactSummaryFailureCode("CRIS_ONLY_FEATURE");

        /// <summary>
        /// Constant FAILED_SAFETY_GUIDELINES for PostContactSummaryFailureCode
        /// </summary>
        public static readonly PostContactSummaryFailureCode FAILED_SAFETY_GUIDELINES = new PostContactSummaryFailureCode("FAILED_SAFETY_GUIDELINES");

        /// <summary>
        /// Constant INSUFFICIENT_CONVERSATION_CONTENT for PostContactSummaryFailureCode
        /// </summary>
        public static readonly PostContactSummaryFailureCode INSUFFICIENT_CONVERSATION_CONTENT = new PostContactSummaryFailureCode("INSUFFICIENT_CONVERSATION_CONTENT");

        /// <summary>
        /// Constant INTERNAL_ERROR for PostContactSummaryFailureCode
        /// </summary>
        public static readonly PostContactSummaryFailureCode INTERNAL_ERROR = new PostContactSummaryFailureCode("INTERNAL_ERROR");

        /// <summary>
        /// Constant INVALID_ANALYSIS_CONFIGURATION for PostContactSummaryFailureCode
        /// </summary>
        public static readonly PostContactSummaryFailureCode INVALID_ANALYSIS_CONFIGURATION = new PostContactSummaryFailureCode("INVALID_ANALYSIS_CONFIGURATION");

        /// <summary>
        /// Constant QUOTA_EXCEEDED for PostContactSummaryFailureCode
        /// </summary>
        public static readonly PostContactSummaryFailureCode QUOTA_EXCEEDED = new PostContactSummaryFailureCode("QUOTA_EXCEEDED");

        /// <summary>
        /// Constructs a custom PostContactSummaryFailureCode for a value not among the defined constants.
        /// </summary>
        public PostContactSummaryFailureCode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PostContactSummaryFailureCode FindValue(string value)
        {
            return FindValue<PostContactSummaryFailureCode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PostContactSummaryFailureCode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PostContactSummaryStatus.
    /// </summary>
    public class PostContactSummaryStatus : ConstantClass
    {
        /// <summary>
        /// Constant COMPLETED for PostContactSummaryStatus
        /// </summary>
        public static readonly PostContactSummaryStatus COMPLETED = new PostContactSummaryStatus("COMPLETED");

        /// <summary>
        /// Constant FAILED for PostContactSummaryStatus
        /// </summary>
        public static readonly PostContactSummaryStatus FAILED = new PostContactSummaryStatus("FAILED");

        /// <summary>
        /// Constructs a custom PostContactSummaryStatus for a value not among the defined constants.
        /// </summary>
        public PostContactSummaryStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PostContactSummaryStatus FindValue(string value)
        {
            return FindValue<PostContactSummaryStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PostContactSummaryStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SentimentValue.
    /// </summary>
    public class SentimentValue : ConstantClass
    {
        /// <summary>
        /// Constant NEGATIVE for SentimentValue
        /// </summary>
        public static readonly SentimentValue NEGATIVE = new SentimentValue("NEGATIVE");

        /// <summary>
        /// Constant NEUTRAL for SentimentValue
        /// </summary>
        public static readonly SentimentValue NEUTRAL = new SentimentValue("NEUTRAL");

        /// <summary>
        /// Constant POSITIVE for SentimentValue
        /// </summary>
        public static readonly SentimentValue POSITIVE = new SentimentValue("POSITIVE");

        /// <summary>
        /// Constructs a custom SentimentValue for a value not among the defined constants.
        /// </summary>
        public SentimentValue(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SentimentValue FindValue(string value)
        {
            return FindValue<SentimentValue>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SentimentValue(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type TagComparisonType.
    /// </summary>
    public class TagComparisonType : ConstantClass
    {
        /// <summary>
        /// Constant EQUALS for TagComparisonType
        /// </summary>
        public static readonly TagComparisonType EQUALS = new TagComparisonType("EQUALS");

        /// <summary>
        /// Constant NOT_EQUALS for TagComparisonType
        /// </summary>
        public static readonly TagComparisonType NOT_EQUALS = new TagComparisonType("NOT_EQUALS");

        /// <summary>
        /// Constructs a custom TagComparisonType for a value not among the defined constants.
        /// </summary>
        public TagComparisonType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TagComparisonType FindValue(string value)
        {
            return FindValue<TagComparisonType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TagComparisonType(string value)
        {
            return FindValue(value);
        }
    }
}
