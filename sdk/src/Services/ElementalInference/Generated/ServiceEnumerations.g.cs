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

namespace Amazon.ElementalInference
{
    /// <summary>
    /// Constants used for properties of type BedrockApi.
    /// </summary>
    public class BedrockApi : ConstantClass
    {
        /// <summary>
        /// Constant INVOKE_MODEL for BedrockApi
        /// </summary>
        public static readonly BedrockApi INVOKE_MODEL = new BedrockApi("INVOKE_MODEL");

        /// <summary>
        /// Constructs a custom BedrockApi for a value not among the defined constants.
        /// </summary>
        public BedrockApi(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static BedrockApi FindValue(string value)
        {
            return FindValue<BedrockApi>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator BedrockApi(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ContextType.
    /// </summary>
    public class ContextType : ConstantClass
    {
        /// <summary>
        /// Constant CLIP_METADATA for ContextType
        /// </summary>
        public static readonly ContextType CLIP_METADATA = new ContextType("CLIP_METADATA");

        /// <summary>
        /// Constant CONTEXTUAL_METADATA for ContextType
        /// </summary>
        public static readonly ContextType CONTEXTUAL_METADATA = new ContextType("CONTEXTUAL_METADATA");

        /// <summary>
        /// Constant FRAMES for ContextType
        /// </summary>
        public static readonly ContextType FRAMES = new ContextType("FRAMES");

        /// <summary>
        /// Constant SUBTITLES for ContextType
        /// </summary>
        public static readonly ContextType SUBTITLES = new ContextType("SUBTITLES");

        /// <summary>
        /// Constructs a custom ContextType for a value not among the defined constants.
        /// </summary>
        public ContextType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ContextType FindValue(string value)
        {
            return FindValue<ContextType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ContextType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DataSourceSport.
    /// </summary>
    public class DataSourceSport : ConstantClass
    {
        /// <summary>
        /// Constant AmericanFootball for DataSourceSport
        /// </summary>
        public static readonly DataSourceSport AmericanFootball = new DataSourceSport("american-football");

        /// <summary>
        /// Constant Basketball for DataSourceSport
        /// </summary>
        public static readonly DataSourceSport Basketball = new DataSourceSport("basketball");

        /// <summary>
        /// Constant IceHockey for DataSourceSport
        /// </summary>
        public static readonly DataSourceSport IceHockey = new DataSourceSport("ice-hockey");

        /// <summary>
        /// Constant Soccer for DataSourceSport
        /// </summary>
        public static readonly DataSourceSport Soccer = new DataSourceSport("soccer");

        /// <summary>
        /// Constructs a custom DataSourceSport for a value not among the defined constants.
        /// </summary>
        public DataSourceSport(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DataSourceSport FindValue(string value)
        {
            return FindValue<DataSourceSport>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DataSourceSport(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DictionaryLanguage.
    /// </summary>
    public class DictionaryLanguage : ConstantClass
    {
        /// <summary>
        /// Constant Ara for DictionaryLanguage
        /// </summary>
        public static readonly DictionaryLanguage Ara = new DictionaryLanguage("ara");

        /// <summary>
        /// Constant Deu for DictionaryLanguage
        /// </summary>
        public static readonly DictionaryLanguage Deu = new DictionaryLanguage("deu");

        /// <summary>
        /// Constant Eng for DictionaryLanguage
        /// </summary>
        public static readonly DictionaryLanguage Eng = new DictionaryLanguage("eng");

        /// <summary>
        /// Constant Fra for DictionaryLanguage
        /// </summary>
        public static readonly DictionaryLanguage Fra = new DictionaryLanguage("fra");

        /// <summary>
        /// Constant Ita for DictionaryLanguage
        /// </summary>
        public static readonly DictionaryLanguage Ita = new DictionaryLanguage("ita");

        /// <summary>
        /// Constant Por for DictionaryLanguage
        /// </summary>
        public static readonly DictionaryLanguage Por = new DictionaryLanguage("por");

        /// <summary>
        /// Constant Spa for DictionaryLanguage
        /// </summary>
        public static readonly DictionaryLanguage Spa = new DictionaryLanguage("spa");

        /// <summary>
        /// Constructs a custom DictionaryLanguage for a value not among the defined constants.
        /// </summary>
        public DictionaryLanguage(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DictionaryLanguage FindValue(string value)
        {
            return FindValue<DictionaryLanguage>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DictionaryLanguage(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DictionaryStatus.
    /// </summary>
    public class DictionaryStatus : ConstantClass
    {
        /// <summary>
        /// Constant AVAILABLE for DictionaryStatus
        /// </summary>
        public static readonly DictionaryStatus AVAILABLE = new DictionaryStatus("AVAILABLE");

        /// <summary>
        /// Constant CREATING for DictionaryStatus
        /// </summary>
        public static readonly DictionaryStatus CREATING = new DictionaryStatus("CREATING");

        /// <summary>
        /// Constant DELETED for DictionaryStatus
        /// </summary>
        public static readonly DictionaryStatus DELETED = new DictionaryStatus("DELETED");

        /// <summary>
        /// Constant DELETING for DictionaryStatus
        /// </summary>
        public static readonly DictionaryStatus DELETING = new DictionaryStatus("DELETING");

        /// <summary>
        /// Constant REFERENCED for DictionaryStatus
        /// </summary>
        public static readonly DictionaryStatus REFERENCED = new DictionaryStatus("REFERENCED");

        /// <summary>
        /// Constructs a custom DictionaryStatus for a value not among the defined constants.
        /// </summary>
        public DictionaryStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DictionaryStatus FindValue(string value)
        {
            return FindValue<DictionaryStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DictionaryStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type EventBridgeDeliveryMode.
    /// </summary>
    public class EventBridgeDeliveryMode : ConstantClass
    {
        /// <summary>
        /// Constant DISABLED for EventBridgeDeliveryMode
        /// </summary>
        public static readonly EventBridgeDeliveryMode DISABLED = new EventBridgeDeliveryMode("DISABLED");

        /// <summary>
        /// Constant ENABLED for EventBridgeDeliveryMode
        /// </summary>
        public static readonly EventBridgeDeliveryMode ENABLED = new EventBridgeDeliveryMode("ENABLED");

        /// <summary>
        /// Constructs a custom EventBridgeDeliveryMode for a value not among the defined constants.
        /// </summary>
        public EventBridgeDeliveryMode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static EventBridgeDeliveryMode FindValue(string value)
        {
            return FindValue<EventBridgeDeliveryMode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator EventBridgeDeliveryMode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ExtendedAnalysisMode.
    /// </summary>
    public class ExtendedAnalysisMode : ConstantClass
    {
        /// <summary>
        /// Constant DISABLED for ExtendedAnalysisMode
        /// </summary>
        public static readonly ExtendedAnalysisMode DISABLED = new ExtendedAnalysisMode("DISABLED");

        /// <summary>
        /// Constant ENABLED for ExtendedAnalysisMode
        /// </summary>
        public static readonly ExtendedAnalysisMode ENABLED = new ExtendedAnalysisMode("ENABLED");

        /// <summary>
        /// Constructs a custom ExtendedAnalysisMode for a value not among the defined constants.
        /// </summary>
        public ExtendedAnalysisMode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ExtendedAnalysisMode FindValue(string value)
        {
            return FindValue<ExtendedAnalysisMode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ExtendedAnalysisMode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type FeedStatus.
    /// </summary>
    public class FeedStatus : ConstantClass
    {
        /// <summary>
        /// Constant ACTIVE for FeedStatus
        /// </summary>
        public static readonly FeedStatus ACTIVE = new FeedStatus("ACTIVE");

        /// <summary>
        /// Constant ARCHIVED for FeedStatus
        /// </summary>
        public static readonly FeedStatus ARCHIVED = new FeedStatus("ARCHIVED");

        /// <summary>
        /// Constant AVAILABLE for FeedStatus
        /// </summary>
        public static readonly FeedStatus AVAILABLE = new FeedStatus("AVAILABLE");

        /// <summary>
        /// Constant CREATING for FeedStatus
        /// </summary>
        public static readonly FeedStatus CREATING = new FeedStatus("CREATING");

        /// <summary>
        /// Constant DELETED for FeedStatus
        /// </summary>
        public static readonly FeedStatus DELETED = new FeedStatus("DELETED");

        /// <summary>
        /// Constant DELETING for FeedStatus
        /// </summary>
        public static readonly FeedStatus DELETING = new FeedStatus("DELETING");

        /// <summary>
        /// Constant UPDATING for FeedStatus
        /// </summary>
        public static readonly FeedStatus UPDATING = new FeedStatus("UPDATING");

        /// <summary>
        /// Constructs a custom FeedStatus for a value not among the defined constants.
        /// </summary>
        public FeedStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static FeedStatus FindValue(string value)
        {
            return FindValue<FeedStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator FeedStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type FilterName.
    /// </summary>
    public class FilterName : ConstantClass
    {
        /// <summary>
        /// Constant COMPETITOR for FilterName
        /// </summary>
        public static readonly FilterName COMPETITOR = new FilterName("COMPETITOR");

        /// <summary>
        /// Constructs a custom FilterName for a value not among the defined constants.
        /// </summary>
        public FilterName(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static FilterName FindValue(string value)
        {
            return FindValue<FilterName>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator FilterName(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type FrameSamplingMode.
    /// </summary>
    public class FrameSamplingMode : ConstantClass
    {
        /// <summary>
        /// Constant FIRST for FrameSamplingMode
        /// </summary>
        public static readonly FrameSamplingMode FIRST = new FrameSamplingMode("FIRST");

        /// <summary>
        /// Constant LAST for FrameSamplingMode
        /// </summary>
        public static readonly FrameSamplingMode LAST = new FrameSamplingMode("LAST");

        /// <summary>
        /// Constant UNIFORM for FrameSamplingMode
        /// </summary>
        public static readonly FrameSamplingMode UNIFORM = new FrameSamplingMode("UNIFORM");

        /// <summary>
        /// Constructs a custom FrameSamplingMode for a value not among the defined constants.
        /// </summary>
        public FrameSamplingMode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static FrameSamplingMode FindValue(string value)
        {
            return FindValue<FrameSamplingMode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator FrameSamplingMode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type FunctionStatus.
    /// </summary>
    public class FunctionStatus : ConstantClass
    {
        /// <summary>
        /// Constant AVAILABLE for FunctionStatus
        /// </summary>
        public static readonly FunctionStatus AVAILABLE = new FunctionStatus("AVAILABLE");

        /// <summary>
        /// Constant CREATING for FunctionStatus
        /// </summary>
        public static readonly FunctionStatus CREATING = new FunctionStatus("CREATING");

        /// <summary>
        /// Constant DELETED for FunctionStatus
        /// </summary>
        public static readonly FunctionStatus DELETED = new FunctionStatus("DELETED");

        /// <summary>
        /// Constant DELETING for FunctionStatus
        /// </summary>
        public static readonly FunctionStatus DELETING = new FunctionStatus("DELETING");

        /// <summary>
        /// Constant REFERENCED for FunctionStatus
        /// </summary>
        public static readonly FunctionStatus REFERENCED = new FunctionStatus("REFERENCED");

        /// <summary>
        /// Constructs a custom FunctionStatus for a value not among the defined constants.
        /// </summary>
        public FunctionStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static FunctionStatus FindValue(string value)
        {
            return FindValue<FunctionStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator FunctionStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type OutputStatus.
    /// </summary>
    public class OutputStatus : ConstantClass
    {
        /// <summary>
        /// Constant DISABLED for OutputStatus
        /// </summary>
        public static readonly OutputStatus DISABLED = new OutputStatus("DISABLED");

        /// <summary>
        /// Constant ENABLED for OutputStatus
        /// </summary>
        public static readonly OutputStatus ENABLED = new OutputStatus("ENABLED");

        /// <summary>
        /// Constructs a custom OutputStatus for a value not among the defined constants.
        /// </summary>
        public OutputStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static OutputStatus FindValue(string value)
        {
            return FindValue<OutputStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator OutputStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ProfanityFilterMode.
    /// </summary>
    public class ProfanityFilterMode : ConstantClass
    {
        /// <summary>
        /// Constant CENSOR for ProfanityFilterMode
        /// </summary>
        public static readonly ProfanityFilterMode CENSOR = new ProfanityFilterMode("CENSOR");

        /// <summary>
        /// Constant DISABLED for ProfanityFilterMode
        /// </summary>
        public static readonly ProfanityFilterMode DISABLED = new ProfanityFilterMode("DISABLED");

        /// <summary>
        /// Constant DROP for ProfanityFilterMode
        /// </summary>
        public static readonly ProfanityFilterMode DROP = new ProfanityFilterMode("DROP");

        /// <summary>
        /// Constructs a custom ProfanityFilterMode for a value not among the defined constants.
        /// </summary>
        public ProfanityFilterMode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ProfanityFilterMode FindValue(string value)
        {
            return FindValue<ProfanityFilterMode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ProfanityFilterMode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ScheduleActionErrorCode.
    /// </summary>
    public class ScheduleActionErrorCode : ConstantClass
    {
        /// <summary>
        /// Constant INTERNAL_ERROR for ScheduleActionErrorCode
        /// </summary>
        public static readonly ScheduleActionErrorCode INTERNAL_ERROR = new ScheduleActionErrorCode("INTERNAL_ERROR");

        /// <summary>
        /// Constant INVALID_ACTION_TARGET for ScheduleActionErrorCode
        /// </summary>
        public static readonly ScheduleActionErrorCode INVALID_ACTION_TARGET = new ScheduleActionErrorCode("INVALID_ACTION_TARGET");

        /// <summary>
        /// Constructs a custom ScheduleActionErrorCode for a value not among the defined constants.
        /// </summary>
        public ScheduleActionErrorCode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ScheduleActionErrorCode FindValue(string value)
        {
            return FindValue<ScheduleActionErrorCode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ScheduleActionErrorCode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ScheduleActionStatus.
    /// </summary>
    public class ScheduleActionStatus : ConstantClass
    {
        /// <summary>
        /// Constant COMPLETED for ScheduleActionStatus
        /// </summary>
        public static readonly ScheduleActionStatus COMPLETED = new ScheduleActionStatus("COMPLETED");

        /// <summary>
        /// Constant FAILED for ScheduleActionStatus
        /// </summary>
        public static readonly ScheduleActionStatus FAILED = new ScheduleActionStatus("FAILED");

        /// <summary>
        /// Constant PENDING for ScheduleActionStatus
        /// </summary>
        public static readonly ScheduleActionStatus PENDING = new ScheduleActionStatus("PENDING");

        /// <summary>
        /// Constructs a custom ScheduleActionStatus for a value not among the defined constants.
        /// </summary>
        public ScheduleActionStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ScheduleActionStatus FindValue(string value)
        {
            return FindValue<ScheduleActionStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ScheduleActionStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SummaryGenerationMode.
    /// </summary>
    public class SummaryGenerationMode : ConstantClass
    {
        /// <summary>
        /// Constant DISABLED for SummaryGenerationMode
        /// </summary>
        public static readonly SummaryGenerationMode DISABLED = new SummaryGenerationMode("DISABLED");

        /// <summary>
        /// Constant ENABLED for SummaryGenerationMode
        /// </summary>
        public static readonly SummaryGenerationMode ENABLED = new SummaryGenerationMode("ENABLED");

        /// <summary>
        /// Constructs a custom SummaryGenerationMode for a value not among the defined constants.
        /// </summary>
        public SummaryGenerationMode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SummaryGenerationMode FindValue(string value)
        {
            return FindValue<SummaryGenerationMode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SummaryGenerationMode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type TranscriptionLanguage.
    /// </summary>
    public class TranscriptionLanguage : ConstantClass
    {
        /// <summary>
        /// Constant Ara for TranscriptionLanguage
        /// </summary>
        public static readonly TranscriptionLanguage Ara = new TranscriptionLanguage("ara");

        /// <summary>
        /// Constant Deu for TranscriptionLanguage
        /// </summary>
        public static readonly TranscriptionLanguage Deu = new TranscriptionLanguage("deu");

        /// <summary>
        /// Constant Eng for TranscriptionLanguage
        /// </summary>
        public static readonly TranscriptionLanguage Eng = new TranscriptionLanguage("eng");

        /// <summary>
        /// Constant EngAu for TranscriptionLanguage
        /// </summary>
        public static readonly TranscriptionLanguage EngAu = new TranscriptionLanguage("eng-au");

        /// <summary>
        /// Constant EngGb for TranscriptionLanguage
        /// </summary>
        public static readonly TranscriptionLanguage EngGb = new TranscriptionLanguage("eng-gb");

        /// <summary>
        /// Constant EngUs for TranscriptionLanguage
        /// </summary>
        public static readonly TranscriptionLanguage EngUs = new TranscriptionLanguage("eng-us");

        /// <summary>
        /// Constant Fra for TranscriptionLanguage
        /// </summary>
        public static readonly TranscriptionLanguage Fra = new TranscriptionLanguage("fra");

        /// <summary>
        /// Constant Ita for TranscriptionLanguage
        /// </summary>
        public static readonly TranscriptionLanguage Ita = new TranscriptionLanguage("ita");

        /// <summary>
        /// Constant Por for TranscriptionLanguage
        /// </summary>
        public static readonly TranscriptionLanguage Por = new TranscriptionLanguage("por");

        /// <summary>
        /// Constant Spa for TranscriptionLanguage
        /// </summary>
        public static readonly TranscriptionLanguage Spa = new TranscriptionLanguage("spa");

        /// <summary>
        /// Constructs a custom TranscriptionLanguage for a value not among the defined constants.
        /// </summary>
        public TranscriptionLanguage(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TranscriptionLanguage FindValue(string value)
        {
            return FindValue<TranscriptionLanguage>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TranscriptionLanguage(string value)
        {
            return FindValue(value);
        }
    }
}
