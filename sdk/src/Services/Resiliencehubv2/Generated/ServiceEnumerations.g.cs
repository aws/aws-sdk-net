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

namespace Amazon.Resiliencehubv2
{
    /// <summary>
    /// Constants used for properties of type AccountTargeting.
    /// </summary>
    public class AccountTargeting : ConstantClass
    {
        /// <summary>
        /// Constant MULTI_ACCOUNT for AccountTargeting
        /// </summary>
        public static readonly AccountTargeting MULTI_ACCOUNT = new AccountTargeting("MULTI_ACCOUNT");

        /// <summary>
        /// Constant SINGLE_ACCOUNT for AccountTargeting
        /// </summary>
        public static readonly AccountTargeting SINGLE_ACCOUNT = new AccountTargeting("SINGLE_ACCOUNT");

        /// <summary>
        /// Constructs a custom AccountTargeting for a value not among the defined constants.
        /// </summary>
        public AccountTargeting(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AccountTargeting FindValue(string value)
        {
            return FindValue<AccountTargeting>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AccountTargeting(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AchievabilityStatus.
    /// </summary>
    public class AchievabilityStatus : ConstantClass
    {
        /// <summary>
        /// Constant ACHIEVABLE for AchievabilityStatus
        /// </summary>
        public static readonly AchievabilityStatus ACHIEVABLE = new AchievabilityStatus("ACHIEVABLE");

        /// <summary>
        /// Constant NOT_ACHIEVABLE for AchievabilityStatus
        /// </summary>
        public static readonly AchievabilityStatus NOT_ACHIEVABLE = new AchievabilityStatus("NOT_ACHIEVABLE");

        /// <summary>
        /// Constructs a custom AchievabilityStatus for a value not among the defined constants.
        /// </summary>
        public AchievabilityStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AchievabilityStatus FindValue(string value)
        {
            return FindValue<AchievabilityStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AchievabilityStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ActorType.
    /// </summary>
    public class ActorType : ConstantClass
    {
        /// <summary>
        /// Constant SYSTEM for ActorType
        /// </summary>
        public static readonly ActorType SYSTEM = new ActorType("SYSTEM");

        /// <summary>
        /// Constant USER for ActorType
        /// </summary>
        public static readonly ActorType USER = new ActorType("USER");

        /// <summary>
        /// Constructs a custom ActorType for a value not among the defined constants.
        /// </summary>
        public ActorType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ActorType FindValue(string value)
        {
            return FindValue<ActorType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ActorType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AlarmState.
    /// </summary>
    public class AlarmState : ConstantClass
    {
        /// <summary>
        /// Constant ALARM for AlarmState
        /// </summary>
        public static readonly AlarmState ALARM = new AlarmState("ALARM");

        /// <summary>
        /// Constant INSUFFICIENT_DATA for AlarmState
        /// </summary>
        public static readonly AlarmState INSUFFICIENT_DATA = new AlarmState("INSUFFICIENT_DATA");

        /// <summary>
        /// Constant OK for AlarmState
        /// </summary>
        public static readonly AlarmState OK = new AlarmState("OK");

        /// <summary>
        /// Constructs a custom AlarmState for a value not among the defined constants.
        /// </summary>
        public AlarmState(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AlarmState FindValue(string value)
        {
            return FindValue<AlarmState>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AlarmState(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AssertionSource.
    /// </summary>
    public class AssertionSource : ConstantClass
    {
        /// <summary>
        /// Constant AI_GENERATED for AssertionSource
        /// </summary>
        public static readonly AssertionSource AI_GENERATED = new AssertionSource("AI_GENERATED");

        /// <summary>
        /// Constant USER for AssertionSource
        /// </summary>
        public static readonly AssertionSource USER = new AssertionSource("USER");

        /// <summary>
        /// Constructs a custom AssertionSource for a value not among the defined constants.
        /// </summary>
        public AssertionSource(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AssertionSource FindValue(string value)
        {
            return FindValue<AssertionSource>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AssertionSource(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AssessmentErrorCode.
    /// </summary>
    public class AssessmentErrorCode : ConstantClass
    {
        /// <summary>
        /// Constant AGENT_ERROR for AssessmentErrorCode
        /// </summary>
        public static readonly AssessmentErrorCode AGENT_ERROR = new AssessmentErrorCode("AGENT_ERROR");

        /// <summary>
        /// Constant CMK_ACCESS_DENIED for AssessmentErrorCode
        /// </summary>
        public static readonly AssessmentErrorCode CMK_ACCESS_DENIED = new AssessmentErrorCode("CMK_ACCESS_DENIED");

        /// <summary>
        /// Constant DESIGN_FILE_ACCESS_DENIED for AssessmentErrorCode
        /// </summary>
        public static readonly AssessmentErrorCode DESIGN_FILE_ACCESS_DENIED = new AssessmentErrorCode("DESIGN_FILE_ACCESS_DENIED");

        /// <summary>
        /// Constant INTERNAL_ERROR for AssessmentErrorCode
        /// </summary>
        public static readonly AssessmentErrorCode INTERNAL_ERROR = new AssessmentErrorCode("INTERNAL_ERROR");

        /// <summary>
        /// Constant INVALID_PERMISSIONS for AssessmentErrorCode
        /// </summary>
        public static readonly AssessmentErrorCode INVALID_PERMISSIONS = new AssessmentErrorCode("INVALID_PERMISSIONS");

        /// <summary>
        /// Constructs a custom AssessmentErrorCode for a value not among the defined constants.
        /// </summary>
        public AssessmentErrorCode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AssessmentErrorCode FindValue(string value)
        {
            return FindValue<AssessmentErrorCode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AssessmentErrorCode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AssessmentSortField.
    /// </summary>
    public class AssessmentSortField : ConstantClass
    {
        /// <summary>
        /// Constant STARTED_AT for AssessmentSortField
        /// </summary>
        public static readonly AssessmentSortField STARTED_AT = new AssessmentSortField("STARTED_AT");

        /// <summary>
        /// Constructs a custom AssessmentSortField for a value not among the defined constants.
        /// </summary>
        public AssessmentSortField(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AssessmentSortField FindValue(string value)
        {
            return FindValue<AssessmentSortField>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AssessmentSortField(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AssessmentStatus.
    /// </summary>
    public class AssessmentStatus : ConstantClass
    {
        /// <summary>
        /// Constant FAILED for AssessmentStatus
        /// </summary>
        public static readonly AssessmentStatus FAILED = new AssessmentStatus("FAILED");

        /// <summary>
        /// Constant IN_PROGRESS for AssessmentStatus
        /// </summary>
        public static readonly AssessmentStatus IN_PROGRESS = new AssessmentStatus("IN_PROGRESS");

        /// <summary>
        /// Constant NOT_STARTED for AssessmentStatus
        /// </summary>
        public static readonly AssessmentStatus NOT_STARTED = new AssessmentStatus("NOT_STARTED");

        /// <summary>
        /// Constant PENDING for AssessmentStatus
        /// </summary>
        public static readonly AssessmentStatus PENDING = new AssessmentStatus("PENDING");

        /// <summary>
        /// Constant SUCCESS for AssessmentStatus
        /// </summary>
        public static readonly AssessmentStatus SUCCESS = new AssessmentStatus("SUCCESS");

        /// <summary>
        /// Constructs a custom AssessmentStatus for a value not among the defined constants.
        /// </summary>
        public AssessmentStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AssessmentStatus FindValue(string value)
        {
            return FindValue<AssessmentStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AssessmentStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AssessmentStep.
    /// </summary>
    public class AssessmentStep : ConstantClass
    {
        /// <summary>
        /// Constant DESIGN_ANALYSIS for AssessmentStep
        /// </summary>
        public static readonly AssessmentStep DESIGN_ANALYSIS = new AssessmentStep("DESIGN_ANALYSIS");

        /// <summary>
        /// Constant FAILURE_MODE_FINDINGS_CONSOLIDATION for AssessmentStep
        /// </summary>
        public static readonly AssessmentStep FAILURE_MODE_FINDINGS_CONSOLIDATION = new AssessmentStep("FAILURE_MODE_FINDINGS_CONSOLIDATION");

        /// <summary>
        /// Constant FAILURE_MODE_FINDINGS_ENRICHMENT for AssessmentStep
        /// </summary>
        public static readonly AssessmentStep FAILURE_MODE_FINDINGS_ENRICHMENT = new AssessmentStep("FAILURE_MODE_FINDINGS_ENRICHMENT");

        /// <summary>
        /// Constant INPUT_VALIDATION for AssessmentStep
        /// </summary>
        public static readonly AssessmentStep INPUT_VALIDATION = new AssessmentStep("INPUT_VALIDATION");

        /// <summary>
        /// Constant POLICY_VALIDATION for AssessmentStep
        /// </summary>
        public static readonly AssessmentStep POLICY_VALIDATION = new AssessmentStep("POLICY_VALIDATION");

        /// <summary>
        /// Constant RESILIENCE_ASSESSMENT for AssessmentStep
        /// </summary>
        public static readonly AssessmentStep RESILIENCE_ASSESSMENT = new AssessmentStep("RESILIENCE_ASSESSMENT");

        /// <summary>
        /// Constant SERVICE_FUNCTION_GENERATION for AssessmentStep
        /// </summary>
        public static readonly AssessmentStep SERVICE_FUNCTION_GENERATION = new AssessmentStep("SERVICE_FUNCTION_GENERATION");

        /// <summary>
        /// Constant TOPOLOGY_ENHANCEMENT for AssessmentStep
        /// </summary>
        public static readonly AssessmentStep TOPOLOGY_ENHANCEMENT = new AssessmentStep("TOPOLOGY_ENHANCEMENT");

        /// <summary>
        /// Constant TOPOLOGY_GENERATION for AssessmentStep
        /// </summary>
        public static readonly AssessmentStep TOPOLOGY_GENERATION = new AssessmentStep("TOPOLOGY_GENERATION");

        /// <summary>
        /// Constructs a custom AssessmentStep for a value not among the defined constants.
        /// </summary>
        public AssessmentStep(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AssessmentStep FindValue(string value)
        {
            return FindValue<AssessmentStep>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AssessmentStep(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type CostCurrency.
    /// </summary>
    public class CostCurrency : ConstantClass
    {
        /// <summary>
        /// Constant USD for CostCurrency
        /// </summary>
        public static readonly CostCurrency USD = new CostCurrency("USD");

        /// <summary>
        /// Constructs a custom CostCurrency for a value not among the defined constants.
        /// </summary>
        public CostCurrency(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static CostCurrency FindValue(string value)
        {
            return FindValue<CostCurrency>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator CostCurrency(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DependencyCriticality.
    /// </summary>
    public class DependencyCriticality : ConstantClass
    {
        /// <summary>
        /// Constant HARD for DependencyCriticality
        /// </summary>
        public static readonly DependencyCriticality HARD = new DependencyCriticality("HARD");

        /// <summary>
        /// Constant SOFT for DependencyCriticality
        /// </summary>
        public static readonly DependencyCriticality SOFT = new DependencyCriticality("SOFT");

        /// <summary>
        /// Constant UNKNOWN for DependencyCriticality
        /// </summary>
        public static readonly DependencyCriticality UNKNOWN = new DependencyCriticality("UNKNOWN");

        /// <summary>
        /// Constructs a custom DependencyCriticality for a value not among the defined constants.
        /// </summary>
        public DependencyCriticality(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DependencyCriticality FindValue(string value)
        {
            return FindValue<DependencyCriticality>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DependencyCriticality(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DependencyDiscoveryInput.
    /// </summary>
    public class DependencyDiscoveryInput : ConstantClass
    {
        /// <summary>
        /// Constant DISABLED for DependencyDiscoveryInput
        /// </summary>
        public static readonly DependencyDiscoveryInput DISABLED = new DependencyDiscoveryInput("DISABLED");

        /// <summary>
        /// Constant ENABLED for DependencyDiscoveryInput
        /// </summary>
        public static readonly DependencyDiscoveryInput ENABLED = new DependencyDiscoveryInput("ENABLED");

        /// <summary>
        /// Constructs a custom DependencyDiscoveryInput for a value not among the defined constants.
        /// </summary>
        public DependencyDiscoveryInput(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DependencyDiscoveryInput FindValue(string value)
        {
            return FindValue<DependencyDiscoveryInput>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DependencyDiscoveryInput(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DependencyDiscoveryStatus.
    /// </summary>
    public class DependencyDiscoveryStatus : ConstantClass
    {
        /// <summary>
        /// Constant DISABLED for DependencyDiscoveryStatus
        /// </summary>
        public static readonly DependencyDiscoveryStatus DISABLED = new DependencyDiscoveryStatus("DISABLED");

        /// <summary>
        /// Constant ENABLED for DependencyDiscoveryStatus
        /// </summary>
        public static readonly DependencyDiscoveryStatus ENABLED = new DependencyDiscoveryStatus("ENABLED");

        /// <summary>
        /// Constant INITIALIZING for DependencyDiscoveryStatus
        /// </summary>
        public static readonly DependencyDiscoveryStatus INITIALIZING = new DependencyDiscoveryStatus("INITIALIZING");

        /// <summary>
        /// Constructs a custom DependencyDiscoveryStatus for a value not among the defined constants.
        /// </summary>
        public DependencyDiscoveryStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DependencyDiscoveryStatus FindValue(string value)
        {
            return FindValue<DependencyDiscoveryStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DependencyDiscoveryStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DependencyInsightsErrorCode.
    /// </summary>
    public class DependencyInsightsErrorCode : ConstantClass
    {
        /// <summary>
        /// Constant INSUFFICIENT_DATA for DependencyInsightsErrorCode
        /// </summary>
        public static readonly DependencyInsightsErrorCode INSUFFICIENT_DATA = new DependencyInsightsErrorCode("INSUFFICIENT_DATA");

        /// <summary>
        /// Constant INTERNAL_ERROR for DependencyInsightsErrorCode
        /// </summary>
        public static readonly DependencyInsightsErrorCode INTERNAL_ERROR = new DependencyInsightsErrorCode("INTERNAL_ERROR");

        /// <summary>
        /// Constant LLM_GENERATION_FAILED for DependencyInsightsErrorCode
        /// </summary>
        public static readonly DependencyInsightsErrorCode LLM_GENERATION_FAILED = new DependencyInsightsErrorCode("LLM_GENERATION_FAILED");

        /// <summary>
        /// Constructs a custom DependencyInsightsErrorCode for a value not among the defined constants.
        /// </summary>
        public DependencyInsightsErrorCode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DependencyInsightsErrorCode FindValue(string value)
        {
            return FindValue<DependencyInsightsErrorCode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DependencyInsightsErrorCode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DependencyInsightsStatus.
    /// </summary>
    public class DependencyInsightsStatus : ConstantClass
    {
        /// <summary>
        /// Constant COMPLETED for DependencyInsightsStatus
        /// </summary>
        public static readonly DependencyInsightsStatus COMPLETED = new DependencyInsightsStatus("COMPLETED");

        /// <summary>
        /// Constant FAILED for DependencyInsightsStatus
        /// </summary>
        public static readonly DependencyInsightsStatus FAILED = new DependencyInsightsStatus("FAILED");

        /// <summary>
        /// Constant IN_PROGRESS for DependencyInsightsStatus
        /// </summary>
        public static readonly DependencyInsightsStatus IN_PROGRESS = new DependencyInsightsStatus("IN_PROGRESS");

        /// <summary>
        /// Constructs a custom DependencyInsightsStatus for a value not among the defined constants.
        /// </summary>
        public DependencyInsightsStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DependencyInsightsStatus FindValue(string value)
        {
            return FindValue<DependencyInsightsStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DependencyInsightsStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DevOpsAgentConfidence.
    /// </summary>
    public class DevOpsAgentConfidence : ConstantClass
    {
        /// <summary>
        /// Constant HIGH for DevOpsAgentConfidence
        /// </summary>
        public static readonly DevOpsAgentConfidence HIGH = new DevOpsAgentConfidence("HIGH");

        /// <summary>
        /// Constant LOW for DevOpsAgentConfidence
        /// </summary>
        public static readonly DevOpsAgentConfidence LOW = new DevOpsAgentConfidence("LOW");

        /// <summary>
        /// Constant MEDIUM for DevOpsAgentConfidence
        /// </summary>
        public static readonly DevOpsAgentConfidence MEDIUM = new DevOpsAgentConfidence("MEDIUM");

        /// <summary>
        /// Constructs a custom DevOpsAgentConfidence for a value not among the defined constants.
        /// </summary>
        public DevOpsAgentConfidence(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DevOpsAgentConfidence FindValue(string value)
        {
            return FindValue<DevOpsAgentConfidence>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DevOpsAgentConfidence(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DevOpsAgentConnectionStatus.
    /// </summary>
    public class DevOpsAgentConnectionStatus : ConstantClass
    {
        /// <summary>
        /// Constant CONNECTED for DevOpsAgentConnectionStatus
        /// </summary>
        public static readonly DevOpsAgentConnectionStatus CONNECTED = new DevOpsAgentConnectionStatus("CONNECTED");

        /// <summary>
        /// Constant CONNECTING for DevOpsAgentConnectionStatus
        /// </summary>
        public static readonly DevOpsAgentConnectionStatus CONNECTING = new DevOpsAgentConnectionStatus("CONNECTING");

        /// <summary>
        /// Constant DISCONNECTED for DevOpsAgentConnectionStatus
        /// </summary>
        public static readonly DevOpsAgentConnectionStatus DISCONNECTED = new DevOpsAgentConnectionStatus("DISCONNECTED");

        /// <summary>
        /// Constant FAILED for DevOpsAgentConnectionStatus
        /// </summary>
        public static readonly DevOpsAgentConnectionStatus FAILED = new DevOpsAgentConnectionStatus("FAILED");

        /// <summary>
        /// Constructs a custom DevOpsAgentConnectionStatus for a value not among the defined constants.
        /// </summary>
        public DevOpsAgentConnectionStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DevOpsAgentConnectionStatus FindValue(string value)
        {
            return FindValue<DevOpsAgentConnectionStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DevOpsAgentConnectionStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DevOpsAgentInvestigationStatus.
    /// </summary>
    public class DevOpsAgentInvestigationStatus : ConstantClass
    {
        /// <summary>
        /// Constant CANCELED for DevOpsAgentInvestigationStatus
        /// </summary>
        public static readonly DevOpsAgentInvestigationStatus CANCELED = new DevOpsAgentInvestigationStatus("CANCELED");

        /// <summary>
        /// Constant COMPLETED for DevOpsAgentInvestigationStatus
        /// </summary>
        public static readonly DevOpsAgentInvestigationStatus COMPLETED = new DevOpsAgentInvestigationStatus("COMPLETED");

        /// <summary>
        /// Constant FAILED for DevOpsAgentInvestigationStatus
        /// </summary>
        public static readonly DevOpsAgentInvestigationStatus FAILED = new DevOpsAgentInvestigationStatus("FAILED");

        /// <summary>
        /// Constant IN_PROGRESS for DevOpsAgentInvestigationStatus
        /// </summary>
        public static readonly DevOpsAgentInvestigationStatus IN_PROGRESS = new DevOpsAgentInvestigationStatus("IN_PROGRESS");

        /// <summary>
        /// Constant PENDING for DevOpsAgentInvestigationStatus
        /// </summary>
        public static readonly DevOpsAgentInvestigationStatus PENDING = new DevOpsAgentInvestigationStatus("PENDING");

        /// <summary>
        /// Constant TIMED_OUT for DevOpsAgentInvestigationStatus
        /// </summary>
        public static readonly DevOpsAgentInvestigationStatus TIMED_OUT = new DevOpsAgentInvestigationStatus("TIMED_OUT");

        /// <summary>
        /// Constructs a custom DevOpsAgentInvestigationStatus for a value not among the defined constants.
        /// </summary>
        public DevOpsAgentInvestigationStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DevOpsAgentInvestigationStatus FindValue(string value)
        {
            return FindValue<DevOpsAgentInvestigationStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DevOpsAgentInvestigationStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DevOpsAgentVerdict.
    /// </summary>
    public class DevOpsAgentVerdict : ConstantClass
    {
        /// <summary>
        /// Constant FAIL for DevOpsAgentVerdict
        /// </summary>
        public static readonly DevOpsAgentVerdict FAIL = new DevOpsAgentVerdict("FAIL");

        /// <summary>
        /// Constant PASS for DevOpsAgentVerdict
        /// </summary>
        public static readonly DevOpsAgentVerdict PASS = new DevOpsAgentVerdict("PASS");

        /// <summary>
        /// Constructs a custom DevOpsAgentVerdict for a value not among the defined constants.
        /// </summary>
        public DevOpsAgentVerdict(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DevOpsAgentVerdict FindValue(string value)
        {
            return FindValue<DevOpsAgentVerdict>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DevOpsAgentVerdict(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type EksLabelSelectorOperator.
    /// </summary>
    public class EksLabelSelectorOperator : ConstantClass
    {
        /// <summary>
        /// Constant DOES_NOT_EXIST for EksLabelSelectorOperator
        /// </summary>
        public static readonly EksLabelSelectorOperator DOES_NOT_EXIST = new EksLabelSelectorOperator("DOES_NOT_EXIST");

        /// <summary>
        /// Constant EXISTS for EksLabelSelectorOperator
        /// </summary>
        public static readonly EksLabelSelectorOperator EXISTS = new EksLabelSelectorOperator("EXISTS");

        /// <summary>
        /// Constant IN for EksLabelSelectorOperator
        /// </summary>
        public static readonly EksLabelSelectorOperator IN = new EksLabelSelectorOperator("IN");

        /// <summary>
        /// Constant NOT_IN for EksLabelSelectorOperator
        /// </summary>
        public static readonly EksLabelSelectorOperator NOT_IN = new EksLabelSelectorOperator("NOT_IN");

        /// <summary>
        /// Constructs a custom EksLabelSelectorOperator for a value not among the defined constants.
        /// </summary>
        public EksLabelSelectorOperator(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static EksLabelSelectorOperator FindValue(string value)
        {
            return FindValue<EksLabelSelectorOperator>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator EksLabelSelectorOperator(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type EnablementStatus.
    /// </summary>
    public class EnablementStatus : ConstantClass
    {
        /// <summary>
        /// Constant DISABLED for EnablementStatus
        /// </summary>
        public static readonly EnablementStatus DISABLED = new EnablementStatus("DISABLED");

        /// <summary>
        /// Constant ENABLED for EnablementStatus
        /// </summary>
        public static readonly EnablementStatus ENABLED = new EnablementStatus("ENABLED");

        /// <summary>
        /// Constructs a custom EnablementStatus for a value not among the defined constants.
        /// </summary>
        public EnablementStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static EnablementStatus FindValue(string value)
        {
            return FindValue<EnablementStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator EnablementStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type FailureCategory.
    /// </summary>
    public class FailureCategory : ConstantClass
    {
        /// <summary>
        /// Constant EXCESSIVE_LATENCY for FailureCategory
        /// </summary>
        public static readonly FailureCategory EXCESSIVE_LATENCY = new FailureCategory("EXCESSIVE_LATENCY");

        /// <summary>
        /// Constant EXCESSIVE_LOAD for FailureCategory
        /// </summary>
        public static readonly FailureCategory EXCESSIVE_LOAD = new FailureCategory("EXCESSIVE_LOAD");

        /// <summary>
        /// Constant MISCONFIGURATION_AND_BUGS for FailureCategory
        /// </summary>
        public static readonly FailureCategory MISCONFIGURATION_AND_BUGS = new FailureCategory("MISCONFIGURATION_AND_BUGS");

        /// <summary>
        /// Constant SHARED_FATE for FailureCategory
        /// </summary>
        public static readonly FailureCategory SHARED_FATE = new FailureCategory("SHARED_FATE");

        /// <summary>
        /// Constant SINGLE_POINT_OF_FAILURE for FailureCategory
        /// </summary>
        public static readonly FailureCategory SINGLE_POINT_OF_FAILURE = new FailureCategory("SINGLE_POINT_OF_FAILURE");

        /// <summary>
        /// Constructs a custom FailureCategory for a value not among the defined constants.
        /// </summary>
        public FailureCategory(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static FailureCategory FindValue(string value)
        {
            return FindValue<FailureCategory>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator FailureCategory(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type FindingSeverity.
    /// </summary>
    public class FindingSeverity : ConstantClass
    {
        /// <summary>
        /// Constant HIGH for FindingSeverity
        /// </summary>
        public static readonly FindingSeverity HIGH = new FindingSeverity("HIGH");

        /// <summary>
        /// Constant LOW for FindingSeverity
        /// </summary>
        public static readonly FindingSeverity LOW = new FindingSeverity("LOW");

        /// <summary>
        /// Constant MEDIUM for FindingSeverity
        /// </summary>
        public static readonly FindingSeverity MEDIUM = new FindingSeverity("MEDIUM");

        /// <summary>
        /// Constructs a custom FindingSeverity for a value not among the defined constants.
        /// </summary>
        public FindingSeverity(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static FindingSeverity FindValue(string value)
        {
            return FindValue<FindingSeverity>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator FindingSeverity(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type FindingStatus.
    /// </summary>
    public class FindingStatus : ConstantClass
    {
        /// <summary>
        /// Constant IRRELEVANT for FindingStatus
        /// </summary>
        public static readonly FindingStatus IRRELEVANT = new FindingStatus("IRRELEVANT");

        /// <summary>
        /// Constant OPEN for FindingStatus
        /// </summary>
        public static readonly FindingStatus OPEN = new FindingStatus("OPEN");

        /// <summary>
        /// Constant RESOLVED for FindingStatus
        /// </summary>
        public static readonly FindingStatus RESOLVED = new FindingStatus("RESOLVED");

        /// <summary>
        /// Constructs a custom FindingStatus for a value not among the defined constants.
        /// </summary>
        public FindingStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static FindingStatus FindValue(string value)
        {
            return FindValue<FindingStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator FindingStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type InputSourceType.
    /// </summary>
    public class InputSourceType : ConstantClass
    {
        /// <summary>
        /// Constant CFN_STACK for InputSourceType
        /// </summary>
        public static readonly InputSourceType CFN_STACK = new InputSourceType("CFN_STACK");

        /// <summary>
        /// Constant DESIGN_FILE for InputSourceType
        /// </summary>
        public static readonly InputSourceType DESIGN_FILE = new InputSourceType("DESIGN_FILE");

        /// <summary>
        /// Constant EKS for InputSourceType
        /// </summary>
        public static readonly InputSourceType EKS = new InputSourceType("EKS");

        /// <summary>
        /// Constant MONITORING for InputSourceType
        /// </summary>
        public static readonly InputSourceType MONITORING = new InputSourceType("MONITORING");

        /// <summary>
        /// Constant TAGS for InputSourceType
        /// </summary>
        public static readonly InputSourceType TAGS = new InputSourceType("TAGS");

        /// <summary>
        /// Constant TERRAFORM for InputSourceType
        /// </summary>
        public static readonly InputSourceType TERRAFORM = new InputSourceType("TERRAFORM");

        /// <summary>
        /// Constructs a custom InputSourceType for a value not among the defined constants.
        /// </summary>
        public InputSourceType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static InputSourceType FindValue(string value)
        {
            return FindValue<InputSourceType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator InputSourceType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type InsightsCategory.
    /// </summary>
    public class InsightsCategory : ConstantClass
    {
        /// <summary>
        /// Constant AWS_SERVICE for InsightsCategory
        /// </summary>
        public static readonly InsightsCategory AWS_SERVICE = new InsightsCategory("AWS_SERVICE");

        /// <summary>
        /// Constant CROSS_REGION for InsightsCategory
        /// </summary>
        public static readonly InsightsCategory CROSS_REGION = new InsightsCategory("CROSS_REGION");

        /// <summary>
        /// Constant NEW_DEPENDENCY for InsightsCategory
        /// </summary>
        public static readonly InsightsCategory NEW_DEPENDENCY = new InsightsCategory("NEW_DEPENDENCY");

        /// <summary>
        /// Constant THIRD_PARTY for InsightsCategory
        /// </summary>
        public static readonly InsightsCategory THIRD_PARTY = new InsightsCategory("THIRD_PARTY");

        /// <summary>
        /// Constant UNEVEN_USAGE for InsightsCategory
        /// </summary>
        public static readonly InsightsCategory UNEVEN_USAGE = new InsightsCategory("UNEVEN_USAGE");

        /// <summary>
        /// Constructs a custom InsightsCategory for a value not among the defined constants.
        /// </summary>
        public InsightsCategory(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static InsightsCategory FindValue(string value)
        {
            return FindValue<InsightsCategory>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator InsightsCategory(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type MultiAzDisasterRecoveryApproach.
    /// </summary>
    public class MultiAzDisasterRecoveryApproach : ConstantClass
    {
        /// <summary>
        /// Constant ACTIVE_ACTIVE for MultiAzDisasterRecoveryApproach
        /// </summary>
        public static readonly MultiAzDisasterRecoveryApproach ACTIVE_ACTIVE = new MultiAzDisasterRecoveryApproach("ACTIVE_ACTIVE");

        /// <summary>
        /// Constant BACKUP_AND_RESTORE for MultiAzDisasterRecoveryApproach
        /// </summary>
        public static readonly MultiAzDisasterRecoveryApproach BACKUP_AND_RESTORE = new MultiAzDisasterRecoveryApproach("BACKUP_AND_RESTORE");

        /// <summary>
        /// Constant HOT_STANDBY for MultiAzDisasterRecoveryApproach
        /// </summary>
        public static readonly MultiAzDisasterRecoveryApproach HOT_STANDBY = new MultiAzDisasterRecoveryApproach("HOT_STANDBY");

        /// <summary>
        /// Constant PILOT_LIGHT for MultiAzDisasterRecoveryApproach
        /// </summary>
        public static readonly MultiAzDisasterRecoveryApproach PILOT_LIGHT = new MultiAzDisasterRecoveryApproach("PILOT_LIGHT");

        /// <summary>
        /// Constant WARM_STANDBY for MultiAzDisasterRecoveryApproach
        /// </summary>
        public static readonly MultiAzDisasterRecoveryApproach WARM_STANDBY = new MultiAzDisasterRecoveryApproach("WARM_STANDBY");

        /// <summary>
        /// Constructs a custom MultiAzDisasterRecoveryApproach for a value not among the defined constants.
        /// </summary>
        public MultiAzDisasterRecoveryApproach(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static MultiAzDisasterRecoveryApproach FindValue(string value)
        {
            return FindValue<MultiAzDisasterRecoveryApproach>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator MultiAzDisasterRecoveryApproach(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type MultiRegionDisasterRecoveryApproach.
    /// </summary>
    public class MultiRegionDisasterRecoveryApproach : ConstantClass
    {
        /// <summary>
        /// Constant ACTIVE_ACTIVE for MultiRegionDisasterRecoveryApproach
        /// </summary>
        public static readonly MultiRegionDisasterRecoveryApproach ACTIVE_ACTIVE = new MultiRegionDisasterRecoveryApproach("ACTIVE_ACTIVE");

        /// <summary>
        /// Constant BACKUP_AND_RESTORE for MultiRegionDisasterRecoveryApproach
        /// </summary>
        public static readonly MultiRegionDisasterRecoveryApproach BACKUP_AND_RESTORE = new MultiRegionDisasterRecoveryApproach("BACKUP_AND_RESTORE");

        /// <summary>
        /// Constant HOT_STANDBY for MultiRegionDisasterRecoveryApproach
        /// </summary>
        public static readonly MultiRegionDisasterRecoveryApproach HOT_STANDBY = new MultiRegionDisasterRecoveryApproach("HOT_STANDBY");

        /// <summary>
        /// Constant PILOT_LIGHT for MultiRegionDisasterRecoveryApproach
        /// </summary>
        public static readonly MultiRegionDisasterRecoveryApproach PILOT_LIGHT = new MultiRegionDisasterRecoveryApproach("PILOT_LIGHT");

        /// <summary>
        /// Constant WARM_STANDBY for MultiRegionDisasterRecoveryApproach
        /// </summary>
        public static readonly MultiRegionDisasterRecoveryApproach WARM_STANDBY = new MultiRegionDisasterRecoveryApproach("WARM_STANDBY");

        /// <summary>
        /// Constructs a custom MultiRegionDisasterRecoveryApproach for a value not among the defined constants.
        /// </summary>
        public MultiRegionDisasterRecoveryApproach(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static MultiRegionDisasterRecoveryApproach FindValue(string value)
        {
            return FindValue<MultiRegionDisasterRecoveryApproach>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator MultiRegionDisasterRecoveryApproach(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ParameterType.
    /// </summary>
    public class ParameterType : ConstantClass
    {
        /// <summary>
        /// Constant INTEGER for ParameterType
        /// </summary>
        public static readonly ParameterType INTEGER = new ParameterType("INTEGER");

        /// <summary>
        /// Constant STRING for ParameterType
        /// </summary>
        public static readonly ParameterType STRING = new ParameterType("STRING");

        /// <summary>
        /// Constant STRING_LIST for ParameterType
        /// </summary>
        public static readonly ParameterType STRING_LIST = new ParameterType("STRING_LIST");

        /// <summary>
        /// Constructs a custom ParameterType for a value not among the defined constants.
        /// </summary>
        public ParameterType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ParameterType FindValue(string value)
        {
            return FindValue<ParameterType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ParameterType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PolicyComponent.
    /// </summary>
    public class PolicyComponent : ConstantClass
    {
        /// <summary>
        /// Constant AVAILABILITY_SLO for PolicyComponent
        /// </summary>
        public static readonly PolicyComponent AVAILABILITY_SLO = new PolicyComponent("AVAILABILITY_SLO");

        /// <summary>
        /// Constant DATA_RECOVERY for PolicyComponent
        /// </summary>
        public static readonly PolicyComponent DATA_RECOVERY = new PolicyComponent("DATA_RECOVERY");

        /// <summary>
        /// Constant MULTI_AZ_DISASTER_RECOVERY for PolicyComponent
        /// </summary>
        public static readonly PolicyComponent MULTI_AZ_DISASTER_RECOVERY = new PolicyComponent("MULTI_AZ_DISASTER_RECOVERY");

        /// <summary>
        /// Constant MULTI_REGION_DISASTER_RECOVERY for PolicyComponent
        /// </summary>
        public static readonly PolicyComponent MULTI_REGION_DISASTER_RECOVERY = new PolicyComponent("MULTI_REGION_DISASTER_RECOVERY");

        /// <summary>
        /// Constructs a custom PolicyComponent for a value not among the defined constants.
        /// </summary>
        public PolicyComponent(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PolicyComponent FindValue(string value)
        {
            return FindValue<PolicyComponent>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PolicyComponent(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PolicyDisassociationReason.
    /// </summary>
    public class PolicyDisassociationReason : ConstantClass
    {
        /// <summary>
        /// Constant POLICY_DELETED for PolicyDisassociationReason
        /// </summary>
        public static readonly PolicyDisassociationReason POLICY_DELETED = new PolicyDisassociationReason("POLICY_DELETED");

        /// <summary>
        /// Constant REPLACED_BY_UPDATE for PolicyDisassociationReason
        /// </summary>
        public static readonly PolicyDisassociationReason REPLACED_BY_UPDATE = new PolicyDisassociationReason("REPLACED_BY_UPDATE");

        /// <summary>
        /// Constant SHARING_REVOKED for PolicyDisassociationReason
        /// </summary>
        public static readonly PolicyDisassociationReason SHARING_REVOKED = new PolicyDisassociationReason("SHARING_REVOKED");

        /// <summary>
        /// Constructs a custom PolicyDisassociationReason for a value not among the defined constants.
        /// </summary>
        public PolicyDisassociationReason(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PolicyDisassociationReason FindValue(string value)
        {
            return FindValue<PolicyDisassociationReason>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PolicyDisassociationReason(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PolicyEventType.
    /// </summary>
    public class PolicyEventType : ConstantClass
    {
        /// <summary>
        /// Constant POLICY_ATTACHED_TO_SERVICE for PolicyEventType
        /// </summary>
        public static readonly PolicyEventType POLICY_ATTACHED_TO_SERVICE = new PolicyEventType("POLICY_ATTACHED_TO_SERVICE");

        /// <summary>
        /// Constant POLICY_DELETED for PolicyEventType
        /// </summary>
        public static readonly PolicyEventType POLICY_DELETED = new PolicyEventType("POLICY_DELETED");

        /// <summary>
        /// Constant POLICY_DETACHED_FROM_SERVICE for PolicyEventType
        /// </summary>
        public static readonly PolicyEventType POLICY_DETACHED_FROM_SERVICE = new PolicyEventType("POLICY_DETACHED_FROM_SERVICE");

        /// <summary>
        /// Constant POLICY_SHARING_REVOKED for PolicyEventType
        /// </summary>
        public static readonly PolicyEventType POLICY_SHARING_REVOKED = new PolicyEventType("POLICY_SHARING_REVOKED");

        /// <summary>
        /// Constructs a custom PolicyEventType for a value not among the defined constants.
        /// </summary>
        public PolicyEventType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PolicyEventType FindValue(string value)
        {
            return FindValue<PolicyEventType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PolicyEventType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PolicyValueSource.
    /// </summary>
    public class PolicyValueSource : ConstantClass
    {
        /// <summary>
        /// Constant CROSS_ACCOUNT for PolicyValueSource
        /// </summary>
        public static readonly PolicyValueSource CROSS_ACCOUNT = new PolicyValueSource("CROSS_ACCOUNT");

        /// <summary>
        /// Constant SELF for PolicyValueSource
        /// </summary>
        public static readonly PolicyValueSource SELF = new PolicyValueSource("SELF");

        /// <summary>
        /// Constructs a custom PolicyValueSource for a value not among the defined constants.
        /// </summary>
        public PolicyValueSource(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PolicyValueSource FindValue(string value)
        {
            return FindValue<PolicyValueSource>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PolicyValueSource(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type QueryGranularity.
    /// </summary>
    public class QueryGranularity : ConstantClass
    {
        /// <summary>
        /// Constant DAILY for QueryGranularity
        /// </summary>
        public static readonly QueryGranularity DAILY = new QueryGranularity("DAILY");

        /// <summary>
        /// Constant HOURLY for QueryGranularity
        /// </summary>
        public static readonly QueryGranularity HOURLY = new QueryGranularity("HOURLY");

        /// <summary>
        /// Constructs a custom QueryGranularity for a value not among the defined constants.
        /// </summary>
        public QueryGranularity(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static QueryGranularity FindValue(string value)
        {
            return FindValue<QueryGranularity>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator QueryGranularity(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ReportGenerationErrorCode.
    /// </summary>
    public class ReportGenerationErrorCode : ConstantClass
    {
        /// <summary>
        /// Constant CONFIGURATION_ERROR for ReportGenerationErrorCode
        /// </summary>
        public static readonly ReportGenerationErrorCode CONFIGURATION_ERROR = new ReportGenerationErrorCode("CONFIGURATION_ERROR");

        /// <summary>
        /// Constant INSUFFICIENT_PERMISSIONS for ReportGenerationErrorCode
        /// </summary>
        public static readonly ReportGenerationErrorCode INSUFFICIENT_PERMISSIONS = new ReportGenerationErrorCode("INSUFFICIENT_PERMISSIONS");

        /// <summary>
        /// Constant INTERNAL_ERROR for ReportGenerationErrorCode
        /// </summary>
        public static readonly ReportGenerationErrorCode INTERNAL_ERROR = new ReportGenerationErrorCode("INTERNAL_ERROR");

        /// <summary>
        /// Constructs a custom ReportGenerationErrorCode for a value not among the defined constants.
        /// </summary>
        public ReportGenerationErrorCode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ReportGenerationErrorCode FindValue(string value)
        {
            return FindValue<ReportGenerationErrorCode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ReportGenerationErrorCode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ReportGenerationStatus.
    /// </summary>
    public class ReportGenerationStatus : ConstantClass
    {
        /// <summary>
        /// Constant FAILED for ReportGenerationStatus
        /// </summary>
        public static readonly ReportGenerationStatus FAILED = new ReportGenerationStatus("FAILED");

        /// <summary>
        /// Constant PENDING for ReportGenerationStatus
        /// </summary>
        public static readonly ReportGenerationStatus PENDING = new ReportGenerationStatus("PENDING");

        /// <summary>
        /// Constant SUCCEEDED for ReportGenerationStatus
        /// </summary>
        public static readonly ReportGenerationStatus SUCCEEDED = new ReportGenerationStatus("SUCCEEDED");

        /// <summary>
        /// Constructs a custom ReportGenerationStatus for a value not among the defined constants.
        /// </summary>
        public ReportGenerationStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ReportGenerationStatus FindValue(string value)
        {
            return FindValue<ReportGenerationStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ReportGenerationStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ReportType.
    /// </summary>
    public class ReportType : ConstantClass
    {
        /// <summary>
        /// Constant FAILURE_MODE for ReportType
        /// </summary>
        public static readonly ReportType FAILURE_MODE = new ReportType("FAILURE_MODE");

        /// <summary>
        /// Constant TESTING for ReportType
        /// </summary>
        public static readonly ReportType TESTING = new ReportType("TESTING");

        /// <summary>
        /// Constructs a custom ReportType for a value not among the defined constants.
        /// </summary>
        public ReportType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ReportType FindValue(string value)
        {
            return FindValue<ReportType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ReportType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ResourceDiscoveryErrorCode.
    /// </summary>
    public class ResourceDiscoveryErrorCode : ConstantClass
    {
        /// <summary>
        /// Constant ACCESS_DENIED for ResourceDiscoveryErrorCode
        /// </summary>
        public static readonly ResourceDiscoveryErrorCode ACCESS_DENIED = new ResourceDiscoveryErrorCode("ACCESS_DENIED");

        /// <summary>
        /// Constant CLUSTER_NOT_FOUND for ResourceDiscoveryErrorCode
        /// </summary>
        public static readonly ResourceDiscoveryErrorCode CLUSTER_NOT_FOUND = new ResourceDiscoveryErrorCode("CLUSTER_NOT_FOUND");

        /// <summary>
        /// Constant INTERNAL_ERROR for ResourceDiscoveryErrorCode
        /// </summary>
        public static readonly ResourceDiscoveryErrorCode INTERNAL_ERROR = new ResourceDiscoveryErrorCode("INTERNAL_ERROR");

        /// <summary>
        /// Constant INVALID_PERMISSIONS for ResourceDiscoveryErrorCode
        /// </summary>
        public static readonly ResourceDiscoveryErrorCode INVALID_PERMISSIONS = new ResourceDiscoveryErrorCode("INVALID_PERMISSIONS");

        /// <summary>
        /// Constant STACK_NOT_FOUND for ResourceDiscoveryErrorCode
        /// </summary>
        public static readonly ResourceDiscoveryErrorCode STACK_NOT_FOUND = new ResourceDiscoveryErrorCode("STACK_NOT_FOUND");

        /// <summary>
        /// Constant STATE_FILE_NOT_FOUND for ResourceDiscoveryErrorCode
        /// </summary>
        public static readonly ResourceDiscoveryErrorCode STATE_FILE_NOT_FOUND = new ResourceDiscoveryErrorCode("STATE_FILE_NOT_FOUND");

        /// <summary>
        /// Constant UNSUPPORTED_CLUSTER for ResourceDiscoveryErrorCode
        /// </summary>
        public static readonly ResourceDiscoveryErrorCode UNSUPPORTED_CLUSTER = new ResourceDiscoveryErrorCode("UNSUPPORTED_CLUSTER");

        /// <summary>
        /// Constructs a custom ResourceDiscoveryErrorCode for a value not among the defined constants.
        /// </summary>
        public ResourceDiscoveryErrorCode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ResourceDiscoveryErrorCode FindValue(string value)
        {
            return FindValue<ResourceDiscoveryErrorCode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ResourceDiscoveryErrorCode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ResourceDiscoveryRunStatus.
    /// </summary>
    public class ResourceDiscoveryRunStatus : ConstantClass
    {
        /// <summary>
        /// Constant COMPLETED_WITH_FAILURES for ResourceDiscoveryRunStatus
        /// </summary>
        public static readonly ResourceDiscoveryRunStatus COMPLETED_WITH_FAILURES = new ResourceDiscoveryRunStatus("COMPLETED_WITH_FAILURES");

        /// <summary>
        /// Constant FAILED for ResourceDiscoveryRunStatus
        /// </summary>
        public static readonly ResourceDiscoveryRunStatus FAILED = new ResourceDiscoveryRunStatus("FAILED");

        /// <summary>
        /// Constant NOT_STARTED for ResourceDiscoveryRunStatus
        /// </summary>
        public static readonly ResourceDiscoveryRunStatus NOT_STARTED = new ResourceDiscoveryRunStatus("NOT_STARTED");

        /// <summary>
        /// Constant RUNNING for ResourceDiscoveryRunStatus
        /// </summary>
        public static readonly ResourceDiscoveryRunStatus RUNNING = new ResourceDiscoveryRunStatus("RUNNING");

        /// <summary>
        /// Constant SUCCEEDED for ResourceDiscoveryRunStatus
        /// </summary>
        public static readonly ResourceDiscoveryRunStatus SUCCEEDED = new ResourceDiscoveryRunStatus("SUCCEEDED");

        /// <summary>
        /// Constructs a custom ResourceDiscoveryRunStatus for a value not among the defined constants.
        /// </summary>
        public ResourceDiscoveryRunStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ResourceDiscoveryRunStatus FindValue(string value)
        {
            return FindValue<ResourceDiscoveryRunStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ResourceDiscoveryRunStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ScoreBand.
    /// </summary>
    public class ScoreBand : ConstantClass
    {
        /// <summary>
        /// Constant FAIR for ScoreBand
        /// </summary>
        public static readonly ScoreBand FAIR = new ScoreBand("FAIR");

        /// <summary>
        /// Constant GOOD for ScoreBand
        /// </summary>
        public static readonly ScoreBand GOOD = new ScoreBand("GOOD");

        /// <summary>
        /// Constant NEEDS_ATTENTION for ScoreBand
        /// </summary>
        public static readonly ScoreBand NEEDS_ATTENTION = new ScoreBand("NEEDS_ATTENTION");

        /// <summary>
        /// Constructs a custom ScoreBand for a value not among the defined constants.
        /// </summary>
        public ScoreBand(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ScoreBand FindValue(string value)
        {
            return FindValue<ScoreBand>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ScoreBand(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ScoreSignalName.
    /// </summary>
    public class ScoreSignalName : ConstantClass
    {
        /// <summary>
        /// Constant FAILURE_MODE_ASSESSMENT_RECENCY for ScoreSignalName
        /// </summary>
        public static readonly ScoreSignalName FAILURE_MODE_ASSESSMENT_RECENCY = new ScoreSignalName("FAILURE_MODE_ASSESSMENT_RECENCY");

        /// <summary>
        /// Constant FAILURE_MODE_FINDING_RESOLUTION_RATE for ScoreSignalName
        /// </summary>
        public static readonly ScoreSignalName FAILURE_MODE_FINDING_RESOLUTION_RATE = new ScoreSignalName("FAILURE_MODE_FINDING_RESOLUTION_RATE");

        /// <summary>
        /// Constant FAILURE_MODE_FINDING_SEVERITY for ScoreSignalName
        /// </summary>
        public static readonly ScoreSignalName FAILURE_MODE_FINDING_SEVERITY = new ScoreSignalName("FAILURE_MODE_FINDING_SEVERITY");

        /// <summary>
        /// Constant POLICY_ACHIEVABILITY for ScoreSignalName
        /// </summary>
        public static readonly ScoreSignalName POLICY_ACHIEVABILITY = new ScoreSignalName("POLICY_ACHIEVABILITY");

        /// <summary>
        /// Constant TEST_RUN_SUCCESS_RATE for ScoreSignalName
        /// </summary>
        public static readonly ScoreSignalName TEST_RUN_SUCCESS_RATE = new ScoreSignalName("TEST_RUN_SUCCESS_RATE");

        /// <summary>
        /// Constructs a custom ScoreSignalName for a value not among the defined constants.
        /// </summary>
        public ScoreSignalName(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ScoreSignalName FindValue(string value)
        {
            return FindValue<ScoreSignalName>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ScoreSignalName(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ScoreSignalStatus.
    /// </summary>
    public class ScoreSignalStatus : ConstantClass
    {
        /// <summary>
        /// Constant INSUFFICIENT_DATA for ScoreSignalStatus
        /// </summary>
        public static readonly ScoreSignalStatus INSUFFICIENT_DATA = new ScoreSignalStatus("INSUFFICIENT_DATA");

        /// <summary>
        /// Constant SCORED for ScoreSignalStatus
        /// </summary>
        public static readonly ScoreSignalStatus SCORED = new ScoreSignalStatus("SCORED");

        /// <summary>
        /// Constructs a custom ScoreSignalStatus for a value not among the defined constants.
        /// </summary>
        public ScoreSignalStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ScoreSignalStatus FindValue(string value)
        {
            return FindValue<ScoreSignalStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ScoreSignalStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ScoringConfigurationScope.
    /// </summary>
    public class ScoringConfigurationScope : ConstantClass
    {
        /// <summary>
        /// Constant ACCOUNT for ScoringConfigurationScope
        /// </summary>
        public static readonly ScoringConfigurationScope ACCOUNT = new ScoringConfigurationScope("ACCOUNT");

        /// <summary>
        /// Constant ORG_STANDARD for ScoringConfigurationScope
        /// </summary>
        public static readonly ScoringConfigurationScope ORG_STANDARD = new ScoringConfigurationScope("ORG_STANDARD");

        /// <summary>
        /// Constructs a custom ScoringConfigurationScope for a value not among the defined constants.
        /// </summary>
        public ScoringConfigurationScope(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ScoringConfigurationScope FindValue(string value)
        {
            return FindValue<ScoringConfigurationScope>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ScoringConfigurationScope(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ScoringConfigurationSource.
    /// </summary>
    public class ScoringConfigurationSource : ConstantClass
    {
        /// <summary>
        /// Constant ORG for ScoringConfigurationSource
        /// </summary>
        public static readonly ScoringConfigurationSource ORG = new ScoringConfigurationSource("ORG");

        /// <summary>
        /// Constant SELF for ScoringConfigurationSource
        /// </summary>
        public static readonly ScoringConfigurationSource SELF = new ScoringConfigurationSource("SELF");

        /// <summary>
        /// Constructs a custom ScoringConfigurationSource for a value not among the defined constants.
        /// </summary>
        public ScoringConfigurationSource(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ScoringConfigurationSource FindValue(string value)
        {
            return FindValue<ScoringConfigurationSource>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ScoringConfigurationSource(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ServiceEventType.
    /// </summary>
    public class ServiceEventType : ConstantClass
    {
        /// <summary>
        /// Constant ASSERTION_CREATED for ServiceEventType
        /// </summary>
        public static readonly ServiceEventType ASSERTION_CREATED = new ServiceEventType("ASSERTION_CREATED");

        /// <summary>
        /// Constant ASSERTION_DELETED for ServiceEventType
        /// </summary>
        public static readonly ServiceEventType ASSERTION_DELETED = new ServiceEventType("ASSERTION_DELETED");

        /// <summary>
        /// Constant ASSERTION_UPDATED for ServiceEventType
        /// </summary>
        public static readonly ServiceEventType ASSERTION_UPDATED = new ServiceEventType("ASSERTION_UPDATED");

        /// <summary>
        /// Constant SERVICE_ACHIEVABILITY_UPDATED for ServiceEventType
        /// </summary>
        public static readonly ServiceEventType SERVICE_ACHIEVABILITY_UPDATED = new ServiceEventType("SERVICE_ACHIEVABILITY_UPDATED");

        /// <summary>
        /// Constant SERVICE_CREATED for ServiceEventType
        /// </summary>
        public static readonly ServiceEventType SERVICE_CREATED = new ServiceEventType("SERVICE_CREATED");

        /// <summary>
        /// Constant SERVICE_DELETED for ServiceEventType
        /// </summary>
        public static readonly ServiceEventType SERVICE_DELETED = new ServiceEventType("SERVICE_DELETED");

        /// <summary>
        /// Constant SERVICE_FUNCTION_CREATED for ServiceEventType
        /// </summary>
        public static readonly ServiceEventType SERVICE_FUNCTION_CREATED = new ServiceEventType("SERVICE_FUNCTION_CREATED");

        /// <summary>
        /// Constant SERVICE_FUNCTION_DELETED for ServiceEventType
        /// </summary>
        public static readonly ServiceEventType SERVICE_FUNCTION_DELETED = new ServiceEventType("SERVICE_FUNCTION_DELETED");

        /// <summary>
        /// Constant SERVICE_FUNCTION_RESOURCES_ADDED for ServiceEventType
        /// </summary>
        public static readonly ServiceEventType SERVICE_FUNCTION_RESOURCES_ADDED = new ServiceEventType("SERVICE_FUNCTION_RESOURCES_ADDED");

        /// <summary>
        /// Constant SERVICE_FUNCTION_RESOURCES_REMOVED for ServiceEventType
        /// </summary>
        public static readonly ServiceEventType SERVICE_FUNCTION_RESOURCES_REMOVED = new ServiceEventType("SERVICE_FUNCTION_RESOURCES_REMOVED");

        /// <summary>
        /// Constant SERVICE_FUNCTION_UPDATED for ServiceEventType
        /// </summary>
        public static readonly ServiceEventType SERVICE_FUNCTION_UPDATED = new ServiceEventType("SERVICE_FUNCTION_UPDATED");

        /// <summary>
        /// Constant SERVICE_INPUT_SOURCES_UPDATED for ServiceEventType
        /// </summary>
        public static readonly ServiceEventType SERVICE_INPUT_SOURCES_UPDATED = new ServiceEventType("SERVICE_INPUT_SOURCES_UPDATED");

        /// <summary>
        /// Constant SERVICE_POLICY_ASSOCIATED for ServiceEventType
        /// </summary>
        public static readonly ServiceEventType SERVICE_POLICY_ASSOCIATED = new ServiceEventType("SERVICE_POLICY_ASSOCIATED");

        /// <summary>
        /// Constant SERVICE_POLICY_DISASSOCIATED for ServiceEventType
        /// </summary>
        public static readonly ServiceEventType SERVICE_POLICY_DISASSOCIATED = new ServiceEventType("SERVICE_POLICY_DISASSOCIATED");

        /// <summary>
        /// Constant SERVICE_RESOURCES_ASSOCIATED for ServiceEventType
        /// </summary>
        public static readonly ServiceEventType SERVICE_RESOURCES_ASSOCIATED = new ServiceEventType("SERVICE_RESOURCES_ASSOCIATED");

        /// <summary>
        /// Constant SERVICE_RESOURCES_DISASSOCIATED for ServiceEventType
        /// </summary>
        public static readonly ServiceEventType SERVICE_RESOURCES_DISASSOCIATED = new ServiceEventType("SERVICE_RESOURCES_DISASSOCIATED");

        /// <summary>
        /// Constant SERVICE_SYSTEM_ASSOCIATED for ServiceEventType
        /// </summary>
        public static readonly ServiceEventType SERVICE_SYSTEM_ASSOCIATED = new ServiceEventType("SERVICE_SYSTEM_ASSOCIATED");

        /// <summary>
        /// Constant SERVICE_SYSTEM_DISASSOCIATED for ServiceEventType
        /// </summary>
        public static readonly ServiceEventType SERVICE_SYSTEM_DISASSOCIATED = new ServiceEventType("SERVICE_SYSTEM_DISASSOCIATED");

        /// <summary>
        /// Constant SERVICE_WORKFLOW_UPDATED for ServiceEventType
        /// </summary>
        public static readonly ServiceEventType SERVICE_WORKFLOW_UPDATED = new ServiceEventType("SERVICE_WORKFLOW_UPDATED");

        /// <summary>
        /// Constructs a custom ServiceEventType for a value not among the defined constants.
        /// </summary>
        public ServiceEventType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ServiceEventType FindValue(string value)
        {
            return FindValue<ServiceEventType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ServiceEventType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ServiceFunctionCriticality.
    /// </summary>
    public class ServiceFunctionCriticality : ConstantClass
    {
        /// <summary>
        /// Constant PRIMARY for ServiceFunctionCriticality
        /// </summary>
        public static readonly ServiceFunctionCriticality PRIMARY = new ServiceFunctionCriticality("PRIMARY");

        /// <summary>
        /// Constant SUPPLEMENTAL for ServiceFunctionCriticality
        /// </summary>
        public static readonly ServiceFunctionCriticality SUPPLEMENTAL = new ServiceFunctionCriticality("SUPPLEMENTAL");

        /// <summary>
        /// Constructs a custom ServiceFunctionCriticality for a value not among the defined constants.
        /// </summary>
        public ServiceFunctionCriticality(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ServiceFunctionCriticality FindValue(string value)
        {
            return FindValue<ServiceFunctionCriticality>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ServiceFunctionCriticality(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ServiceFunctionSource.
    /// </summary>
    public class ServiceFunctionSource : ConstantClass
    {
        /// <summary>
        /// Constant AI_GENERATED for ServiceFunctionSource
        /// </summary>
        public static readonly ServiceFunctionSource AI_GENERATED = new ServiceFunctionSource("AI_GENERATED");

        /// <summary>
        /// Constant USER for ServiceFunctionSource
        /// </summary>
        public static readonly ServiceFunctionSource USER = new ServiceFunctionSource("USER");

        /// <summary>
        /// Constructs a custom ServiceFunctionSource for a value not among the defined constants.
        /// </summary>
        public ServiceFunctionSource(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ServiceFunctionSource FindValue(string value)
        {
            return FindValue<ServiceFunctionSource>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ServiceFunctionSource(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ServiceScoreEventType.
    /// </summary>
    public class ServiceScoreEventType : ConstantClass
    {
        /// <summary>
        /// Constant FAILURE_MODE_ASSESSMENT_COMPLETED for ServiceScoreEventType
        /// </summary>
        public static readonly ServiceScoreEventType FAILURE_MODE_ASSESSMENT_COMPLETED = new ServiceScoreEventType("FAILURE_MODE_ASSESSMENT_COMPLETED");

        /// <summary>
        /// Constant FAILURE_MODE_ASSESSMENT_RECENCY_THRESHOLD_CROSSED for ServiceScoreEventType
        /// </summary>
        public static readonly ServiceScoreEventType FAILURE_MODE_ASSESSMENT_RECENCY_THRESHOLD_CROSSED = new ServiceScoreEventType("FAILURE_MODE_ASSESSMENT_RECENCY_THRESHOLD_CROSSED");

        /// <summary>
        /// Constant FAILURE_MODE_FINDING_CHANGED for ServiceScoreEventType
        /// </summary>
        public static readonly ServiceScoreEventType FAILURE_MODE_FINDING_CHANGED = new ServiceScoreEventType("FAILURE_MODE_FINDING_CHANGED");

        /// <summary>
        /// Constant SCORING_CONFIGURATION_CHANGED for ServiceScoreEventType
        /// </summary>
        public static readonly ServiceScoreEventType SCORING_CONFIGURATION_CHANGED = new ServiceScoreEventType("SCORING_CONFIGURATION_CHANGED");

        /// <summary>
        /// Constant TEST_RUN_COMPLETED for ServiceScoreEventType
        /// </summary>
        public static readonly ServiceScoreEventType TEST_RUN_COMPLETED = new ServiceScoreEventType("TEST_RUN_COMPLETED");

        /// <summary>
        /// Constructs a custom ServiceScoreEventType for a value not among the defined constants.
        /// </summary>
        public ServiceScoreEventType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ServiceScoreEventType FindValue(string value)
        {
            return FindValue<ServiceScoreEventType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ServiceScoreEventType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SortOrder.
    /// </summary>
    public class SortOrder : ConstantClass
    {
        /// <summary>
        /// Constant ASC for SortOrder
        /// </summary>
        public static readonly SortOrder ASC = new SortOrder("ASC");

        /// <summary>
        /// Constant DESC for SortOrder
        /// </summary>
        public static readonly SortOrder DESC = new SortOrder("DESC");

        /// <summary>
        /// Constructs a custom SortOrder for a value not among the defined constants.
        /// </summary>
        public SortOrder(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SortOrder FindValue(string value)
        {
            return FindValue<SortOrder>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SortOrder(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type StopConditionSource.
    /// </summary>
    public class StopConditionSource : ConstantClass
    {
        /// <summary>
        /// Constant AwsCloudwatchAlarm for StopConditionSource
        /// </summary>
        public static readonly StopConditionSource AwsCloudwatchAlarm = new StopConditionSource("aws:cloudwatch:alarm");

        /// <summary>
        /// Constant None for StopConditionSource
        /// </summary>
        public static readonly StopConditionSource None = new StopConditionSource("none");

        /// <summary>
        /// Constructs a custom StopConditionSource for a value not among the defined constants.
        /// </summary>
        public StopConditionSource(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static StopConditionSource FindValue(string value)
        {
            return FindValue<StopConditionSource>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator StopConditionSource(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SystemEventType.
    /// </summary>
    public class SystemEventType : ConstantClass
    {
        /// <summary>
        /// Constant SYSTEM_CREATED for SystemEventType
        /// </summary>
        public static readonly SystemEventType SYSTEM_CREATED = new SystemEventType("SYSTEM_CREATED");

        /// <summary>
        /// Constant SYSTEM_DELETED for SystemEventType
        /// </summary>
        public static readonly SystemEventType SYSTEM_DELETED = new SystemEventType("SYSTEM_DELETED");

        /// <summary>
        /// Constant SYSTEM_POLICY_ASSOCIATED for SystemEventType
        /// </summary>
        public static readonly SystemEventType SYSTEM_POLICY_ASSOCIATED = new SystemEventType("SYSTEM_POLICY_ASSOCIATED");

        /// <summary>
        /// Constant SYSTEM_POLICY_DISASSOCIATED for SystemEventType
        /// </summary>
        public static readonly SystemEventType SYSTEM_POLICY_DISASSOCIATED = new SystemEventType("SYSTEM_POLICY_DISASSOCIATED");

        /// <summary>
        /// Constant SYSTEM_SERVICE_ASSOCIATED for SystemEventType
        /// </summary>
        public static readonly SystemEventType SYSTEM_SERVICE_ASSOCIATED = new SystemEventType("SYSTEM_SERVICE_ASSOCIATED");

        /// <summary>
        /// Constant SYSTEM_SERVICE_DISASSOCIATED for SystemEventType
        /// </summary>
        public static readonly SystemEventType SYSTEM_SERVICE_DISASSOCIATED = new SystemEventType("SYSTEM_SERVICE_DISASSOCIATED");

        /// <summary>
        /// Constant SYSTEM_USER_JOURNEY_CREATED for SystemEventType
        /// </summary>
        public static readonly SystemEventType SYSTEM_USER_JOURNEY_CREATED = new SystemEventType("SYSTEM_USER_JOURNEY_CREATED");

        /// <summary>
        /// Constant SYSTEM_USER_JOURNEY_DELETED for SystemEventType
        /// </summary>
        public static readonly SystemEventType SYSTEM_USER_JOURNEY_DELETED = new SystemEventType("SYSTEM_USER_JOURNEY_DELETED");

        /// <summary>
        /// Constant SYSTEM_USER_JOURNEY_UPDATED for SystemEventType
        /// </summary>
        public static readonly SystemEventType SYSTEM_USER_JOURNEY_UPDATED = new SystemEventType("SYSTEM_USER_JOURNEY_UPDATED");

        /// <summary>
        /// Constructs a custom SystemEventType for a value not among the defined constants.
        /// </summary>
        public SystemEventType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SystemEventType FindValue(string value)
        {
            return FindValue<SystemEventType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SystemEventType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type TestBoundary.
    /// </summary>
    public class TestBoundary : ConstantClass
    {
        /// <summary>
        /// Constant AVAILABILITY_ZONE for TestBoundary
        /// </summary>
        public static readonly TestBoundary AVAILABILITY_ZONE = new TestBoundary("AVAILABILITY_ZONE");

        /// <summary>
        /// Constant MULTI_REGION for TestBoundary
        /// </summary>
        public static readonly TestBoundary MULTI_REGION = new TestBoundary("MULTI_REGION");

        /// <summary>
        /// Constant REGION for TestBoundary
        /// </summary>
        public static readonly TestBoundary REGION = new TestBoundary("REGION");

        /// <summary>
        /// Constructs a custom TestBoundary for a value not among the defined constants.
        /// </summary>
        public TestBoundary(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TestBoundary FindValue(string value)
        {
            return FindValue<TestBoundary>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TestBoundary(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type TestEvaluationCriteria.
    /// </summary>
    public class TestEvaluationCriteria : ConstantClass
    {
        /// <summary>
        /// Constant RTO for TestEvaluationCriteria
        /// </summary>
        public static readonly TestEvaluationCriteria RTO = new TestEvaluationCriteria("RTO");

        /// <summary>
        /// Constant SUSTAINED_HEALTH for TestEvaluationCriteria
        /// </summary>
        public static readonly TestEvaluationCriteria SUSTAINED_HEALTH = new TestEvaluationCriteria("SUSTAINED_HEALTH");

        /// <summary>
        /// Constructs a custom TestEvaluationCriteria for a value not among the defined constants.
        /// </summary>
        public TestEvaluationCriteria(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TestEvaluationCriteria FindValue(string value)
        {
            return FindValue<TestEvaluationCriteria>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TestEvaluationCriteria(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type TestRunDependencySource.
    /// </summary>
    public class TestRunDependencySource : ConstantClass
    {
        /// <summary>
        /// Constant DISCOVERED for TestRunDependencySource
        /// </summary>
        public static readonly TestRunDependencySource DISCOVERED = new TestRunDependencySource("DISCOVERED");

        /// <summary>
        /// Constant MANUAL for TestRunDependencySource
        /// </summary>
        public static readonly TestRunDependencySource MANUAL = new TestRunDependencySource("MANUAL");

        /// <summary>
        /// Constructs a custom TestRunDependencySource for a value not among the defined constants.
        /// </summary>
        public TestRunDependencySource(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TestRunDependencySource FindValue(string value)
        {
            return FindValue<TestRunDependencySource>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TestRunDependencySource(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type TestRunReasonCode.
    /// </summary>
    public class TestRunReasonCode : ConstantClass
    {
        /// <summary>
        /// Constant INTERNAL_ERROR for TestRunReasonCode
        /// </summary>
        public static readonly TestRunReasonCode INTERNAL_ERROR = new TestRunReasonCode("INTERNAL_ERROR");

        /// <summary>
        /// Constant INVALID_CONFIGURATION for TestRunReasonCode
        /// </summary>
        public static readonly TestRunReasonCode INVALID_CONFIGURATION = new TestRunReasonCode("INVALID_CONFIGURATION");

        /// <summary>
        /// Constant PERMISSION_DENIED for TestRunReasonCode
        /// </summary>
        public static readonly TestRunReasonCode PERMISSION_DENIED = new TestRunReasonCode("PERMISSION_DENIED");

        /// <summary>
        /// Constant POLICY_NOT_CONFIGURED for TestRunReasonCode
        /// </summary>
        public static readonly TestRunReasonCode POLICY_NOT_CONFIGURED = new TestRunReasonCode("POLICY_NOT_CONFIGURED");

        /// <summary>
        /// Constant POLICY_RTO_MISMATCH for TestRunReasonCode
        /// </summary>
        public static readonly TestRunReasonCode POLICY_RTO_MISMATCH = new TestRunReasonCode("POLICY_RTO_MISMATCH");

        /// <summary>
        /// Constant QUOTA_EXCEEDED for TestRunReasonCode
        /// </summary>
        public static readonly TestRunReasonCode QUOTA_EXCEEDED = new TestRunReasonCode("QUOTA_EXCEEDED");

        /// <summary>
        /// Constant STOP_CONDITION_NOT_OK for TestRunReasonCode
        /// </summary>
        public static readonly TestRunReasonCode STOP_CONDITION_NOT_OK = new TestRunReasonCode("STOP_CONDITION_NOT_OK");

        /// <summary>
        /// Constant SUCCESS_CRITERIA_NOT_MET for TestRunReasonCode
        /// </summary>
        public static readonly TestRunReasonCode SUCCESS_CRITERIA_NOT_MET = new TestRunReasonCode("SUCCESS_CRITERIA_NOT_MET");

        /// <summary>
        /// Constant TARGET_NOT_FOUND for TestRunReasonCode
        /// </summary>
        public static readonly TestRunReasonCode TARGET_NOT_FOUND = new TestRunReasonCode("TARGET_NOT_FOUND");

        /// <summary>
        /// Constant TIMEOUT for TestRunReasonCode
        /// </summary>
        public static readonly TestRunReasonCode TIMEOUT = new TestRunReasonCode("TIMEOUT");

        /// <summary>
        /// Constructs a custom TestRunReasonCode for a value not among the defined constants.
        /// </summary>
        public TestRunReasonCode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TestRunReasonCode FindValue(string value)
        {
            return FindValue<TestRunReasonCode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TestRunReasonCode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type TestRunSourceEventErrorCode.
    /// </summary>
    public class TestRunSourceEventErrorCode : ConstantClass
    {
        /// <summary>
        /// Constant ACCESS_DENIED for TestRunSourceEventErrorCode
        /// </summary>
        public static readonly TestRunSourceEventErrorCode ACCESS_DENIED = new TestRunSourceEventErrorCode("ACCESS_DENIED");

        /// <summary>
        /// Constant INTERNAL_ERROR for TestRunSourceEventErrorCode
        /// </summary>
        public static readonly TestRunSourceEventErrorCode INTERNAL_ERROR = new TestRunSourceEventErrorCode("INTERNAL_ERROR");

        /// <summary>
        /// Constructs a custom TestRunSourceEventErrorCode for a value not among the defined constants.
        /// </summary>
        public TestRunSourceEventErrorCode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TestRunSourceEventErrorCode FindValue(string value)
        {
            return FindValue<TestRunSourceEventErrorCode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TestRunSourceEventErrorCode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type TestRunSourceEventType.
    /// </summary>
    public class TestRunSourceEventType : ConstantClass
    {
        /// <summary>
        /// Constant ALARM for TestRunSourceEventType
        /// </summary>
        public static readonly TestRunSourceEventType ALARM = new TestRunSourceEventType("ALARM");

        /// <summary>
        /// Constructs a custom TestRunSourceEventType for a value not among the defined constants.
        /// </summary>
        public TestRunSourceEventType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TestRunSourceEventType FindValue(string value)
        {
            return FindValue<TestRunSourceEventType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TestRunSourceEventType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type TestRunSourceType.
    /// </summary>
    public class TestRunSourceType : ConstantClass
    {
        /// <summary>
        /// Constant OBSERVABILITY for TestRunSourceType
        /// </summary>
        public static readonly TestRunSourceType OBSERVABILITY = new TestRunSourceType("OBSERVABILITY");

        /// <summary>
        /// Constant SUCCESS_CRITERIA for TestRunSourceType
        /// </summary>
        public static readonly TestRunSourceType SUCCESS_CRITERIA = new TestRunSourceType("SUCCESS_CRITERIA");

        /// <summary>
        /// Constructs a custom TestRunSourceType for a value not among the defined constants.
        /// </summary>
        public TestRunSourceType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TestRunSourceType FindValue(string value)
        {
            return FindValue<TestRunSourceType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TestRunSourceType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type TestRunStatus.
    /// </summary>
    public class TestRunStatus : ConstantClass
    {
        /// <summary>
        /// Constant ERROR for TestRunStatus
        /// </summary>
        public static readonly TestRunStatus ERROR = new TestRunStatus("ERROR");

        /// <summary>
        /// Constant FAILED for TestRunStatus
        /// </summary>
        public static readonly TestRunStatus FAILED = new TestRunStatus("FAILED");

        /// <summary>
        /// Constant FAILED_TO_COMPLETE for TestRunStatus
        /// </summary>
        public static readonly TestRunStatus FAILED_TO_COMPLETE = new TestRunStatus("FAILED_TO_COMPLETE");

        /// <summary>
        /// Constant INITIALIZING for TestRunStatus
        /// </summary>
        public static readonly TestRunStatus INITIALIZING = new TestRunStatus("INITIALIZING");

        /// <summary>
        /// Constant PASSED for TestRunStatus
        /// </summary>
        public static readonly TestRunStatus PASSED = new TestRunStatus("PASSED");

        /// <summary>
        /// Constant RUNNING for TestRunStatus
        /// </summary>
        public static readonly TestRunStatus RUNNING = new TestRunStatus("RUNNING");

        /// <summary>
        /// Constant STOPPED for TestRunStatus
        /// </summary>
        public static readonly TestRunStatus STOPPED = new TestRunStatus("STOPPED");

        /// <summary>
        /// Constant STOPPING for TestRunStatus
        /// </summary>
        public static readonly TestRunStatus STOPPING = new TestRunStatus("STOPPING");

        /// <summary>
        /// Constructs a custom TestRunStatus for a value not among the defined constants.
        /// </summary>
        public TestRunStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TestRunStatus FindValue(string value)
        {
            return FindValue<TestRunStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TestRunStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type TestSourceOutcome.
    /// </summary>
    public class TestSourceOutcome : ConstantClass
    {
        /// <summary>
        /// Constant ERROR for TestSourceOutcome
        /// </summary>
        public static readonly TestSourceOutcome ERROR = new TestSourceOutcome("ERROR");

        /// <summary>
        /// Constant FAILED for TestSourceOutcome
        /// </summary>
        public static readonly TestSourceOutcome FAILED = new TestSourceOutcome("FAILED");

        /// <summary>
        /// Constant PASSED for TestSourceOutcome
        /// </summary>
        public static readonly TestSourceOutcome PASSED = new TestSourceOutcome("PASSED");

        /// <summary>
        /// Constructs a custom TestSourceOutcome for a value not among the defined constants.
        /// </summary>
        public TestSourceOutcome(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TestSourceOutcome FindValue(string value)
        {
            return FindValue<TestSourceOutcome>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TestSourceOutcome(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type TestSourceType.
    /// </summary>
    public class TestSourceType : ConstantClass
    {
        /// <summary>
        /// Constant OBSERVABILITY for TestSourceType
        /// </summary>
        public static readonly TestSourceType OBSERVABILITY = new TestSourceType("OBSERVABILITY");

        /// <summary>
        /// Constant SUCCESS_CRITERIA for TestSourceType
        /// </summary>
        public static readonly TestSourceType SUCCESS_CRITERIA = new TestSourceType("SUCCESS_CRITERIA");

        /// <summary>
        /// Constructs a custom TestSourceType for a value not among the defined constants.
        /// </summary>
        public TestSourceType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TestSourceType FindValue(string value)
        {
            return FindValue<TestSourceType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TestSourceType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type TestTemplateEvaluationCriteria.
    /// </summary>
    public class TestTemplateEvaluationCriteria : ConstantClass
    {
        /// <summary>
        /// Constant RTO for TestTemplateEvaluationCriteria
        /// </summary>
        public static readonly TestTemplateEvaluationCriteria RTO = new TestTemplateEvaluationCriteria("RTO");

        /// <summary>
        /// Constant SUSTAINED_HEALTH for TestTemplateEvaluationCriteria
        /// </summary>
        public static readonly TestTemplateEvaluationCriteria SUSTAINED_HEALTH = new TestTemplateEvaluationCriteria("SUSTAINED_HEALTH");

        /// <summary>
        /// Constructs a custom TestTemplateEvaluationCriteria for a value not among the defined constants.
        /// </summary>
        public TestTemplateEvaluationCriteria(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TestTemplateEvaluationCriteria FindValue(string value)
        {
            return FindValue<TestTemplateEvaluationCriteria>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TestTemplateEvaluationCriteria(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type TestTemplateSource.
    /// </summary>
    public class TestTemplateSource : ConstantClass
    {
        /// <summary>
        /// Constant AWS for TestTemplateSource
        /// </summary>
        public static readonly TestTemplateSource AWS = new TestTemplateSource("AWS");

        /// <summary>
        /// Constant CROSS_ACCOUNT for TestTemplateSource
        /// </summary>
        public static readonly TestTemplateSource CROSS_ACCOUNT = new TestTemplateSource("CROSS_ACCOUNT");

        /// <summary>
        /// Constant SELF for TestTemplateSource
        /// </summary>
        public static readonly TestTemplateSource SELF = new TestTemplateSource("SELF");

        /// <summary>
        /// Constructs a custom TestTemplateSource for a value not among the defined constants.
        /// </summary>
        public TestTemplateSource(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TestTemplateSource FindValue(string value)
        {
            return FindValue<TestTemplateSource>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TestTemplateSource(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type TestTemplateTestBoundary.
    /// </summary>
    public class TestTemplateTestBoundary : ConstantClass
    {
        /// <summary>
        /// Constant AVAILABILITY_ZONE for TestTemplateTestBoundary
        /// </summary>
        public static readonly TestTemplateTestBoundary AVAILABILITY_ZONE = new TestTemplateTestBoundary("AVAILABILITY_ZONE");

        /// <summary>
        /// Constant MULTI_REGION for TestTemplateTestBoundary
        /// </summary>
        public static readonly TestTemplateTestBoundary MULTI_REGION = new TestTemplateTestBoundary("MULTI_REGION");

        /// <summary>
        /// Constant REGION for TestTemplateTestBoundary
        /// </summary>
        public static readonly TestTemplateTestBoundary REGION = new TestTemplateTestBoundary("REGION");

        /// <summary>
        /// Constructs a custom TestTemplateTestBoundary for a value not among the defined constants.
        /// </summary>
        public TestTemplateTestBoundary(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TestTemplateTestBoundary FindValue(string value)
        {
            return FindValue<TestTemplateTestBoundary>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TestTemplateTestBoundary(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type TopologyType.
    /// </summary>
    public class TopologyType : ConstantClass
    {
        /// <summary>
        /// Constant CONTAINMENT for TopologyType
        /// </summary>
        public static readonly TopologyType CONTAINMENT = new TopologyType("CONTAINMENT");

        /// <summary>
        /// Constant DATA_FLOW for TopologyType
        /// </summary>
        public static readonly TopologyType DATA_FLOW = new TopologyType("DATA_FLOW");

        /// <summary>
        /// Constant OBSERVABILITY for TopologyType
        /// </summary>
        public static readonly TopologyType OBSERVABILITY = new TopologyType("OBSERVABILITY");

        /// <summary>
        /// Constant PERMISSIONS for TopologyType
        /// </summary>
        public static readonly TopologyType PERMISSIONS = new TopologyType("PERMISSIONS");

        /// <summary>
        /// Constructs a custom TopologyType for a value not among the defined constants.
        /// </summary>
        public TopologyType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TopologyType FindValue(string value)
        {
            return FindValue<TopologyType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TopologyType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ValidationExceptionReason.
    /// </summary>
    public class ValidationExceptionReason : ConstantClass
    {
        /// <summary>
        /// Constant DUPLICATE_VALUE for ValidationExceptionReason
        /// </summary>
        public static readonly ValidationExceptionReason DUPLICATE_VALUE = new ValidationExceptionReason("DUPLICATE_VALUE");

        /// <summary>
        /// Constant INVALID_FIELD_VALUE for ValidationExceptionReason
        /// </summary>
        public static readonly ValidationExceptionReason INVALID_FIELD_VALUE = new ValidationExceptionReason("INVALID_FIELD_VALUE");

        /// <summary>
        /// Constant MISSING_REQUIRED_FIELD for ValidationExceptionReason
        /// </summary>
        public static readonly ValidationExceptionReason MISSING_REQUIRED_FIELD = new ValidationExceptionReason("MISSING_REQUIRED_FIELD");

        /// <summary>
        /// Constant OTHER for ValidationExceptionReason
        /// </summary>
        public static readonly ValidationExceptionReason OTHER = new ValidationExceptionReason("OTHER");

        /// <summary>
        /// Constructs a custom ValidationExceptionReason for a value not among the defined constants.
        /// </summary>
        public ValidationExceptionReason(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ValidationExceptionReason FindValue(string value)
        {
            return FindValue<ValidationExceptionReason>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ValidationExceptionReason(string value)
        {
            return FindValue(value);
        }
    }
}
