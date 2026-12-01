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

namespace Amazon.Context
{
    /// <summary>
    /// Constants used for properties of type AccessControl.
    /// </summary>
    public class AccessControl : ConstantClass
    {
        /// <summary>
        /// Constant ACL_RESTRICTED for AccessControl
        /// </summary>
        public static readonly AccessControl ACL_RESTRICTED = new AccessControl("ACL_RESTRICTED");

        /// <summary>
        /// Constant NO_ACL for AccessControl
        /// </summary>
        public static readonly AccessControl NO_ACL = new AccessControl("NO_ACL");

        /// <summary>
        /// Constructs a custom AccessControl for a value not among the defined constants.
        /// </summary>
        public AccessControl(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AccessControl FindValue(string value)
        {
            return FindValue<AccessControl>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AccessControl(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AccessEffect.
    /// </summary>
    public class AccessEffect : ConstantClass
    {
        /// <summary>
        /// Constant ALLOW for AccessEffect
        /// </summary>
        public static readonly AccessEffect ALLOW = new AccessEffect("ALLOW");

        /// <summary>
        /// Constant DENY for AccessEffect
        /// </summary>
        public static readonly AccessEffect DENY = new AccessEffect("DENY");

        /// <summary>
        /// Constructs a custom AccessEffect for a value not among the defined constants.
        /// </summary>
        public AccessEffect(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AccessEffect FindValue(string value)
        {
            return FindValue<AccessEffect>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AccessEffect(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type Activity.
    /// </summary>
    public class Activity : ConstantClass
    {
        /// <summary>
        /// Constant DATA_SOURCE_EXTRACTION for Activity
        /// </summary>
        public static readonly Activity DATA_SOURCE_EXTRACTION = new Activity("DATA_SOURCE_EXTRACTION");

        /// <summary>
        /// Constant DATA_SOURCE_INGESTION for Activity
        /// </summary>
        public static readonly Activity DATA_SOURCE_INGESTION = new Activity("DATA_SOURCE_INGESTION");

        /// <summary>
        /// Constant DIRECT_MODIFICATION for Activity
        /// </summary>
        public static readonly Activity DIRECT_MODIFICATION = new Activity("DIRECT_MODIFICATION");

        /// <summary>
        /// Constant ENTITY_RESOLUTION for Activity
        /// </summary>
        public static readonly Activity ENTITY_RESOLUTION = new Activity("ENTITY_RESOLUTION");

        /// <summary>
        /// Constant IMPORT_DATA_DICTIONARY_TASK for Activity
        /// </summary>
        public static readonly Activity IMPORT_DATA_DICTIONARY_TASK = new Activity("IMPORT_DATA_DICTIONARY_TASK");

        /// <summary>
        /// Constant IMPORT_ONTOLOGY_TASK for Activity
        /// </summary>
        public static readonly Activity IMPORT_ONTOLOGY_TASK = new Activity("IMPORT_ONTOLOGY_TASK");

        /// <summary>
        /// Constant IMPORT_VERIFIED_QUERIES_TASK for Activity
        /// </summary>
        public static readonly Activity IMPORT_VERIFIED_QUERIES_TASK = new Activity("IMPORT_VERIFIED_QUERIES_TASK");

        /// <summary>
        /// Constant ONTOLOGY_GROUNDING for Activity
        /// </summary>
        public static readonly Activity ONTOLOGY_GROUNDING = new Activity("ONTOLOGY_GROUNDING");

        /// <summary>
        /// Constant TRACE_ANALYSIS for Activity
        /// </summary>
        public static readonly Activity TRACE_ANALYSIS = new Activity("TRACE_ANALYSIS");

        /// <summary>
        /// Constructs a custom Activity for a value not among the defined constants.
        /// </summary>
        public Activity(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static Activity FindValue(string value)
        {
            return FindValue<Activity>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator Activity(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AgentContextStatus.
    /// </summary>
    public class AgentContextStatus : ConstantClass
    {
        /// <summary>
        /// Constant ACTIVE for AgentContextStatus
        /// </summary>
        public static readonly AgentContextStatus ACTIVE = new AgentContextStatus("ACTIVE");

        /// <summary>
        /// Constant CREATING for AgentContextStatus
        /// </summary>
        public static readonly AgentContextStatus CREATING = new AgentContextStatus("CREATING");

        /// <summary>
        /// Constant DELETING for AgentContextStatus
        /// </summary>
        public static readonly AgentContextStatus DELETING = new AgentContextStatus("DELETING");

        /// <summary>
        /// Constant FAILED for AgentContextStatus
        /// </summary>
        public static readonly AgentContextStatus FAILED = new AgentContextStatus("FAILED");

        /// <summary>
        /// Constant UPDATING for AgentContextStatus
        /// </summary>
        public static readonly AgentContextStatus UPDATING = new AgentContextStatus("UPDATING");

        /// <summary>
        /// Constructs a custom AgentContextStatus for a value not among the defined constants.
        /// </summary>
        public AgentContextStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AgentContextStatus FindValue(string value)
        {
            return FindValue<AgentContextStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AgentContextStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AgenticRetrieveStep.
    /// </summary>
    public class AgenticRetrieveStep : ConstantClass
    {
        /// <summary>
        /// Constant Planning for AgenticRetrieveStep
        /// </summary>
        public static readonly AgenticRetrieveStep Planning = new AgenticRetrieveStep("Planning");

        /// <summary>
        /// Constant Retrieval for AgenticRetrieveStep
        /// </summary>
        public static readonly AgenticRetrieveStep Retrieval = new AgenticRetrieveStep("Retrieval");

        /// <summary>
        /// Constructs a custom AgenticRetrieveStep for a value not among the defined constants.
        /// </summary>
        public AgenticRetrieveStep(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AgenticRetrieveStep FindValue(string value)
        {
            return FindValue<AgenticRetrieveStep>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AgenticRetrieveStep(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AgenticRetrieveStepStatus.
    /// </summary>
    public class AgenticRetrieveStepStatus : ConstantClass
    {
        /// <summary>
        /// Constant FAILED for AgenticRetrieveStepStatus
        /// </summary>
        public static readonly AgenticRetrieveStepStatus FAILED = new AgenticRetrieveStepStatus("FAILED");

        /// <summary>
        /// Constant IN_PROGRESS for AgenticRetrieveStepStatus
        /// </summary>
        public static readonly AgenticRetrieveStepStatus IN_PROGRESS = new AgenticRetrieveStepStatus("IN_PROGRESS");

        /// <summary>
        /// Constant SUCCEEDED for AgenticRetrieveStepStatus
        /// </summary>
        public static readonly AgenticRetrieveStepStatus SUCCEEDED = new AgenticRetrieveStepStatus("SUCCEEDED");

        /// <summary>
        /// Constructs a custom AgenticRetrieveStepStatus for a value not among the defined constants.
        /// </summary>
        public AgenticRetrieveStepStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AgenticRetrieveStepStatus FindValue(string value)
        {
            return FindValue<AgenticRetrieveStepStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AgenticRetrieveStepStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ChangeSetStatus.
    /// </summary>
    public class ChangeSetStatus : ConstantClass
    {
        /// <summary>
        /// Constant AUTHORIZED for ChangeSetStatus
        /// </summary>
        public static readonly ChangeSetStatus AUTHORIZED = new ChangeSetStatus("AUTHORIZED");

        /// <summary>
        /// Constant DRAFT for ChangeSetStatus
        /// </summary>
        public static readonly ChangeSetStatus DRAFT = new ChangeSetStatus("DRAFT");

        /// <summary>
        /// Constant FAILED for ChangeSetStatus
        /// </summary>
        public static readonly ChangeSetStatus FAILED = new ChangeSetStatus("FAILED");

        /// <summary>
        /// Constant PENDING for ChangeSetStatus
        /// </summary>
        public static readonly ChangeSetStatus PENDING = new ChangeSetStatus("PENDING");

        /// <summary>
        /// Constant PUBLISHED for ChangeSetStatus
        /// </summary>
        public static readonly ChangeSetStatus PUBLISHED = new ChangeSetStatus("PUBLISHED");

        /// <summary>
        /// Constant SUPPRESSED for ChangeSetStatus
        /// </summary>
        public static readonly ChangeSetStatus SUPPRESSED = new ChangeSetStatus("SUPPRESSED");

        /// <summary>
        /// Constructs a custom ChangeSetStatus for a value not among the defined constants.
        /// </summary>
        public ChangeSetStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ChangeSetStatus FindValue(string value)
        {
            return FindValue<ChangeSetStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ChangeSetStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ConnectionFailureCode.
    /// </summary>
    public class ConnectionFailureCode : ConstantClass
    {
        /// <summary>
        /// Constant GLUE_CONNECTION_UNAVAILABLE for ConnectionFailureCode
        /// </summary>
        public static readonly ConnectionFailureCode GLUE_CONNECTION_UNAVAILABLE = new ConnectionFailureCode("GLUE_CONNECTION_UNAVAILABLE");

        /// <summary>
        /// Constructs a custom ConnectionFailureCode for a value not among the defined constants.
        /// </summary>
        public ConnectionFailureCode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ConnectionFailureCode FindValue(string value)
        {
            return FindValue<ConnectionFailureCode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ConnectionFailureCode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ConnectionStatus.
    /// </summary>
    public class ConnectionStatus : ConstantClass
    {
        /// <summary>
        /// Constant ACTIVE for ConnectionStatus
        /// </summary>
        public static readonly ConnectionStatus ACTIVE = new ConnectionStatus("ACTIVE");

        /// <summary>
        /// Constant CREATING for ConnectionStatus
        /// </summary>
        public static readonly ConnectionStatus CREATING = new ConnectionStatus("CREATING");

        /// <summary>
        /// Constant DELETING for ConnectionStatus
        /// </summary>
        public static readonly ConnectionStatus DELETING = new ConnectionStatus("DELETING");

        /// <summary>
        /// Constant FAILED for ConnectionStatus
        /// </summary>
        public static readonly ConnectionStatus FAILED = new ConnectionStatus("FAILED");

        /// <summary>
        /// Constant UPDATING for ConnectionStatus
        /// </summary>
        public static readonly ConnectionStatus UPDATING = new ConnectionStatus("UPDATING");

        /// <summary>
        /// Constructs a custom ConnectionStatus for a value not among the defined constants.
        /// </summary>
        public ConnectionStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ConnectionStatus FindValue(string value)
        {
            return FindValue<ConnectionStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ConnectionStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ConnectionType.
    /// </summary>
    public class ConnectionType : ConstantClass
    {
        /// <summary>
        /// Constant BEDROCK_KNOWLEDGE_BASE for ConnectionType
        /// </summary>
        public static readonly ConnectionType BEDROCK_KNOWLEDGE_BASE = new ConnectionType("BEDROCK_KNOWLEDGE_BASE");

        /// <summary>
        /// Constant DATABRICKS for ConnectionType
        /// </summary>
        public static readonly ConnectionType DATABRICKS = new ConnectionType("DATABRICKS");

        /// <summary>
        /// Constant GLUE_DATA_CATALOG for ConnectionType
        /// </summary>
        public static readonly ConnectionType GLUE_DATA_CATALOG = new ConnectionType("GLUE_DATA_CATALOG");

        /// <summary>
        /// Constant SNOWFLAKE for ConnectionType
        /// </summary>
        public static readonly ConnectionType SNOWFLAKE = new ConnectionType("SNOWFLAKE");

        /// <summary>
        /// Constructs a custom ConnectionType for a value not among the defined constants.
        /// </summary>
        public ConnectionType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ConnectionType FindValue(string value)
        {
            return FindValue<ConnectionType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ConnectionType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ContextAgentTracesStatus.
    /// </summary>
    public class ContextAgentTracesStatus : ConstantClass
    {
        /// <summary>
        /// Constant DISABLED for ContextAgentTracesStatus
        /// </summary>
        public static readonly ContextAgentTracesStatus DISABLED = new ContextAgentTracesStatus("DISABLED");

        /// <summary>
        /// Constant ENABLED for ContextAgentTracesStatus
        /// </summary>
        public static readonly ContextAgentTracesStatus ENABLED = new ContextAgentTracesStatus("ENABLED");

        /// <summary>
        /// Constructs a custom ContextAgentTracesStatus for a value not among the defined constants.
        /// </summary>
        public ContextAgentTracesStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ContextAgentTracesStatus FindValue(string value)
        {
            return FindValue<ContextAgentTracesStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ContextAgentTracesStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type CurationPolicyStatus.
    /// </summary>
    public class CurationPolicyStatus : ConstantClass
    {
        /// <summary>
        /// Constant ACTIVE for CurationPolicyStatus
        /// </summary>
        public static readonly CurationPolicyStatus ACTIVE = new CurationPolicyStatus("ACTIVE");

        /// <summary>
        /// Constant DELETED for CurationPolicyStatus
        /// </summary>
        public static readonly CurationPolicyStatus DELETED = new CurationPolicyStatus("DELETED");

        /// <summary>
        /// Constant DRAFT for CurationPolicyStatus
        /// </summary>
        public static readonly CurationPolicyStatus DRAFT = new CurationPolicyStatus("DRAFT");

        /// <summary>
        /// Constructs a custom CurationPolicyStatus for a value not among the defined constants.
        /// </summary>
        public CurationPolicyStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static CurationPolicyStatus FindValue(string value)
        {
            return FindValue<CurationPolicyStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator CurationPolicyStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type CurationPolicyStatusFilter.
    /// </summary>
    public class CurationPolicyStatusFilter : ConstantClass
    {
        /// <summary>
        /// Constant ACTIVE for CurationPolicyStatusFilter
        /// </summary>
        public static readonly CurationPolicyStatusFilter ACTIVE = new CurationPolicyStatusFilter("ACTIVE");

        /// <summary>
        /// Constant DRAFT for CurationPolicyStatusFilter
        /// </summary>
        public static readonly CurationPolicyStatusFilter DRAFT = new CurationPolicyStatusFilter("DRAFT");

        /// <summary>
        /// Constructs a custom CurationPolicyStatusFilter for a value not among the defined constants.
        /// </summary>
        public CurationPolicyStatusFilter(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static CurationPolicyStatusFilter FindValue(string value)
        {
            return FindValue<CurationPolicyStatusFilter>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator CurationPolicyStatusFilter(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type CurationProposalStatus.
    /// </summary>
    public class CurationProposalStatus : ConstantClass
    {
        /// <summary>
        /// Constant APPROVED for CurationProposalStatus
        /// </summary>
        public static readonly CurationProposalStatus APPROVED = new CurationProposalStatus("APPROVED");

        /// <summary>
        /// Constant ARCHIVED for CurationProposalStatus
        /// </summary>
        public static readonly CurationProposalStatus ARCHIVED = new CurationProposalStatus("ARCHIVED");

        /// <summary>
        /// Constant FAILED for CurationProposalStatus
        /// </summary>
        public static readonly CurationProposalStatus FAILED = new CurationProposalStatus("FAILED");

        /// <summary>
        /// Constant PENDING_REVIEW for CurationProposalStatus
        /// </summary>
        public static readonly CurationProposalStatus PENDING_REVIEW = new CurationProposalStatus("PENDING_REVIEW");

        /// <summary>
        /// Constant PUBLISHING for CurationProposalStatus
        /// </summary>
        public static readonly CurationProposalStatus PUBLISHING = new CurationProposalStatus("PUBLISHING");

        /// <summary>
        /// Constant REJECTED for CurationProposalStatus
        /// </summary>
        public static readonly CurationProposalStatus REJECTED = new CurationProposalStatus("REJECTED");

        /// <summary>
        /// Constant SUPERSEDED for CurationProposalStatus
        /// </summary>
        public static readonly CurationProposalStatus SUPERSEDED = new CurationProposalStatus("SUPERSEDED");

        /// <summary>
        /// Constructs a custom CurationProposalStatus for a value not among the defined constants.
        /// </summary>
        public CurationProposalStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static CurationProposalStatus FindValue(string value)
        {
            return FindValue<CurationProposalStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator CurationProposalStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DeletionMode.
    /// </summary>
    public class DeletionMode : ConstantClass
    {
        /// <summary>
        /// Constant DELETE for DeletionMode
        /// </summary>
        public static readonly DeletionMode DELETE = new DeletionMode("DELETE");

        /// <summary>
        /// Constant RETAIN for DeletionMode
        /// </summary>
        public static readonly DeletionMode RETAIN = new DeletionMode("RETAIN");

        /// <summary>
        /// Constructs a custom DeletionMode for a value not among the defined constants.
        /// </summary>
        public DeletionMode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DeletionMode FindValue(string value)
        {
            return FindValue<DeletionMode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DeletionMode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DocumentContentType.
    /// </summary>
    public class DocumentContentType : ConstantClass
    {
        /// <summary>
        /// Constant CSV for DocumentContentType
        /// </summary>
        public static readonly DocumentContentType CSV = new DocumentContentType("CSV");

        /// <summary>
        /// Constant JSON for DocumentContentType
        /// </summary>
        public static readonly DocumentContentType JSON = new DocumentContentType("JSON");

        /// <summary>
        /// Constant MARKDOWN for DocumentContentType
        /// </summary>
        public static readonly DocumentContentType MARKDOWN = new DocumentContentType("MARKDOWN");

        /// <summary>
        /// Constant SQL for DocumentContentType
        /// </summary>
        public static readonly DocumentContentType SQL = new DocumentContentType("SQL");

        /// <summary>
        /// Constant TXT for DocumentContentType
        /// </summary>
        public static readonly DocumentContentType TXT = new DocumentContentType("TXT");

        /// <summary>
        /// Constant YAML for DocumentContentType
        /// </summary>
        public static readonly DocumentContentType YAML = new DocumentContentType("YAML");

        /// <summary>
        /// Constructs a custom DocumentContentType for a value not among the defined constants.
        /// </summary>
        public DocumentContentType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DocumentContentType FindValue(string value)
        {
            return FindValue<DocumentContentType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DocumentContentType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type EmitTrace.
    /// </summary>
    public class EmitTrace : ConstantClass
    {
        /// <summary>
        /// Constant DISABLED for EmitTrace
        /// </summary>
        public static readonly EmitTrace DISABLED = new EmitTrace("DISABLED");

        /// <summary>
        /// Constant ENABLED for EmitTrace
        /// </summary>
        public static readonly EmitTrace ENABLED = new EmitTrace("ENABLED");

        /// <summary>
        /// Constructs a custom EmitTrace for a value not among the defined constants.
        /// </summary>
        public EmitTrace(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static EmitTrace FindValue(string value)
        {
            return FindValue<EmitTrace>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator EmitTrace(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type EncryptionMode.
    /// </summary>
    public class EncryptionMode : ConstantClass
    {
        /// <summary>
        /// Constant AWS_OWNED for EncryptionMode
        /// </summary>
        public static readonly EncryptionMode AWS_OWNED = new EncryptionMode("AWS_OWNED");

        /// <summary>
        /// Constant CUSTOMER_MANAGED for EncryptionMode
        /// </summary>
        public static readonly EncryptionMode CUSTOMER_MANAGED = new EncryptionMode("CUSTOMER_MANAGED");

        /// <summary>
        /// Constructs a custom EncryptionMode for a value not among the defined constants.
        /// </summary>
        public EncryptionMode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static EncryptionMode FindValue(string value)
        {
            return FindValue<EncryptionMode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator EncryptionMode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type EntityResolutionStatus.
    /// </summary>
    public class EntityResolutionStatus : ConstantClass
    {
        /// <summary>
        /// Constant DISABLED for EntityResolutionStatus
        /// </summary>
        public static readonly EntityResolutionStatus DISABLED = new EntityResolutionStatus("DISABLED");

        /// <summary>
        /// Constant ENABLED for EntityResolutionStatus
        /// </summary>
        public static readonly EntityResolutionStatus ENABLED = new EntityResolutionStatus("ENABLED");

        /// <summary>
        /// Constructs a custom EntityResolutionStatus for a value not among the defined constants.
        /// </summary>
        public EntityResolutionStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static EntityResolutionStatus FindValue(string value)
        {
            return FindValue<EntityResolutionStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator EntityResolutionStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type EntityType.
    /// </summary>
    public class EntityType : ConstantClass
    {
        /// <summary>
        /// Constant EDGE for EntityType
        /// </summary>
        public static readonly EntityType EDGE = new EntityType("EDGE");

        /// <summary>
        /// Constant NODE for EntityType
        /// </summary>
        public static readonly EntityType NODE = new EntityType("NODE");

        /// <summary>
        /// Constructs a custom EntityType for a value not among the defined constants.
        /// </summary>
        public EntityType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static EntityType FindValue(string value)
        {
            return FindValue<EntityType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator EntityType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type MessageRole.
    /// </summary>
    public class MessageRole : ConstantClass
    {
        /// <summary>
        /// Constant ASSISTANT for MessageRole
        /// </summary>
        public static readonly MessageRole ASSISTANT = new MessageRole("ASSISTANT");

        /// <summary>
        /// Constant USER for MessageRole
        /// </summary>
        public static readonly MessageRole USER = new MessageRole("USER");

        /// <summary>
        /// Constructs a custom MessageRole for a value not among the defined constants.
        /// </summary>
        public MessageRole(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static MessageRole FindValue(string value)
        {
            return FindValue<MessageRole>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator MessageRole(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type OntologyInductionDocumentContentType.
    /// </summary>
    public class OntologyInductionDocumentContentType : ConstantClass
    {
        /// <summary>
        /// Constant CSV for OntologyInductionDocumentContentType
        /// </summary>
        public static readonly OntologyInductionDocumentContentType CSV = new OntologyInductionDocumentContentType("CSV");

        /// <summary>
        /// Constant DOC for OntologyInductionDocumentContentType
        /// </summary>
        public static readonly OntologyInductionDocumentContentType DOC = new OntologyInductionDocumentContentType("DOC");

        /// <summary>
        /// Constant DOCX for OntologyInductionDocumentContentType
        /// </summary>
        public static readonly OntologyInductionDocumentContentType DOCX = new OntologyInductionDocumentContentType("DOCX");

        /// <summary>
        /// Constant HTML for OntologyInductionDocumentContentType
        /// </summary>
        public static readonly OntologyInductionDocumentContentType HTML = new OntologyInductionDocumentContentType("HTML");

        /// <summary>
        /// Constant JSON for OntologyInductionDocumentContentType
        /// </summary>
        public static readonly OntologyInductionDocumentContentType JSON = new OntologyInductionDocumentContentType("JSON");

        /// <summary>
        /// Constant MARKDOWN for OntologyInductionDocumentContentType
        /// </summary>
        public static readonly OntologyInductionDocumentContentType MARKDOWN = new OntologyInductionDocumentContentType("MARKDOWN");

        /// <summary>
        /// Constant PDF for OntologyInductionDocumentContentType
        /// </summary>
        public static readonly OntologyInductionDocumentContentType PDF = new OntologyInductionDocumentContentType("PDF");

        /// <summary>
        /// Constant TXT for OntologyInductionDocumentContentType
        /// </summary>
        public static readonly OntologyInductionDocumentContentType TXT = new OntologyInductionDocumentContentType("TXT");

        /// <summary>
        /// Constant YAML for OntologyInductionDocumentContentType
        /// </summary>
        public static readonly OntologyInductionDocumentContentType YAML = new OntologyInductionDocumentContentType("YAML");

        /// <summary>
        /// Constructs a custom OntologyInductionDocumentContentType for a value not among the defined constants.
        /// </summary>
        public OntologyInductionDocumentContentType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static OntologyInductionDocumentContentType FindValue(string value)
        {
            return FindValue<OntologyInductionDocumentContentType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator OntologyInductionDocumentContentType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type OntologyInductionStatus.
    /// </summary>
    public class OntologyInductionStatus : ConstantClass
    {
        /// <summary>
        /// Constant CANCELLED for OntologyInductionStatus
        /// </summary>
        public static readonly OntologyInductionStatus CANCELLED = new OntologyInductionStatus("CANCELLED");

        /// <summary>
        /// Constant DRAFT for OntologyInductionStatus
        /// </summary>
        public static readonly OntologyInductionStatus DRAFT = new OntologyInductionStatus("DRAFT");

        /// <summary>
        /// Constant FAILED for OntologyInductionStatus
        /// </summary>
        public static readonly OntologyInductionStatus FAILED = new OntologyInductionStatus("FAILED");

        /// <summary>
        /// Constant INDUCING for OntologyInductionStatus
        /// </summary>
        public static readonly OntologyInductionStatus INDUCING = new OntologyInductionStatus("INDUCING");

        /// <summary>
        /// Constructs a custom OntologyInductionStatus for a value not among the defined constants.
        /// </summary>
        public OntologyInductionStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static OntologyInductionStatus FindValue(string value)
        {
            return FindValue<OntologyInductionStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator OntologyInductionStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type OntologySourceFormat.
    /// </summary>
    public class OntologySourceFormat : ConstantClass
    {
        /// <summary>
        /// Constant TURTLE for OntologySourceFormat
        /// </summary>
        public static readonly OntologySourceFormat TURTLE = new OntologySourceFormat("TURTLE");

        /// <summary>
        /// Constructs a custom OntologySourceFormat for a value not among the defined constants.
        /// </summary>
        public OntologySourceFormat(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static OntologySourceFormat FindValue(string value)
        {
            return FindValue<OntologySourceFormat>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator OntologySourceFormat(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type OntologyStatus.
    /// </summary>
    public class OntologyStatus : ConstantClass
    {
        /// <summary>
        /// Constant DRAFT for OntologyStatus
        /// </summary>
        public static readonly OntologyStatus DRAFT = new OntologyStatus("DRAFT");

        /// <summary>
        /// Constant PUBLISHED for OntologyStatus
        /// </summary>
        public static readonly OntologyStatus PUBLISHED = new OntologyStatus("PUBLISHED");

        /// <summary>
        /// Constructs a custom OntologyStatus for a value not among the defined constants.
        /// </summary>
        public OntologyStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static OntologyStatus FindValue(string value)
        {
            return FindValue<OntologyStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator OntologyStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PrincipalType.
    /// </summary>
    public class PrincipalType : ConstantClass
    {
        /// <summary>
        /// Constant GROUP for PrincipalType
        /// </summary>
        public static readonly PrincipalType GROUP = new PrincipalType("GROUP");

        /// <summary>
        /// Constant USER for PrincipalType
        /// </summary>
        public static readonly PrincipalType USER = new PrincipalType("USER");

        /// <summary>
        /// Constructs a custom PrincipalType for a value not among the defined constants.
        /// </summary>
        public PrincipalType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PrincipalType FindValue(string value)
        {
            return FindValue<PrincipalType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PrincipalType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ResourceSubStatus.
    /// </summary>
    public class ResourceSubStatus : ConstantClass
    {
        /// <summary>
        /// Constant GLUE_CONNECTION_CREATED for ResourceSubStatus
        /// </summary>
        public static readonly ResourceSubStatus GLUE_CONNECTION_CREATED = new ResourceSubStatus("GLUE_CONNECTION_CREATED");

        /// <summary>
        /// Constant GLUE_CONNECTION_VALIDATED for ResourceSubStatus
        /// </summary>
        public static readonly ResourceSubStatus GLUE_CONNECTION_VALIDATED = new ResourceSubStatus("GLUE_CONNECTION_VALIDATED");

        /// <summary>
        /// Constant SYNC_JOB_CREATED for ResourceSubStatus
        /// </summary>
        public static readonly ResourceSubStatus SYNC_JOB_CREATED = new ResourceSubStatus("SYNC_JOB_CREATED");

        /// <summary>
        /// Constructs a custom ResourceSubStatus for a value not among the defined constants.
        /// </summary>
        public ResourceSubStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ResourceSubStatus FindValue(string value)
        {
            return FindValue<ResourceSubStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ResourceSubStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ResourceType.
    /// </summary>
    public class ResourceType : ConstantClass
    {
        /// <summary>
        /// Constant AgentContext for ResourceType
        /// </summary>
        public static readonly ResourceType AgentContext = new ResourceType("agent-context");

        /// <summary>
        /// Constant Connection for ResourceType
        /// </summary>
        public static readonly ResourceType Connection = new ResourceType("connection");

        /// <summary>
        /// Constant CurationPolicy for ResourceType
        /// </summary>
        public static readonly ResourceType CurationPolicy = new ResourceType("curation-policy");

        /// <summary>
        /// Constant Evaluation for ResourceType
        /// </summary>
        public static readonly ResourceType Evaluation = new ResourceType("evaluation");

        /// <summary>
        /// Constant Ontology for ResourceType
        /// </summary>
        public static readonly ResourceType Ontology = new ResourceType("ontology");

        /// <summary>
        /// Constant OntologyInduction for ResourceType
        /// </summary>
        public static readonly ResourceType OntologyInduction = new ResourceType("ontology-induction");

        /// <summary>
        /// Constant ResourcePolicy for ResourceType
        /// </summary>
        public static readonly ResourceType ResourcePolicy = new ResourceType("resource-policy");

        /// <summary>
        /// Constructs a custom ResourceType for a value not among the defined constants.
        /// </summary>
        public ResourceType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ResourceType FindValue(string value)
        {
            return FindValue<ResourceType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ResourceType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type RetrievedContextEntityType.
    /// </summary>
    public class RetrievedContextEntityType : ConstantClass
    {
        /// <summary>
        /// Constant DOCUMENT for RetrievedContextEntityType
        /// </summary>
        public static readonly RetrievedContextEntityType DOCUMENT = new RetrievedContextEntityType("DOCUMENT");

        /// <summary>
        /// Constant EDGE for RetrievedContextEntityType
        /// </summary>
        public static readonly RetrievedContextEntityType EDGE = new RetrievedContextEntityType("EDGE");

        /// <summary>
        /// Constant NODE for RetrievedContextEntityType
        /// </summary>
        public static readonly RetrievedContextEntityType NODE = new RetrievedContextEntityType("NODE");

        /// <summary>
        /// Constructs a custom RetrievedContextEntityType for a value not among the defined constants.
        /// </summary>
        public RetrievedContextEntityType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RetrievedContextEntityType FindValue(string value)
        {
            return FindValue<RetrievedContextEntityType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RetrievedContextEntityType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SearchAgentContextType.
    /// </summary>
    public class SearchAgentContextType : ConstantClass
    {
        /// <summary>
        /// Constant AUTO for SearchAgentContextType
        /// </summary>
        public static readonly SearchAgentContextType AUTO = new SearchAgentContextType("AUTO");

        /// <summary>
        /// Constant KEYWORD for SearchAgentContextType
        /// </summary>
        public static readonly SearchAgentContextType KEYWORD = new SearchAgentContextType("KEYWORD");

        /// <summary>
        /// Constant SEMANTIC for SearchAgentContextType
        /// </summary>
        public static readonly SearchAgentContextType SEMANTIC = new SearchAgentContextType("SEMANTIC");

        /// <summary>
        /// Constructs a custom SearchAgentContextType for a value not among the defined constants.
        /// </summary>
        public SearchAgentContextType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SearchAgentContextType FindValue(string value)
        {
            return FindValue<SearchAgentContextType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SearchAgentContextType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SqlType.
    /// </summary>
    public class SqlType : ConstantClass
    {
        /// <summary>
        /// Constant ARRAY for SqlType
        /// </summary>
        public static readonly SqlType ARRAY = new SqlType("ARRAY");

        /// <summary>
        /// Constant BIGINT for SqlType
        /// </summary>
        public static readonly SqlType BIGINT = new SqlType("BIGINT");

        /// <summary>
        /// Constant BOOLEAN for SqlType
        /// </summary>
        public static readonly SqlType BOOLEAN = new SqlType("BOOLEAN");

        /// <summary>
        /// Constant DATE for SqlType
        /// </summary>
        public static readonly SqlType DATE = new SqlType("DATE");

        /// <summary>
        /// Constant DECIMAL for SqlType
        /// </summary>
        public static readonly SqlType DECIMAL = new SqlType("DECIMAL");

        /// <summary>
        /// Constant DOUBLE for SqlType
        /// </summary>
        public static readonly SqlType DOUBLE = new SqlType("DOUBLE");

        /// <summary>
        /// Constant INTEGER for SqlType
        /// </summary>
        public static readonly SqlType INTEGER = new SqlType("INTEGER");

        /// <summary>
        /// Constant INTERVAL for SqlType
        /// </summary>
        public static readonly SqlType INTERVAL = new SqlType("INTERVAL");

        /// <summary>
        /// Constant MAP for SqlType
        /// </summary>
        public static readonly SqlType MAP = new SqlType("MAP");

        /// <summary>
        /// Constant REAL for SqlType
        /// </summary>
        public static readonly SqlType REAL = new SqlType("REAL");

        /// <summary>
        /// Constant SMALLINT for SqlType
        /// </summary>
        public static readonly SqlType SMALLINT = new SqlType("SMALLINT");

        /// <summary>
        /// Constant STRUCT for SqlType
        /// </summary>
        public static readonly SqlType STRUCT = new SqlType("STRUCT");

        /// <summary>
        /// Constant TIME for SqlType
        /// </summary>
        public static readonly SqlType TIME = new SqlType("TIME");

        /// <summary>
        /// Constant TIMESTAMP for SqlType
        /// </summary>
        public static readonly SqlType TIMESTAMP = new SqlType("TIMESTAMP");

        /// <summary>
        /// Constant TINYINT for SqlType
        /// </summary>
        public static readonly SqlType TINYINT = new SqlType("TINYINT");

        /// <summary>
        /// Constant UNKNOWN for SqlType
        /// </summary>
        public static readonly SqlType UNKNOWN = new SqlType("UNKNOWN");

        /// <summary>
        /// Constant VARBINARY for SqlType
        /// </summary>
        public static readonly SqlType VARBINARY = new SqlType("VARBINARY");

        /// <summary>
        /// Constant VARCHAR for SqlType
        /// </summary>
        public static readonly SqlType VARCHAR = new SqlType("VARCHAR");

        /// <summary>
        /// Constructs a custom SqlType for a value not among the defined constants.
        /// </summary>
        public SqlType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SqlType FindValue(string value)
        {
            return FindValue<SqlType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SqlType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type StatusReasonCode.
    /// </summary>
    public class StatusReasonCode : ConstantClass
    {
        /// <summary>
        /// Constant CONNECTION_REMOVED for StatusReasonCode
        /// </summary>
        public static readonly StatusReasonCode CONNECTION_REMOVED = new StatusReasonCode("CONNECTION_REMOVED");

        /// <summary>
        /// Constant REQUEST_EXPIRED for StatusReasonCode
        /// </summary>
        public static readonly StatusReasonCode REQUEST_EXPIRED = new StatusReasonCode("REQUEST_EXPIRED");

        /// <summary>
        /// Constructs a custom StatusReasonCode for a value not among the defined constants.
        /// </summary>
        public StatusReasonCode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static StatusReasonCode FindValue(string value)
        {
            return FindValue<StatusReasonCode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator StatusReasonCode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SyncFrequency.
    /// </summary>
    public class SyncFrequency : ConstantClass
    {
        /// <summary>
        /// Constant DAILY for SyncFrequency
        /// </summary>
        public static readonly SyncFrequency DAILY = new SyncFrequency("DAILY");

        /// <summary>
        /// Constant HOURLY for SyncFrequency
        /// </summary>
        public static readonly SyncFrequency HOURLY = new SyncFrequency("HOURLY");

        /// <summary>
        /// Constant MONTHLY for SyncFrequency
        /// </summary>
        public static readonly SyncFrequency MONTHLY = new SyncFrequency("MONTHLY");

        /// <summary>
        /// Constant WEEKLY for SyncFrequency
        /// </summary>
        public static readonly SyncFrequency WEEKLY = new SyncFrequency("WEEKLY");

        /// <summary>
        /// Constructs a custom SyncFrequency for a value not among the defined constants.
        /// </summary>
        public SyncFrequency(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SyncFrequency FindValue(string value)
        {
            return FindValue<SyncFrequency>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SyncFrequency(string value)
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
        /// Constant CANCELLED for TaskStatus
        /// </summary>
        public static readonly TaskStatus CANCELLED = new TaskStatus("CANCELLED");

        /// <summary>
        /// Constant CANCELLING for TaskStatus
        /// </summary>
        public static readonly TaskStatus CANCELLING = new TaskStatus("CANCELLING");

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
        /// Constant PENDING for TaskStatus
        /// </summary>
        public static readonly TaskStatus PENDING = new TaskStatus("PENDING");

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
    /// Constants used for properties of type TaskStatusReasonCode.
    /// </summary>
    public class TaskStatusReasonCode : ConstantClass
    {
        /// <summary>
        /// Constant GRAPH_NOT_ACTIVE for TaskStatusReasonCode
        /// </summary>
        public static readonly TaskStatusReasonCode GRAPH_NOT_ACTIVE = new TaskStatusReasonCode("GRAPH_NOT_ACTIVE");

        /// <summary>
        /// Constant ONTOLOGY_ALREADY_IMPORTED for TaskStatusReasonCode
        /// </summary>
        public static readonly TaskStatusReasonCode ONTOLOGY_ALREADY_IMPORTED = new TaskStatusReasonCode("ONTOLOGY_ALREADY_IMPORTED");

        /// <summary>
        /// Constant ONTOLOGY_IMPORT_UNAVAILABLE for TaskStatusReasonCode
        /// </summary>
        public static readonly TaskStatusReasonCode ONTOLOGY_IMPORT_UNAVAILABLE = new TaskStatusReasonCode("ONTOLOGY_IMPORT_UNAVAILABLE");

        /// <summary>
        /// Constant ONTOLOGY_INVALID for TaskStatusReasonCode
        /// </summary>
        public static readonly TaskStatusReasonCode ONTOLOGY_INVALID = new TaskStatusReasonCode("ONTOLOGY_INVALID");

        /// <summary>
        /// Constructs a custom TaskStatusReasonCode for a value not among the defined constants.
        /// </summary>
        public TaskStatusReasonCode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TaskStatusReasonCode FindValue(string value)
        {
            return FindValue<TaskStatusReasonCode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TaskStatusReasonCode(string value)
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
        /// Constant IMPORT_DATA_DICTIONARY for TaskType
        /// </summary>
        public static readonly TaskType IMPORT_DATA_DICTIONARY = new TaskType("IMPORT_DATA_DICTIONARY");

        /// <summary>
        /// Constant IMPORT_ONTOLOGY for TaskType
        /// </summary>
        public static readonly TaskType IMPORT_ONTOLOGY = new TaskType("IMPORT_ONTOLOGY");

        /// <summary>
        /// Constant IMPORT_VERIFIED_QUERIES for TaskType
        /// </summary>
        public static readonly TaskType IMPORT_VERIFIED_QUERIES = new TaskType("IMPORT_VERIFIED_QUERIES");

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
    /// Constants used for properties of type TraceAnalysisStatus.
    /// </summary>
    public class TraceAnalysisStatus : ConstantClass
    {
        /// <summary>
        /// Constant DISABLED for TraceAnalysisStatus
        /// </summary>
        public static readonly TraceAnalysisStatus DISABLED = new TraceAnalysisStatus("DISABLED");

        /// <summary>
        /// Constant ENABLED for TraceAnalysisStatus
        /// </summary>
        public static readonly TraceAnalysisStatus ENABLED = new TraceAnalysisStatus("ENABLED");

        /// <summary>
        /// Constructs a custom TraceAnalysisStatus for a value not among the defined constants.
        /// </summary>
        public TraceAnalysisStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TraceAnalysisStatus FindValue(string value)
        {
            return FindValue<TraceAnalysisStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TraceAnalysisStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type TraceFormat.
    /// </summary>
    public class TraceFormat : ConstantClass
    {
        /// <summary>
        /// Constant ANTHROPIC for TraceFormat
        /// </summary>
        public static readonly TraceFormat ANTHROPIC = new TraceFormat("ANTHROPIC");

        /// <summary>
        /// Constant BEDROCK_CONVERSE for TraceFormat
        /// </summary>
        public static readonly TraceFormat BEDROCK_CONVERSE = new TraceFormat("BEDROCK_CONVERSE");

        /// <summary>
        /// Constant KIRO for TraceFormat
        /// </summary>
        public static readonly TraceFormat KIRO = new TraceFormat("KIRO");

        /// <summary>
        /// Constant OTEL for TraceFormat
        /// </summary>
        public static readonly TraceFormat OTEL = new TraceFormat("OTEL");

        /// <summary>
        /// Constructs a custom TraceFormat for a value not among the defined constants.
        /// </summary>
        public TraceFormat(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TraceFormat FindValue(string value)
        {
            return FindValue<TraceFormat>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TraceFormat(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type TraversalDirection.
    /// </summary>
    public class TraversalDirection : ConstantClass
    {
        /// <summary>
        /// Constant BOTH for TraversalDirection
        /// </summary>
        public static readonly TraversalDirection BOTH = new TraversalDirection("BOTH");

        /// <summary>
        /// Constant INCOMING for TraversalDirection
        /// </summary>
        public static readonly TraversalDirection INCOMING = new TraversalDirection("INCOMING");

        /// <summary>
        /// Constant OUTGOING for TraversalDirection
        /// </summary>
        public static readonly TraversalDirection OUTGOING = new TraversalDirection("OUTGOING");

        /// <summary>
        /// Constructs a custom TraversalDirection for a value not among the defined constants.
        /// </summary>
        public TraversalDirection(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TraversalDirection FindValue(string value)
        {
            return FindValue<TraversalDirection>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TraversalDirection(string value)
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
        /// Constant CannotParse for ValidationExceptionReason
        /// </summary>
        public static readonly ValidationExceptionReason CannotParse = new ValidationExceptionReason("cannotParse");

        /// <summary>
        /// Constant FieldValidationFailed for ValidationExceptionReason
        /// </summary>
        public static readonly ValidationExceptionReason FieldValidationFailed = new ValidationExceptionReason("fieldValidationFailed");

        /// <summary>
        /// Constant Other for ValidationExceptionReason
        /// </summary>
        public static readonly ValidationExceptionReason Other = new ValidationExceptionReason("other");

        /// <summary>
        /// Constant UnknownOperation for ValidationExceptionReason
        /// </summary>
        public static readonly ValidationExceptionReason UnknownOperation = new ValidationExceptionReason("unknownOperation");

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

    /// <summary>
    /// Constants used for properties of type WorkforceSignInStatus.
    /// </summary>
    public class WorkforceSignInStatus : ConstantClass
    {
        /// <summary>
        /// Constant DISABLED for WorkforceSignInStatus
        /// </summary>
        public static readonly WorkforceSignInStatus DISABLED = new WorkforceSignInStatus("DISABLED");

        /// <summary>
        /// Constant ENABLED for WorkforceSignInStatus
        /// </summary>
        public static readonly WorkforceSignInStatus ENABLED = new WorkforceSignInStatus("ENABLED");

        /// <summary>
        /// Constructs a custom WorkforceSignInStatus for a value not among the defined constants.
        /// </summary>
        public WorkforceSignInStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static WorkforceSignInStatus FindValue(string value)
        {
            return FindValue<WorkforceSignInStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator WorkforceSignInStatus(string value)
        {
            return FindValue(value);
        }
    }
}
