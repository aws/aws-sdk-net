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

namespace Amazon.DevOpsAgent
{
    /// <summary>
    /// Constants used for properties of type AgentSpacePreferenceKey.
    /// </summary>
    public class AgentSpacePreferenceKey : ConstantClass
    {
        /// <summary>
        /// Constant ElevatedActionsEnabled for AgentSpacePreferenceKey
        /// </summary>
        public static readonly AgentSpacePreferenceKey ElevatedActionsEnabled = new AgentSpacePreferenceKey("elevatedActionsEnabled");

        /// <summary>
        /// Constructs a custom AgentSpacePreferenceKey for a value not among the defined constants.
        /// </summary>
        public AgentSpacePreferenceKey(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AgentSpacePreferenceKey FindValue(string value)
        {
            return FindValue<AgentSpacePreferenceKey>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AgentSpacePreferenceKey(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AgentSpaceRelationshipType.
    /// </summary>
    public class AgentSpaceRelationshipType : ConstantClass
    {
        /// <summary>
        /// Constant Consumer for AgentSpaceRelationshipType
        /// </summary>
        public static readonly AgentSpaceRelationshipType Consumer = new AgentSpaceRelationshipType("consumer");

        /// <summary>
        /// Constant Dependency for AgentSpaceRelationshipType
        /// </summary>
        public static readonly AgentSpaceRelationshipType Dependency = new AgentSpaceRelationshipType("dependency");

        /// <summary>
        /// Constant Lead for AgentSpaceRelationshipType
        /// </summary>
        public static readonly AgentSpaceRelationshipType Lead = new AgentSpaceRelationshipType("lead");

        /// <summary>
        /// Constant Member for AgentSpaceRelationshipType
        /// </summary>
        public static readonly AgentSpaceRelationshipType Member = new AgentSpaceRelationshipType("member");

        /// <summary>
        /// Constructs a custom AgentSpaceRelationshipType for a value not among the defined constants.
        /// </summary>
        public AgentSpaceRelationshipType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AgentSpaceRelationshipType FindValue(string value)
        {
            return FindValue<AgentSpaceRelationshipType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AgentSpaceRelationshipType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ApprovalActionType.
    /// </summary>
    public class ApprovalActionType : ConstantClass
    {
        /// <summary>
        /// Constant APPROVED for ApprovalActionType
        /// </summary>
        public static readonly ApprovalActionType APPROVED = new ApprovalActionType("APPROVED");

        /// <summary>
        /// Constant REJECTED for ApprovalActionType
        /// </summary>
        public static readonly ApprovalActionType REJECTED = new ApprovalActionType("REJECTED");

        /// <summary>
        /// Constructs a custom ApprovalActionType for a value not among the defined constants.
        /// </summary>
        public ApprovalActionType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ApprovalActionType FindValue(string value)
        {
            return FindValue<ApprovalActionType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ApprovalActionType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ApprovalStatus.
    /// </summary>
    public class ApprovalStatus : ConstantClass
    {
        /// <summary>
        /// Constant APPROVED for ApprovalStatus
        /// </summary>
        public static readonly ApprovalStatus APPROVED = new ApprovalStatus("APPROVED");

        /// <summary>
        /// Constant PENDING for ApprovalStatus
        /// </summary>
        public static readonly ApprovalStatus PENDING = new ApprovalStatus("PENDING");

        /// <summary>
        /// Constant REDEEMED for ApprovalStatus
        /// </summary>
        public static readonly ApprovalStatus REDEEMED = new ApprovalStatus("REDEEMED");

        /// <summary>
        /// Constant REJECTED for ApprovalStatus
        /// </summary>
        public static readonly ApprovalStatus REJECTED = new ApprovalStatus("REJECTED");

        /// <summary>
        /// Constant REVOKED for ApprovalStatus
        /// </summary>
        public static readonly ApprovalStatus REVOKED = new ApprovalStatus("REVOKED");

        /// <summary>
        /// Constructs a custom ApprovalStatus for a value not among the defined constants.
        /// </summary>
        public ApprovalStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ApprovalStatus FindValue(string value)
        {
            return FindValue<ApprovalStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ApprovalStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AuthFlow.
    /// </summary>
    public class AuthFlow : ConstantClass
    {
        /// <summary>
        /// Constant Iam for AuthFlow
        /// </summary>
        public static readonly AuthFlow Iam = new AuthFlow("iam");

        /// <summary>
        /// Constant Idc for AuthFlow
        /// </summary>
        public static readonly AuthFlow Idc = new AuthFlow("idc");

        /// <summary>
        /// Constant Idp for AuthFlow
        /// </summary>
        public static readonly AuthFlow Idp = new AuthFlow("idp");

        /// <summary>
        /// Constructs a custom AuthFlow for a value not among the defined constants.
        /// </summary>
        public AuthFlow(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AuthFlow FindValue(string value)
        {
            return FindValue<AuthFlow>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AuthFlow(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AwsSourceMode.
    /// </summary>
    public class AwsSourceMode : ConstantClass
    {
        /// <summary>
        /// Constant Organization for AwsSourceMode
        /// </summary>
        public static readonly AwsSourceMode Organization = new AwsSourceMode("organization");

        /// <summary>
        /// Constant Standalone for AwsSourceMode
        /// </summary>
        public static readonly AwsSourceMode Standalone = new AwsSourceMode("standalone");

        /// <summary>
        /// Constructs a custom AwsSourceMode for a value not among the defined constants.
        /// </summary>
        public AwsSourceMode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AwsSourceMode FindValue(string value)
        {
            return FindValue<AwsSourceMode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AwsSourceMode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type CapabilityType.
    /// </summary>
    public class CapabilityType : ConstantClass
    {
        /// <summary>
        /// Constant CODE_CHANGE_RISK_ANALYSIS for CapabilityType
        /// </summary>
        public static readonly CapabilityType CODE_CHANGE_RISK_ANALYSIS = new CapabilityType("CODE_CHANGE_RISK_ANALYSIS");

        /// <summary>
        /// Constant CODE_CHANGE_RISK_ANALYSIS_AUTOMATED_TESTING for CapabilityType
        /// </summary>
        public static readonly CapabilityType CODE_CHANGE_RISK_ANALYSIS_AUTOMATED_TESTING = new CapabilityType("CODE_CHANGE_RISK_ANALYSIS_AUTOMATED_TESTING");

        /// <summary>
        /// Constant RELEASE_READINESS_REVIEW for CapabilityType
        /// </summary>
        public static readonly CapabilityType RELEASE_READINESS_REVIEW = new CapabilityType("RELEASE_READINESS_REVIEW");

        /// <summary>
        /// Constant RELEASE_READINESS_REVIEW_AUTOMATED_TESTING for CapabilityType
        /// </summary>
        public static readonly CapabilityType RELEASE_READINESS_REVIEW_AUTOMATED_TESTING = new CapabilityType("RELEASE_READINESS_REVIEW_AUTOMATED_TESTING");

        /// <summary>
        /// Constructs a custom CapabilityType for a value not among the defined constants.
        /// </summary>
        public CapabilityType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static CapabilityType FindValue(string value)
        {
            return FindValue<CapabilityType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator CapabilityType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ChatArchiveStatus.
    /// </summary>
    public class ChatArchiveStatus : ConstantClass
    {
        /// <summary>
        /// Constant ACTIVE for ChatArchiveStatus
        /// </summary>
        public static readonly ChatArchiveStatus ACTIVE = new ChatArchiveStatus("ACTIVE");

        /// <summary>
        /// Constant ARCHIVED for ChatArchiveStatus
        /// </summary>
        public static readonly ChatArchiveStatus ARCHIVED = new ChatArchiveStatus("ARCHIVED");

        /// <summary>
        /// Constructs a custom ChatArchiveStatus for a value not among the defined constants.
        /// </summary>
        public ChatArchiveStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ChatArchiveStatus FindValue(string value)
        {
            return FindValue<ChatArchiveStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ChatArchiveStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ConflictExceptionReason.
    /// </summary>
    public class ConflictExceptionReason : ConstantClass
    {
        /// <summary>
        /// Constant CHAT_ARCHIVED for ConflictExceptionReason
        /// </summary>
        public static readonly ConflictExceptionReason CHAT_ARCHIVED = new ConflictExceptionReason("CHAT_ARCHIVED");

        /// <summary>
        /// Constructs a custom ConflictExceptionReason for a value not among the defined constants.
        /// </summary>
        public ConflictExceptionReason(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ConflictExceptionReason FindValue(string value)
        {
            return FindValue<ConflictExceptionReason>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ConflictExceptionReason(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DayOfWeek.
    /// </summary>
    public class DayOfWeek : ConstantClass
    {
        /// <summary>
        /// Constant FRIDAY for DayOfWeek
        /// </summary>
        public static readonly DayOfWeek FRIDAY = new DayOfWeek("FRIDAY");

        /// <summary>
        /// Constant MONDAY for DayOfWeek
        /// </summary>
        public static readonly DayOfWeek MONDAY = new DayOfWeek("MONDAY");

        /// <summary>
        /// Constant SATURDAY for DayOfWeek
        /// </summary>
        public static readonly DayOfWeek SATURDAY = new DayOfWeek("SATURDAY");

        /// <summary>
        /// Constant SUNDAY for DayOfWeek
        /// </summary>
        public static readonly DayOfWeek SUNDAY = new DayOfWeek("SUNDAY");

        /// <summary>
        /// Constant THURSDAY for DayOfWeek
        /// </summary>
        public static readonly DayOfWeek THURSDAY = new DayOfWeek("THURSDAY");

        /// <summary>
        /// Constant TUESDAY for DayOfWeek
        /// </summary>
        public static readonly DayOfWeek TUESDAY = new DayOfWeek("TUESDAY");

        /// <summary>
        /// Constant WEDNESDAY for DayOfWeek
        /// </summary>
        public static readonly DayOfWeek WEDNESDAY = new DayOfWeek("WEDNESDAY");

        /// <summary>
        /// Constructs a custom DayOfWeek for a value not among the defined constants.
        /// </summary>
        public DayOfWeek(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DayOfWeek FindValue(string value)
        {
            return FindValue<DayOfWeek>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DayOfWeek(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type EventChannelType.
    /// </summary>
    public class EventChannelType : ConstantClass
    {
        /// <summary>
        /// Constant Webhook for EventChannelType
        /// </summary>
        public static readonly EventChannelType Webhook = new EventChannelType("webhook");

        /// <summary>
        /// Constructs a custom EventChannelType for a value not among the defined constants.
        /// </summary>
        public EventChannelType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static EventChannelType FindValue(string value)
        {
            return FindValue<EventChannelType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator EventChannelType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ExecutionStatus.
    /// </summary>
    public class ExecutionStatus : ConstantClass
    {
        /// <summary>
        /// Constant CANCELED for ExecutionStatus
        /// </summary>
        public static readonly ExecutionStatus CANCELED = new ExecutionStatus("CANCELED");

        /// <summary>
        /// Constant FAILED for ExecutionStatus
        /// </summary>
        public static readonly ExecutionStatus FAILED = new ExecutionStatus("FAILED");

        /// <summary>
        /// Constant RUNNING for ExecutionStatus
        /// </summary>
        public static readonly ExecutionStatus RUNNING = new ExecutionStatus("RUNNING");

        /// <summary>
        /// Constant STOPPED for ExecutionStatus
        /// </summary>
        public static readonly ExecutionStatus STOPPED = new ExecutionStatus("STOPPED");

        /// <summary>
        /// Constant TIMED_OUT for ExecutionStatus
        /// </summary>
        public static readonly ExecutionStatus TIMED_OUT = new ExecutionStatus("TIMED_OUT");

        /// <summary>
        /// Constant WAITING for ExecutionStatus
        /// </summary>
        public static readonly ExecutionStatus WAITING = new ExecutionStatus("WAITING");

        /// <summary>
        /// Constructs a custom ExecutionStatus for a value not among the defined constants.
        /// </summary>
        public ExecutionStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ExecutionStatus FindValue(string value)
        {
            return FindValue<ExecutionStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ExecutionStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type GitLabTokenType.
    /// </summary>
    public class GitLabTokenType : ConstantClass
    {
        /// <summary>
        /// Constant Group for GitLabTokenType
        /// </summary>
        public static readonly GitLabTokenType Group = new GitLabTokenType("group");

        /// <summary>
        /// Constant Personal for GitLabTokenType
        /// </summary>
        public static readonly GitLabTokenType Personal = new GitLabTokenType("personal");

        /// <summary>
        /// Constructs a custom GitLabTokenType for a value not among the defined constants.
        /// </summary>
        public GitLabTokenType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static GitLabTokenType FindValue(string value)
        {
            return FindValue<GitLabTokenType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator GitLabTokenType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type GithubRepoOwnerType.
    /// </summary>
    public class GithubRepoOwnerType : ConstantClass
    {
        /// <summary>
        /// Constant Organization for GithubRepoOwnerType
        /// </summary>
        public static readonly GithubRepoOwnerType Organization = new GithubRepoOwnerType("organization");

        /// <summary>
        /// Constant User for GithubRepoOwnerType
        /// </summary>
        public static readonly GithubRepoOwnerType User = new GithubRepoOwnerType("user");

        /// <summary>
        /// Constructs a custom GithubRepoOwnerType for a value not among the defined constants.
        /// </summary>
        public GithubRepoOwnerType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static GithubRepoOwnerType FindValue(string value)
        {
            return FindValue<GithubRepoOwnerType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator GithubRepoOwnerType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type GoalStatus.
    /// </summary>
    public class GoalStatus : ConstantClass
    {
        /// <summary>
        /// Constant ACTIVE for GoalStatus
        /// </summary>
        public static readonly GoalStatus ACTIVE = new GoalStatus("ACTIVE");

        /// <summary>
        /// Constant COMPLETE for GoalStatus
        /// </summary>
        public static readonly GoalStatus COMPLETE = new GoalStatus("COMPLETE");

        /// <summary>
        /// Constant PAUSED for GoalStatus
        /// </summary>
        public static readonly GoalStatus PAUSED = new GoalStatus("PAUSED");

        /// <summary>
        /// Constructs a custom GoalStatus for a value not among the defined constants.
        /// </summary>
        public GoalStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static GoalStatus FindValue(string value)
        {
            return FindValue<GoalStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator GoalStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type GoalType.
    /// </summary>
    public class GoalType : ConstantClass
    {
        /// <summary>
        /// Constant CUSTOMER_DEFINED for GoalType
        /// </summary>
        public static readonly GoalType CUSTOMER_DEFINED = new GoalType("CUSTOMER_DEFINED");

        /// <summary>
        /// Constant ONCALL_REPORT for GoalType
        /// </summary>
        public static readonly GoalType ONCALL_REPORT = new GoalType("ONCALL_REPORT");

        /// <summary>
        /// Constructs a custom GoalType for a value not among the defined constants.
        /// </summary>
        public GoalType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static GoalType FindValue(string value)
        {
            return FindValue<GoalType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator GoalType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type IncludedData.
    /// </summary>
    public class IncludedData : ConstantClass
    {
        /// <summary>
        /// Constant ALL_DATA for IncludedData
        /// </summary>
        public static readonly IncludedData ALL_DATA = new IncludedData("ALL_DATA");

        /// <summary>
        /// Constant METADATA_ONLY for IncludedData
        /// </summary>
        public static readonly IncludedData METADATA_ONLY = new IncludedData("METADATA_ONLY");

        /// <summary>
        /// Constructs a custom IncludedData for a value not among the defined constants.
        /// </summary>
        public IncludedData(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static IncludedData FindValue(string value)
        {
            return FindValue<IncludedData>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator IncludedData(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type IpAddressType.
    /// </summary>
    public class IpAddressType : ConstantClass
    {
        /// <summary>
        /// Constant DUAL_STACK for IpAddressType
        /// </summary>
        public static readonly IpAddressType DUAL_STACK = new IpAddressType("DUAL_STACK");

        /// <summary>
        /// Constant IPV4 for IpAddressType
        /// </summary>
        public static readonly IpAddressType IPV4 = new IpAddressType("IPV4");

        /// <summary>
        /// Constant IPV6 for IpAddressType
        /// </summary>
        public static readonly IpAddressType IPV6 = new IpAddressType("IPV6");

        /// <summary>
        /// Constructs a custom IpAddressType for a value not among the defined constants.
        /// </summary>
        public IpAddressType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static IpAddressType FindValue(string value)
        {
            return FindValue<IpAddressType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator IpAddressType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type MCPServerAuthorizationMethod.
    /// </summary>
    public class MCPServerAuthorizationMethod : ConstantClass
    {
        /// <summary>
        /// Constant ApiKey for MCPServerAuthorizationMethod
        /// </summary>
        public static readonly MCPServerAuthorizationMethod ApiKey = new MCPServerAuthorizationMethod("api-key");

        /// <summary>
        /// Constant BearerToken for MCPServerAuthorizationMethod
        /// </summary>
        public static readonly MCPServerAuthorizationMethod BearerToken = new MCPServerAuthorizationMethod("bearer-token");

        /// <summary>
        /// Constant CustomHeaders for MCPServerAuthorizationMethod
        /// </summary>
        public static readonly MCPServerAuthorizationMethod CustomHeaders = new MCPServerAuthorizationMethod("custom-headers");

        /// <summary>
        /// Constant Oauth3lo for MCPServerAuthorizationMethod
        /// </summary>
        public static readonly MCPServerAuthorizationMethod Oauth3lo = new MCPServerAuthorizationMethod("oauth-3lo");

        /// <summary>
        /// Constant OauthClientCredentials for MCPServerAuthorizationMethod
        /// </summary>
        public static readonly MCPServerAuthorizationMethod OauthClientCredentials = new MCPServerAuthorizationMethod("oauth-client-credentials");

        /// <summary>
        /// Constructs a custom MCPServerAuthorizationMethod for a value not among the defined constants.
        /// </summary>
        public MCPServerAuthorizationMethod(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static MCPServerAuthorizationMethod FindValue(string value)
        {
            return FindValue<MCPServerAuthorizationMethod>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator MCPServerAuthorizationMethod(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type MonitorAccountType.
    /// </summary>
    public class MonitorAccountType : ConstantClass
    {
        /// <summary>
        /// Constant Monitor for MonitorAccountType
        /// </summary>
        public static readonly MonitorAccountType Monitor = new MonitorAccountType("monitor");

        /// <summary>
        /// Constructs a custom MonitorAccountType for a value not among the defined constants.
        /// </summary>
        public MonitorAccountType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static MonitorAccountType FindValue(string value)
        {
            return FindValue<MonitorAccountType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator MonitorAccountType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type NewRelicRegion.
    /// </summary>
    public class NewRelicRegion : ConstantClass
    {
        /// <summary>
        /// Constant EU for NewRelicRegion
        /// </summary>
        public static readonly NewRelicRegion EU = new NewRelicRegion("EU");

        /// <summary>
        /// Constant JP for NewRelicRegion
        /// </summary>
        public static readonly NewRelicRegion JP = new NewRelicRegion("JP");

        /// <summary>
        /// Constant US for NewRelicRegion
        /// </summary>
        public static readonly NewRelicRegion US = new NewRelicRegion("US");

        /// <summary>
        /// Constructs a custom NewRelicRegion for a value not among the defined constants.
        /// </summary>
        public NewRelicRegion(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static NewRelicRegion FindValue(string value)
        {
            return FindValue<NewRelicRegion>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator NewRelicRegion(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type NotificationDeliveryStatus.
    /// </summary>
    public class NotificationDeliveryStatus : ConstantClass
    {
        /// <summary>
        /// Constant DISABLED for NotificationDeliveryStatus
        /// </summary>
        public static readonly NotificationDeliveryStatus DISABLED = new NotificationDeliveryStatus("DISABLED");

        /// <summary>
        /// Constant ENABLED for NotificationDeliveryStatus
        /// </summary>
        public static readonly NotificationDeliveryStatus ENABLED = new NotificationDeliveryStatus("ENABLED");

        /// <summary>
        /// Constructs a custom NotificationDeliveryStatus for a value not among the defined constants.
        /// </summary>
        public NotificationDeliveryStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static NotificationDeliveryStatus FindValue(string value)
        {
            return FindValue<NotificationDeliveryStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator NotificationDeliveryStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type NotificationFilterPriority.
    /// </summary>
    public class NotificationFilterPriority : ConstantClass
    {
        /// <summary>
        /// Constant CRITICAL for NotificationFilterPriority
        /// </summary>
        public static readonly NotificationFilterPriority CRITICAL = new NotificationFilterPriority("CRITICAL");

        /// <summary>
        /// Constant HIGH for NotificationFilterPriority
        /// </summary>
        public static readonly NotificationFilterPriority HIGH = new NotificationFilterPriority("HIGH");

        /// <summary>
        /// Constant LOW for NotificationFilterPriority
        /// </summary>
        public static readonly NotificationFilterPriority LOW = new NotificationFilterPriority("LOW");

        /// <summary>
        /// Constant MEDIUM for NotificationFilterPriority
        /// </summary>
        public static readonly NotificationFilterPriority MEDIUM = new NotificationFilterPriority("MEDIUM");

        /// <summary>
        /// Constant MINIMAL for NotificationFilterPriority
        /// </summary>
        public static readonly NotificationFilterPriority MINIMAL = new NotificationFilterPriority("MINIMAL");

        /// <summary>
        /// Constructs a custom NotificationFilterPriority for a value not among the defined constants.
        /// </summary>
        public NotificationFilterPriority(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static NotificationFilterPriority FindValue(string value)
        {
            return FindValue<NotificationFilterPriority>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator NotificationFilterPriority(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type NotificationFilterTriageOutcome.
    /// </summary>
    public class NotificationFilterTriageOutcome : ConstantClass
    {
        /// <summary>
        /// Constant LINKED for NotificationFilterTriageOutcome
        /// </summary>
        public static readonly NotificationFilterTriageOutcome LINKED = new NotificationFilterTriageOutcome("LINKED");

        /// <summary>
        /// Constant SKIPPED for NotificationFilterTriageOutcome
        /// </summary>
        public static readonly NotificationFilterTriageOutcome SKIPPED = new NotificationFilterTriageOutcome("SKIPPED");

        /// <summary>
        /// Constructs a custom NotificationFilterTriageOutcome for a value not among the defined constants.
        /// </summary>
        public NotificationFilterTriageOutcome(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static NotificationFilterTriageOutcome FindValue(string value)
        {
            return FindValue<NotificationFilterTriageOutcome>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator NotificationFilterTriageOutcome(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type OrderType.
    /// </summary>
    public class OrderType : ConstantClass
    {
        /// <summary>
        /// Constant ASC for OrderType
        /// </summary>
        public static readonly OrderType ASC = new OrderType("ASC");

        /// <summary>
        /// Constant DESC for OrderType
        /// </summary>
        public static readonly OrderType DESC = new OrderType("DESC");

        /// <summary>
        /// Constructs a custom OrderType for a value not among the defined constants.
        /// </summary>
        public OrderType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static OrderType FindValue(string value)
        {
            return FindValue<OrderType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator OrderType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type OrgSourceAccountReasonCode.
    /// </summary>
    public class OrgSourceAccountReasonCode : ConstantClass
    {
        /// <summary>
        /// Constant AccessDenied for OrgSourceAccountReasonCode
        /// </summary>
        public static readonly OrgSourceAccountReasonCode AccessDenied = new OrgSourceAccountReasonCode("accessDenied");

        /// <summary>
        /// Constant AccountNotInScope for OrgSourceAccountReasonCode
        /// </summary>
        public static readonly OrgSourceAccountReasonCode AccountNotInScope = new OrgSourceAccountReasonCode("accountNotInScope");

        /// <summary>
        /// Constant AccountSuspended for OrgSourceAccountReasonCode
        /// </summary>
        public static readonly OrgSourceAccountReasonCode AccountSuspended = new OrgSourceAccountReasonCode("accountSuspended");

        /// <summary>
        /// Constant DeploymentFailed for OrgSourceAccountReasonCode
        /// </summary>
        public static readonly OrgSourceAccountReasonCode DeploymentFailed = new OrgSourceAccountReasonCode("deploymentFailed");

        /// <summary>
        /// Constant ManagementAccountNotSupported for OrgSourceAccountReasonCode
        /// </summary>
        public static readonly OrgSourceAccountReasonCode ManagementAccountNotSupported = new OrgSourceAccountReasonCode("managementAccountNotSupported");

        /// <summary>
        /// Constant SecondaryAccountLimitExceeded for OrgSourceAccountReasonCode
        /// </summary>
        public static readonly OrgSourceAccountReasonCode SecondaryAccountLimitExceeded = new OrgSourceAccountReasonCode("secondaryAccountLimitExceeded");

        /// <summary>
        /// Constant StackInstanceInoperable for OrgSourceAccountReasonCode
        /// </summary>
        public static readonly OrgSourceAccountReasonCode StackInstanceInoperable = new OrgSourceAccountReasonCode("stackInstanceInoperable");

        /// <summary>
        /// Constructs a custom OrgSourceAccountReasonCode for a value not among the defined constants.
        /// </summary>
        public OrgSourceAccountReasonCode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static OrgSourceAccountReasonCode FindValue(string value)
        {
            return FindValue<OrgSourceAccountReasonCode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator OrgSourceAccountReasonCode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PostRegisterServiceSupportedService.
    /// </summary>
    public class PostRegisterServiceSupportedService : ConstantClass
    {
        /// <summary>
        /// Constant Agentspace for PostRegisterServiceSupportedService
        /// </summary>
        public static readonly PostRegisterServiceSupportedService Agentspace = new PostRegisterServiceSupportedService("agentspace");

        /// <summary>
        /// Constant Azureidentity for PostRegisterServiceSupportedService
        /// </summary>
        public static readonly PostRegisterServiceSupportedService Azureidentity = new PostRegisterServiceSupportedService("azureidentity");

        /// <summary>
        /// Constant Dynatrace for PostRegisterServiceSupportedService
        /// </summary>
        public static readonly PostRegisterServiceSupportedService Dynatrace = new PostRegisterServiceSupportedService("dynatrace");

        /// <summary>
        /// Constant EventChannel for PostRegisterServiceSupportedService
        /// </summary>
        public static readonly PostRegisterServiceSupportedService EventChannel = new PostRegisterServiceSupportedService("eventChannel");

        /// <summary>
        /// Constant Gitlab for PostRegisterServiceSupportedService
        /// </summary>
        public static readonly PostRegisterServiceSupportedService Gitlab = new PostRegisterServiceSupportedService("gitlab");

        /// <summary>
        /// Constant Mcpserver for PostRegisterServiceSupportedService
        /// </summary>
        public static readonly PostRegisterServiceSupportedService Mcpserver = new PostRegisterServiceSupportedService("mcpserver");

        /// <summary>
        /// Constant Mcpserverdatadog for PostRegisterServiceSupportedService
        /// </summary>
        public static readonly PostRegisterServiceSupportedService Mcpserverdatadog = new PostRegisterServiceSupportedService("mcpserverdatadog");

        /// <summary>
        /// Constant Mcpservergrafana for PostRegisterServiceSupportedService
        /// </summary>
        public static readonly PostRegisterServiceSupportedService Mcpservergrafana = new PostRegisterServiceSupportedService("mcpservergrafana");

        /// <summary>
        /// Constant Mcpservernewrelic for PostRegisterServiceSupportedService
        /// </summary>
        public static readonly PostRegisterServiceSupportedService Mcpservernewrelic = new PostRegisterServiceSupportedService("mcpservernewrelic");

        /// <summary>
        /// Constant Mcpserversigv4 for PostRegisterServiceSupportedService
        /// </summary>
        public static readonly PostRegisterServiceSupportedService Mcpserversigv4 = new PostRegisterServiceSupportedService("mcpserversigv4");

        /// <summary>
        /// Constant Mcpserversplunk for PostRegisterServiceSupportedService
        /// </summary>
        public static readonly PostRegisterServiceSupportedService Mcpserversplunk = new PostRegisterServiceSupportedService("mcpserversplunk");

        /// <summary>
        /// Constant Pagerduty for PostRegisterServiceSupportedService
        /// </summary>
        public static readonly PostRegisterServiceSupportedService Pagerduty = new PostRegisterServiceSupportedService("pagerduty");

        /// <summary>
        /// Constant Remoteagent for PostRegisterServiceSupportedService
        /// </summary>
        public static readonly PostRegisterServiceSupportedService Remoteagent = new PostRegisterServiceSupportedService("remoteagent");

        /// <summary>
        /// Constant Remoteagentsigv4 for PostRegisterServiceSupportedService
        /// </summary>
        public static readonly PostRegisterServiceSupportedService Remoteagentsigv4 = new PostRegisterServiceSupportedService("remoteagentsigv4");

        /// <summary>
        /// Constant Servicenow for PostRegisterServiceSupportedService
        /// </summary>
        public static readonly PostRegisterServiceSupportedService Servicenow = new PostRegisterServiceSupportedService("servicenow");

        /// <summary>
        /// Constructs a custom PostRegisterServiceSupportedService for a value not among the defined constants.
        /// </summary>
        public PostRegisterServiceSupportedService(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PostRegisterServiceSupportedService FindValue(string value)
        {
            return FindValue<PostRegisterServiceSupportedService>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PostRegisterServiceSupportedService(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type Priority.
    /// </summary>
    public class Priority : ConstantClass
    {
        /// <summary>
        /// Constant CRITICAL for Priority
        /// </summary>
        public static readonly Priority CRITICAL = new Priority("CRITICAL");

        /// <summary>
        /// Constant HIGH for Priority
        /// </summary>
        public static readonly Priority HIGH = new Priority("HIGH");

        /// <summary>
        /// Constant LOW for Priority
        /// </summary>
        public static readonly Priority LOW = new Priority("LOW");

        /// <summary>
        /// Constant MEDIUM for Priority
        /// </summary>
        public static readonly Priority MEDIUM = new Priority("MEDIUM");

        /// <summary>
        /// Constant MINIMAL for Priority
        /// </summary>
        public static readonly Priority MINIMAL = new Priority("MINIMAL");

        /// <summary>
        /// Constructs a custom Priority for a value not among the defined constants.
        /// </summary>
        public Priority(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static Priority FindValue(string value)
        {
            return FindValue<Priority>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator Priority(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PrivateConnectionStatus.
    /// </summary>
    public class PrivateConnectionStatus : ConstantClass
    {
        /// <summary>
        /// Constant ACTIVE for PrivateConnectionStatus
        /// </summary>
        public static readonly PrivateConnectionStatus ACTIVE = new PrivateConnectionStatus("ACTIVE");

        /// <summary>
        /// Constant CREATE_FAILED for PrivateConnectionStatus
        /// </summary>
        public static readonly PrivateConnectionStatus CREATE_FAILED = new PrivateConnectionStatus("CREATE_FAILED");

        /// <summary>
        /// Constant CREATE_IN_PROGRESS for PrivateConnectionStatus
        /// </summary>
        public static readonly PrivateConnectionStatus CREATE_IN_PROGRESS = new PrivateConnectionStatus("CREATE_IN_PROGRESS");

        /// <summary>
        /// Constant DELETE_FAILED for PrivateConnectionStatus
        /// </summary>
        public static readonly PrivateConnectionStatus DELETE_FAILED = new PrivateConnectionStatus("DELETE_FAILED");

        /// <summary>
        /// Constant DELETE_IN_PROGRESS for PrivateConnectionStatus
        /// </summary>
        public static readonly PrivateConnectionStatus DELETE_IN_PROGRESS = new PrivateConnectionStatus("DELETE_IN_PROGRESS");

        /// <summary>
        /// Constructs a custom PrivateConnectionStatus for a value not among the defined constants.
        /// </summary>
        public PrivateConnectionStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PrivateConnectionStatus FindValue(string value)
        {
            return FindValue<PrivateConnectionStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PrivateConnectionStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PrivateConnectionType.
    /// </summary>
    public class PrivateConnectionType : ConstantClass
    {
        /// <summary>
        /// Constant SELF_MANAGED for PrivateConnectionType
        /// </summary>
        public static readonly PrivateConnectionType SELF_MANAGED = new PrivateConnectionType("SELF_MANAGED");

        /// <summary>
        /// Constant SERVICE_MANAGED for PrivateConnectionType
        /// </summary>
        public static readonly PrivateConnectionType SERVICE_MANAGED = new PrivateConnectionType("SERVICE_MANAGED");

        /// <summary>
        /// Constructs a custom PrivateConnectionType for a value not among the defined constants.
        /// </summary>
        public PrivateConnectionType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PrivateConnectionType FindValue(string value)
        {
            return FindValue<PrivateConnectionType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PrivateConnectionType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type RecommendationPriority.
    /// </summary>
    public class RecommendationPriority : ConstantClass
    {
        /// <summary>
        /// Constant HIGH for RecommendationPriority
        /// </summary>
        public static readonly RecommendationPriority HIGH = new RecommendationPriority("HIGH");

        /// <summary>
        /// Constant LOW for RecommendationPriority
        /// </summary>
        public static readonly RecommendationPriority LOW = new RecommendationPriority("LOW");

        /// <summary>
        /// Constant MEDIUM for RecommendationPriority
        /// </summary>
        public static readonly RecommendationPriority MEDIUM = new RecommendationPriority("MEDIUM");

        /// <summary>
        /// Constructs a custom RecommendationPriority for a value not among the defined constants.
        /// </summary>
        public RecommendationPriority(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RecommendationPriority FindValue(string value)
        {
            return FindValue<RecommendationPriority>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RecommendationPriority(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type RecommendationStatus.
    /// </summary>
    public class RecommendationStatus : ConstantClass
    {
        /// <summary>
        /// Constant ACCEPTED for RecommendationStatus
        /// </summary>
        public static readonly RecommendationStatus ACCEPTED = new RecommendationStatus("ACCEPTED");

        /// <summary>
        /// Constant CLOSED for RecommendationStatus
        /// </summary>
        public static readonly RecommendationStatus CLOSED = new RecommendationStatus("CLOSED");

        /// <summary>
        /// Constant COMPLETED for RecommendationStatus
        /// </summary>
        public static readonly RecommendationStatus COMPLETED = new RecommendationStatus("COMPLETED");

        /// <summary>
        /// Constant PROPOSED for RecommendationStatus
        /// </summary>
        public static readonly RecommendationStatus PROPOSED = new RecommendationStatus("PROPOSED");

        /// <summary>
        /// Constant REJECTED for RecommendationStatus
        /// </summary>
        public static readonly RecommendationStatus REJECTED = new RecommendationStatus("REJECTED");

        /// <summary>
        /// Constant UPDATE_IN_PROGRESS for RecommendationStatus
        /// </summary>
        public static readonly RecommendationStatus UPDATE_IN_PROGRESS = new RecommendationStatus("UPDATE_IN_PROGRESS");

        /// <summary>
        /// Constructs a custom RecommendationStatus for a value not among the defined constants.
        /// </summary>
        public RecommendationStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RecommendationStatus FindValue(string value)
        {
            return FindValue<RecommendationStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RecommendationStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type RemoteAgentAuthorizationMethod.
    /// </summary>
    public class RemoteAgentAuthorizationMethod : ConstantClass
    {
        /// <summary>
        /// Constant ApiKey for RemoteAgentAuthorizationMethod
        /// </summary>
        public static readonly RemoteAgentAuthorizationMethod ApiKey = new RemoteAgentAuthorizationMethod("api-key");

        /// <summary>
        /// Constant BearerToken for RemoteAgentAuthorizationMethod
        /// </summary>
        public static readonly RemoteAgentAuthorizationMethod BearerToken = new RemoteAgentAuthorizationMethod("bearer-token");

        /// <summary>
        /// Constant OauthClientCredentials for RemoteAgentAuthorizationMethod
        /// </summary>
        public static readonly RemoteAgentAuthorizationMethod OauthClientCredentials = new RemoteAgentAuthorizationMethod("oauth-client-credentials");

        /// <summary>
        /// Constructs a custom RemoteAgentAuthorizationMethod for a value not among the defined constants.
        /// </summary>
        public RemoteAgentAuthorizationMethod(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RemoteAgentAuthorizationMethod FindValue(string value)
        {
            return FindValue<RemoteAgentAuthorizationMethod>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RemoteAgentAuthorizationMethod(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ResourceConfigDnsResolution.
    /// </summary>
    public class ResourceConfigDnsResolution : ConstantClass
    {
        /// <summary>
        /// Constant IN_VPC for ResourceConfigDnsResolution
        /// </summary>
        public static readonly ResourceConfigDnsResolution IN_VPC = new ResourceConfigDnsResolution("IN_VPC");

        /// <summary>
        /// Constant PUBLIC for ResourceConfigDnsResolution
        /// </summary>
        public static readonly ResourceConfigDnsResolution PUBLIC = new ResourceConfigDnsResolution("PUBLIC");

        /// <summary>
        /// Constructs a custom ResourceConfigDnsResolution for a value not among the defined constants.
        /// </summary>
        public ResourceConfigDnsResolution(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ResourceConfigDnsResolution FindValue(string value)
        {
            return FindValue<ResourceConfigDnsResolution>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ResourceConfigDnsResolution(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SchedulerState.
    /// </summary>
    public class SchedulerState : ConstantClass
    {
        /// <summary>
        /// Constant DISABLED for SchedulerState
        /// </summary>
        public static readonly SchedulerState DISABLED = new SchedulerState("DISABLED");

        /// <summary>
        /// Constant ENABLED for SchedulerState
        /// </summary>
        public static readonly SchedulerState ENABLED = new SchedulerState("ENABLED");

        /// <summary>
        /// Constructs a custom SchedulerState for a value not among the defined constants.
        /// </summary>
        public SchedulerState(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SchedulerState FindValue(string value)
        {
            return FindValue<SchedulerState>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SchedulerState(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type Service.
    /// </summary>
    public class Service : ConstantClass
    {
        /// <summary>
        /// Constant Agentspace for Service
        /// </summary>
        public static readonly Service Agentspace = new Service("agentspace");

        /// <summary>
        /// Constant Azure for Service
        /// </summary>
        public static readonly Service Azure = new Service("azure");

        /// <summary>
        /// Constant Azuredevops for Service
        /// </summary>
        public static readonly Service Azuredevops = new Service("azuredevops");

        /// <summary>
        /// Constant Azureidentity for Service
        /// </summary>
        public static readonly Service Azureidentity = new Service("azureidentity");

        /// <summary>
        /// Constant Dynatrace for Service
        /// </summary>
        public static readonly Service Dynatrace = new Service("dynatrace");

        /// <summary>
        /// Constant EventChannel for Service
        /// </summary>
        public static readonly Service EventChannel = new Service("eventChannel");

        /// <summary>
        /// Constant Github for Service
        /// </summary>
        public static readonly Service Github = new Service("github");

        /// <summary>
        /// Constant Gitlab for Service
        /// </summary>
        public static readonly Service Gitlab = new Service("gitlab");

        /// <summary>
        /// Constant Mcpserver for Service
        /// </summary>
        public static readonly Service Mcpserver = new Service("mcpserver");

        /// <summary>
        /// Constant Mcpserverdatadog for Service
        /// </summary>
        public static readonly Service Mcpserverdatadog = new Service("mcpserverdatadog");

        /// <summary>
        /// Constant Mcpservergrafana for Service
        /// </summary>
        public static readonly Service Mcpservergrafana = new Service("mcpservergrafana");

        /// <summary>
        /// Constant Mcpservernewrelic for Service
        /// </summary>
        public static readonly Service Mcpservernewrelic = new Service("mcpservernewrelic");

        /// <summary>
        /// Constant Mcpserversigv4 for Service
        /// </summary>
        public static readonly Service Mcpserversigv4 = new Service("mcpserversigv4");

        /// <summary>
        /// Constant Mcpserversplunk for Service
        /// </summary>
        public static readonly Service Mcpserversplunk = new Service("mcpserversplunk");

        /// <summary>
        /// Constant Msteams for Service
        /// </summary>
        public static readonly Service Msteams = new Service("msteams");

        /// <summary>
        /// Constant Pagerduty for Service
        /// </summary>
        public static readonly Service Pagerduty = new Service("pagerduty");

        /// <summary>
        /// Constant Remoteagent for Service
        /// </summary>
        public static readonly Service Remoteagent = new Service("remoteagent");

        /// <summary>
        /// Constant Remoteagentsigv4 for Service
        /// </summary>
        public static readonly Service Remoteagentsigv4 = new Service("remoteagentsigv4");

        /// <summary>
        /// Constant Servicenow for Service
        /// </summary>
        public static readonly Service Servicenow = new Service("servicenow");

        /// <summary>
        /// Constant Slack for Service
        /// </summary>
        public static readonly Service Slack = new Service("slack");

        /// <summary>
        /// Constructs a custom Service for a value not among the defined constants.
        /// </summary>
        public Service(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static Service FindValue(string value)
        {
            return FindValue<Service>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator Service(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SourceAccountType.
    /// </summary>
    public class SourceAccountType : ConstantClass
    {
        /// <summary>
        /// Constant Source for SourceAccountType
        /// </summary>
        public static readonly SourceAccountType Source = new SourceAccountType("source");

        /// <summary>
        /// Constructs a custom SourceAccountType for a value not among the defined constants.
        /// </summary>
        public SourceAccountType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SourceAccountType FindValue(string value)
        {
            return FindValue<SourceAccountType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SourceAccountType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type TaskSortField.
    /// </summary>
    public class TaskSortField : ConstantClass
    {
        /// <summary>
        /// Constant CREATED_AT for TaskSortField
        /// </summary>
        public static readonly TaskSortField CREATED_AT = new TaskSortField("CREATED_AT");

        /// <summary>
        /// Constant PRIORITY for TaskSortField
        /// </summary>
        public static readonly TaskSortField PRIORITY = new TaskSortField("PRIORITY");

        /// <summary>
        /// Constructs a custom TaskSortField for a value not among the defined constants.
        /// </summary>
        public TaskSortField(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TaskSortField FindValue(string value)
        {
            return FindValue<TaskSortField>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TaskSortField(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type TaskSortOrder.
    /// </summary>
    public class TaskSortOrder : ConstantClass
    {
        /// <summary>
        /// Constant ASC for TaskSortOrder
        /// </summary>
        public static readonly TaskSortOrder ASC = new TaskSortOrder("ASC");

        /// <summary>
        /// Constant DESC for TaskSortOrder
        /// </summary>
        public static readonly TaskSortOrder DESC = new TaskSortOrder("DESC");

        /// <summary>
        /// Constructs a custom TaskSortOrder for a value not among the defined constants.
        /// </summary>
        public TaskSortOrder(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TaskSortOrder FindValue(string value)
        {
            return FindValue<TaskSortOrder>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TaskSortOrder(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type TaskStatus.
    /// </summary>
    public class TaskStatus : ConstantClass
    {
        /// <summary>
        /// Constant CANCELED for TaskStatus
        /// </summary>
        public static readonly TaskStatus CANCELED = new TaskStatus("CANCELED");

        /// <summary>
        /// Constant COMPLETED for TaskStatus
        /// </summary>
        public static readonly TaskStatus COMPLETED = new TaskStatus("COMPLETED");

        /// <summary>
        /// Constant FAILED for TaskStatus
        /// </summary>
        public static readonly TaskStatus FAILED = new TaskStatus("FAILED");

        /// <summary>
        /// Constant IN_PROGRESS for TaskStatus
        /// </summary>
        public static readonly TaskStatus IN_PROGRESS = new TaskStatus("IN_PROGRESS");

        /// <summary>
        /// Constant LINKED for TaskStatus
        /// </summary>
        public static readonly TaskStatus LINKED = new TaskStatus("LINKED");

        /// <summary>
        /// Constant PENDING_CUSTOMER_APPROVAL for TaskStatus
        /// </summary>
        public static readonly TaskStatus PENDING_CUSTOMER_APPROVAL = new TaskStatus("PENDING_CUSTOMER_APPROVAL");

        /// <summary>
        /// Constant PENDING_START for TaskStatus
        /// </summary>
        public static readonly TaskStatus PENDING_START = new TaskStatus("PENDING_START");

        /// <summary>
        /// Constant PENDING_TRIAGE for TaskStatus
        /// </summary>
        public static readonly TaskStatus PENDING_TRIAGE = new TaskStatus("PENDING_TRIAGE");

        /// <summary>
        /// Constant SKIPPED for TaskStatus
        /// </summary>
        public static readonly TaskStatus SKIPPED = new TaskStatus("SKIPPED");

        /// <summary>
        /// Constant TIMED_OUT for TaskStatus
        /// </summary>
        public static readonly TaskStatus TIMED_OUT = new TaskStatus("TIMED_OUT");

        /// <summary>
        /// Constant WAITING for TaskStatus
        /// </summary>
        public static readonly TaskStatus WAITING = new TaskStatus("WAITING");

        /// <summary>
        /// Constructs a custom TaskStatus for a value not among the defined constants.
        /// </summary>
        public TaskStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TaskStatus FindValue(string value)
        {
            return FindValue<TaskStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TaskStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type TaskType.
    /// </summary>
    public class TaskType : ConstantClass
    {
        /// <summary>
        /// Constant CODE_CHANGE_RISK_ANALYSIS for TaskType
        /// </summary>
        public static readonly TaskType CODE_CHANGE_RISK_ANALYSIS = new TaskType("CODE_CHANGE_RISK_ANALYSIS");

        /// <summary>
        /// Constant EVALUATION for TaskType
        /// </summary>
        public static readonly TaskType EVALUATION = new TaskType("EVALUATION");

        /// <summary>
        /// Constant INVESTIGATION for TaskType
        /// </summary>
        public static readonly TaskType INVESTIGATION = new TaskType("INVESTIGATION");

        /// <summary>
        /// Constant RELEASE_READINESS_REVIEW for TaskType
        /// </summary>
        public static readonly TaskType RELEASE_READINESS_REVIEW = new TaskType("RELEASE_READINESS_REVIEW");

        /// <summary>
        /// Constant RELEASE_TESTING for TaskType
        /// </summary>
        public static readonly TaskType RELEASE_TESTING = new TaskType("RELEASE_TESTING");

        /// <summary>
        /// Constructs a custom TaskType for a value not among the defined constants.
        /// </summary>
        public TaskType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TaskType FindValue(string value)
        {
            return FindValue<TaskType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TaskType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ToolClassification.
    /// </summary>
    public class ToolClassification : ConstantClass
    {
        /// <summary>
        /// Constant DESTRUCTIVE for ToolClassification
        /// </summary>
        public static readonly ToolClassification DESTRUCTIVE = new ToolClassification("DESTRUCTIVE");

        /// <summary>
        /// Constant MUTATIVE for ToolClassification
        /// </summary>
        public static readonly ToolClassification MUTATIVE = new ToolClassification("MUTATIVE");

        /// <summary>
        /// Constant READ_ONLY for ToolClassification
        /// </summary>
        public static readonly ToolClassification READ_ONLY = new ToolClassification("READ_ONLY");

        /// <summary>
        /// Constructs a custom ToolClassification for a value not among the defined constants.
        /// </summary>
        public ToolClassification(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ToolClassification FindValue(string value)
        {
            return FindValue<ToolClassification>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ToolClassification(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type TriggerEvent.
    /// </summary>
    public class TriggerEvent : ConstantClass
    {
        /// <summary>
        /// Constant PULL_REQUEST_DRAFT for TriggerEvent
        /// </summary>
        public static readonly TriggerEvent PULL_REQUEST_DRAFT = new TriggerEvent("PULL_REQUEST_DRAFT");

        /// <summary>
        /// Constant PULL_REQUEST_READY_FOR_REVIEW for TriggerEvent
        /// </summary>
        public static readonly TriggerEvent PULL_REQUEST_READY_FOR_REVIEW = new TriggerEvent("PULL_REQUEST_READY_FOR_REVIEW");

        /// <summary>
        /// Constructs a custom TriggerEvent for a value not among the defined constants.
        /// </summary>
        public TriggerEvent(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TriggerEvent FindValue(string value)
        {
            return FindValue<TriggerEvent>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TriggerEvent(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type UserType.
    /// </summary>
    public class UserType : ConstantClass
    {
        /// <summary>
        /// Constant IAM for UserType
        /// </summary>
        public static readonly UserType IAM = new UserType("IAM");

        /// <summary>
        /// Constant IDC for UserType
        /// </summary>
        public static readonly UserType IDC = new UserType("IDC");

        /// <summary>
        /// Constant IDP for UserType
        /// </summary>
        public static readonly UserType IDP = new UserType("IDP");

        /// <summary>
        /// Constructs a custom UserType for a value not among the defined constants.
        /// </summary>
        public UserType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static UserType FindValue(string value)
        {
            return FindValue<UserType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator UserType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ValidationStatus.
    /// </summary>
    public class ValidationStatus : ConstantClass
    {
        /// <summary>
        /// Constant Invalid for ValidationStatus
        /// </summary>
        public static readonly ValidationStatus Invalid = new ValidationStatus("invalid");

        /// <summary>
        /// Constant PendingConfirmation for ValidationStatus
        /// </summary>
        public static readonly ValidationStatus PendingConfirmation = new ValidationStatus("pending-confirmation");

        /// <summary>
        /// Constant Valid for ValidationStatus
        /// </summary>
        public static readonly ValidationStatus Valid = new ValidationStatus("valid");

        /// <summary>
        /// Constructs a custom ValidationStatus for a value not among the defined constants.
        /// </summary>
        public ValidationStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ValidationStatus FindValue(string value)
        {
            return FindValue<ValidationStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ValidationStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type WebhookType.
    /// </summary>
    public class WebhookType : ConstantClass
    {
        /// <summary>
        /// Constant Apikey for WebhookType
        /// </summary>
        public static readonly WebhookType Apikey = new WebhookType("apikey");

        /// <summary>
        /// Constant Gitlab for WebhookType
        /// </summary>
        public static readonly WebhookType Gitlab = new WebhookType("gitlab");

        /// <summary>
        /// Constant Hmac for WebhookType
        /// </summary>
        public static readonly WebhookType Hmac = new WebhookType("hmac");

        /// <summary>
        /// Constant Pagerduty for WebhookType
        /// </summary>
        public static readonly WebhookType Pagerduty = new WebhookType("pagerduty");

        /// <summary>
        /// Constructs a custom WebhookType for a value not among the defined constants.
        /// </summary>
        public WebhookType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static WebhookType FindValue(string value)
        {
            return FindValue<WebhookType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator WebhookType(string value)
        {
            return FindValue(value);
        }
    }
}
