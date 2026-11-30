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

namespace Amazon.QConnect
{
    /// <summary>
    /// Constants used for properties of type AIAgentAssociationConfigurationType.
    /// </summary>
    public class AIAgentAssociationConfigurationType : ConstantClass
    {
        /// <summary>
        /// Constant KNOWLEDGE_BASE for AIAgentAssociationConfigurationType
        /// </summary>
        public static readonly AIAgentAssociationConfigurationType KNOWLEDGE_BASE = new AIAgentAssociationConfigurationType("KNOWLEDGE_BASE");

        /// <summary>
        /// Constructs a custom AIAgentAssociationConfigurationType for a value not among the defined constants.
        /// </summary>
        public AIAgentAssociationConfigurationType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AIAgentAssociationConfigurationType FindValue(string value)
        {
            return FindValue<AIAgentAssociationConfigurationType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AIAgentAssociationConfigurationType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AIAgentType.
    /// </summary>
    public class AIAgentType : ConstantClass
    {
        /// <summary>
        /// Constant ANSWER_RECOMMENDATION for AIAgentType
        /// </summary>
        public static readonly AIAgentType ANSWER_RECOMMENDATION = new AIAgentType("ANSWER_RECOMMENDATION");

        /// <summary>
        /// Constant CASE_SUMMARIZATION for AIAgentType
        /// </summary>
        public static readonly AIAgentType CASE_SUMMARIZATION = new AIAgentType("CASE_SUMMARIZATION");

        /// <summary>
        /// Constant EMAIL_GENERATIVE_ANSWER for AIAgentType
        /// </summary>
        public static readonly AIAgentType EMAIL_GENERATIVE_ANSWER = new AIAgentType("EMAIL_GENERATIVE_ANSWER");

        /// <summary>
        /// Constant EMAIL_OVERVIEW for AIAgentType
        /// </summary>
        public static readonly AIAgentType EMAIL_OVERVIEW = new AIAgentType("EMAIL_OVERVIEW");

        /// <summary>
        /// Constant EMAIL_RESPONSE for AIAgentType
        /// </summary>
        public static readonly AIAgentType EMAIL_RESPONSE = new AIAgentType("EMAIL_RESPONSE");

        /// <summary>
        /// Constant MANUAL_SEARCH for AIAgentType
        /// </summary>
        public static readonly AIAgentType MANUAL_SEARCH = new AIAgentType("MANUAL_SEARCH");

        /// <summary>
        /// Constant NOTE_TAKING for AIAgentType
        /// </summary>
        public static readonly AIAgentType NOTE_TAKING = new AIAgentType("NOTE_TAKING");

        /// <summary>
        /// Constant ORCHESTRATION for AIAgentType
        /// </summary>
        public static readonly AIAgentType ORCHESTRATION = new AIAgentType("ORCHESTRATION");

        /// <summary>
        /// Constant SELF_SERVICE for AIAgentType
        /// </summary>
        public static readonly AIAgentType SELF_SERVICE = new AIAgentType("SELF_SERVICE");

        /// <summary>
        /// Constructs a custom AIAgentType for a value not among the defined constants.
        /// </summary>
        public AIAgentType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AIAgentType FindValue(string value)
        {
            return FindValue<AIAgentType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AIAgentType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AIPromptAPIFormat.
    /// </summary>
    public class AIPromptAPIFormat : ConstantClass
    {
        /// <summary>
        /// Constant ANTHROPIC_CLAUDE_MESSAGES for AIPromptAPIFormat
        /// </summary>
        public static readonly AIPromptAPIFormat ANTHROPIC_CLAUDE_MESSAGES = new AIPromptAPIFormat("ANTHROPIC_CLAUDE_MESSAGES");

        /// <summary>
        /// Constant ANTHROPIC_CLAUDE_TEXT_COMPLETIONS for AIPromptAPIFormat
        /// </summary>
        public static readonly AIPromptAPIFormat ANTHROPIC_CLAUDE_TEXT_COMPLETIONS = new AIPromptAPIFormat("ANTHROPIC_CLAUDE_TEXT_COMPLETIONS");

        /// <summary>
        /// Constant MESSAGES for AIPromptAPIFormat
        /// </summary>
        public static readonly AIPromptAPIFormat MESSAGES = new AIPromptAPIFormat("MESSAGES");

        /// <summary>
        /// Constant TEXT_COMPLETIONS for AIPromptAPIFormat
        /// </summary>
        public static readonly AIPromptAPIFormat TEXT_COMPLETIONS = new AIPromptAPIFormat("TEXT_COMPLETIONS");

        /// <summary>
        /// Constructs a custom AIPromptAPIFormat for a value not among the defined constants.
        /// </summary>
        public AIPromptAPIFormat(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AIPromptAPIFormat FindValue(string value)
        {
            return FindValue<AIPromptAPIFormat>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AIPromptAPIFormat(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AIPromptTemplateType.
    /// </summary>
    public class AIPromptTemplateType : ConstantClass
    {
        /// <summary>
        /// Constant TEXT for AIPromptTemplateType
        /// </summary>
        public static readonly AIPromptTemplateType TEXT = new AIPromptTemplateType("TEXT");

        /// <summary>
        /// Constructs a custom AIPromptTemplateType for a value not among the defined constants.
        /// </summary>
        public AIPromptTemplateType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AIPromptTemplateType FindValue(string value)
        {
            return FindValue<AIPromptTemplateType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AIPromptTemplateType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AIPromptType.
    /// </summary>
    public class AIPromptType : ConstantClass
    {
        /// <summary>
        /// Constant ANSWER_GENERATION for AIPromptType
        /// </summary>
        public static readonly AIPromptType ANSWER_GENERATION = new AIPromptType("ANSWER_GENERATION");

        /// <summary>
        /// Constant CASE_SUMMARIZATION for AIPromptType
        /// </summary>
        public static readonly AIPromptType CASE_SUMMARIZATION = new AIPromptType("CASE_SUMMARIZATION");

        /// <summary>
        /// Constant EMAIL_GENERATIVE_ANSWER for AIPromptType
        /// </summary>
        public static readonly AIPromptType EMAIL_GENERATIVE_ANSWER = new AIPromptType("EMAIL_GENERATIVE_ANSWER");

        /// <summary>
        /// Constant EMAIL_OVERVIEW for AIPromptType
        /// </summary>
        public static readonly AIPromptType EMAIL_OVERVIEW = new AIPromptType("EMAIL_OVERVIEW");

        /// <summary>
        /// Constant EMAIL_QUERY_REFORMULATION for AIPromptType
        /// </summary>
        public static readonly AIPromptType EMAIL_QUERY_REFORMULATION = new AIPromptType("EMAIL_QUERY_REFORMULATION");

        /// <summary>
        /// Constant EMAIL_RESPONSE for AIPromptType
        /// </summary>
        public static readonly AIPromptType EMAIL_RESPONSE = new AIPromptType("EMAIL_RESPONSE");

        /// <summary>
        /// Constant INTENT_LABELING_GENERATION for AIPromptType
        /// </summary>
        public static readonly AIPromptType INTENT_LABELING_GENERATION = new AIPromptType("INTENT_LABELING_GENERATION");

        /// <summary>
        /// Constant NOTE_TAKING for AIPromptType
        /// </summary>
        public static readonly AIPromptType NOTE_TAKING = new AIPromptType("NOTE_TAKING");

        /// <summary>
        /// Constant ORCHESTRATION for AIPromptType
        /// </summary>
        public static readonly AIPromptType ORCHESTRATION = new AIPromptType("ORCHESTRATION");

        /// <summary>
        /// Constant QUERY_REFORMULATION for AIPromptType
        /// </summary>
        public static readonly AIPromptType QUERY_REFORMULATION = new AIPromptType("QUERY_REFORMULATION");

        /// <summary>
        /// Constant SELF_SERVICE_ANSWER_GENERATION for AIPromptType
        /// </summary>
        public static readonly AIPromptType SELF_SERVICE_ANSWER_GENERATION = new AIPromptType("SELF_SERVICE_ANSWER_GENERATION");

        /// <summary>
        /// Constant SELF_SERVICE_PRE_PROCESSING for AIPromptType
        /// </summary>
        public static readonly AIPromptType SELF_SERVICE_PRE_PROCESSING = new AIPromptType("SELF_SERVICE_PRE_PROCESSING");

        /// <summary>
        /// Constructs a custom AIPromptType for a value not among the defined constants.
        /// </summary>
        public AIPromptType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AIPromptType FindValue(string value)
        {
            return FindValue<AIPromptType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AIPromptType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AssistantCapabilityType.
    /// </summary>
    public class AssistantCapabilityType : ConstantClass
    {
        /// <summary>
        /// Constant V1 for AssistantCapabilityType
        /// </summary>
        public static readonly AssistantCapabilityType V1 = new AssistantCapabilityType("V1");

        /// <summary>
        /// Constant V2 for AssistantCapabilityType
        /// </summary>
        public static readonly AssistantCapabilityType V2 = new AssistantCapabilityType("V2");

        /// <summary>
        /// Constructs a custom AssistantCapabilityType for a value not among the defined constants.
        /// </summary>
        public AssistantCapabilityType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AssistantCapabilityType FindValue(string value)
        {
            return FindValue<AssistantCapabilityType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AssistantCapabilityType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AssistantGlobalResiliencyStatus.
    /// </summary>
    public class AssistantGlobalResiliencyStatus : ConstantClass
    {
        /// <summary>
        /// Constant DISABLED for AssistantGlobalResiliencyStatus
        /// </summary>
        public static readonly AssistantGlobalResiliencyStatus DISABLED = new AssistantGlobalResiliencyStatus("DISABLED");

        /// <summary>
        /// Constant ENABLED for AssistantGlobalResiliencyStatus
        /// </summary>
        public static readonly AssistantGlobalResiliencyStatus ENABLED = new AssistantGlobalResiliencyStatus("ENABLED");

        /// <summary>
        /// Constructs a custom AssistantGlobalResiliencyStatus for a value not among the defined constants.
        /// </summary>
        public AssistantGlobalResiliencyStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AssistantGlobalResiliencyStatus FindValue(string value)
        {
            return FindValue<AssistantGlobalResiliencyStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AssistantGlobalResiliencyStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AssistantStatus.
    /// </summary>
    public class AssistantStatus : ConstantClass
    {
        /// <summary>
        /// Constant ACTIVE for AssistantStatus
        /// </summary>
        public static readonly AssistantStatus ACTIVE = new AssistantStatus("ACTIVE");

        /// <summary>
        /// Constant CREATE_FAILED for AssistantStatus
        /// </summary>
        public static readonly AssistantStatus CREATE_FAILED = new AssistantStatus("CREATE_FAILED");

        /// <summary>
        /// Constant CREATE_IN_PROGRESS for AssistantStatus
        /// </summary>
        public static readonly AssistantStatus CREATE_IN_PROGRESS = new AssistantStatus("CREATE_IN_PROGRESS");

        /// <summary>
        /// Constant DELETED for AssistantStatus
        /// </summary>
        public static readonly AssistantStatus DELETED = new AssistantStatus("DELETED");

        /// <summary>
        /// Constant DELETE_FAILED for AssistantStatus
        /// </summary>
        public static readonly AssistantStatus DELETE_FAILED = new AssistantStatus("DELETE_FAILED");

        /// <summary>
        /// Constant DELETE_IN_PROGRESS for AssistantStatus
        /// </summary>
        public static readonly AssistantStatus DELETE_IN_PROGRESS = new AssistantStatus("DELETE_IN_PROGRESS");

        /// <summary>
        /// Constructs a custom AssistantStatus for a value not among the defined constants.
        /// </summary>
        public AssistantStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AssistantStatus FindValue(string value)
        {
            return FindValue<AssistantStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AssistantStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AssistantType.
    /// </summary>
    public class AssistantType : ConstantClass
    {
        /// <summary>
        /// Constant AGENT for AssistantType
        /// </summary>
        public static readonly AssistantType AGENT = new AssistantType("AGENT");

        /// <summary>
        /// Constructs a custom AssistantType for a value not among the defined constants.
        /// </summary>
        public AssistantType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AssistantType FindValue(string value)
        {
            return FindValue<AssistantType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AssistantType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AssociationType.
    /// </summary>
    public class AssociationType : ConstantClass
    {
        /// <summary>
        /// Constant EXTERNAL_BEDROCK_KNOWLEDGE_BASE for AssociationType
        /// </summary>
        public static readonly AssociationType EXTERNAL_BEDROCK_KNOWLEDGE_BASE = new AssociationType("EXTERNAL_BEDROCK_KNOWLEDGE_BASE");

        /// <summary>
        /// Constant KNOWLEDGE_BASE for AssociationType
        /// </summary>
        public static readonly AssociationType KNOWLEDGE_BASE = new AssociationType("KNOWLEDGE_BASE");

        /// <summary>
        /// Constructs a custom AssociationType for a value not among the defined constants.
        /// </summary>
        public AssociationType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AssociationType FindValue(string value)
        {
            return FindValue<AssociationType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AssociationType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ChannelSubtype.
    /// </summary>
    public class ChannelSubtype : ConstantClass
    {
        /// <summary>
        /// Constant EMAIL for ChannelSubtype
        /// </summary>
        public static readonly ChannelSubtype EMAIL = new ChannelSubtype("EMAIL");

        /// <summary>
        /// Constant PUSH for ChannelSubtype
        /// </summary>
        public static readonly ChannelSubtype PUSH = new ChannelSubtype("PUSH");

        /// <summary>
        /// Constant SMS for ChannelSubtype
        /// </summary>
        public static readonly ChannelSubtype SMS = new ChannelSubtype("SMS");

        /// <summary>
        /// Constant WHATSAPP for ChannelSubtype
        /// </summary>
        public static readonly ChannelSubtype WHATSAPP = new ChannelSubtype("WHATSAPP");

        /// <summary>
        /// Constructs a custom ChannelSubtype for a value not among the defined constants.
        /// </summary>
        public ChannelSubtype(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ChannelSubtype FindValue(string value)
        {
            return FindValue<ChannelSubtype>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ChannelSubtype(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ChunkingStrategy.
    /// </summary>
    public class ChunkingStrategy : ConstantClass
    {
        /// <summary>
        /// Constant FIXED_SIZE for ChunkingStrategy
        /// </summary>
        public static readonly ChunkingStrategy FIXED_SIZE = new ChunkingStrategy("FIXED_SIZE");

        /// <summary>
        /// Constant HIERARCHICAL for ChunkingStrategy
        /// </summary>
        public static readonly ChunkingStrategy HIERARCHICAL = new ChunkingStrategy("HIERARCHICAL");

        /// <summary>
        /// Constant NONE for ChunkingStrategy
        /// </summary>
        public static readonly ChunkingStrategy NONE = new ChunkingStrategy("NONE");

        /// <summary>
        /// Constant SEMANTIC for ChunkingStrategy
        /// </summary>
        public static readonly ChunkingStrategy SEMANTIC = new ChunkingStrategy("SEMANTIC");

        /// <summary>
        /// Constructs a custom ChunkingStrategy for a value not among the defined constants.
        /// </summary>
        public ChunkingStrategy(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ChunkingStrategy FindValue(string value)
        {
            return FindValue<ChunkingStrategy>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ChunkingStrategy(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ContentAssociationType.
    /// </summary>
    public class ContentAssociationType : ConstantClass
    {
        /// <summary>
        /// Constant AMAZON_CONNECT_GUIDE for ContentAssociationType
        /// </summary>
        public static readonly ContentAssociationType AMAZON_CONNECT_GUIDE = new ContentAssociationType("AMAZON_CONNECT_GUIDE");

        /// <summary>
        /// Constructs a custom ContentAssociationType for a value not among the defined constants.
        /// </summary>
        public ContentAssociationType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ContentAssociationType FindValue(string value)
        {
            return FindValue<ContentAssociationType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ContentAssociationType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ContentDisposition.
    /// </summary>
    public class ContentDisposition : ConstantClass
    {
        /// <summary>
        /// Constant ATTACHMENT for ContentDisposition
        /// </summary>
        public static readonly ContentDisposition ATTACHMENT = new ContentDisposition("ATTACHMENT");

        /// <summary>
        /// Constructs a custom ContentDisposition for a value not among the defined constants.
        /// </summary>
        public ContentDisposition(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ContentDisposition FindValue(string value)
        {
            return FindValue<ContentDisposition>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ContentDisposition(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ContentStatus.
    /// </summary>
    public class ContentStatus : ConstantClass
    {
        /// <summary>
        /// Constant ACTIVE for ContentStatus
        /// </summary>
        public static readonly ContentStatus ACTIVE = new ContentStatus("ACTIVE");

        /// <summary>
        /// Constant CREATE_FAILED for ContentStatus
        /// </summary>
        public static readonly ContentStatus CREATE_FAILED = new ContentStatus("CREATE_FAILED");

        /// <summary>
        /// Constant CREATE_IN_PROGRESS for ContentStatus
        /// </summary>
        public static readonly ContentStatus CREATE_IN_PROGRESS = new ContentStatus("CREATE_IN_PROGRESS");

        /// <summary>
        /// Constant DELETED for ContentStatus
        /// </summary>
        public static readonly ContentStatus DELETED = new ContentStatus("DELETED");

        /// <summary>
        /// Constant DELETE_FAILED for ContentStatus
        /// </summary>
        public static readonly ContentStatus DELETE_FAILED = new ContentStatus("DELETE_FAILED");

        /// <summary>
        /// Constant DELETE_IN_PROGRESS for ContentStatus
        /// </summary>
        public static readonly ContentStatus DELETE_IN_PROGRESS = new ContentStatus("DELETE_IN_PROGRESS");

        /// <summary>
        /// Constant UPDATE_FAILED for ContentStatus
        /// </summary>
        public static readonly ContentStatus UPDATE_FAILED = new ContentStatus("UPDATE_FAILED");

        /// <summary>
        /// Constructs a custom ContentStatus for a value not among the defined constants.
        /// </summary>
        public ContentStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ContentStatus FindValue(string value)
        {
            return FindValue<ContentStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ContentStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ContextFulfillmentTiming.
    /// </summary>
    public class ContextFulfillmentTiming : ConstantClass
    {
        /// <summary>
        /// Constant BEFORE_EACH_TURN for ContextFulfillmentTiming
        /// </summary>
        public static readonly ContextFulfillmentTiming BEFORE_EACH_TURN = new ContextFulfillmentTiming("BEFORE_EACH_TURN");

        /// <summary>
        /// Constant SESSION_INITIALIZATION for ContextFulfillmentTiming
        /// </summary>
        public static readonly ContextFulfillmentTiming SESSION_INITIALIZATION = new ContextFulfillmentTiming("SESSION_INITIALIZATION");

        /// <summary>
        /// Constructs a custom ContextFulfillmentTiming for a value not among the defined constants.
        /// </summary>
        public ContextFulfillmentTiming(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ContextFulfillmentTiming FindValue(string value)
        {
            return FindValue<ContextFulfillmentTiming>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ContextFulfillmentTiming(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ConversationStatus.
    /// </summary>
    public class ConversationStatus : ConstantClass
    {
        /// <summary>
        /// Constant CLOSED for ConversationStatus
        /// </summary>
        public static readonly ConversationStatus CLOSED = new ConversationStatus("CLOSED");

        /// <summary>
        /// Constant PROCESSING for ConversationStatus
        /// </summary>
        public static readonly ConversationStatus PROCESSING = new ConversationStatus("PROCESSING");

        /// <summary>
        /// Constant READY for ConversationStatus
        /// </summary>
        public static readonly ConversationStatus READY = new ConversationStatus("READY");

        /// <summary>
        /// Constructs a custom ConversationStatus for a value not among the defined constants.
        /// </summary>
        public ConversationStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ConversationStatus FindValue(string value)
        {
            return FindValue<ConversationStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ConversationStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ConversationStatusReason.
    /// </summary>
    public class ConversationStatusReason : ConstantClass
    {
        /// <summary>
        /// Constant FAILED for ConversationStatusReason
        /// </summary>
        public static readonly ConversationStatusReason FAILED = new ConversationStatusReason("FAILED");

        /// <summary>
        /// Constant REJECTED for ConversationStatusReason
        /// </summary>
        public static readonly ConversationStatusReason REJECTED = new ConversationStatusReason("REJECTED");

        /// <summary>
        /// Constant SUCCESS for ConversationStatusReason
        /// </summary>
        public static readonly ConversationStatusReason SUCCESS = new ConversationStatusReason("SUCCESS");

        /// <summary>
        /// Constructs a custom ConversationStatusReason for a value not among the defined constants.
        /// </summary>
        public ConversationStatusReason(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ConversationStatusReason FindValue(string value)
        {
            return FindValue<ConversationStatusReason>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ConversationStatusReason(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type CrossRegionStatus.
    /// </summary>
    public class CrossRegionStatus : ConstantClass
    {
        /// <summary>
        /// Constant GLOBAL for CrossRegionStatus
        /// </summary>
        public static readonly CrossRegionStatus GLOBAL = new CrossRegionStatus("GLOBAL");

        /// <summary>
        /// Constant NONE for CrossRegionStatus
        /// </summary>
        public static readonly CrossRegionStatus NONE = new CrossRegionStatus("NONE");

        /// <summary>
        /// Constant REGIONAL for CrossRegionStatus
        /// </summary>
        public static readonly CrossRegionStatus REGIONAL = new CrossRegionStatus("REGIONAL");

        /// <summary>
        /// Constructs a custom CrossRegionStatus for a value not among the defined constants.
        /// </summary>
        public CrossRegionStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static CrossRegionStatus FindValue(string value)
        {
            return FindValue<CrossRegionStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator CrossRegionStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DataRequestType.
    /// </summary>
    public class DataRequestType : ConstantClass
    {
        /// <summary>
        /// Constant CASES for DataRequestType
        /// </summary>
        public static readonly DataRequestType CASES = new DataRequestType("CASES");

        /// <summary>
        /// Constant CUSTOMER_PROFILE for DataRequestType
        /// </summary>
        public static readonly DataRequestType CUSTOMER_PROFILE = new DataRequestType("CUSTOMER_PROFILE");

        /// <summary>
        /// Constant EMAIL for DataRequestType
        /// </summary>
        public static readonly DataRequestType EMAIL = new DataRequestType("EMAIL");

        /// <summary>
        /// Constant TASK for DataRequestType
        /// </summary>
        public static readonly DataRequestType TASK = new DataRequestType("TASK");

        /// <summary>
        /// Constructs a custom DataRequestType for a value not among the defined constants.
        /// </summary>
        public DataRequestType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DataRequestType FindValue(string value)
        {
            return FindValue<DataRequestType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DataRequestType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DestinationType.
    /// </summary>
    public class DestinationType : ConstantClass
    {
        /// <summary>
        /// Constant CONTEXT_DATA for DestinationType
        /// </summary>
        public static readonly DestinationType CONTEXT_DATA = new DestinationType("CONTEXT_DATA");

        /// <summary>
        /// Constructs a custom DestinationType for a value not among the defined constants.
        /// </summary>
        public DestinationType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DestinationType FindValue(string value)
        {
            return FindValue<DestinationType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DestinationType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ExternalSource.
    /// </summary>
    public class ExternalSource : ConstantClass
    {
        /// <summary>
        /// Constant AMAZON_CONNECT for ExternalSource
        /// </summary>
        public static readonly ExternalSource AMAZON_CONNECT = new ExternalSource("AMAZON_CONNECT");

        /// <summary>
        /// Constructs a custom ExternalSource for a value not among the defined constants.
        /// </summary>
        public ExternalSource(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ExternalSource FindValue(string value)
        {
            return FindValue<ExternalSource>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ExternalSource(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type FilterField.
    /// </summary>
    public class FilterField : ConstantClass
    {
        /// <summary>
        /// Constant NAME for FilterField
        /// </summary>
        public static readonly FilterField NAME = new FilterField("NAME");

        /// <summary>
        /// Constructs a custom FilterField for a value not among the defined constants.
        /// </summary>
        public FilterField(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static FilterField FindValue(string value)
        {
            return FindValue<FilterField>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator FilterField(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type FilterOperator.
    /// </summary>
    public class FilterOperator : ConstantClass
    {
        /// <summary>
        /// Constant EQUALS for FilterOperator
        /// </summary>
        public static readonly FilterOperator EQUALS = new FilterOperator("EQUALS");

        /// <summary>
        /// Constructs a custom FilterOperator for a value not among the defined constants.
        /// </summary>
        public FilterOperator(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static FilterOperator FindValue(string value)
        {
            return FindValue<FilterOperator>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator FilterOperator(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type GlobalResiliencyStatus.
    /// </summary>
    public class GlobalResiliencyStatus : ConstantClass
    {
        /// <summary>
        /// Constant SUPPORTED for GlobalResiliencyStatus
        /// </summary>
        public static readonly GlobalResiliencyStatus SUPPORTED = new GlobalResiliencyStatus("SUPPORTED");

        /// <summary>
        /// Constant UNSUPPORTED for GlobalResiliencyStatus
        /// </summary>
        public static readonly GlobalResiliencyStatus UNSUPPORTED = new GlobalResiliencyStatus("UNSUPPORTED");

        /// <summary>
        /// Constructs a custom GlobalResiliencyStatus for a value not among the defined constants.
        /// </summary>
        public GlobalResiliencyStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static GlobalResiliencyStatus FindValue(string value)
        {
            return FindValue<GlobalResiliencyStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator GlobalResiliencyStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type GuardrailAction.
    /// </summary>
    public class GuardrailAction : ConstantClass
    {
        /// <summary>
        /// Constant BLOCKED for GuardrailAction
        /// </summary>
        public static readonly GuardrailAction BLOCKED = new GuardrailAction("BLOCKED");

        /// <summary>
        /// Constant MASKED for GuardrailAction
        /// </summary>
        public static readonly GuardrailAction MASKED = new GuardrailAction("MASKED");

        /// <summary>
        /// Constant NONE for GuardrailAction
        /// </summary>
        public static readonly GuardrailAction NONE = new GuardrailAction("NONE");

        /// <summary>
        /// Constructs a custom GuardrailAction for a value not among the defined constants.
        /// </summary>
        public GuardrailAction(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static GuardrailAction FindValue(string value)
        {
            return FindValue<GuardrailAction>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator GuardrailAction(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type GuardrailContentFilterType.
    /// </summary>
    public class GuardrailContentFilterType : ConstantClass
    {
        /// <summary>
        /// Constant HATE for GuardrailContentFilterType
        /// </summary>
        public static readonly GuardrailContentFilterType HATE = new GuardrailContentFilterType("HATE");

        /// <summary>
        /// Constant INSULTS for GuardrailContentFilterType
        /// </summary>
        public static readonly GuardrailContentFilterType INSULTS = new GuardrailContentFilterType("INSULTS");

        /// <summary>
        /// Constant MISCONDUCT for GuardrailContentFilterType
        /// </summary>
        public static readonly GuardrailContentFilterType MISCONDUCT = new GuardrailContentFilterType("MISCONDUCT");

        /// <summary>
        /// Constant PROMPT_ATTACK for GuardrailContentFilterType
        /// </summary>
        public static readonly GuardrailContentFilterType PROMPT_ATTACK = new GuardrailContentFilterType("PROMPT_ATTACK");

        /// <summary>
        /// Constant SEXUAL for GuardrailContentFilterType
        /// </summary>
        public static readonly GuardrailContentFilterType SEXUAL = new GuardrailContentFilterType("SEXUAL");

        /// <summary>
        /// Constant VIOLENCE for GuardrailContentFilterType
        /// </summary>
        public static readonly GuardrailContentFilterType VIOLENCE = new GuardrailContentFilterType("VIOLENCE");

        /// <summary>
        /// Constructs a custom GuardrailContentFilterType for a value not among the defined constants.
        /// </summary>
        public GuardrailContentFilterType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static GuardrailContentFilterType FindValue(string value)
        {
            return FindValue<GuardrailContentFilterType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator GuardrailContentFilterType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type GuardrailContextualGroundingFilterType.
    /// </summary>
    public class GuardrailContextualGroundingFilterType : ConstantClass
    {
        /// <summary>
        /// Constant GROUNDING for GuardrailContextualGroundingFilterType
        /// </summary>
        public static readonly GuardrailContextualGroundingFilterType GROUNDING = new GuardrailContextualGroundingFilterType("GROUNDING");

        /// <summary>
        /// Constant RELEVANCE for GuardrailContextualGroundingFilterType
        /// </summary>
        public static readonly GuardrailContextualGroundingFilterType RELEVANCE = new GuardrailContextualGroundingFilterType("RELEVANCE");

        /// <summary>
        /// Constructs a custom GuardrailContextualGroundingFilterType for a value not among the defined constants.
        /// </summary>
        public GuardrailContextualGroundingFilterType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static GuardrailContextualGroundingFilterType FindValue(string value)
        {
            return FindValue<GuardrailContextualGroundingFilterType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator GuardrailContextualGroundingFilterType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type GuardrailFilterStrength.
    /// </summary>
    public class GuardrailFilterStrength : ConstantClass
    {
        /// <summary>
        /// Constant HIGH for GuardrailFilterStrength
        /// </summary>
        public static readonly GuardrailFilterStrength HIGH = new GuardrailFilterStrength("HIGH");

        /// <summary>
        /// Constant LOW for GuardrailFilterStrength
        /// </summary>
        public static readonly GuardrailFilterStrength LOW = new GuardrailFilterStrength("LOW");

        /// <summary>
        /// Constant MEDIUM for GuardrailFilterStrength
        /// </summary>
        public static readonly GuardrailFilterStrength MEDIUM = new GuardrailFilterStrength("MEDIUM");

        /// <summary>
        /// Constant NONE for GuardrailFilterStrength
        /// </summary>
        public static readonly GuardrailFilterStrength NONE = new GuardrailFilterStrength("NONE");

        /// <summary>
        /// Constructs a custom GuardrailFilterStrength for a value not among the defined constants.
        /// </summary>
        public GuardrailFilterStrength(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static GuardrailFilterStrength FindValue(string value)
        {
            return FindValue<GuardrailFilterStrength>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator GuardrailFilterStrength(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type GuardrailManagedWordsType.
    /// </summary>
    public class GuardrailManagedWordsType : ConstantClass
    {
        /// <summary>
        /// Constant PROFANITY for GuardrailManagedWordsType
        /// </summary>
        public static readonly GuardrailManagedWordsType PROFANITY = new GuardrailManagedWordsType("PROFANITY");

        /// <summary>
        /// Constructs a custom GuardrailManagedWordsType for a value not among the defined constants.
        /// </summary>
        public GuardrailManagedWordsType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static GuardrailManagedWordsType FindValue(string value)
        {
            return FindValue<GuardrailManagedWordsType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator GuardrailManagedWordsType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type GuardrailPiiEntityType.
    /// </summary>
    public class GuardrailPiiEntityType : ConstantClass
    {
        /// <summary>
        /// Constant ADDRESS for GuardrailPiiEntityType
        /// </summary>
        public static readonly GuardrailPiiEntityType ADDRESS = new GuardrailPiiEntityType("ADDRESS");

        /// <summary>
        /// Constant AGE for GuardrailPiiEntityType
        /// </summary>
        public static readonly GuardrailPiiEntityType AGE = new GuardrailPiiEntityType("AGE");

        /// <summary>
        /// Constant AWS_ACCESS_KEY for GuardrailPiiEntityType
        /// </summary>
        public static readonly GuardrailPiiEntityType AWS_ACCESS_KEY = new GuardrailPiiEntityType("AWS_ACCESS_KEY");

        /// <summary>
        /// Constant AWS_SECRET_KEY for GuardrailPiiEntityType
        /// </summary>
        public static readonly GuardrailPiiEntityType AWS_SECRET_KEY = new GuardrailPiiEntityType("AWS_SECRET_KEY");

        /// <summary>
        /// Constant CA_HEALTH_NUMBER for GuardrailPiiEntityType
        /// </summary>
        public static readonly GuardrailPiiEntityType CA_HEALTH_NUMBER = new GuardrailPiiEntityType("CA_HEALTH_NUMBER");

        /// <summary>
        /// Constant CA_SOCIAL_INSURANCE_NUMBER for GuardrailPiiEntityType
        /// </summary>
        public static readonly GuardrailPiiEntityType CA_SOCIAL_INSURANCE_NUMBER = new GuardrailPiiEntityType("CA_SOCIAL_INSURANCE_NUMBER");

        /// <summary>
        /// Constant CREDIT_DEBIT_CARD_CVV for GuardrailPiiEntityType
        /// </summary>
        public static readonly GuardrailPiiEntityType CREDIT_DEBIT_CARD_CVV = new GuardrailPiiEntityType("CREDIT_DEBIT_CARD_CVV");

        /// <summary>
        /// Constant CREDIT_DEBIT_CARD_EXPIRY for GuardrailPiiEntityType
        /// </summary>
        public static readonly GuardrailPiiEntityType CREDIT_DEBIT_CARD_EXPIRY = new GuardrailPiiEntityType("CREDIT_DEBIT_CARD_EXPIRY");

        /// <summary>
        /// Constant CREDIT_DEBIT_CARD_NUMBER for GuardrailPiiEntityType
        /// </summary>
        public static readonly GuardrailPiiEntityType CREDIT_DEBIT_CARD_NUMBER = new GuardrailPiiEntityType("CREDIT_DEBIT_CARD_NUMBER");

        /// <summary>
        /// Constant DRIVER_ID for GuardrailPiiEntityType
        /// </summary>
        public static readonly GuardrailPiiEntityType DRIVER_ID = new GuardrailPiiEntityType("DRIVER_ID");

        /// <summary>
        /// Constant EMAIL for GuardrailPiiEntityType
        /// </summary>
        public static readonly GuardrailPiiEntityType EMAIL = new GuardrailPiiEntityType("EMAIL");

        /// <summary>
        /// Constant INTERNATIONAL_BANK_ACCOUNT_NUMBER for GuardrailPiiEntityType
        /// </summary>
        public static readonly GuardrailPiiEntityType INTERNATIONAL_BANK_ACCOUNT_NUMBER = new GuardrailPiiEntityType("INTERNATIONAL_BANK_ACCOUNT_NUMBER");

        /// <summary>
        /// Constant IP_ADDRESS for GuardrailPiiEntityType
        /// </summary>
        public static readonly GuardrailPiiEntityType IP_ADDRESS = new GuardrailPiiEntityType("IP_ADDRESS");

        /// <summary>
        /// Constant LICENSE_PLATE for GuardrailPiiEntityType
        /// </summary>
        public static readonly GuardrailPiiEntityType LICENSE_PLATE = new GuardrailPiiEntityType("LICENSE_PLATE");

        /// <summary>
        /// Constant MAC_ADDRESS for GuardrailPiiEntityType
        /// </summary>
        public static readonly GuardrailPiiEntityType MAC_ADDRESS = new GuardrailPiiEntityType("MAC_ADDRESS");

        /// <summary>
        /// Constant NAME for GuardrailPiiEntityType
        /// </summary>
        public static readonly GuardrailPiiEntityType NAME = new GuardrailPiiEntityType("NAME");

        /// <summary>
        /// Constant PASSWORD for GuardrailPiiEntityType
        /// </summary>
        public static readonly GuardrailPiiEntityType PASSWORD = new GuardrailPiiEntityType("PASSWORD");

        /// <summary>
        /// Constant PHONE for GuardrailPiiEntityType
        /// </summary>
        public static readonly GuardrailPiiEntityType PHONE = new GuardrailPiiEntityType("PHONE");

        /// <summary>
        /// Constant PIN for GuardrailPiiEntityType
        /// </summary>
        public static readonly GuardrailPiiEntityType PIN = new GuardrailPiiEntityType("PIN");

        /// <summary>
        /// Constant SWIFT_CODE for GuardrailPiiEntityType
        /// </summary>
        public static readonly GuardrailPiiEntityType SWIFT_CODE = new GuardrailPiiEntityType("SWIFT_CODE");

        /// <summary>
        /// Constant UK_NATIONAL_HEALTH_SERVICE_NUMBER for GuardrailPiiEntityType
        /// </summary>
        public static readonly GuardrailPiiEntityType UK_NATIONAL_HEALTH_SERVICE_NUMBER = new GuardrailPiiEntityType("UK_NATIONAL_HEALTH_SERVICE_NUMBER");

        /// <summary>
        /// Constant UK_NATIONAL_INSURANCE_NUMBER for GuardrailPiiEntityType
        /// </summary>
        public static readonly GuardrailPiiEntityType UK_NATIONAL_INSURANCE_NUMBER = new GuardrailPiiEntityType("UK_NATIONAL_INSURANCE_NUMBER");

        /// <summary>
        /// Constant UK_UNIQUE_TAXPAYER_REFERENCE_NUMBER for GuardrailPiiEntityType
        /// </summary>
        public static readonly GuardrailPiiEntityType UK_UNIQUE_TAXPAYER_REFERENCE_NUMBER = new GuardrailPiiEntityType("UK_UNIQUE_TAXPAYER_REFERENCE_NUMBER");

        /// <summary>
        /// Constant URL for GuardrailPiiEntityType
        /// </summary>
        public static readonly GuardrailPiiEntityType URL = new GuardrailPiiEntityType("URL");

        /// <summary>
        /// Constant USERNAME for GuardrailPiiEntityType
        /// </summary>
        public static readonly GuardrailPiiEntityType USERNAME = new GuardrailPiiEntityType("USERNAME");

        /// <summary>
        /// Constant US_BANK_ACCOUNT_NUMBER for GuardrailPiiEntityType
        /// </summary>
        public static readonly GuardrailPiiEntityType US_BANK_ACCOUNT_NUMBER = new GuardrailPiiEntityType("US_BANK_ACCOUNT_NUMBER");

        /// <summary>
        /// Constant US_BANK_ROUTING_NUMBER for GuardrailPiiEntityType
        /// </summary>
        public static readonly GuardrailPiiEntityType US_BANK_ROUTING_NUMBER = new GuardrailPiiEntityType("US_BANK_ROUTING_NUMBER");

        /// <summary>
        /// Constant US_INDIVIDUAL_TAX_IDENTIFICATION_NUMBER for GuardrailPiiEntityType
        /// </summary>
        public static readonly GuardrailPiiEntityType US_INDIVIDUAL_TAX_IDENTIFICATION_NUMBER = new GuardrailPiiEntityType("US_INDIVIDUAL_TAX_IDENTIFICATION_NUMBER");

        /// <summary>
        /// Constant US_PASSPORT_NUMBER for GuardrailPiiEntityType
        /// </summary>
        public static readonly GuardrailPiiEntityType US_PASSPORT_NUMBER = new GuardrailPiiEntityType("US_PASSPORT_NUMBER");

        /// <summary>
        /// Constant US_SOCIAL_SECURITY_NUMBER for GuardrailPiiEntityType
        /// </summary>
        public static readonly GuardrailPiiEntityType US_SOCIAL_SECURITY_NUMBER = new GuardrailPiiEntityType("US_SOCIAL_SECURITY_NUMBER");

        /// <summary>
        /// Constant VEHICLE_IDENTIFICATION_NUMBER for GuardrailPiiEntityType
        /// </summary>
        public static readonly GuardrailPiiEntityType VEHICLE_IDENTIFICATION_NUMBER = new GuardrailPiiEntityType("VEHICLE_IDENTIFICATION_NUMBER");

        /// <summary>
        /// Constructs a custom GuardrailPiiEntityType for a value not among the defined constants.
        /// </summary>
        public GuardrailPiiEntityType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static GuardrailPiiEntityType FindValue(string value)
        {
            return FindValue<GuardrailPiiEntityType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator GuardrailPiiEntityType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type GuardrailPolicyType.
    /// </summary>
    public class GuardrailPolicyType : ConstantClass
    {
        /// <summary>
        /// Constant CONTENT_FILTER for GuardrailPolicyType
        /// </summary>
        public static readonly GuardrailPolicyType CONTENT_FILTER = new GuardrailPolicyType("CONTENT_FILTER");

        /// <summary>
        /// Constant CONTEXTUAL_GROUNDING for GuardrailPolicyType
        /// </summary>
        public static readonly GuardrailPolicyType CONTEXTUAL_GROUNDING = new GuardrailPolicyType("CONTEXTUAL_GROUNDING");

        /// <summary>
        /// Constant SENSITIVE_INFORMATION_PII for GuardrailPolicyType
        /// </summary>
        public static readonly GuardrailPolicyType SENSITIVE_INFORMATION_PII = new GuardrailPolicyType("SENSITIVE_INFORMATION_PII");

        /// <summary>
        /// Constant SENSITIVE_INFORMATION_REGEX for GuardrailPolicyType
        /// </summary>
        public static readonly GuardrailPolicyType SENSITIVE_INFORMATION_REGEX = new GuardrailPolicyType("SENSITIVE_INFORMATION_REGEX");

        /// <summary>
        /// Constant TOPIC for GuardrailPolicyType
        /// </summary>
        public static readonly GuardrailPolicyType TOPIC = new GuardrailPolicyType("TOPIC");

        /// <summary>
        /// Constant WORD for GuardrailPolicyType
        /// </summary>
        public static readonly GuardrailPolicyType WORD = new GuardrailPolicyType("WORD");

        /// <summary>
        /// Constructs a custom GuardrailPolicyType for a value not among the defined constants.
        /// </summary>
        public GuardrailPolicyType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static GuardrailPolicyType FindValue(string value)
        {
            return FindValue<GuardrailPolicyType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator GuardrailPolicyType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type GuardrailSensitiveInformationAction.
    /// </summary>
    public class GuardrailSensitiveInformationAction : ConstantClass
    {
        /// <summary>
        /// Constant ANONYMIZE for GuardrailSensitiveInformationAction
        /// </summary>
        public static readonly GuardrailSensitiveInformationAction ANONYMIZE = new GuardrailSensitiveInformationAction("ANONYMIZE");

        /// <summary>
        /// Constant BLOCK for GuardrailSensitiveInformationAction
        /// </summary>
        public static readonly GuardrailSensitiveInformationAction BLOCK = new GuardrailSensitiveInformationAction("BLOCK");

        /// <summary>
        /// Constructs a custom GuardrailSensitiveInformationAction for a value not among the defined constants.
        /// </summary>
        public GuardrailSensitiveInformationAction(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static GuardrailSensitiveInformationAction FindValue(string value)
        {
            return FindValue<GuardrailSensitiveInformationAction>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator GuardrailSensitiveInformationAction(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type GuardrailSource.
    /// </summary>
    public class GuardrailSource : ConstantClass
    {
        /// <summary>
        /// Constant INPUT for GuardrailSource
        /// </summary>
        public static readonly GuardrailSource INPUT = new GuardrailSource("INPUT");

        /// <summary>
        /// Constant OUTPUT for GuardrailSource
        /// </summary>
        public static readonly GuardrailSource OUTPUT = new GuardrailSource("OUTPUT");

        /// <summary>
        /// Constructs a custom GuardrailSource for a value not among the defined constants.
        /// </summary>
        public GuardrailSource(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static GuardrailSource FindValue(string value)
        {
            return FindValue<GuardrailSource>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator GuardrailSource(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type GuardrailTopicType.
    /// </summary>
    public class GuardrailTopicType : ConstantClass
    {
        /// <summary>
        /// Constant DENY for GuardrailTopicType
        /// </summary>
        public static readonly GuardrailTopicType DENY = new GuardrailTopicType("DENY");

        /// <summary>
        /// Constructs a custom GuardrailTopicType for a value not among the defined constants.
        /// </summary>
        public GuardrailTopicType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static GuardrailTopicType FindValue(string value)
        {
            return FindValue<GuardrailTopicType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator GuardrailTopicType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ImportJobStatus.
    /// </summary>
    public class ImportJobStatus : ConstantClass
    {
        /// <summary>
        /// Constant COMPLETE for ImportJobStatus
        /// </summary>
        public static readonly ImportJobStatus COMPLETE = new ImportJobStatus("COMPLETE");

        /// <summary>
        /// Constant DELETED for ImportJobStatus
        /// </summary>
        public static readonly ImportJobStatus DELETED = new ImportJobStatus("DELETED");

        /// <summary>
        /// Constant DELETE_FAILED for ImportJobStatus
        /// </summary>
        public static readonly ImportJobStatus DELETE_FAILED = new ImportJobStatus("DELETE_FAILED");

        /// <summary>
        /// Constant DELETE_IN_PROGRESS for ImportJobStatus
        /// </summary>
        public static readonly ImportJobStatus DELETE_IN_PROGRESS = new ImportJobStatus("DELETE_IN_PROGRESS");

        /// <summary>
        /// Constant FAILED for ImportJobStatus
        /// </summary>
        public static readonly ImportJobStatus FAILED = new ImportJobStatus("FAILED");

        /// <summary>
        /// Constant START_IN_PROGRESS for ImportJobStatus
        /// </summary>
        public static readonly ImportJobStatus START_IN_PROGRESS = new ImportJobStatus("START_IN_PROGRESS");

        /// <summary>
        /// Constructs a custom ImportJobStatus for a value not among the defined constants.
        /// </summary>
        public ImportJobStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ImportJobStatus FindValue(string value)
        {
            return FindValue<ImportJobStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ImportJobStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ImportJobType.
    /// </summary>
    public class ImportJobType : ConstantClass
    {
        /// <summary>
        /// Constant QUICK_RESPONSES for ImportJobType
        /// </summary>
        public static readonly ImportJobType QUICK_RESPONSES = new ImportJobType("QUICK_RESPONSES");

        /// <summary>
        /// Constructs a custom ImportJobType for a value not among the defined constants.
        /// </summary>
        public ImportJobType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ImportJobType FindValue(string value)
        {
            return FindValue<ImportJobType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ImportJobType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type InteractionMode.
    /// </summary>
    public class InteractionMode : ConstantClass
    {
        /// <summary>
        /// Constant DELEGATE for InteractionMode
        /// </summary>
        public static readonly InteractionMode DELEGATE = new InteractionMode("DELEGATE");

        /// <summary>
        /// Constant HANDOFF for InteractionMode
        /// </summary>
        public static readonly InteractionMode HANDOFF = new InteractionMode("HANDOFF");

        /// <summary>
        /// Constructs a custom InteractionMode for a value not among the defined constants.
        /// </summary>
        public InteractionMode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static InteractionMode FindValue(string value)
        {
            return FindValue<InteractionMode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator InteractionMode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type KnowledgeBaseSearchType.
    /// </summary>
    public class KnowledgeBaseSearchType : ConstantClass
    {
        /// <summary>
        /// Constant HYBRID for KnowledgeBaseSearchType
        /// </summary>
        public static readonly KnowledgeBaseSearchType HYBRID = new KnowledgeBaseSearchType("HYBRID");

        /// <summary>
        /// Constant SEMANTIC for KnowledgeBaseSearchType
        /// </summary>
        public static readonly KnowledgeBaseSearchType SEMANTIC = new KnowledgeBaseSearchType("SEMANTIC");

        /// <summary>
        /// Constructs a custom KnowledgeBaseSearchType for a value not among the defined constants.
        /// </summary>
        public KnowledgeBaseSearchType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static KnowledgeBaseSearchType FindValue(string value)
        {
            return FindValue<KnowledgeBaseSearchType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator KnowledgeBaseSearchType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type KnowledgeBaseStatus.
    /// </summary>
    public class KnowledgeBaseStatus : ConstantClass
    {
        /// <summary>
        /// Constant ACTIVE for KnowledgeBaseStatus
        /// </summary>
        public static readonly KnowledgeBaseStatus ACTIVE = new KnowledgeBaseStatus("ACTIVE");

        /// <summary>
        /// Constant CREATE_FAILED for KnowledgeBaseStatus
        /// </summary>
        public static readonly KnowledgeBaseStatus CREATE_FAILED = new KnowledgeBaseStatus("CREATE_FAILED");

        /// <summary>
        /// Constant CREATE_IN_PROGRESS for KnowledgeBaseStatus
        /// </summary>
        public static readonly KnowledgeBaseStatus CREATE_IN_PROGRESS = new KnowledgeBaseStatus("CREATE_IN_PROGRESS");

        /// <summary>
        /// Constant DELETED for KnowledgeBaseStatus
        /// </summary>
        public static readonly KnowledgeBaseStatus DELETED = new KnowledgeBaseStatus("DELETED");

        /// <summary>
        /// Constant DELETE_FAILED for KnowledgeBaseStatus
        /// </summary>
        public static readonly KnowledgeBaseStatus DELETE_FAILED = new KnowledgeBaseStatus("DELETE_FAILED");

        /// <summary>
        /// Constant DELETE_IN_PROGRESS for KnowledgeBaseStatus
        /// </summary>
        public static readonly KnowledgeBaseStatus DELETE_IN_PROGRESS = new KnowledgeBaseStatus("DELETE_IN_PROGRESS");

        /// <summary>
        /// Constructs a custom KnowledgeBaseStatus for a value not among the defined constants.
        /// </summary>
        public KnowledgeBaseStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static KnowledgeBaseStatus FindValue(string value)
        {
            return FindValue<KnowledgeBaseStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator KnowledgeBaseStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type KnowledgeBaseType.
    /// </summary>
    public class KnowledgeBaseType : ConstantClass
    {
        /// <summary>
        /// Constant CUSTOM for KnowledgeBaseType
        /// </summary>
        public static readonly KnowledgeBaseType CUSTOM = new KnowledgeBaseType("CUSTOM");

        /// <summary>
        /// Constant EXTERNAL for KnowledgeBaseType
        /// </summary>
        public static readonly KnowledgeBaseType EXTERNAL = new KnowledgeBaseType("EXTERNAL");

        /// <summary>
        /// Constant MANAGED for KnowledgeBaseType
        /// </summary>
        public static readonly KnowledgeBaseType MANAGED = new KnowledgeBaseType("MANAGED");

        /// <summary>
        /// Constant MESSAGE_TEMPLATES for KnowledgeBaseType
        /// </summary>
        public static readonly KnowledgeBaseType MESSAGE_TEMPLATES = new KnowledgeBaseType("MESSAGE_TEMPLATES");

        /// <summary>
        /// Constant QUICK_RESPONSES for KnowledgeBaseType
        /// </summary>
        public static readonly KnowledgeBaseType QUICK_RESPONSES = new KnowledgeBaseType("QUICK_RESPONSES");

        /// <summary>
        /// Constructs a custom KnowledgeBaseType for a value not among the defined constants.
        /// </summary>
        public KnowledgeBaseType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static KnowledgeBaseType FindValue(string value)
        {
            return FindValue<KnowledgeBaseType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator KnowledgeBaseType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type MessageFilterType.
    /// </summary>
    public class MessageFilterType : ConstantClass
    {
        /// <summary>
        /// Constant ALL for MessageFilterType
        /// </summary>
        public static readonly MessageFilterType ALL = new MessageFilterType("ALL");

        /// <summary>
        /// Constant TEXT_ONLY for MessageFilterType
        /// </summary>
        public static readonly MessageFilterType TEXT_ONLY = new MessageFilterType("TEXT_ONLY");

        /// <summary>
        /// Constructs a custom MessageFilterType for a value not among the defined constants.
        /// </summary>
        public MessageFilterType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static MessageFilterType FindValue(string value)
        {
            return FindValue<MessageFilterType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator MessageFilterType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type MessageTemplateAttributeType.
    /// </summary>
    public class MessageTemplateAttributeType : ConstantClass
    {
        /// <summary>
        /// Constant AGENT for MessageTemplateAttributeType
        /// </summary>
        public static readonly MessageTemplateAttributeType AGENT = new MessageTemplateAttributeType("AGENT");

        /// <summary>
        /// Constant CASE for MessageTemplateAttributeType
        /// </summary>
        public static readonly MessageTemplateAttributeType CASE = new MessageTemplateAttributeType("CASE");

        /// <summary>
        /// Constant CUSTOM for MessageTemplateAttributeType
        /// </summary>
        public static readonly MessageTemplateAttributeType CUSTOM = new MessageTemplateAttributeType("CUSTOM");

        /// <summary>
        /// Constant CUSTOMER_PROFILE for MessageTemplateAttributeType
        /// </summary>
        public static readonly MessageTemplateAttributeType CUSTOMER_PROFILE = new MessageTemplateAttributeType("CUSTOMER_PROFILE");

        /// <summary>
        /// Constant SYSTEM for MessageTemplateAttributeType
        /// </summary>
        public static readonly MessageTemplateAttributeType SYSTEM = new MessageTemplateAttributeType("SYSTEM");

        /// <summary>
        /// Constructs a custom MessageTemplateAttributeType for a value not among the defined constants.
        /// </summary>
        public MessageTemplateAttributeType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static MessageTemplateAttributeType FindValue(string value)
        {
            return FindValue<MessageTemplateAttributeType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator MessageTemplateAttributeType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type MessageTemplateFilterOperator.
    /// </summary>
    public class MessageTemplateFilterOperator : ConstantClass
    {
        /// <summary>
        /// Constant EQUALS for MessageTemplateFilterOperator
        /// </summary>
        public static readonly MessageTemplateFilterOperator EQUALS = new MessageTemplateFilterOperator("EQUALS");

        /// <summary>
        /// Constant PREFIX for MessageTemplateFilterOperator
        /// </summary>
        public static readonly MessageTemplateFilterOperator PREFIX = new MessageTemplateFilterOperator("PREFIX");

        /// <summary>
        /// Constructs a custom MessageTemplateFilterOperator for a value not among the defined constants.
        /// </summary>
        public MessageTemplateFilterOperator(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static MessageTemplateFilterOperator FindValue(string value)
        {
            return FindValue<MessageTemplateFilterOperator>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator MessageTemplateFilterOperator(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type MessageTemplateQueryOperator.
    /// </summary>
    public class MessageTemplateQueryOperator : ConstantClass
    {
        /// <summary>
        /// Constant CONTAINS for MessageTemplateQueryOperator
        /// </summary>
        public static readonly MessageTemplateQueryOperator CONTAINS = new MessageTemplateQueryOperator("CONTAINS");

        /// <summary>
        /// Constant CONTAINS_AND_PREFIX for MessageTemplateQueryOperator
        /// </summary>
        public static readonly MessageTemplateQueryOperator CONTAINS_AND_PREFIX = new MessageTemplateQueryOperator("CONTAINS_AND_PREFIX");

        /// <summary>
        /// Constructs a custom MessageTemplateQueryOperator for a value not among the defined constants.
        /// </summary>
        public MessageTemplateQueryOperator(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static MessageTemplateQueryOperator FindValue(string value)
        {
            return FindValue<MessageTemplateQueryOperator>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator MessageTemplateQueryOperator(string value)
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
        /// Constant DATA for MessageType
        /// </summary>
        public static readonly MessageType DATA = new MessageType("DATA");

        /// <summary>
        /// Constant TEXT for MessageType
        /// </summary>
        public static readonly MessageType TEXT = new MessageType("TEXT");

        /// <summary>
        /// Constant TOOL_USE_RESULT for MessageType
        /// </summary>
        public static readonly MessageType TOOL_USE_RESULT = new MessageType("TOOL_USE_RESULT");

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
    /// Constants used for properties of type ModelLifecycle.
    /// </summary>
    public class ModelLifecycle : ConstantClass
    {
        /// <summary>
        /// Constant ACTIVE for ModelLifecycle
        /// </summary>
        public static readonly ModelLifecycle ACTIVE = new ModelLifecycle("ACTIVE");

        /// <summary>
        /// Constant LEGACY for ModelLifecycle
        /// </summary>
        public static readonly ModelLifecycle LEGACY = new ModelLifecycle("LEGACY");

        /// <summary>
        /// Constructs a custom ModelLifecycle for a value not among the defined constants.
        /// </summary>
        public ModelLifecycle(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ModelLifecycle FindValue(string value)
        {
            return FindValue<ModelLifecycle>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ModelLifecycle(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type Order.
    /// </summary>
    public class Order : ConstantClass
    {
        /// <summary>
        /// Constant ASC for Order
        /// </summary>
        public static readonly Order ASC = new Order("ASC");

        /// <summary>
        /// Constant DESC for Order
        /// </summary>
        public static readonly Order DESC = new Order("DESC");

        /// <summary>
        /// Constructs a custom Order for a value not among the defined constants.
        /// </summary>
        public Order(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static Order FindValue(string value)
        {
            return FindValue<Order>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator Order(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type Origin.
    /// </summary>
    public class Origin : ConstantClass
    {
        /// <summary>
        /// Constant CUSTOMER for Origin
        /// </summary>
        public static readonly Origin CUSTOMER = new Origin("CUSTOMER");

        /// <summary>
        /// Constant SYSTEM for Origin
        /// </summary>
        public static readonly Origin SYSTEM = new Origin("SYSTEM");

        /// <summary>
        /// Constructs a custom Origin for a value not among the defined constants.
        /// </summary>
        public Origin(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static Origin FindValue(string value)
        {
            return FindValue<Origin>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator Origin(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ParsingStrategy.
    /// </summary>
    public class ParsingStrategy : ConstantClass
    {
        /// <summary>
        /// Constant BEDROCK_FOUNDATION_MODEL for ParsingStrategy
        /// </summary>
        public static readonly ParsingStrategy BEDROCK_FOUNDATION_MODEL = new ParsingStrategy("BEDROCK_FOUNDATION_MODEL");

        /// <summary>
        /// Constructs a custom ParsingStrategy for a value not among the defined constants.
        /// </summary>
        public ParsingStrategy(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ParsingStrategy FindValue(string value)
        {
            return FindValue<ParsingStrategy>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ParsingStrategy(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type Participant.
    /// </summary>
    public class Participant : ConstantClass
    {
        /// <summary>
        /// Constant AGENT for Participant
        /// </summary>
        public static readonly Participant AGENT = new Participant("AGENT");

        /// <summary>
        /// Constant BOT for Participant
        /// </summary>
        public static readonly Participant BOT = new Participant("BOT");

        /// <summary>
        /// Constant CUSTOMER for Participant
        /// </summary>
        public static readonly Participant CUSTOMER = new Participant("CUSTOMER");

        /// <summary>
        /// Constructs a custom Participant for a value not among the defined constants.
        /// </summary>
        public Participant(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static Participant FindValue(string value)
        {
            return FindValue<Participant>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator Participant(string value)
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
    /// Constants used for properties of type PushMessageAction.
    /// </summary>
    public class PushMessageAction : ConstantClass
    {
        /// <summary>
        /// Constant DEEP_LINK for PushMessageAction
        /// </summary>
        public static readonly PushMessageAction DEEP_LINK = new PushMessageAction("DEEP_LINK");

        /// <summary>
        /// Constant OPEN_APP for PushMessageAction
        /// </summary>
        public static readonly PushMessageAction OPEN_APP = new PushMessageAction("OPEN_APP");

        /// <summary>
        /// Constant URL for PushMessageAction
        /// </summary>
        public static readonly PushMessageAction URL = new PushMessageAction("URL");

        /// <summary>
        /// Constructs a custom PushMessageAction for a value not among the defined constants.
        /// </summary>
        public PushMessageAction(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PushMessageAction FindValue(string value)
        {
            return FindValue<PushMessageAction>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PushMessageAction(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type QueryConditionComparisonOperator.
    /// </summary>
    public class QueryConditionComparisonOperator : ConstantClass
    {
        /// <summary>
        /// Constant EQUALS for QueryConditionComparisonOperator
        /// </summary>
        public static readonly QueryConditionComparisonOperator EQUALS = new QueryConditionComparisonOperator("EQUALS");

        /// <summary>
        /// Constructs a custom QueryConditionComparisonOperator for a value not among the defined constants.
        /// </summary>
        public QueryConditionComparisonOperator(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static QueryConditionComparisonOperator FindValue(string value)
        {
            return FindValue<QueryConditionComparisonOperator>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator QueryConditionComparisonOperator(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type QueryConditionFieldName.
    /// </summary>
    public class QueryConditionFieldName : ConstantClass
    {
        /// <summary>
        /// Constant RESULT_TYPE for QueryConditionFieldName
        /// </summary>
        public static readonly QueryConditionFieldName RESULT_TYPE = new QueryConditionFieldName("RESULT_TYPE");

        /// <summary>
        /// Constructs a custom QueryConditionFieldName for a value not among the defined constants.
        /// </summary>
        public QueryConditionFieldName(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static QueryConditionFieldName FindValue(string value)
        {
            return FindValue<QueryConditionFieldName>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator QueryConditionFieldName(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type QueryResultType.
    /// </summary>
    public class QueryResultType : ConstantClass
    {
        /// <summary>
        /// Constant BLOCKED_CASE_SUMMARIZATION_CHUNK for QueryResultType
        /// </summary>
        public static readonly QueryResultType BLOCKED_CASE_SUMMARIZATION_CHUNK = new QueryResultType("BLOCKED_CASE_SUMMARIZATION_CHUNK");

        /// <summary>
        /// Constant BLOCKED_GENERATIVE_ANSWER_CHUNK for QueryResultType
        /// </summary>
        public static readonly QueryResultType BLOCKED_GENERATIVE_ANSWER_CHUNK = new QueryResultType("BLOCKED_GENERATIVE_ANSWER_CHUNK");

        /// <summary>
        /// Constant BLOCKED_INTENT_ANSWER_CHUNK for QueryResultType
        /// </summary>
        public static readonly QueryResultType BLOCKED_INTENT_ANSWER_CHUNK = new QueryResultType("BLOCKED_INTENT_ANSWER_CHUNK");

        /// <summary>
        /// Constant BLOCKED_NOTES_CHUNK for QueryResultType
        /// </summary>
        public static readonly QueryResultType BLOCKED_NOTES_CHUNK = new QueryResultType("BLOCKED_NOTES_CHUNK");

        /// <summary>
        /// Constant CASE_SUMMARIZATION_CHUNK for QueryResultType
        /// </summary>
        public static readonly QueryResultType CASE_SUMMARIZATION_CHUNK = new QueryResultType("CASE_SUMMARIZATION_CHUNK");

        /// <summary>
        /// Constant EMAIL_GENERATIVE_ANSWER_CHUNK for QueryResultType
        /// </summary>
        public static readonly QueryResultType EMAIL_GENERATIVE_ANSWER_CHUNK = new QueryResultType("EMAIL_GENERATIVE_ANSWER_CHUNK");

        /// <summary>
        /// Constant EMAIL_OVERVIEW_CHUNK for QueryResultType
        /// </summary>
        public static readonly QueryResultType EMAIL_OVERVIEW_CHUNK = new QueryResultType("EMAIL_OVERVIEW_CHUNK");

        /// <summary>
        /// Constant EMAIL_RESPONSE_CHUNK for QueryResultType
        /// </summary>
        public static readonly QueryResultType EMAIL_RESPONSE_CHUNK = new QueryResultType("EMAIL_RESPONSE_CHUNK");

        /// <summary>
        /// Constant GENERATIVE_ANSWER for QueryResultType
        /// </summary>
        public static readonly QueryResultType GENERATIVE_ANSWER = new QueryResultType("GENERATIVE_ANSWER");

        /// <summary>
        /// Constant GENERATIVE_ANSWER_CHUNK for QueryResultType
        /// </summary>
        public static readonly QueryResultType GENERATIVE_ANSWER_CHUNK = new QueryResultType("GENERATIVE_ANSWER_CHUNK");

        /// <summary>
        /// Constant INTENT_ANSWER for QueryResultType
        /// </summary>
        public static readonly QueryResultType INTENT_ANSWER = new QueryResultType("INTENT_ANSWER");

        /// <summary>
        /// Constant INTENT_ANSWER_CHUNK for QueryResultType
        /// </summary>
        public static readonly QueryResultType INTENT_ANSWER_CHUNK = new QueryResultType("INTENT_ANSWER_CHUNK");

        /// <summary>
        /// Constant KNOWLEDGE_CONTENT for QueryResultType
        /// </summary>
        public static readonly QueryResultType KNOWLEDGE_CONTENT = new QueryResultType("KNOWLEDGE_CONTENT");

        /// <summary>
        /// Constant NOTES for QueryResultType
        /// </summary>
        public static readonly QueryResultType NOTES = new QueryResultType("NOTES");

        /// <summary>
        /// Constant NOTES_CHUNK for QueryResultType
        /// </summary>
        public static readonly QueryResultType NOTES_CHUNK = new QueryResultType("NOTES_CHUNK");

        /// <summary>
        /// Constructs a custom QueryResultType for a value not among the defined constants.
        /// </summary>
        public QueryResultType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static QueryResultType FindValue(string value)
        {
            return FindValue<QueryResultType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator QueryResultType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type QuickResponseFilterOperator.
    /// </summary>
    public class QuickResponseFilterOperator : ConstantClass
    {
        /// <summary>
        /// Constant EQUALS for QuickResponseFilterOperator
        /// </summary>
        public static readonly QuickResponseFilterOperator EQUALS = new QuickResponseFilterOperator("EQUALS");

        /// <summary>
        /// Constant PREFIX for QuickResponseFilterOperator
        /// </summary>
        public static readonly QuickResponseFilterOperator PREFIX = new QuickResponseFilterOperator("PREFIX");

        /// <summary>
        /// Constructs a custom QuickResponseFilterOperator for a value not among the defined constants.
        /// </summary>
        public QuickResponseFilterOperator(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static QuickResponseFilterOperator FindValue(string value)
        {
            return FindValue<QuickResponseFilterOperator>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator QuickResponseFilterOperator(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type QuickResponseQueryOperator.
    /// </summary>
    public class QuickResponseQueryOperator : ConstantClass
    {
        /// <summary>
        /// Constant CONTAINS for QuickResponseQueryOperator
        /// </summary>
        public static readonly QuickResponseQueryOperator CONTAINS = new QuickResponseQueryOperator("CONTAINS");

        /// <summary>
        /// Constant CONTAINS_AND_PREFIX for QuickResponseQueryOperator
        /// </summary>
        public static readonly QuickResponseQueryOperator CONTAINS_AND_PREFIX = new QuickResponseQueryOperator("CONTAINS_AND_PREFIX");

        /// <summary>
        /// Constructs a custom QuickResponseQueryOperator for a value not among the defined constants.
        /// </summary>
        public QuickResponseQueryOperator(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static QuickResponseQueryOperator FindValue(string value)
        {
            return FindValue<QuickResponseQueryOperator>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator QuickResponseQueryOperator(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type QuickResponseStatus.
    /// </summary>
    public class QuickResponseStatus : ConstantClass
    {
        /// <summary>
        /// Constant CREATED for QuickResponseStatus
        /// </summary>
        public static readonly QuickResponseStatus CREATED = new QuickResponseStatus("CREATED");

        /// <summary>
        /// Constant CREATE_FAILED for QuickResponseStatus
        /// </summary>
        public static readonly QuickResponseStatus CREATE_FAILED = new QuickResponseStatus("CREATE_FAILED");

        /// <summary>
        /// Constant CREATE_IN_PROGRESS for QuickResponseStatus
        /// </summary>
        public static readonly QuickResponseStatus CREATE_IN_PROGRESS = new QuickResponseStatus("CREATE_IN_PROGRESS");

        /// <summary>
        /// Constant DELETED for QuickResponseStatus
        /// </summary>
        public static readonly QuickResponseStatus DELETED = new QuickResponseStatus("DELETED");

        /// <summary>
        /// Constant DELETE_FAILED for QuickResponseStatus
        /// </summary>
        public static readonly QuickResponseStatus DELETE_FAILED = new QuickResponseStatus("DELETE_FAILED");

        /// <summary>
        /// Constant DELETE_IN_PROGRESS for QuickResponseStatus
        /// </summary>
        public static readonly QuickResponseStatus DELETE_IN_PROGRESS = new QuickResponseStatus("DELETE_IN_PROGRESS");

        /// <summary>
        /// Constant UPDATE_FAILED for QuickResponseStatus
        /// </summary>
        public static readonly QuickResponseStatus UPDATE_FAILED = new QuickResponseStatus("UPDATE_FAILED");

        /// <summary>
        /// Constant UPDATE_IN_PROGRESS for QuickResponseStatus
        /// </summary>
        public static readonly QuickResponseStatus UPDATE_IN_PROGRESS = new QuickResponseStatus("UPDATE_IN_PROGRESS");

        /// <summary>
        /// Constructs a custom QuickResponseStatus for a value not among the defined constants.
        /// </summary>
        public QuickResponseStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static QuickResponseStatus FindValue(string value)
        {
            return FindValue<QuickResponseStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator QuickResponseStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type RecommendationSourceType.
    /// </summary>
    public class RecommendationSourceType : ConstantClass
    {
        /// <summary>
        /// Constant ISSUE_DETECTION for RecommendationSourceType
        /// </summary>
        public static readonly RecommendationSourceType ISSUE_DETECTION = new RecommendationSourceType("ISSUE_DETECTION");

        /// <summary>
        /// Constant OTHER for RecommendationSourceType
        /// </summary>
        public static readonly RecommendationSourceType OTHER = new RecommendationSourceType("OTHER");

        /// <summary>
        /// Constant RULE_EVALUATION for RecommendationSourceType
        /// </summary>
        public static readonly RecommendationSourceType RULE_EVALUATION = new RecommendationSourceType("RULE_EVALUATION");

        /// <summary>
        /// Constructs a custom RecommendationSourceType for a value not among the defined constants.
        /// </summary>
        public RecommendationSourceType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RecommendationSourceType FindValue(string value)
        {
            return FindValue<RecommendationSourceType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RecommendationSourceType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type RecommendationTriggerType.
    /// </summary>
    public class RecommendationTriggerType : ConstantClass
    {
        /// <summary>
        /// Constant GENERATIVE for RecommendationTriggerType
        /// </summary>
        public static readonly RecommendationTriggerType GENERATIVE = new RecommendationTriggerType("GENERATIVE");

        /// <summary>
        /// Constant QUERY for RecommendationTriggerType
        /// </summary>
        public static readonly RecommendationTriggerType QUERY = new RecommendationTriggerType("QUERY");

        /// <summary>
        /// Constructs a custom RecommendationTriggerType for a value not among the defined constants.
        /// </summary>
        public RecommendationTriggerType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RecommendationTriggerType FindValue(string value)
        {
            return FindValue<RecommendationTriggerType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RecommendationTriggerType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type RecommendationType.
    /// </summary>
    public class RecommendationType : ConstantClass
    {
        /// <summary>
        /// Constant BLOCKED_CASE_SUMMARIZATION_CHUNK for RecommendationType
        /// </summary>
        public static readonly RecommendationType BLOCKED_CASE_SUMMARIZATION_CHUNK = new RecommendationType("BLOCKED_CASE_SUMMARIZATION_CHUNK");

        /// <summary>
        /// Constant BLOCKED_GENERATIVE_ANSWER_CHUNK for RecommendationType
        /// </summary>
        public static readonly RecommendationType BLOCKED_GENERATIVE_ANSWER_CHUNK = new RecommendationType("BLOCKED_GENERATIVE_ANSWER_CHUNK");

        /// <summary>
        /// Constant BLOCKED_INTENT_ANSWER_CHUNK for RecommendationType
        /// </summary>
        public static readonly RecommendationType BLOCKED_INTENT_ANSWER_CHUNK = new RecommendationType("BLOCKED_INTENT_ANSWER_CHUNK");

        /// <summary>
        /// Constant BLOCKED_NOTES_CHUNK for RecommendationType
        /// </summary>
        public static readonly RecommendationType BLOCKED_NOTES_CHUNK = new RecommendationType("BLOCKED_NOTES_CHUNK");

        /// <summary>
        /// Constant CASE_SUMMARIZATION_CHUNK for RecommendationType
        /// </summary>
        public static readonly RecommendationType CASE_SUMMARIZATION_CHUNK = new RecommendationType("CASE_SUMMARIZATION_CHUNK");

        /// <summary>
        /// Constant DETECTED_INTENT for RecommendationType
        /// </summary>
        public static readonly RecommendationType DETECTED_INTENT = new RecommendationType("DETECTED_INTENT");

        /// <summary>
        /// Constant EMAIL_GENERATIVE_ANSWER_CHUNK for RecommendationType
        /// </summary>
        public static readonly RecommendationType EMAIL_GENERATIVE_ANSWER_CHUNK = new RecommendationType("EMAIL_GENERATIVE_ANSWER_CHUNK");

        /// <summary>
        /// Constant EMAIL_OVERVIEW_CHUNK for RecommendationType
        /// </summary>
        public static readonly RecommendationType EMAIL_OVERVIEW_CHUNK = new RecommendationType("EMAIL_OVERVIEW_CHUNK");

        /// <summary>
        /// Constant EMAIL_RESPONSE_CHUNK for RecommendationType
        /// </summary>
        public static readonly RecommendationType EMAIL_RESPONSE_CHUNK = new RecommendationType("EMAIL_RESPONSE_CHUNK");

        /// <summary>
        /// Constant GENERATIVE_ANSWER for RecommendationType
        /// </summary>
        public static readonly RecommendationType GENERATIVE_ANSWER = new RecommendationType("GENERATIVE_ANSWER");

        /// <summary>
        /// Constant GENERATIVE_ANSWER_CHUNK for RecommendationType
        /// </summary>
        public static readonly RecommendationType GENERATIVE_ANSWER_CHUNK = new RecommendationType("GENERATIVE_ANSWER_CHUNK");

        /// <summary>
        /// Constant GENERATIVE_RESPONSE for RecommendationType
        /// </summary>
        public static readonly RecommendationType GENERATIVE_RESPONSE = new RecommendationType("GENERATIVE_RESPONSE");

        /// <summary>
        /// Constant INTENT_ANSWER_CHUNK for RecommendationType
        /// </summary>
        public static readonly RecommendationType INTENT_ANSWER_CHUNK = new RecommendationType("INTENT_ANSWER_CHUNK");

        /// <summary>
        /// Constant KNOWLEDGE_CONTENT for RecommendationType
        /// </summary>
        public static readonly RecommendationType KNOWLEDGE_CONTENT = new RecommendationType("KNOWLEDGE_CONTENT");

        /// <summary>
        /// Constant NOTES_CHUNK for RecommendationType
        /// </summary>
        public static readonly RecommendationType NOTES_CHUNK = new RecommendationType("NOTES_CHUNK");

        /// <summary>
        /// Constant PROACTIVE_RECOMMENDATION for RecommendationType
        /// </summary>
        public static readonly RecommendationType PROACTIVE_RECOMMENDATION = new RecommendationType("PROACTIVE_RECOMMENDATION");

        /// <summary>
        /// Constant SUGGESTED_MESSAGE for RecommendationType
        /// </summary>
        public static readonly RecommendationType SUGGESTED_MESSAGE = new RecommendationType("SUGGESTED_MESSAGE");

        /// <summary>
        /// Constructs a custom RecommendationType for a value not among the defined constants.
        /// </summary>
        public RecommendationType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RecommendationType FindValue(string value)
        {
            return FindValue<RecommendationType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RecommendationType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ReferenceType.
    /// </summary>
    public class ReferenceType : ConstantClass
    {
        /// <summary>
        /// Constant BEDROCK_KB_CONFLUENCE for ReferenceType
        /// </summary>
        public static readonly ReferenceType BEDROCK_KB_CONFLUENCE = new ReferenceType("BEDROCK_KB_CONFLUENCE");

        /// <summary>
        /// Constant BEDROCK_KB_CUSTOM_DOCUMENT for ReferenceType
        /// </summary>
        public static readonly ReferenceType BEDROCK_KB_CUSTOM_DOCUMENT = new ReferenceType("BEDROCK_KB_CUSTOM_DOCUMENT");

        /// <summary>
        /// Constant BEDROCK_KB_KENDRA for ReferenceType
        /// </summary>
        public static readonly ReferenceType BEDROCK_KB_KENDRA = new ReferenceType("BEDROCK_KB_KENDRA");

        /// <summary>
        /// Constant BEDROCK_KB_S3 for ReferenceType
        /// </summary>
        public static readonly ReferenceType BEDROCK_KB_S3 = new ReferenceType("BEDROCK_KB_S3");

        /// <summary>
        /// Constant BEDROCK_KB_SALESFORCE for ReferenceType
        /// </summary>
        public static readonly ReferenceType BEDROCK_KB_SALESFORCE = new ReferenceType("BEDROCK_KB_SALESFORCE");

        /// <summary>
        /// Constant BEDROCK_KB_SHAREPOINT for ReferenceType
        /// </summary>
        public static readonly ReferenceType BEDROCK_KB_SHAREPOINT = new ReferenceType("BEDROCK_KB_SHAREPOINT");

        /// <summary>
        /// Constant BEDROCK_KB_SQL for ReferenceType
        /// </summary>
        public static readonly ReferenceType BEDROCK_KB_SQL = new ReferenceType("BEDROCK_KB_SQL");

        /// <summary>
        /// Constant BEDROCK_KB_WEB for ReferenceType
        /// </summary>
        public static readonly ReferenceType BEDROCK_KB_WEB = new ReferenceType("BEDROCK_KB_WEB");

        /// <summary>
        /// Constant KNOWLEDGE_BASE for ReferenceType
        /// </summary>
        public static readonly ReferenceType KNOWLEDGE_BASE = new ReferenceType("KNOWLEDGE_BASE");

        /// <summary>
        /// Constant WEB_CRAWLER for ReferenceType
        /// </summary>
        public static readonly ReferenceType WEB_CRAWLER = new ReferenceType("WEB_CRAWLER");

        /// <summary>
        /// Constructs a custom ReferenceType for a value not among the defined constants.
        /// </summary>
        public ReferenceType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ReferenceType FindValue(string value)
        {
            return FindValue<ReferenceType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ReferenceType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type Relevance.
    /// </summary>
    public class Relevance : ConstantClass
    {
        /// <summary>
        /// Constant HELPFUL for Relevance
        /// </summary>
        public static readonly Relevance HELPFUL = new Relevance("HELPFUL");

        /// <summary>
        /// Constant NOT_HELPFUL for Relevance
        /// </summary>
        public static readonly Relevance NOT_HELPFUL = new Relevance("NOT_HELPFUL");

        /// <summary>
        /// Constructs a custom Relevance for a value not among the defined constants.
        /// </summary>
        public Relevance(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static Relevance FindValue(string value)
        {
            return FindValue<Relevance>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator Relevance(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type RelevanceLevel.
    /// </summary>
    public class RelevanceLevel : ConstantClass
    {
        /// <summary>
        /// Constant HIGH for RelevanceLevel
        /// </summary>
        public static readonly RelevanceLevel HIGH = new RelevanceLevel("HIGH");

        /// <summary>
        /// Constant LOW for RelevanceLevel
        /// </summary>
        public static readonly RelevanceLevel LOW = new RelevanceLevel("LOW");

        /// <summary>
        /// Constant MEDIUM for RelevanceLevel
        /// </summary>
        public static readonly RelevanceLevel MEDIUM = new RelevanceLevel("MEDIUM");

        /// <summary>
        /// Constructs a custom RelevanceLevel for a value not among the defined constants.
        /// </summary>
        public RelevanceLevel(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RelevanceLevel FindValue(string value)
        {
            return FindValue<RelevanceLevel>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RelevanceLevel(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type RetrieveErrorCode.
    /// </summary>
    public class RetrieveErrorCode : ConstantClass
    {
        /// <summary>
        /// Constant ACCESS_DENIED for RetrieveErrorCode
        /// </summary>
        public static readonly RetrieveErrorCode ACCESS_DENIED = new RetrieveErrorCode("ACCESS_DENIED");

        /// <summary>
        /// Constant DEPENDENCY_FAILED for RetrieveErrorCode
        /// </summary>
        public static readonly RetrieveErrorCode DEPENDENCY_FAILED = new RetrieveErrorCode("DEPENDENCY_FAILED");

        /// <summary>
        /// Constant INTERNAL_SERVER_ERROR for RetrieveErrorCode
        /// </summary>
        public static readonly RetrieveErrorCode INTERNAL_SERVER_ERROR = new RetrieveErrorCode("INTERNAL_SERVER_ERROR");

        /// <summary>
        /// Constant RESOURCE_NOT_FOUND for RetrieveErrorCode
        /// </summary>
        public static readonly RetrieveErrorCode RESOURCE_NOT_FOUND = new RetrieveErrorCode("RESOURCE_NOT_FOUND");

        /// <summary>
        /// Constant THROTTLED for RetrieveErrorCode
        /// </summary>
        public static readonly RetrieveErrorCode THROTTLED = new RetrieveErrorCode("THROTTLED");

        /// <summary>
        /// Constant VALIDATION_ERROR for RetrieveErrorCode
        /// </summary>
        public static readonly RetrieveErrorCode VALIDATION_ERROR = new RetrieveErrorCode("VALIDATION_ERROR");

        /// <summary>
        /// Constructs a custom RetrieveErrorCode for a value not among the defined constants.
        /// </summary>
        public RetrieveErrorCode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RetrieveErrorCode FindValue(string value)
        {
            return FindValue<RetrieveErrorCode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RetrieveErrorCode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ReturnReason.
    /// </summary>
    public class ReturnReason : ConstantClass
    {
        /// <summary>
        /// Constant COMPLETE for ReturnReason
        /// </summary>
        public static readonly ReturnReason COMPLETE = new ReturnReason("COMPLETE");

        /// <summary>
        /// Constant COMPLETE_WITH_ERROR for ReturnReason
        /// </summary>
        public static readonly ReturnReason COMPLETE_WITH_ERROR = new ReturnReason("COMPLETE_WITH_ERROR");

        /// <summary>
        /// Constant ESCALATE for ReturnReason
        /// </summary>
        public static readonly ReturnReason ESCALATE = new ReturnReason("ESCALATE");

        /// <summary>
        /// Constant OUT_OF_DOMAIN for ReturnReason
        /// </summary>
        public static readonly ReturnReason OUT_OF_DOMAIN = new ReturnReason("OUT_OF_DOMAIN");

        /// <summary>
        /// Constructs a custom ReturnReason for a value not among the defined constants.
        /// </summary>
        public ReturnReason(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ReturnReason FindValue(string value)
        {
            return FindValue<ReturnReason>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ReturnReason(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SessionDataNamespace.
    /// </summary>
    public class SessionDataNamespace : ConstantClass
    {
        /// <summary>
        /// Constant Custom for SessionDataNamespace
        /// </summary>
        public static readonly SessionDataNamespace Custom = new SessionDataNamespace("Custom");

        /// <summary>
        /// Constructs a custom SessionDataNamespace for a value not among the defined constants.
        /// </summary>
        public SessionDataNamespace(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SessionDataNamespace FindValue(string value)
        {
            return FindValue<SessionDataNamespace>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SessionDataNamespace(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SourceContentType.
    /// </summary>
    public class SourceContentType : ConstantClass
    {
        /// <summary>
        /// Constant KNOWLEDGE_CONTENT for SourceContentType
        /// </summary>
        public static readonly SourceContentType KNOWLEDGE_CONTENT = new SourceContentType("KNOWLEDGE_CONTENT");

        /// <summary>
        /// Constructs a custom SourceContentType for a value not among the defined constants.
        /// </summary>
        public SourceContentType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SourceContentType FindValue(string value)
        {
            return FindValue<SourceContentType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SourceContentType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SpanStatus.
    /// </summary>
    public class SpanStatus : ConstantClass
    {
        /// <summary>
        /// Constant ERROR for SpanStatus
        /// </summary>
        public static readonly SpanStatus ERROR = new SpanStatus("ERROR");

        /// <summary>
        /// Constant OK for SpanStatus
        /// </summary>
        public static readonly SpanStatus OK = new SpanStatus("OK");

        /// <summary>
        /// Constant TIMEOUT for SpanStatus
        /// </summary>
        public static readonly SpanStatus TIMEOUT = new SpanStatus("TIMEOUT");

        /// <summary>
        /// Constructs a custom SpanStatus for a value not among the defined constants.
        /// </summary>
        public SpanStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SpanStatus FindValue(string value)
        {
            return FindValue<SpanStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SpanStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SpanType.
    /// </summary>
    public class SpanType : ConstantClass
    {
        /// <summary>
        /// Constant CLIENT for SpanType
        /// </summary>
        public static readonly SpanType CLIENT = new SpanType("CLIENT");

        /// <summary>
        /// Constant INTERNAL for SpanType
        /// </summary>
        public static readonly SpanType INTERNAL = new SpanType("INTERNAL");

        /// <summary>
        /// Constant SERVER for SpanType
        /// </summary>
        public static readonly SpanType SERVER = new SpanType("SERVER");

        /// <summary>
        /// Constructs a custom SpanType for a value not among the defined constants.
        /// </summary>
        public SpanType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SpanType FindValue(string value)
        {
            return FindValue<SpanType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SpanType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type Status.
    /// </summary>
    public class Status : ConstantClass
    {
        /// <summary>
        /// Constant ACTIVE for Status
        /// </summary>
        public static readonly Status ACTIVE = new Status("ACTIVE");

        /// <summary>
        /// Constant CREATE_FAILED for Status
        /// </summary>
        public static readonly Status CREATE_FAILED = new Status("CREATE_FAILED");

        /// <summary>
        /// Constant CREATE_IN_PROGRESS for Status
        /// </summary>
        public static readonly Status CREATE_IN_PROGRESS = new Status("CREATE_IN_PROGRESS");

        /// <summary>
        /// Constant DELETED for Status
        /// </summary>
        public static readonly Status DELETED = new Status("DELETED");

        /// <summary>
        /// Constant DELETE_FAILED for Status
        /// </summary>
        public static readonly Status DELETE_FAILED = new Status("DELETE_FAILED");

        /// <summary>
        /// Constant DELETE_IN_PROGRESS for Status
        /// </summary>
        public static readonly Status DELETE_IN_PROGRESS = new Status("DELETE_IN_PROGRESS");

        /// <summary>
        /// Constructs a custom Status for a value not among the defined constants.
        /// </summary>
        public Status(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static Status FindValue(string value)
        {
            return FindValue<Status>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator Status(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SyncStatus.
    /// </summary>
    public class SyncStatus : ConstantClass
    {
        /// <summary>
        /// Constant CREATE_IN_PROGRESS for SyncStatus
        /// </summary>
        public static readonly SyncStatus CREATE_IN_PROGRESS = new SyncStatus("CREATE_IN_PROGRESS");

        /// <summary>
        /// Constant SYNCING_IN_PROGRESS for SyncStatus
        /// </summary>
        public static readonly SyncStatus SYNCING_IN_PROGRESS = new SyncStatus("SYNCING_IN_PROGRESS");

        /// <summary>
        /// Constant SYNC_FAILED for SyncStatus
        /// </summary>
        public static readonly SyncStatus SYNC_FAILED = new SyncStatus("SYNC_FAILED");

        /// <summary>
        /// Constant SYNC_SUCCESS for SyncStatus
        /// </summary>
        public static readonly SyncStatus SYNC_SUCCESS = new SyncStatus("SYNC_SUCCESS");

        /// <summary>
        /// Constructs a custom SyncStatus for a value not among the defined constants.
        /// </summary>
        public SyncStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SyncStatus FindValue(string value)
        {
            return FindValue<SyncStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SyncStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type TargetType.
    /// </summary>
    public class TargetType : ConstantClass
    {
        /// <summary>
        /// Constant MESSAGE for TargetType
        /// </summary>
        public static readonly TargetType MESSAGE = new TargetType("MESSAGE");

        /// <summary>
        /// Constant RECOMMENDATION for TargetType
        /// </summary>
        public static readonly TargetType RECOMMENDATION = new TargetType("RECOMMENDATION");

        /// <summary>
        /// Constant RESULT for TargetType
        /// </summary>
        public static readonly TargetType RESULT = new TargetType("RESULT");

        /// <summary>
        /// Constructs a custom TargetType for a value not among the defined constants.
        /// </summary>
        public TargetType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TargetType FindValue(string value)
        {
            return FindValue<TargetType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TargetType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ToolOverrideInputValueType.
    /// </summary>
    public class ToolOverrideInputValueType : ConstantClass
    {
        /// <summary>
        /// Constant JSON_STRING for ToolOverrideInputValueType
        /// </summary>
        public static readonly ToolOverrideInputValueType JSON_STRING = new ToolOverrideInputValueType("JSON_STRING");

        /// <summary>
        /// Constant NUMBER for ToolOverrideInputValueType
        /// </summary>
        public static readonly ToolOverrideInputValueType NUMBER = new ToolOverrideInputValueType("NUMBER");

        /// <summary>
        /// Constant STRING for ToolOverrideInputValueType
        /// </summary>
        public static readonly ToolOverrideInputValueType STRING = new ToolOverrideInputValueType("STRING");

        /// <summary>
        /// Constructs a custom ToolOverrideInputValueType for a value not among the defined constants.
        /// </summary>
        public ToolOverrideInputValueType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ToolOverrideInputValueType FindValue(string value)
        {
            return FindValue<ToolOverrideInputValueType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ToolOverrideInputValueType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ToolType.
    /// </summary>
    public class ToolType : ConstantClass
    {
        /// <summary>
        /// Constant CONSTANT for ToolType
        /// </summary>
        public static readonly ToolType CONSTANT = new ToolType("CONSTANT");

        /// <summary>
        /// Constant MODEL_CONTEXT_PROTOCOL for ToolType
        /// </summary>
        public static readonly ToolType MODEL_CONTEXT_PROTOCOL = new ToolType("MODEL_CONTEXT_PROTOCOL");

        /// <summary>
        /// Constant RETURN_TO_CONTROL for ToolType
        /// </summary>
        public static readonly ToolType RETURN_TO_CONTROL = new ToolType("RETURN_TO_CONTROL");

        /// <summary>
        /// Constructs a custom ToolType for a value not among the defined constants.
        /// </summary>
        public ToolType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ToolType FindValue(string value)
        {
            return FindValue<ToolType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ToolType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type UnprocessableContentReason.
    /// </summary>
    public class UnprocessableContentReason : ConstantClass
    {
        /// <summary>
        /// Constant AI_INFERENCE_MODEL_UNAVAILABLE for UnprocessableContentReason
        /// </summary>
        public static readonly UnprocessableContentReason AI_INFERENCE_MODEL_UNAVAILABLE = new UnprocessableContentReason("AI_INFERENCE_MODEL_UNAVAILABLE");

        /// <summary>
        /// Constant ORCHESTRATION_ERROR for UnprocessableContentReason
        /// </summary>
        public static readonly UnprocessableContentReason ORCHESTRATION_ERROR = new UnprocessableContentReason("ORCHESTRATION_ERROR");

        /// <summary>
        /// Constructs a custom UnprocessableContentReason for a value not among the defined constants.
        /// </summary>
        public UnprocessableContentReason(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static UnprocessableContentReason FindValue(string value)
        {
            return FindValue<UnprocessableContentReason>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator UnprocessableContentReason(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type VisibilityStatus.
    /// </summary>
    public class VisibilityStatus : ConstantClass
    {
        /// <summary>
        /// Constant PUBLISHED for VisibilityStatus
        /// </summary>
        public static readonly VisibilityStatus PUBLISHED = new VisibilityStatus("PUBLISHED");

        /// <summary>
        /// Constant SAVED for VisibilityStatus
        /// </summary>
        public static readonly VisibilityStatus SAVED = new VisibilityStatus("SAVED");

        /// <summary>
        /// Constructs a custom VisibilityStatus for a value not among the defined constants.
        /// </summary>
        public VisibilityStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static VisibilityStatus FindValue(string value)
        {
            return FindValue<VisibilityStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator VisibilityStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type WebScopeType.
    /// </summary>
    public class WebScopeType : ConstantClass
    {
        /// <summary>
        /// Constant HOST_ONLY for WebScopeType
        /// </summary>
        public static readonly WebScopeType HOST_ONLY = new WebScopeType("HOST_ONLY");

        /// <summary>
        /// Constant SUBDOMAINS for WebScopeType
        /// </summary>
        public static readonly WebScopeType SUBDOMAINS = new WebScopeType("SUBDOMAINS");

        /// <summary>
        /// Constructs a custom WebScopeType for a value not among the defined constants.
        /// </summary>
        public WebScopeType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static WebScopeType FindValue(string value)
        {
            return FindValue<WebScopeType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator WebScopeType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type WhatsAppSourceConfigurationStatus.
    /// </summary>
    public class WhatsAppSourceConfigurationStatus : ConstantClass
    {
        /// <summary>
        /// Constant INVALID for WhatsAppSourceConfigurationStatus
        /// </summary>
        public static readonly WhatsAppSourceConfigurationStatus INVALID = new WhatsAppSourceConfigurationStatus("INVALID");

        /// <summary>
        /// Constant REJECTED for WhatsAppSourceConfigurationStatus
        /// </summary>
        public static readonly WhatsAppSourceConfigurationStatus REJECTED = new WhatsAppSourceConfigurationStatus("REJECTED");

        /// <summary>
        /// Constant VALID for WhatsAppSourceConfigurationStatus
        /// </summary>
        public static readonly WhatsAppSourceConfigurationStatus VALID = new WhatsAppSourceConfigurationStatus("VALID");

        /// <summary>
        /// Constructs a custom WhatsAppSourceConfigurationStatus for a value not among the defined constants.
        /// </summary>
        public WhatsAppSourceConfigurationStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static WhatsAppSourceConfigurationStatus FindValue(string value)
        {
            return FindValue<WhatsAppSourceConfigurationStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator WhatsAppSourceConfigurationStatus(string value)
        {
            return FindValue(value);
        }
    }
}
