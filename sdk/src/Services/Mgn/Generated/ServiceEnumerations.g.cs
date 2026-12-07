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

namespace Amazon.Mgn
{
    /// <summary>
    /// Constants used for properties of type ActionCategory.
    /// </summary>
    public class ActionCategory : ConstantClass
    {
        /// <summary>
        /// Constant BACKUP for ActionCategory
        /// </summary>
        public static readonly ActionCategory BACKUP = new ActionCategory("BACKUP");

        /// <summary>
        /// Constant CONFIGURATION for ActionCategory
        /// </summary>
        public static readonly ActionCategory CONFIGURATION = new ActionCategory("CONFIGURATION");

        /// <summary>
        /// Constant DISASTER_RECOVERY for ActionCategory
        /// </summary>
        public static readonly ActionCategory DISASTER_RECOVERY = new ActionCategory("DISASTER_RECOVERY");

        /// <summary>
        /// Constant LICENSE_AND_SUBSCRIPTION for ActionCategory
        /// </summary>
        public static readonly ActionCategory LICENSE_AND_SUBSCRIPTION = new ActionCategory("LICENSE_AND_SUBSCRIPTION");

        /// <summary>
        /// Constant NETWORKING for ActionCategory
        /// </summary>
        public static readonly ActionCategory NETWORKING = new ActionCategory("NETWORKING");

        /// <summary>
        /// Constant OBSERVABILITY for ActionCategory
        /// </summary>
        public static readonly ActionCategory OBSERVABILITY = new ActionCategory("OBSERVABILITY");

        /// <summary>
        /// Constant OPERATING_SYSTEM for ActionCategory
        /// </summary>
        public static readonly ActionCategory OPERATING_SYSTEM = new ActionCategory("OPERATING_SYSTEM");

        /// <summary>
        /// Constant OTHER for ActionCategory
        /// </summary>
        public static readonly ActionCategory OTHER = new ActionCategory("OTHER");

        /// <summary>
        /// Constant REFACTORING for ActionCategory
        /// </summary>
        public static readonly ActionCategory REFACTORING = new ActionCategory("REFACTORING");

        /// <summary>
        /// Constant SECURITY for ActionCategory
        /// </summary>
        public static readonly ActionCategory SECURITY = new ActionCategory("SECURITY");

        /// <summary>
        /// Constant VALIDATION for ActionCategory
        /// </summary>
        public static readonly ActionCategory VALIDATION = new ActionCategory("VALIDATION");

        /// <summary>
        /// Constructs a custom ActionCategory for a value not among the defined constants.
        /// </summary>
        public ActionCategory(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ActionCategory FindValue(string value)
        {
            return FindValue<ActionCategory>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ActionCategory(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AnalyzerType.
    /// </summary>
    public class AnalyzerType : ConstantClass
    {
        /// <summary>
        /// Constant REACHABILITY_ANALYZER for AnalyzerType
        /// </summary>
        public static readonly AnalyzerType REACHABILITY_ANALYZER = new AnalyzerType("REACHABILITY_ANALYZER");

        /// <summary>
        /// Constructs a custom AnalyzerType for a value not among the defined constants.
        /// </summary>
        public AnalyzerType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AnalyzerType FindValue(string value)
        {
            return FindValue<AnalyzerType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AnalyzerType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ApplicationHealthStatus.
    /// </summary>
    public class ApplicationHealthStatus : ConstantClass
    {
        /// <summary>
        /// Constant ERROR for ApplicationHealthStatus
        /// </summary>
        public static readonly ApplicationHealthStatus ERROR = new ApplicationHealthStatus("ERROR");

        /// <summary>
        /// Constant HEALTHY for ApplicationHealthStatus
        /// </summary>
        public static readonly ApplicationHealthStatus HEALTHY = new ApplicationHealthStatus("HEALTHY");

        /// <summary>
        /// Constant LAGGING for ApplicationHealthStatus
        /// </summary>
        public static readonly ApplicationHealthStatus LAGGING = new ApplicationHealthStatus("LAGGING");

        /// <summary>
        /// Constructs a custom ApplicationHealthStatus for a value not among the defined constants.
        /// </summary>
        public ApplicationHealthStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ApplicationHealthStatus FindValue(string value)
        {
            return FindValue<ApplicationHealthStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ApplicationHealthStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ApplicationProgressStatus.
    /// </summary>
    public class ApplicationProgressStatus : ConstantClass
    {
        /// <summary>
        /// Constant COMPLETED for ApplicationProgressStatus
        /// </summary>
        public static readonly ApplicationProgressStatus COMPLETED = new ApplicationProgressStatus("COMPLETED");

        /// <summary>
        /// Constant IN_PROGRESS for ApplicationProgressStatus
        /// </summary>
        public static readonly ApplicationProgressStatus IN_PROGRESS = new ApplicationProgressStatus("IN_PROGRESS");

        /// <summary>
        /// Constant NOT_STARTED for ApplicationProgressStatus
        /// </summary>
        public static readonly ApplicationProgressStatus NOT_STARTED = new ApplicationProgressStatus("NOT_STARTED");

        /// <summary>
        /// Constructs a custom ApplicationProgressStatus for a value not among the defined constants.
        /// </summary>
        public ApplicationProgressStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ApplicationProgressStatus FindValue(string value)
        {
            return FindValue<ApplicationProgressStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ApplicationProgressStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type BootMode.
    /// </summary>
    public class BootMode : ConstantClass
    {
        /// <summary>
        /// Constant LEGACY_BIOS for BootMode
        /// </summary>
        public static readonly BootMode LEGACY_BIOS = new BootMode("LEGACY_BIOS");

        /// <summary>
        /// Constant UEFI for BootMode
        /// </summary>
        public static readonly BootMode UEFI = new BootMode("UEFI");

        /// <summary>
        /// Constant USE_SOURCE for BootMode
        /// </summary>
        public static readonly BootMode USE_SOURCE = new BootMode("USE_SOURCE");

        /// <summary>
        /// Constructs a custom BootMode for a value not among the defined constants.
        /// </summary>
        public BootMode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static BootMode FindValue(string value)
        {
            return FindValue<BootMode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator BootMode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ChangeServerLifeCycleStateSourceServerLifecycleState.
    /// </summary>
    public class ChangeServerLifeCycleStateSourceServerLifecycleState : ConstantClass
    {
        /// <summary>
        /// Constant CUTOVER for ChangeServerLifeCycleStateSourceServerLifecycleState
        /// </summary>
        public static readonly ChangeServerLifeCycleStateSourceServerLifecycleState CUTOVER = new ChangeServerLifeCycleStateSourceServerLifecycleState("CUTOVER");

        /// <summary>
        /// Constant READY_FOR_CUTOVER for ChangeServerLifeCycleStateSourceServerLifecycleState
        /// </summary>
        public static readonly ChangeServerLifeCycleStateSourceServerLifecycleState READY_FOR_CUTOVER = new ChangeServerLifeCycleStateSourceServerLifecycleState("READY_FOR_CUTOVER");

        /// <summary>
        /// Constant READY_FOR_TEST for ChangeServerLifeCycleStateSourceServerLifecycleState
        /// </summary>
        public static readonly ChangeServerLifeCycleStateSourceServerLifecycleState READY_FOR_TEST = new ChangeServerLifeCycleStateSourceServerLifecycleState("READY_FOR_TEST");

        /// <summary>
        /// Constructs a custom ChangeServerLifeCycleStateSourceServerLifecycleState for a value not among the defined constants.
        /// </summary>
        public ChangeServerLifeCycleStateSourceServerLifecycleState(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ChangeServerLifeCycleStateSourceServerLifecycleState FindValue(string value)
        {
            return FindValue<ChangeServerLifeCycleStateSourceServerLifecycleState>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ChangeServerLifeCycleStateSourceServerLifecycleState(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type CodeGenerationOutputFormatStatus.
    /// </summary>
    public class CodeGenerationOutputFormatStatus : ConstantClass
    {
        /// <summary>
        /// Constant FAILED for CodeGenerationOutputFormatStatus
        /// </summary>
        public static readonly CodeGenerationOutputFormatStatus FAILED = new CodeGenerationOutputFormatStatus("FAILED");

        /// <summary>
        /// Constant SUCCEEDED for CodeGenerationOutputFormatStatus
        /// </summary>
        public static readonly CodeGenerationOutputFormatStatus SUCCEEDED = new CodeGenerationOutputFormatStatus("SUCCEEDED");

        /// <summary>
        /// Constructs a custom CodeGenerationOutputFormatStatus for a value not among the defined constants.
        /// </summary>
        public CodeGenerationOutputFormatStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static CodeGenerationOutputFormatStatus FindValue(string value)
        {
            return FindValue<CodeGenerationOutputFormatStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator CodeGenerationOutputFormatStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type CodeGenerationOutputFormatType.
    /// </summary>
    public class CodeGenerationOutputFormatType : ConstantClass
    {
        /// <summary>
        /// Constant CDK_L1 for CodeGenerationOutputFormatType
        /// </summary>
        public static readonly CodeGenerationOutputFormatType CDK_L1 = new CodeGenerationOutputFormatType("CDK_L1");

        /// <summary>
        /// Constant CDK_L2 for CodeGenerationOutputFormatType
        /// </summary>
        public static readonly CodeGenerationOutputFormatType CDK_L2 = new CodeGenerationOutputFormatType("CDK_L2");

        /// <summary>
        /// Constant LZA for CodeGenerationOutputFormatType
        /// </summary>
        public static readonly CodeGenerationOutputFormatType LZA = new CodeGenerationOutputFormatType("LZA");

        /// <summary>
        /// Constant TERRAFORM for CodeGenerationOutputFormatType
        /// </summary>
        public static readonly CodeGenerationOutputFormatType TERRAFORM = new CodeGenerationOutputFormatType("TERRAFORM");

        /// <summary>
        /// Constructs a custom CodeGenerationOutputFormatType for a value not among the defined constants.
        /// </summary>
        public CodeGenerationOutputFormatType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static CodeGenerationOutputFormatType FindValue(string value)
        {
            return FindValue<CodeGenerationOutputFormatType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator CodeGenerationOutputFormatType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DataReplicationErrorString.
    /// </summary>
    public class DataReplicationErrorString : ConstantClass
    {
        /// <summary>
        /// Constant AGENT_NOT_SEEN for DataReplicationErrorString
        /// </summary>
        public static readonly DataReplicationErrorString AGENT_NOT_SEEN = new DataReplicationErrorString("AGENT_NOT_SEEN");

        /// <summary>
        /// Constant FAILED_TO_ATTACH_STAGING_DISKS for DataReplicationErrorString
        /// </summary>
        public static readonly DataReplicationErrorString FAILED_TO_ATTACH_STAGING_DISKS = new DataReplicationErrorString("FAILED_TO_ATTACH_STAGING_DISKS");

        /// <summary>
        /// Constant FAILED_TO_AUTHENTICATE_WITH_SERVICE for DataReplicationErrorString
        /// </summary>
        public static readonly DataReplicationErrorString FAILED_TO_AUTHENTICATE_WITH_SERVICE = new DataReplicationErrorString("FAILED_TO_AUTHENTICATE_WITH_SERVICE");

        /// <summary>
        /// Constant FAILED_TO_BOOT_REPLICATION_SERVER for DataReplicationErrorString
        /// </summary>
        public static readonly DataReplicationErrorString FAILED_TO_BOOT_REPLICATION_SERVER = new DataReplicationErrorString("FAILED_TO_BOOT_REPLICATION_SERVER");

        /// <summary>
        /// Constant FAILED_TO_CONNECT_AGENT_TO_REPLICATION_SERVER for DataReplicationErrorString
        /// </summary>
        public static readonly DataReplicationErrorString FAILED_TO_CONNECT_AGENT_TO_REPLICATION_SERVER = new DataReplicationErrorString("FAILED_TO_CONNECT_AGENT_TO_REPLICATION_SERVER");

        /// <summary>
        /// Constant FAILED_TO_CREATE_FSX_SNAPSHOT for DataReplicationErrorString
        /// </summary>
        public static readonly DataReplicationErrorString FAILED_TO_CREATE_FSX_SNAPSHOT = new DataReplicationErrorString("FAILED_TO_CREATE_FSX_SNAPSHOT");

        /// <summary>
        /// Constant FAILED_TO_CREATE_SECURITY_GROUP for DataReplicationErrorString
        /// </summary>
        public static readonly DataReplicationErrorString FAILED_TO_CREATE_SECURITY_GROUP = new DataReplicationErrorString("FAILED_TO_CREATE_SECURITY_GROUP");

        /// <summary>
        /// Constant FAILED_TO_CREATE_STAGING_DISKS for DataReplicationErrorString
        /// </summary>
        public static readonly DataReplicationErrorString FAILED_TO_CREATE_STAGING_DISKS = new DataReplicationErrorString("FAILED_TO_CREATE_STAGING_DISKS");

        /// <summary>
        /// Constant FAILED_TO_DOWNLOAD_REPLICATION_SOFTWARE for DataReplicationErrorString
        /// </summary>
        public static readonly DataReplicationErrorString FAILED_TO_DOWNLOAD_REPLICATION_SOFTWARE = new DataReplicationErrorString("FAILED_TO_DOWNLOAD_REPLICATION_SOFTWARE");

        /// <summary>
        /// Constant FAILED_TO_LAUNCH_REPLICATION_SERVER for DataReplicationErrorString
        /// </summary>
        public static readonly DataReplicationErrorString FAILED_TO_LAUNCH_REPLICATION_SERVER = new DataReplicationErrorString("FAILED_TO_LAUNCH_REPLICATION_SERVER");

        /// <summary>
        /// Constant FAILED_TO_PAIR_REPLICATION_SERVER_WITH_AGENT for DataReplicationErrorString
        /// </summary>
        public static readonly DataReplicationErrorString FAILED_TO_PAIR_REPLICATION_SERVER_WITH_AGENT = new DataReplicationErrorString("FAILED_TO_PAIR_REPLICATION_SERVER_WITH_AGENT");

        /// <summary>
        /// Constant FAILED_TO_SETUP_FSX_PROXY for DataReplicationErrorString
        /// </summary>
        public static readonly DataReplicationErrorString FAILED_TO_SETUP_FSX_PROXY = new DataReplicationErrorString("FAILED_TO_SETUP_FSX_PROXY");

        /// <summary>
        /// Constant FAILED_TO_START_DATA_TRANSFER for DataReplicationErrorString
        /// </summary>
        public static readonly DataReplicationErrorString FAILED_TO_START_DATA_TRANSFER = new DataReplicationErrorString("FAILED_TO_START_DATA_TRANSFER");

        /// <summary>
        /// Constant LAST_SNAPSHOT_JOB_FAILED for DataReplicationErrorString
        /// </summary>
        public static readonly DataReplicationErrorString LAST_SNAPSHOT_JOB_FAILED = new DataReplicationErrorString("LAST_SNAPSHOT_JOB_FAILED");

        /// <summary>
        /// Constant NOT_CONVERGING for DataReplicationErrorString
        /// </summary>
        public static readonly DataReplicationErrorString NOT_CONVERGING = new DataReplicationErrorString("NOT_CONVERGING");

        /// <summary>
        /// Constant SNAPSHOTS_FAILURE for DataReplicationErrorString
        /// </summary>
        public static readonly DataReplicationErrorString SNAPSHOTS_FAILURE = new DataReplicationErrorString("SNAPSHOTS_FAILURE");

        /// <summary>
        /// Constant UNSTABLE_NETWORK for DataReplicationErrorString
        /// </summary>
        public static readonly DataReplicationErrorString UNSTABLE_NETWORK = new DataReplicationErrorString("UNSTABLE_NETWORK");

        /// <summary>
        /// Constant UNSUPPORTED_VM_CONFIGURATION for DataReplicationErrorString
        /// </summary>
        public static readonly DataReplicationErrorString UNSUPPORTED_VM_CONFIGURATION = new DataReplicationErrorString("UNSUPPORTED_VM_CONFIGURATION");

        /// <summary>
        /// Constructs a custom DataReplicationErrorString for a value not among the defined constants.
        /// </summary>
        public DataReplicationErrorString(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DataReplicationErrorString FindValue(string value)
        {
            return FindValue<DataReplicationErrorString>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DataReplicationErrorString(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DataReplicationInitiationStepName.
    /// </summary>
    public class DataReplicationInitiationStepName : ConstantClass
    {
        /// <summary>
        /// Constant ATTACH_STAGING_DISKS for DataReplicationInitiationStepName
        /// </summary>
        public static readonly DataReplicationInitiationStepName ATTACH_STAGING_DISKS = new DataReplicationInitiationStepName("ATTACH_STAGING_DISKS");

        /// <summary>
        /// Constant AUTHENTICATE_WITH_SERVICE for DataReplicationInitiationStepName
        /// </summary>
        public static readonly DataReplicationInitiationStepName AUTHENTICATE_WITH_SERVICE = new DataReplicationInitiationStepName("AUTHENTICATE_WITH_SERVICE");

        /// <summary>
        /// Constant BOOT_REPLICATION_SERVER for DataReplicationInitiationStepName
        /// </summary>
        public static readonly DataReplicationInitiationStepName BOOT_REPLICATION_SERVER = new DataReplicationInitiationStepName("BOOT_REPLICATION_SERVER");

        /// <summary>
        /// Constant CONNECT_AGENT_TO_REPLICATION_SERVER for DataReplicationInitiationStepName
        /// </summary>
        public static readonly DataReplicationInitiationStepName CONNECT_AGENT_TO_REPLICATION_SERVER = new DataReplicationInitiationStepName("CONNECT_AGENT_TO_REPLICATION_SERVER");

        /// <summary>
        /// Constant CREATE_SECURITY_GROUP for DataReplicationInitiationStepName
        /// </summary>
        public static readonly DataReplicationInitiationStepName CREATE_SECURITY_GROUP = new DataReplicationInitiationStepName("CREATE_SECURITY_GROUP");

        /// <summary>
        /// Constant CREATE_STAGING_DISKS for DataReplicationInitiationStepName
        /// </summary>
        public static readonly DataReplicationInitiationStepName CREATE_STAGING_DISKS = new DataReplicationInitiationStepName("CREATE_STAGING_DISKS");

        /// <summary>
        /// Constant DOWNLOAD_REPLICATION_SOFTWARE for DataReplicationInitiationStepName
        /// </summary>
        public static readonly DataReplicationInitiationStepName DOWNLOAD_REPLICATION_SOFTWARE = new DataReplicationInitiationStepName("DOWNLOAD_REPLICATION_SOFTWARE");

        /// <summary>
        /// Constant LAUNCH_REPLICATION_SERVER for DataReplicationInitiationStepName
        /// </summary>
        public static readonly DataReplicationInitiationStepName LAUNCH_REPLICATION_SERVER = new DataReplicationInitiationStepName("LAUNCH_REPLICATION_SERVER");

        /// <summary>
        /// Constant PAIR_REPLICATION_SERVER_WITH_AGENT for DataReplicationInitiationStepName
        /// </summary>
        public static readonly DataReplicationInitiationStepName PAIR_REPLICATION_SERVER_WITH_AGENT = new DataReplicationInitiationStepName("PAIR_REPLICATION_SERVER_WITH_AGENT");

        /// <summary>
        /// Constant SETUP_FSX_PROXY for DataReplicationInitiationStepName
        /// </summary>
        public static readonly DataReplicationInitiationStepName SETUP_FSX_PROXY = new DataReplicationInitiationStepName("SETUP_FSX_PROXY");

        /// <summary>
        /// Constant START_DATA_TRANSFER for DataReplicationInitiationStepName
        /// </summary>
        public static readonly DataReplicationInitiationStepName START_DATA_TRANSFER = new DataReplicationInitiationStepName("START_DATA_TRANSFER");

        /// <summary>
        /// Constant WAIT for DataReplicationInitiationStepName
        /// </summary>
        public static readonly DataReplicationInitiationStepName WAIT = new DataReplicationInitiationStepName("WAIT");

        /// <summary>
        /// Constructs a custom DataReplicationInitiationStepName for a value not among the defined constants.
        /// </summary>
        public DataReplicationInitiationStepName(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DataReplicationInitiationStepName FindValue(string value)
        {
            return FindValue<DataReplicationInitiationStepName>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DataReplicationInitiationStepName(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DataReplicationInitiationStepStatus.
    /// </summary>
    public class DataReplicationInitiationStepStatus : ConstantClass
    {
        /// <summary>
        /// Constant FAILED for DataReplicationInitiationStepStatus
        /// </summary>
        public static readonly DataReplicationInitiationStepStatus FAILED = new DataReplicationInitiationStepStatus("FAILED");

        /// <summary>
        /// Constant IN_PROGRESS for DataReplicationInitiationStepStatus
        /// </summary>
        public static readonly DataReplicationInitiationStepStatus IN_PROGRESS = new DataReplicationInitiationStepStatus("IN_PROGRESS");

        /// <summary>
        /// Constant NOT_STARTED for DataReplicationInitiationStepStatus
        /// </summary>
        public static readonly DataReplicationInitiationStepStatus NOT_STARTED = new DataReplicationInitiationStepStatus("NOT_STARTED");

        /// <summary>
        /// Constant SKIPPED for DataReplicationInitiationStepStatus
        /// </summary>
        public static readonly DataReplicationInitiationStepStatus SKIPPED = new DataReplicationInitiationStepStatus("SKIPPED");

        /// <summary>
        /// Constant SUCCEEDED for DataReplicationInitiationStepStatus
        /// </summary>
        public static readonly DataReplicationInitiationStepStatus SUCCEEDED = new DataReplicationInitiationStepStatus("SUCCEEDED");

        /// <summary>
        /// Constructs a custom DataReplicationInitiationStepStatus for a value not among the defined constants.
        /// </summary>
        public DataReplicationInitiationStepStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DataReplicationInitiationStepStatus FindValue(string value)
        {
            return FindValue<DataReplicationInitiationStepStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DataReplicationInitiationStepStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DataReplicationState.
    /// </summary>
    public class DataReplicationState : ConstantClass
    {
        /// <summary>
        /// Constant BACKLOG for DataReplicationState
        /// </summary>
        public static readonly DataReplicationState BACKLOG = new DataReplicationState("BACKLOG");

        /// <summary>
        /// Constant CONTINUOUS for DataReplicationState
        /// </summary>
        public static readonly DataReplicationState CONTINUOUS = new DataReplicationState("CONTINUOUS");

        /// <summary>
        /// Constant CREATING_SNAPSHOT for DataReplicationState
        /// </summary>
        public static readonly DataReplicationState CREATING_SNAPSHOT = new DataReplicationState("CREATING_SNAPSHOT");

        /// <summary>
        /// Constant DISCONNECTED for DataReplicationState
        /// </summary>
        public static readonly DataReplicationState DISCONNECTED = new DataReplicationState("DISCONNECTED");

        /// <summary>
        /// Constant INITIAL_SYNC for DataReplicationState
        /// </summary>
        public static readonly DataReplicationState INITIAL_SYNC = new DataReplicationState("INITIAL_SYNC");

        /// <summary>
        /// Constant INITIATING for DataReplicationState
        /// </summary>
        public static readonly DataReplicationState INITIATING = new DataReplicationState("INITIATING");

        /// <summary>
        /// Constant PAUSED for DataReplicationState
        /// </summary>
        public static readonly DataReplicationState PAUSED = new DataReplicationState("PAUSED");

        /// <summary>
        /// Constant PENDING_SNAPSHOT_SHIPPING for DataReplicationState
        /// </summary>
        public static readonly DataReplicationState PENDING_SNAPSHOT_SHIPPING = new DataReplicationState("PENDING_SNAPSHOT_SHIPPING");

        /// <summary>
        /// Constant RESCAN for DataReplicationState
        /// </summary>
        public static readonly DataReplicationState RESCAN = new DataReplicationState("RESCAN");

        /// <summary>
        /// Constant SHIPPING_SNAPSHOT for DataReplicationState
        /// </summary>
        public static readonly DataReplicationState SHIPPING_SNAPSHOT = new DataReplicationState("SHIPPING_SNAPSHOT");

        /// <summary>
        /// Constant STALLED for DataReplicationState
        /// </summary>
        public static readonly DataReplicationState STALLED = new DataReplicationState("STALLED");

        /// <summary>
        /// Constant STOPPED for DataReplicationState
        /// </summary>
        public static readonly DataReplicationState STOPPED = new DataReplicationState("STOPPED");

        /// <summary>
        /// Constructs a custom DataReplicationState for a value not among the defined constants.
        /// </summary>
        public DataReplicationState(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DataReplicationState FindValue(string value)
        {
            return FindValue<DataReplicationState>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DataReplicationState(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DefinitionType.
    /// </summary>
    public class DefinitionType : ConstantClass
    {
        /// <summary>
        /// Constant MIGRATION for DefinitionType
        /// </summary>
        public static readonly DefinitionType MIGRATION = new DefinitionType("MIGRATION");

        /// <summary>
        /// Constant NEW_NETWORK for DefinitionType
        /// </summary>
        public static readonly DefinitionType NEW_NETWORK = new DefinitionType("NEW_NETWORK");

        /// <summary>
        /// Constructs a custom DefinitionType for a value not among the defined constants.
        /// </summary>
        public DefinitionType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DefinitionType FindValue(string value)
        {
            return FindValue<DefinitionType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DefinitionType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DeleteOnTermination.
    /// </summary>
    public class DeleteOnTermination : ConstantClass
    {
        /// <summary>
        /// Constant DISABLED for DeleteOnTermination
        /// </summary>
        public static readonly DeleteOnTermination DISABLED = new DeleteOnTermination("DISABLED");

        /// <summary>
        /// Constant ENABLED for DeleteOnTermination
        /// </summary>
        public static readonly DeleteOnTermination ENABLED = new DeleteOnTermination("ENABLED");

        /// <summary>
        /// Constructs a custom DeleteOnTermination for a value not among the defined constants.
        /// </summary>
        public DeleteOnTermination(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DeleteOnTermination FindValue(string value)
        {
            return FindValue<DeleteOnTermination>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DeleteOnTermination(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type EncryptionAlgorithm.
    /// </summary>
    public class EncryptionAlgorithm : ConstantClass
    {
        /// <summary>
        /// Constant SHA256 for EncryptionAlgorithm
        /// </summary>
        public static readonly EncryptionAlgorithm SHA256 = new EncryptionAlgorithm("SHA256");

        /// <summary>
        /// Constructs a custom EncryptionAlgorithm for a value not among the defined constants.
        /// </summary>
        public EncryptionAlgorithm(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static EncryptionAlgorithm FindValue(string value)
        {
            return FindValue<EncryptionAlgorithm>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator EncryptionAlgorithm(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ExecutionStage.
    /// </summary>
    public class ExecutionStage : ConstantClass
    {
        /// <summary>
        /// Constant ANALYZE for ExecutionStage
        /// </summary>
        public static readonly ExecutionStage ANALYZE = new ExecutionStage("ANALYZE");

        /// <summary>
        /// Constant CODE_GENERATION for ExecutionStage
        /// </summary>
        public static readonly ExecutionStage CODE_GENERATION = new ExecutionStage("CODE_GENERATION");

        /// <summary>
        /// Constant DEPLOY for ExecutionStage
        /// </summary>
        public static readonly ExecutionStage DEPLOY = new ExecutionStage("DEPLOY");

        /// <summary>
        /// Constant DEPLOYED_STACKS_DELETION for ExecutionStage
        /// </summary>
        public static readonly ExecutionStage DEPLOYED_STACKS_DELETION = new ExecutionStage("DEPLOYED_STACKS_DELETION");

        /// <summary>
        /// Constant MAPPING for ExecutionStage
        /// </summary>
        public static readonly ExecutionStage MAPPING = new ExecutionStage("MAPPING");

        /// <summary>
        /// Constructs a custom ExecutionStage for a value not among the defined constants.
        /// </summary>
        public ExecutionStage(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ExecutionStage FindValue(string value)
        {
            return FindValue<ExecutionStage>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ExecutionStage(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ExecutionStageActivity.
    /// </summary>
    public class ExecutionStageActivity : ConstantClass
    {
        /// <summary>
        /// Constant ANALYZE for ExecutionStageActivity
        /// </summary>
        public static readonly ExecutionStageActivity ANALYZE = new ExecutionStageActivity("ANALYZE");

        /// <summary>
        /// Constant CODE_GENERATION for ExecutionStageActivity
        /// </summary>
        public static readonly ExecutionStageActivity CODE_GENERATION = new ExecutionStageActivity("CODE_GENERATION");

        /// <summary>
        /// Constant DEPLOY for ExecutionStageActivity
        /// </summary>
        public static readonly ExecutionStageActivity DEPLOY = new ExecutionStageActivity("DEPLOY");

        /// <summary>
        /// Constant DEPLOYED_STACKS_DELETION for ExecutionStageActivity
        /// </summary>
        public static readonly ExecutionStageActivity DEPLOYED_STACKS_DELETION = new ExecutionStageActivity("DEPLOYED_STACKS_DELETION");

        /// <summary>
        /// Constant MAPPING for ExecutionStageActivity
        /// </summary>
        public static readonly ExecutionStageActivity MAPPING = new ExecutionStageActivity("MAPPING");

        /// <summary>
        /// Constant MAPPING_UPDATE for ExecutionStageActivity
        /// </summary>
        public static readonly ExecutionStageActivity MAPPING_UPDATE = new ExecutionStageActivity("MAPPING_UPDATE");

        /// <summary>
        /// Constructs a custom ExecutionStageActivity for a value not among the defined constants.
        /// </summary>
        public ExecutionStageActivity(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ExecutionStageActivity FindValue(string value)
        {
            return FindValue<ExecutionStageActivity>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ExecutionStageActivity(string value)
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
        /// Constant FAILED for ExecutionStatus
        /// </summary>
        public static readonly ExecutionStatus FAILED = new ExecutionStatus("FAILED");

        /// <summary>
        /// Constant PENDING for ExecutionStatus
        /// </summary>
        public static readonly ExecutionStatus PENDING = new ExecutionStatus("PENDING");

        /// <summary>
        /// Constant STARTED for ExecutionStatus
        /// </summary>
        public static readonly ExecutionStatus STARTED = new ExecutionStatus("STARTED");

        /// <summary>
        /// Constant SUCCEEDED for ExecutionStatus
        /// </summary>
        public static readonly ExecutionStatus SUCCEEDED = new ExecutionStatus("SUCCEEDED");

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
    /// Constants used for properties of type ExportStatus.
    /// </summary>
    public class ExportStatus : ConstantClass
    {
        /// <summary>
        /// Constant FAILED for ExportStatus
        /// </summary>
        public static readonly ExportStatus FAILED = new ExportStatus("FAILED");

        /// <summary>
        /// Constant PENDING for ExportStatus
        /// </summary>
        public static readonly ExportStatus PENDING = new ExportStatus("PENDING");

        /// <summary>
        /// Constant STARTED for ExportStatus
        /// </summary>
        public static readonly ExportStatus STARTED = new ExportStatus("STARTED");

        /// <summary>
        /// Constant SUCCEEDED for ExportStatus
        /// </summary>
        public static readonly ExportStatus SUCCEEDED = new ExportStatus("SUCCEEDED");

        /// <summary>
        /// Constructs a custom ExportStatus for a value not among the defined constants.
        /// </summary>
        public ExportStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ExportStatus FindValue(string value)
        {
            return FindValue<ExportStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ExportStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type FirstBoot.
    /// </summary>
    public class FirstBoot : ConstantClass
    {
        /// <summary>
        /// Constant STOPPED for FirstBoot
        /// </summary>
        public static readonly FirstBoot STOPPED = new FirstBoot("STOPPED");

        /// <summary>
        /// Constant SUCCEEDED for FirstBoot
        /// </summary>
        public static readonly FirstBoot SUCCEEDED = new FirstBoot("SUCCEEDED");

        /// <summary>
        /// Constant UNKNOWN for FirstBoot
        /// </summary>
        public static readonly FirstBoot UNKNOWN = new FirstBoot("UNKNOWN");

        /// <summary>
        /// Constant WAITING for FirstBoot
        /// </summary>
        public static readonly FirstBoot WAITING = new FirstBoot("WAITING");

        /// <summary>
        /// Constructs a custom FirstBoot for a value not among the defined constants.
        /// </summary>
        public FirstBoot(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static FirstBoot FindValue(string value)
        {
            return FindValue<FirstBoot>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator FirstBoot(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ImportErrorType.
    /// </summary>
    public class ImportErrorType : ConstantClass
    {
        /// <summary>
        /// Constant PROCESSING_ERROR for ImportErrorType
        /// </summary>
        public static readonly ImportErrorType PROCESSING_ERROR = new ImportErrorType("PROCESSING_ERROR");

        /// <summary>
        /// Constant VALIDATION_ERROR for ImportErrorType
        /// </summary>
        public static readonly ImportErrorType VALIDATION_ERROR = new ImportErrorType("VALIDATION_ERROR");

        /// <summary>
        /// Constructs a custom ImportErrorType for a value not among the defined constants.
        /// </summary>
        public ImportErrorType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ImportErrorType FindValue(string value)
        {
            return FindValue<ImportErrorType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ImportErrorType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ImportFileEnrichmentStatus.
    /// </summary>
    public class ImportFileEnrichmentStatus : ConstantClass
    {
        /// <summary>
        /// Constant FAILED for ImportFileEnrichmentStatus
        /// </summary>
        public static readonly ImportFileEnrichmentStatus FAILED = new ImportFileEnrichmentStatus("FAILED");

        /// <summary>
        /// Constant PENDING for ImportFileEnrichmentStatus
        /// </summary>
        public static readonly ImportFileEnrichmentStatus PENDING = new ImportFileEnrichmentStatus("PENDING");

        /// <summary>
        /// Constant STARTED for ImportFileEnrichmentStatus
        /// </summary>
        public static readonly ImportFileEnrichmentStatus STARTED = new ImportFileEnrichmentStatus("STARTED");

        /// <summary>
        /// Constant SUCCEEDED for ImportFileEnrichmentStatus
        /// </summary>
        public static readonly ImportFileEnrichmentStatus SUCCEEDED = new ImportFileEnrichmentStatus("SUCCEEDED");

        /// <summary>
        /// Constant SUCCEEDED_WITH_WARNINGS for ImportFileEnrichmentStatus
        /// </summary>
        public static readonly ImportFileEnrichmentStatus SUCCEEDED_WITH_WARNINGS = new ImportFileEnrichmentStatus("SUCCEEDED_WITH_WARNINGS");

        /// <summary>
        /// Constructs a custom ImportFileEnrichmentStatus for a value not among the defined constants.
        /// </summary>
        public ImportFileEnrichmentStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ImportFileEnrichmentStatus FindValue(string value)
        {
            return FindValue<ImportFileEnrichmentStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ImportFileEnrichmentStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ImportStatus.
    /// </summary>
    public class ImportStatus : ConstantClass
    {
        /// <summary>
        /// Constant FAILED for ImportStatus
        /// </summary>
        public static readonly ImportStatus FAILED = new ImportStatus("FAILED");

        /// <summary>
        /// Constant PENDING for ImportStatus
        /// </summary>
        public static readonly ImportStatus PENDING = new ImportStatus("PENDING");

        /// <summary>
        /// Constant STARTED for ImportStatus
        /// </summary>
        public static readonly ImportStatus STARTED = new ImportStatus("STARTED");

        /// <summary>
        /// Constant SUCCEEDED for ImportStatus
        /// </summary>
        public static readonly ImportStatus SUCCEEDED = new ImportStatus("SUCCEEDED");

        /// <summary>
        /// Constructs a custom ImportStatus for a value not among the defined constants.
        /// </summary>
        public ImportStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ImportStatus FindValue(string value)
        {
            return FindValue<ImportStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ImportStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type InitiatedBy.
    /// </summary>
    public class InitiatedBy : ConstantClass
    {
        /// <summary>
        /// Constant DIAGNOSTIC for InitiatedBy
        /// </summary>
        public static readonly InitiatedBy DIAGNOSTIC = new InitiatedBy("DIAGNOSTIC");

        /// <summary>
        /// Constant START_CUTOVER for InitiatedBy
        /// </summary>
        public static readonly InitiatedBy START_CUTOVER = new InitiatedBy("START_CUTOVER");

        /// <summary>
        /// Constant START_TEST for InitiatedBy
        /// </summary>
        public static readonly InitiatedBy START_TEST = new InitiatedBy("START_TEST");

        /// <summary>
        /// Constant TERMINATE for InitiatedBy
        /// </summary>
        public static readonly InitiatedBy TERMINATE = new InitiatedBy("TERMINATE");

        /// <summary>
        /// Constructs a custom InitiatedBy for a value not among the defined constants.
        /// </summary>
        public InitiatedBy(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static InitiatedBy FindValue(string value)
        {
            return FindValue<InitiatedBy>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator InitiatedBy(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type InsightLevel.
    /// </summary>
    public class InsightLevel : ConstantClass
    {
        /// <summary>
        /// Constant CONSTRUCT for InsightLevel
        /// </summary>
        public static readonly InsightLevel CONSTRUCT = new InsightLevel("CONSTRUCT");

        /// <summary>
        /// Constant RUN for InsightLevel
        /// </summary>
        public static readonly InsightLevel RUN = new InsightLevel("RUN");

        /// <summary>
        /// Constant SEGMENT for InsightLevel
        /// </summary>
        public static readonly InsightLevel SEGMENT = new InsightLevel("SEGMENT");

        /// <summary>
        /// Constructs a custom InsightLevel for a value not among the defined constants.
        /// </summary>
        public InsightLevel(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static InsightLevel FindValue(string value)
        {
            return FindValue<InsightLevel>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator InsightLevel(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type InsightProducerName.
    /// </summary>
    public class InsightProducerName : ConstantClass
    {
        /// <summary>
        /// Constant ANALYZE for InsightProducerName
        /// </summary>
        public static readonly InsightProducerName ANALYZE = new InsightProducerName("ANALYZE");

        /// <summary>
        /// Constant CODE_GENERATION for InsightProducerName
        /// </summary>
        public static readonly InsightProducerName CODE_GENERATION = new InsightProducerName("CODE_GENERATION");

        /// <summary>
        /// Constant DEPLOY for InsightProducerName
        /// </summary>
        public static readonly InsightProducerName DEPLOY = new InsightProducerName("DEPLOY");

        /// <summary>
        /// Constant DEPLOYED_STACKS_DELETION for InsightProducerName
        /// </summary>
        public static readonly InsightProducerName DEPLOYED_STACKS_DELETION = new InsightProducerName("DEPLOYED_STACKS_DELETION");

        /// <summary>
        /// Constant MAPPING for InsightProducerName
        /// </summary>
        public static readonly InsightProducerName MAPPING = new InsightProducerName("MAPPING");

        /// <summary>
        /// Constant MAPPING_UPDATE for InsightProducerName
        /// </summary>
        public static readonly InsightProducerName MAPPING_UPDATE = new InsightProducerName("MAPPING_UPDATE");

        /// <summary>
        /// Constructs a custom InsightProducerName for a value not among the defined constants.
        /// </summary>
        public InsightProducerName(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static InsightProducerName FindValue(string value)
        {
            return FindValue<InsightProducerName>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator InsightProducerName(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type InsightProducerType.
    /// </summary>
    public class InsightProducerType : ConstantClass
    {
        /// <summary>
        /// Constant API for InsightProducerType
        /// </summary>
        public static readonly InsightProducerType API = new InsightProducerType("API");

        /// <summary>
        /// Constant JOB for InsightProducerType
        /// </summary>
        public static readonly InsightProducerType JOB = new InsightProducerType("JOB");

        /// <summary>
        /// Constructs a custom InsightProducerType for a value not among the defined constants.
        /// </summary>
        public InsightProducerType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static InsightProducerType FindValue(string value)
        {
            return FindValue<InsightProducerType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator InsightProducerType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type InsightType.
    /// </summary>
    public class InsightType : ConstantClass
    {
        /// <summary>
        /// Constant BEHAVIOR_CHANGE for InsightType
        /// </summary>
        public static readonly InsightType BEHAVIOR_CHANGE = new InsightType("BEHAVIOR_CHANGE");

        /// <summary>
        /// Constant CONTEXT for InsightType
        /// </summary>
        public static readonly InsightType CONTEXT = new InsightType("CONTEXT");

        /// <summary>
        /// Constant ERROR for InsightType
        /// </summary>
        public static readonly InsightType ERROR = new InsightType("ERROR");

        /// <summary>
        /// Constant EXCLUDED for InsightType
        /// </summary>
        public static readonly InsightType EXCLUDED = new InsightType("EXCLUDED");

        /// <summary>
        /// Constant INFO for InsightType
        /// </summary>
        public static readonly InsightType INFO = new InsightType("INFO");

        /// <summary>
        /// Constant INTENT_GAP for InsightType
        /// </summary>
        public static readonly InsightType INTENT_GAP = new InsightType("INTENT_GAP");

        /// <summary>
        /// Constant QUESTION for InsightType
        /// </summary>
        public static readonly InsightType QUESTION = new InsightType("QUESTION");

        /// <summary>
        /// Constant WARNING for InsightType
        /// </summary>
        public static readonly InsightType WARNING = new InsightType("WARNING");

        /// <summary>
        /// Constructs a custom InsightType for a value not among the defined constants.
        /// </summary>
        public InsightType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static InsightType FindValue(string value)
        {
            return FindValue<InsightType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator InsightType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type InternetProtocol.
    /// </summary>
    public class InternetProtocol : ConstantClass
    {
        /// <summary>
        /// Constant IPV4 for InternetProtocol
        /// </summary>
        public static readonly InternetProtocol IPV4 = new InternetProtocol("IPV4");

        /// <summary>
        /// Constant IPV6 for InternetProtocol
        /// </summary>
        public static readonly InternetProtocol IPV6 = new InternetProtocol("IPV6");

        /// <summary>
        /// Constructs a custom InternetProtocol for a value not among the defined constants.
        /// </summary>
        public InternetProtocol(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static InternetProtocol FindValue(string value)
        {
            return FindValue<InternetProtocol>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator InternetProtocol(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type IpAssignmentStrategy.
    /// </summary>
    public class IpAssignmentStrategy : ConstantClass
    {
        /// <summary>
        /// Constant DYNAMIC for IpAssignmentStrategy
        /// </summary>
        public static readonly IpAssignmentStrategy DYNAMIC = new IpAssignmentStrategy("DYNAMIC");

        /// <summary>
        /// Constant STATIC for IpAssignmentStrategy
        /// </summary>
        public static readonly IpAssignmentStrategy STATIC = new IpAssignmentStrategy("STATIC");

        /// <summary>
        /// Constructs a custom IpAssignmentStrategy for a value not among the defined constants.
        /// </summary>
        public IpAssignmentStrategy(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static IpAssignmentStrategy FindValue(string value)
        {
            return FindValue<IpAssignmentStrategy>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator IpAssignmentStrategy(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type JobLogEvent.
    /// </summary>
    public class JobLogEvent : ConstantClass
    {
        /// <summary>
        /// Constant CLEANUP_END for JobLogEvent
        /// </summary>
        public static readonly JobLogEvent CLEANUP_END = new JobLogEvent("CLEANUP_END");

        /// <summary>
        /// Constant CLEANUP_FAIL for JobLogEvent
        /// </summary>
        public static readonly JobLogEvent CLEANUP_FAIL = new JobLogEvent("CLEANUP_FAIL");

        /// <summary>
        /// Constant CLEANUP_START for JobLogEvent
        /// </summary>
        public static readonly JobLogEvent CLEANUP_START = new JobLogEvent("CLEANUP_START");

        /// <summary>
        /// Constant CONVERSION_END for JobLogEvent
        /// </summary>
        public static readonly JobLogEvent CONVERSION_END = new JobLogEvent("CONVERSION_END");

        /// <summary>
        /// Constant CONVERSION_FAIL for JobLogEvent
        /// </summary>
        public static readonly JobLogEvent CONVERSION_FAIL = new JobLogEvent("CONVERSION_FAIL");

        /// <summary>
        /// Constant CONVERSION_START for JobLogEvent
        /// </summary>
        public static readonly JobLogEvent CONVERSION_START = new JobLogEvent("CONVERSION_START");

        /// <summary>
        /// Constant JOB_CANCEL for JobLogEvent
        /// </summary>
        public static readonly JobLogEvent JOB_CANCEL = new JobLogEvent("JOB_CANCEL");

        /// <summary>
        /// Constant JOB_END for JobLogEvent
        /// </summary>
        public static readonly JobLogEvent JOB_END = new JobLogEvent("JOB_END");

        /// <summary>
        /// Constant JOB_START for JobLogEvent
        /// </summary>
        public static readonly JobLogEvent JOB_START = new JobLogEvent("JOB_START");

        /// <summary>
        /// Constant LAUNCH_FAILED for JobLogEvent
        /// </summary>
        public static readonly JobLogEvent LAUNCH_FAILED = new JobLogEvent("LAUNCH_FAILED");

        /// <summary>
        /// Constant LAUNCH_START for JobLogEvent
        /// </summary>
        public static readonly JobLogEvent LAUNCH_START = new JobLogEvent("LAUNCH_START");

        /// <summary>
        /// Constant SERVER_SKIPPED for JobLogEvent
        /// </summary>
        public static readonly JobLogEvent SERVER_SKIPPED = new JobLogEvent("SERVER_SKIPPED");

        /// <summary>
        /// Constant SNAPSHOT_END for JobLogEvent
        /// </summary>
        public static readonly JobLogEvent SNAPSHOT_END = new JobLogEvent("SNAPSHOT_END");

        /// <summary>
        /// Constant SNAPSHOT_FAIL for JobLogEvent
        /// </summary>
        public static readonly JobLogEvent SNAPSHOT_FAIL = new JobLogEvent("SNAPSHOT_FAIL");

        /// <summary>
        /// Constant SNAPSHOT_START for JobLogEvent
        /// </summary>
        public static readonly JobLogEvent SNAPSHOT_START = new JobLogEvent("SNAPSHOT_START");

        /// <summary>
        /// Constant USING_PREVIOUS_SNAPSHOT for JobLogEvent
        /// </summary>
        public static readonly JobLogEvent USING_PREVIOUS_SNAPSHOT = new JobLogEvent("USING_PREVIOUS_SNAPSHOT");

        /// <summary>
        /// Constructs a custom JobLogEvent for a value not among the defined constants.
        /// </summary>
        public JobLogEvent(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static JobLogEvent FindValue(string value)
        {
            return FindValue<JobLogEvent>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator JobLogEvent(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type JobStatus.
    /// </summary>
    public class JobStatus : ConstantClass
    {
        /// <summary>
        /// Constant COMPLETED for JobStatus
        /// </summary>
        public static readonly JobStatus COMPLETED = new JobStatus("COMPLETED");

        /// <summary>
        /// Constant PENDING for JobStatus
        /// </summary>
        public static readonly JobStatus PENDING = new JobStatus("PENDING");

        /// <summary>
        /// Constant STARTED for JobStatus
        /// </summary>
        public static readonly JobStatus STARTED = new JobStatus("STARTED");

        /// <summary>
        /// Constructs a custom JobStatus for a value not among the defined constants.
        /// </summary>
        public JobStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static JobStatus FindValue(string value)
        {
            return FindValue<JobStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator JobStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type JobType.
    /// </summary>
    public class JobType : ConstantClass
    {
        /// <summary>
        /// Constant LAUNCH for JobType
        /// </summary>
        public static readonly JobType LAUNCH = new JobType("LAUNCH");

        /// <summary>
        /// Constant TERMINATE for JobType
        /// </summary>
        public static readonly JobType TERMINATE = new JobType("TERMINATE");

        /// <summary>
        /// Constructs a custom JobType for a value not among the defined constants.
        /// </summary>
        public JobType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static JobType FindValue(string value)
        {
            return FindValue<JobType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator JobType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type LastKnownCheckStatus.
    /// </summary>
    public class LastKnownCheckStatus : ConstantClass
    {
        /// <summary>
        /// Constant FAILED for LastKnownCheckStatus
        /// </summary>
        public static readonly LastKnownCheckStatus FAILED = new LastKnownCheckStatus("FAILED");

        /// <summary>
        /// Constant PASSED for LastKnownCheckStatus
        /// </summary>
        public static readonly LastKnownCheckStatus PASSED = new LastKnownCheckStatus("PASSED");

        /// <summary>
        /// Constant PENDING for LastKnownCheckStatus
        /// </summary>
        public static readonly LastKnownCheckStatus PENDING = new LastKnownCheckStatus("PENDING");

        /// <summary>
        /// Constructs a custom LastKnownCheckStatus for a value not among the defined constants.
        /// </summary>
        public LastKnownCheckStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static LastKnownCheckStatus FindValue(string value)
        {
            return FindValue<LastKnownCheckStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator LastKnownCheckStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type LastKnownCheckType.
    /// </summary>
    public class LastKnownCheckType : ConstantClass
    {
        /// <summary>
        /// Constant EC2 for LastKnownCheckType
        /// </summary>
        public static readonly LastKnownCheckType EC2 = new LastKnownCheckType("EC2");

        /// <summary>
        /// Constant FSx for LastKnownCheckType
        /// </summary>
        public static readonly LastKnownCheckType FSx = new LastKnownCheckType("FSx");

        /// <summary>
        /// Constructs a custom LastKnownCheckType for a value not among the defined constants.
        /// </summary>
        public LastKnownCheckType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static LastKnownCheckType FindValue(string value)
        {
            return FindValue<LastKnownCheckType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator LastKnownCheckType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type LaunchDisposition.
    /// </summary>
    public class LaunchDisposition : ConstantClass
    {
        /// <summary>
        /// Constant STARTED for LaunchDisposition
        /// </summary>
        public static readonly LaunchDisposition STARTED = new LaunchDisposition("STARTED");

        /// <summary>
        /// Constant STOPPED for LaunchDisposition
        /// </summary>
        public static readonly LaunchDisposition STOPPED = new LaunchDisposition("STOPPED");

        /// <summary>
        /// Constructs a custom LaunchDisposition for a value not among the defined constants.
        /// </summary>
        public LaunchDisposition(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static LaunchDisposition FindValue(string value)
        {
            return FindValue<LaunchDisposition>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator LaunchDisposition(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type LaunchStatus.
    /// </summary>
    public class LaunchStatus : ConstantClass
    {
        /// <summary>
        /// Constant FAILED for LaunchStatus
        /// </summary>
        public static readonly LaunchStatus FAILED = new LaunchStatus("FAILED");

        /// <summary>
        /// Constant IN_PROGRESS for LaunchStatus
        /// </summary>
        public static readonly LaunchStatus IN_PROGRESS = new LaunchStatus("IN_PROGRESS");

        /// <summary>
        /// Constant LAUNCHED for LaunchStatus
        /// </summary>
        public static readonly LaunchStatus LAUNCHED = new LaunchStatus("LAUNCHED");

        /// <summary>
        /// Constant PENDING for LaunchStatus
        /// </summary>
        public static readonly LaunchStatus PENDING = new LaunchStatus("PENDING");

        /// <summary>
        /// Constant TERMINATED for LaunchStatus
        /// </summary>
        public static readonly LaunchStatus TERMINATED = new LaunchStatus("TERMINATED");

        /// <summary>
        /// Constructs a custom LaunchStatus for a value not among the defined constants.
        /// </summary>
        public LaunchStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static LaunchStatus FindValue(string value)
        {
            return FindValue<LaunchStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator LaunchStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type LifeCycleState.
    /// </summary>
    public class LifeCycleState : ConstantClass
    {
        /// <summary>
        /// Constant CUTOVER for LifeCycleState
        /// </summary>
        public static readonly LifeCycleState CUTOVER = new LifeCycleState("CUTOVER");

        /// <summary>
        /// Constant CUTTING_OVER for LifeCycleState
        /// </summary>
        public static readonly LifeCycleState CUTTING_OVER = new LifeCycleState("CUTTING_OVER");

        /// <summary>
        /// Constant DISCONNECTED for LifeCycleState
        /// </summary>
        public static readonly LifeCycleState DISCONNECTED = new LifeCycleState("DISCONNECTED");

        /// <summary>
        /// Constant DISCOVERED for LifeCycleState
        /// </summary>
        public static readonly LifeCycleState DISCOVERED = new LifeCycleState("DISCOVERED");

        /// <summary>
        /// Constant NOT_READY for LifeCycleState
        /// </summary>
        public static readonly LifeCycleState NOT_READY = new LifeCycleState("NOT_READY");

        /// <summary>
        /// Constant PENDING_INSTALLATION for LifeCycleState
        /// </summary>
        public static readonly LifeCycleState PENDING_INSTALLATION = new LifeCycleState("PENDING_INSTALLATION");

        /// <summary>
        /// Constant READY_FOR_CUTOVER for LifeCycleState
        /// </summary>
        public static readonly LifeCycleState READY_FOR_CUTOVER = new LifeCycleState("READY_FOR_CUTOVER");

        /// <summary>
        /// Constant READY_FOR_TEST for LifeCycleState
        /// </summary>
        public static readonly LifeCycleState READY_FOR_TEST = new LifeCycleState("READY_FOR_TEST");

        /// <summary>
        /// Constant STOPPED for LifeCycleState
        /// </summary>
        public static readonly LifeCycleState STOPPED = new LifeCycleState("STOPPED");

        /// <summary>
        /// Constant TESTING for LifeCycleState
        /// </summary>
        public static readonly LifeCycleState TESTING = new LifeCycleState("TESTING");

        /// <summary>
        /// Constructs a custom LifeCycleState for a value not among the defined constants.
        /// </summary>
        public LifeCycleState(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static LifeCycleState FindValue(string value)
        {
            return FindValue<LifeCycleState>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator LifeCycleState(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type NetworkMigrationAnalysisResultStatus.
    /// </summary>
    public class NetworkMigrationAnalysisResultStatus : ConstantClass
    {
        /// <summary>
        /// Constant FAILED for NetworkMigrationAnalysisResultStatus
        /// </summary>
        public static readonly NetworkMigrationAnalysisResultStatus FAILED = new NetworkMigrationAnalysisResultStatus("FAILED");

        /// <summary>
        /// Constant PENDING for NetworkMigrationAnalysisResultStatus
        /// </summary>
        public static readonly NetworkMigrationAnalysisResultStatus PENDING = new NetworkMigrationAnalysisResultStatus("PENDING");

        /// <summary>
        /// Constant STARTED for NetworkMigrationAnalysisResultStatus
        /// </summary>
        public static readonly NetworkMigrationAnalysisResultStatus STARTED = new NetworkMigrationAnalysisResultStatus("STARTED");

        /// <summary>
        /// Constant SUCCEEDED for NetworkMigrationAnalysisResultStatus
        /// </summary>
        public static readonly NetworkMigrationAnalysisResultStatus SUCCEEDED = new NetworkMigrationAnalysisResultStatus("SUCCEEDED");

        /// <summary>
        /// Constructs a custom NetworkMigrationAnalysisResultStatus for a value not among the defined constants.
        /// </summary>
        public NetworkMigrationAnalysisResultStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static NetworkMigrationAnalysisResultStatus FindValue(string value)
        {
            return FindValue<NetworkMigrationAnalysisResultStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator NetworkMigrationAnalysisResultStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type NetworkMigrationCodeGenerationArtifactSubType.
    /// </summary>
    public class NetworkMigrationCodeGenerationArtifactSubType : ConstantClass
    {
        /// <summary>
        /// Constant APPLICATION for NetworkMigrationCodeGenerationArtifactSubType
        /// </summary>
        public static readonly NetworkMigrationCodeGenerationArtifactSubType APPLICATION = new NetworkMigrationCodeGenerationArtifactSubType("APPLICATION");

        /// <summary>
        /// Constant NESTED_STACK for NetworkMigrationCodeGenerationArtifactSubType
        /// </summary>
        public static readonly NetworkMigrationCodeGenerationArtifactSubType NESTED_STACK = new NetworkMigrationCodeGenerationArtifactSubType("NESTED_STACK");

        /// <summary>
        /// Constant STACK for NetworkMigrationCodeGenerationArtifactSubType
        /// </summary>
        public static readonly NetworkMigrationCodeGenerationArtifactSubType STACK = new NetworkMigrationCodeGenerationArtifactSubType("STACK");

        /// <summary>
        /// Constructs a custom NetworkMigrationCodeGenerationArtifactSubType for a value not among the defined constants.
        /// </summary>
        public NetworkMigrationCodeGenerationArtifactSubType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static NetworkMigrationCodeGenerationArtifactSubType FindValue(string value)
        {
            return FindValue<NetworkMigrationCodeGenerationArtifactSubType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator NetworkMigrationCodeGenerationArtifactSubType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type NetworkMigrationCodeGenerationArtifactType.
    /// </summary>
    public class NetworkMigrationCodeGenerationArtifactType : ConstantClass
    {
        /// <summary>
        /// Constant CDKTF_TYPESCRIPT for NetworkMigrationCodeGenerationArtifactType
        /// </summary>
        public static readonly NetworkMigrationCodeGenerationArtifactType CDKTF_TYPESCRIPT = new NetworkMigrationCodeGenerationArtifactType("CDKTF_TYPESCRIPT");

        /// <summary>
        /// Constant CDK_L2_TYPESCRIPT for NetworkMigrationCodeGenerationArtifactType
        /// </summary>
        public static readonly NetworkMigrationCodeGenerationArtifactType CDK_L2_TYPESCRIPT = new NetworkMigrationCodeGenerationArtifactType("CDK_L2_TYPESCRIPT");

        /// <summary>
        /// Constant CDK_TYPESCRIPT for NetworkMigrationCodeGenerationArtifactType
        /// </summary>
        public static readonly NetworkMigrationCodeGenerationArtifactType CDK_TYPESCRIPT = new NetworkMigrationCodeGenerationArtifactType("CDK_TYPESCRIPT");

        /// <summary>
        /// Constant CLOUDFORMATION_TEMPLATE for NetworkMigrationCodeGenerationArtifactType
        /// </summary>
        public static readonly NetworkMigrationCodeGenerationArtifactType CLOUDFORMATION_TEMPLATE = new NetworkMigrationCodeGenerationArtifactType("CLOUDFORMATION_TEMPLATE");

        /// <summary>
        /// Constant TERRAFORM_CONFIGURATION for NetworkMigrationCodeGenerationArtifactType
        /// </summary>
        public static readonly NetworkMigrationCodeGenerationArtifactType TERRAFORM_CONFIGURATION = new NetworkMigrationCodeGenerationArtifactType("TERRAFORM_CONFIGURATION");

        /// <summary>
        /// Constructs a custom NetworkMigrationCodeGenerationArtifactType for a value not among the defined constants.
        /// </summary>
        public NetworkMigrationCodeGenerationArtifactType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static NetworkMigrationCodeGenerationArtifactType FindValue(string value)
        {
            return FindValue<NetworkMigrationCodeGenerationArtifactType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator NetworkMigrationCodeGenerationArtifactType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type NetworkMigrationCodeGenerationSegmentType.
    /// </summary>
    public class NetworkMigrationCodeGenerationSegmentType : ConstantClass
    {
        /// <summary>
        /// Constant APPLIANCE for NetworkMigrationCodeGenerationSegmentType
        /// </summary>
        public static readonly NetworkMigrationCodeGenerationSegmentType APPLIANCE = new NetworkMigrationCodeGenerationSegmentType("APPLIANCE");

        /// <summary>
        /// Constant NETWORK for NetworkMigrationCodeGenerationSegmentType
        /// </summary>
        public static readonly NetworkMigrationCodeGenerationSegmentType NETWORK = new NetworkMigrationCodeGenerationSegmentType("NETWORK");

        /// <summary>
        /// Constant WORKLOAD for NetworkMigrationCodeGenerationSegmentType
        /// </summary>
        public static readonly NetworkMigrationCodeGenerationSegmentType WORKLOAD = new NetworkMigrationCodeGenerationSegmentType("WORKLOAD");

        /// <summary>
        /// Constructs a custom NetworkMigrationCodeGenerationSegmentType for a value not among the defined constants.
        /// </summary>
        public NetworkMigrationCodeGenerationSegmentType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static NetworkMigrationCodeGenerationSegmentType FindValue(string value)
        {
            return FindValue<NetworkMigrationCodeGenerationSegmentType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator NetworkMigrationCodeGenerationSegmentType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type NetworkMigrationDeployedStackStatus.
    /// </summary>
    public class NetworkMigrationDeployedStackStatus : ConstantClass
    {
        /// <summary>
        /// Constant CREATE_COMPLETE for NetworkMigrationDeployedStackStatus
        /// </summary>
        public static readonly NetworkMigrationDeployedStackStatus CREATE_COMPLETE = new NetworkMigrationDeployedStackStatus("CREATE_COMPLETE");

        /// <summary>
        /// Constant CREATE_FAILED for NetworkMigrationDeployedStackStatus
        /// </summary>
        public static readonly NetworkMigrationDeployedStackStatus CREATE_FAILED = new NetworkMigrationDeployedStackStatus("CREATE_FAILED");

        /// <summary>
        /// Constant CREATE_STARTED for NetworkMigrationDeployedStackStatus
        /// </summary>
        public static readonly NetworkMigrationDeployedStackStatus CREATE_STARTED = new NetworkMigrationDeployedStackStatus("CREATE_STARTED");

        /// <summary>
        /// Constant DELETE_COMPLETE for NetworkMigrationDeployedStackStatus
        /// </summary>
        public static readonly NetworkMigrationDeployedStackStatus DELETE_COMPLETE = new NetworkMigrationDeployedStackStatus("DELETE_COMPLETE");

        /// <summary>
        /// Constant DELETE_FAILED for NetworkMigrationDeployedStackStatus
        /// </summary>
        public static readonly NetworkMigrationDeployedStackStatus DELETE_FAILED = new NetworkMigrationDeployedStackStatus("DELETE_FAILED");

        /// <summary>
        /// Constant DELETE_STARTED for NetworkMigrationDeployedStackStatus
        /// </summary>
        public static readonly NetworkMigrationDeployedStackStatus DELETE_STARTED = new NetworkMigrationDeployedStackStatus("DELETE_STARTED");

        /// <summary>
        /// Constructs a custom NetworkMigrationDeployedStackStatus for a value not among the defined constants.
        /// </summary>
        public NetworkMigrationDeployedStackStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static NetworkMigrationDeployedStackStatus FindValue(string value)
        {
            return FindValue<NetworkMigrationDeployedStackStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator NetworkMigrationDeployedStackStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type NetworkMigrationFailedResourceStatus.
    /// </summary>
    public class NetworkMigrationFailedResourceStatus : ConstantClass
    {
        /// <summary>
        /// Constant CREATE_FAILED for NetworkMigrationFailedResourceStatus
        /// </summary>
        public static readonly NetworkMigrationFailedResourceStatus CREATE_FAILED = new NetworkMigrationFailedResourceStatus("CREATE_FAILED");

        /// <summary>
        /// Constant DELETE_FAILED for NetworkMigrationFailedResourceStatus
        /// </summary>
        public static readonly NetworkMigrationFailedResourceStatus DELETE_FAILED = new NetworkMigrationFailedResourceStatus("DELETE_FAILED");

        /// <summary>
        /// Constructs a custom NetworkMigrationFailedResourceStatus for a value not among the defined constants.
        /// </summary>
        public NetworkMigrationFailedResourceStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static NetworkMigrationFailedResourceStatus FindValue(string value)
        {
            return FindValue<NetworkMigrationFailedResourceStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator NetworkMigrationFailedResourceStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type NetworkMigrationJobStatus.
    /// </summary>
    public class NetworkMigrationJobStatus : ConstantClass
    {
        /// <summary>
        /// Constant FAILED for NetworkMigrationJobStatus
        /// </summary>
        public static readonly NetworkMigrationJobStatus FAILED = new NetworkMigrationJobStatus("FAILED");

        /// <summary>
        /// Constant PENDING for NetworkMigrationJobStatus
        /// </summary>
        public static readonly NetworkMigrationJobStatus PENDING = new NetworkMigrationJobStatus("PENDING");

        /// <summary>
        /// Constant STARTED for NetworkMigrationJobStatus
        /// </summary>
        public static readonly NetworkMigrationJobStatus STARTED = new NetworkMigrationJobStatus("STARTED");

        /// <summary>
        /// Constant SUCCEEDED for NetworkMigrationJobStatus
        /// </summary>
        public static readonly NetworkMigrationJobStatus SUCCEEDED = new NetworkMigrationJobStatus("SUCCEEDED");

        /// <summary>
        /// Constructs a custom NetworkMigrationJobStatus for a value not among the defined constants.
        /// </summary>
        public NetworkMigrationJobStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static NetworkMigrationJobStatus FindValue(string value)
        {
            return FindValue<NetworkMigrationJobStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator NetworkMigrationJobStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type NetworkMigrationMapperSegmentType.
    /// </summary>
    public class NetworkMigrationMapperSegmentType : ConstantClass
    {
        /// <summary>
        /// Constant APPLIANCE for NetworkMigrationMapperSegmentType
        /// </summary>
        public static readonly NetworkMigrationMapperSegmentType APPLIANCE = new NetworkMigrationMapperSegmentType("APPLIANCE");

        /// <summary>
        /// Constant WORKLOAD for NetworkMigrationMapperSegmentType
        /// </summary>
        public static readonly NetworkMigrationMapperSegmentType WORKLOAD = new NetworkMigrationMapperSegmentType("WORKLOAD");

        /// <summary>
        /// Constructs a custom NetworkMigrationMapperSegmentType for a value not among the defined constants.
        /// </summary>
        public NetworkMigrationMapperSegmentType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static NetworkMigrationMapperSegmentType FindValue(string value)
        {
            return FindValue<NetworkMigrationMapperSegmentType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator NetworkMigrationMapperSegmentType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type OutpostSnapshotLocation.
    /// </summary>
    public class OutpostSnapshotLocation : ConstantClass
    {
        /// <summary>
        /// Constant OUTPOST for OutpostSnapshotLocation
        /// </summary>
        public static readonly OutpostSnapshotLocation OUTPOST = new OutpostSnapshotLocation("OUTPOST");

        /// <summary>
        /// Constant REGION for OutpostSnapshotLocation
        /// </summary>
        public static readonly OutpostSnapshotLocation REGION = new OutpostSnapshotLocation("REGION");

        /// <summary>
        /// Constructs a custom OutpostSnapshotLocation for a value not among the defined constants.
        /// </summary>
        public OutpostSnapshotLocation(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static OutpostSnapshotLocation FindValue(string value)
        {
            return FindValue<OutpostSnapshotLocation>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator OutpostSnapshotLocation(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PostLaunchActionExecutionStatus.
    /// </summary>
    public class PostLaunchActionExecutionStatus : ConstantClass
    {
        /// <summary>
        /// Constant FAILED for PostLaunchActionExecutionStatus
        /// </summary>
        public static readonly PostLaunchActionExecutionStatus FAILED = new PostLaunchActionExecutionStatus("FAILED");

        /// <summary>
        /// Constant IN_PROGRESS for PostLaunchActionExecutionStatus
        /// </summary>
        public static readonly PostLaunchActionExecutionStatus IN_PROGRESS = new PostLaunchActionExecutionStatus("IN_PROGRESS");

        /// <summary>
        /// Constant SUCCESS for PostLaunchActionExecutionStatus
        /// </summary>
        public static readonly PostLaunchActionExecutionStatus SUCCESS = new PostLaunchActionExecutionStatus("SUCCESS");

        /// <summary>
        /// Constructs a custom PostLaunchActionExecutionStatus for a value not among the defined constants.
        /// </summary>
        public PostLaunchActionExecutionStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PostLaunchActionExecutionStatus FindValue(string value)
        {
            return FindValue<PostLaunchActionExecutionStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PostLaunchActionExecutionStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PostLaunchActionsDeploymentType.
    /// </summary>
    public class PostLaunchActionsDeploymentType : ConstantClass
    {
        /// <summary>
        /// Constant CUTOVER_ONLY for PostLaunchActionsDeploymentType
        /// </summary>
        public static readonly PostLaunchActionsDeploymentType CUTOVER_ONLY = new PostLaunchActionsDeploymentType("CUTOVER_ONLY");

        /// <summary>
        /// Constant TEST_AND_CUTOVER for PostLaunchActionsDeploymentType
        /// </summary>
        public static readonly PostLaunchActionsDeploymentType TEST_AND_CUTOVER = new PostLaunchActionsDeploymentType("TEST_AND_CUTOVER");

        /// <summary>
        /// Constant TEST_ONLY for PostLaunchActionsDeploymentType
        /// </summary>
        public static readonly PostLaunchActionsDeploymentType TEST_ONLY = new PostLaunchActionsDeploymentType("TEST_ONLY");

        /// <summary>
        /// Constructs a custom PostLaunchActionsDeploymentType for a value not among the defined constants.
        /// </summary>
        public PostLaunchActionsDeploymentType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PostLaunchActionsDeploymentType FindValue(string value)
        {
            return FindValue<PostLaunchActionsDeploymentType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PostLaunchActionsDeploymentType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type RemoteSourceActionInvocationStatus.
    /// </summary>
    public class RemoteSourceActionInvocationStatus : ConstantClass
    {
        /// <summary>
        /// Constant CANCELLED for RemoteSourceActionInvocationStatus
        /// </summary>
        public static readonly RemoteSourceActionInvocationStatus CANCELLED = new RemoteSourceActionInvocationStatus("CANCELLED");

        /// <summary>
        /// Constant CANCELLING for RemoteSourceActionInvocationStatus
        /// </summary>
        public static readonly RemoteSourceActionInvocationStatus CANCELLING = new RemoteSourceActionInvocationStatus("CANCELLING");

        /// <summary>
        /// Constant DELAYED for RemoteSourceActionInvocationStatus
        /// </summary>
        public static readonly RemoteSourceActionInvocationStatus DELAYED = new RemoteSourceActionInvocationStatus("DELAYED");

        /// <summary>
        /// Constant FAILED for RemoteSourceActionInvocationStatus
        /// </summary>
        public static readonly RemoteSourceActionInvocationStatus FAILED = new RemoteSourceActionInvocationStatus("FAILED");

        /// <summary>
        /// Constant IN_PROGRESS for RemoteSourceActionInvocationStatus
        /// </summary>
        public static readonly RemoteSourceActionInvocationStatus IN_PROGRESS = new RemoteSourceActionInvocationStatus("IN_PROGRESS");

        /// <summary>
        /// Constant PENDING for RemoteSourceActionInvocationStatus
        /// </summary>
        public static readonly RemoteSourceActionInvocationStatus PENDING = new RemoteSourceActionInvocationStatus("PENDING");

        /// <summary>
        /// Constant STALLED for RemoteSourceActionInvocationStatus
        /// </summary>
        public static readonly RemoteSourceActionInvocationStatus STALLED = new RemoteSourceActionInvocationStatus("STALLED");

        /// <summary>
        /// Constant SUCCESS for RemoteSourceActionInvocationStatus
        /// </summary>
        public static readonly RemoteSourceActionInvocationStatus SUCCESS = new RemoteSourceActionInvocationStatus("SUCCESS");

        /// <summary>
        /// Constant TIMED_OUT for RemoteSourceActionInvocationStatus
        /// </summary>
        public static readonly RemoteSourceActionInvocationStatus TIMED_OUT = new RemoteSourceActionInvocationStatus("TIMED_OUT");

        /// <summary>
        /// Constructs a custom RemoteSourceActionInvocationStatus for a value not among the defined constants.
        /// </summary>
        public RemoteSourceActionInvocationStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RemoteSourceActionInvocationStatus FindValue(string value)
        {
            return FindValue<RemoteSourceActionInvocationStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RemoteSourceActionInvocationStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type RemoteSourceActionJobStatus.
    /// </summary>
    public class RemoteSourceActionJobStatus : ConstantClass
    {
        /// <summary>
        /// Constant COMPLETED for RemoteSourceActionJobStatus
        /// </summary>
        public static readonly RemoteSourceActionJobStatus COMPLETED = new RemoteSourceActionJobStatus("COMPLETED");

        /// <summary>
        /// Constant FAILED for RemoteSourceActionJobStatus
        /// </summary>
        public static readonly RemoteSourceActionJobStatus FAILED = new RemoteSourceActionJobStatus("FAILED");

        /// <summary>
        /// Constant PENDING for RemoteSourceActionJobStatus
        /// </summary>
        public static readonly RemoteSourceActionJobStatus PENDING = new RemoteSourceActionJobStatus("PENDING");

        /// <summary>
        /// Constant RUNNING for RemoteSourceActionJobStatus
        /// </summary>
        public static readonly RemoteSourceActionJobStatus RUNNING = new RemoteSourceActionJobStatus("RUNNING");

        /// <summary>
        /// Constant STALLED for RemoteSourceActionJobStatus
        /// </summary>
        public static readonly RemoteSourceActionJobStatus STALLED = new RemoteSourceActionJobStatus("STALLED");

        /// <summary>
        /// Constructs a custom RemoteSourceActionJobStatus for a value not among the defined constants.
        /// </summary>
        public RemoteSourceActionJobStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RemoteSourceActionJobStatus FindValue(string value)
        {
            return FindValue<RemoteSourceActionJobStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RemoteSourceActionJobStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ReplicationConfigurationDataPlaneRouting.
    /// </summary>
    public class ReplicationConfigurationDataPlaneRouting : ConstantClass
    {
        /// <summary>
        /// Constant PRIVATE_IP for ReplicationConfigurationDataPlaneRouting
        /// </summary>
        public static readonly ReplicationConfigurationDataPlaneRouting PRIVATE_IP = new ReplicationConfigurationDataPlaneRouting("PRIVATE_IP");

        /// <summary>
        /// Constant PUBLIC_IP for ReplicationConfigurationDataPlaneRouting
        /// </summary>
        public static readonly ReplicationConfigurationDataPlaneRouting PUBLIC_IP = new ReplicationConfigurationDataPlaneRouting("PUBLIC_IP");

        /// <summary>
        /// Constructs a custom ReplicationConfigurationDataPlaneRouting for a value not among the defined constants.
        /// </summary>
        public ReplicationConfigurationDataPlaneRouting(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ReplicationConfigurationDataPlaneRouting FindValue(string value)
        {
            return FindValue<ReplicationConfigurationDataPlaneRouting>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ReplicationConfigurationDataPlaneRouting(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ReplicationConfigurationDefaultLargeStagingDiskType.
    /// </summary>
    public class ReplicationConfigurationDefaultLargeStagingDiskType : ConstantClass
    {
        /// <summary>
        /// Constant GP2 for ReplicationConfigurationDefaultLargeStagingDiskType
        /// </summary>
        public static readonly ReplicationConfigurationDefaultLargeStagingDiskType GP2 = new ReplicationConfigurationDefaultLargeStagingDiskType("GP2");

        /// <summary>
        /// Constant GP3 for ReplicationConfigurationDefaultLargeStagingDiskType
        /// </summary>
        public static readonly ReplicationConfigurationDefaultLargeStagingDiskType GP3 = new ReplicationConfigurationDefaultLargeStagingDiskType("GP3");

        /// <summary>
        /// Constant ST1 for ReplicationConfigurationDefaultLargeStagingDiskType
        /// </summary>
        public static readonly ReplicationConfigurationDefaultLargeStagingDiskType ST1 = new ReplicationConfigurationDefaultLargeStagingDiskType("ST1");

        /// <summary>
        /// Constructs a custom ReplicationConfigurationDefaultLargeStagingDiskType for a value not among the defined constants.
        /// </summary>
        public ReplicationConfigurationDefaultLargeStagingDiskType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ReplicationConfigurationDefaultLargeStagingDiskType FindValue(string value)
        {
            return FindValue<ReplicationConfigurationDefaultLargeStagingDiskType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ReplicationConfigurationDefaultLargeStagingDiskType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ReplicationConfigurationEbsEncryption.
    /// </summary>
    public class ReplicationConfigurationEbsEncryption : ConstantClass
    {
        /// <summary>
        /// Constant CUSTOM for ReplicationConfigurationEbsEncryption
        /// </summary>
        public static readonly ReplicationConfigurationEbsEncryption CUSTOM = new ReplicationConfigurationEbsEncryption("CUSTOM");

        /// <summary>
        /// Constant DEFAULT for ReplicationConfigurationEbsEncryption
        /// </summary>
        public static readonly ReplicationConfigurationEbsEncryption DEFAULT = new ReplicationConfigurationEbsEncryption("DEFAULT");

        /// <summary>
        /// Constructs a custom ReplicationConfigurationEbsEncryption for a value not among the defined constants.
        /// </summary>
        public ReplicationConfigurationEbsEncryption(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ReplicationConfigurationEbsEncryption FindValue(string value)
        {
            return FindValue<ReplicationConfigurationEbsEncryption>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ReplicationConfigurationEbsEncryption(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ReplicationConfigurationReplicatedDiskStagingDiskType.
    /// </summary>
    public class ReplicationConfigurationReplicatedDiskStagingDiskType : ConstantClass
    {
        /// <summary>
        /// Constant AUTO for ReplicationConfigurationReplicatedDiskStagingDiskType
        /// </summary>
        public static readonly ReplicationConfigurationReplicatedDiskStagingDiskType AUTO = new ReplicationConfigurationReplicatedDiskStagingDiskType("AUTO");

        /// <summary>
        /// Constant FSX_ONTAP for ReplicationConfigurationReplicatedDiskStagingDiskType
        /// </summary>
        public static readonly ReplicationConfigurationReplicatedDiskStagingDiskType FSX_ONTAP = new ReplicationConfigurationReplicatedDiskStagingDiskType("FSX_ONTAP");

        /// <summary>
        /// Constant GP2 for ReplicationConfigurationReplicatedDiskStagingDiskType
        /// </summary>
        public static readonly ReplicationConfigurationReplicatedDiskStagingDiskType GP2 = new ReplicationConfigurationReplicatedDiskStagingDiskType("GP2");

        /// <summary>
        /// Constant GP3 for ReplicationConfigurationReplicatedDiskStagingDiskType
        /// </summary>
        public static readonly ReplicationConfigurationReplicatedDiskStagingDiskType GP3 = new ReplicationConfigurationReplicatedDiskStagingDiskType("GP3");

        /// <summary>
        /// Constant IO1 for ReplicationConfigurationReplicatedDiskStagingDiskType
        /// </summary>
        public static readonly ReplicationConfigurationReplicatedDiskStagingDiskType IO1 = new ReplicationConfigurationReplicatedDiskStagingDiskType("IO1");

        /// <summary>
        /// Constant IO2 for ReplicationConfigurationReplicatedDiskStagingDiskType
        /// </summary>
        public static readonly ReplicationConfigurationReplicatedDiskStagingDiskType IO2 = new ReplicationConfigurationReplicatedDiskStagingDiskType("IO2");

        /// <summary>
        /// Constant SC1 for ReplicationConfigurationReplicatedDiskStagingDiskType
        /// </summary>
        public static readonly ReplicationConfigurationReplicatedDiskStagingDiskType SC1 = new ReplicationConfigurationReplicatedDiskStagingDiskType("SC1");

        /// <summary>
        /// Constant ST1 for ReplicationConfigurationReplicatedDiskStagingDiskType
        /// </summary>
        public static readonly ReplicationConfigurationReplicatedDiskStagingDiskType ST1 = new ReplicationConfigurationReplicatedDiskStagingDiskType("ST1");

        /// <summary>
        /// Constant STANDARD for ReplicationConfigurationReplicatedDiskStagingDiskType
        /// </summary>
        public static readonly ReplicationConfigurationReplicatedDiskStagingDiskType STANDARD = new ReplicationConfigurationReplicatedDiskStagingDiskType("STANDARD");

        /// <summary>
        /// Constructs a custom ReplicationConfigurationReplicatedDiskStagingDiskType for a value not among the defined constants.
        /// </summary>
        public ReplicationConfigurationReplicatedDiskStagingDiskType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ReplicationConfigurationReplicatedDiskStagingDiskType FindValue(string value)
        {
            return FindValue<ReplicationConfigurationReplicatedDiskStagingDiskType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ReplicationConfigurationReplicatedDiskStagingDiskType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ReplicationType.
    /// </summary>
    public class ReplicationType : ConstantClass
    {
        /// <summary>
        /// Constant AGENT_BASED for ReplicationType
        /// </summary>
        public static readonly ReplicationType AGENT_BASED = new ReplicationType("AGENT_BASED");

        /// <summary>
        /// Constant SNAPSHOT_SHIPPING for ReplicationType
        /// </summary>
        public static readonly ReplicationType SNAPSHOT_SHIPPING = new ReplicationType("SNAPSHOT_SHIPPING");

        /// <summary>
        /// Constructs a custom ReplicationType for a value not among the defined constants.
        /// </summary>
        public ReplicationType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ReplicationType FindValue(string value)
        {
            return FindValue<ReplicationType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ReplicationType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SecurityGroupMappingStrategy.
    /// </summary>
    public class SecurityGroupMappingStrategy : ConstantClass
    {
        /// <summary>
        /// Constant MAP for SecurityGroupMappingStrategy
        /// </summary>
        public static readonly SecurityGroupMappingStrategy MAP = new SecurityGroupMappingStrategy("MAP");

        /// <summary>
        /// Constant MAP_DHCP for SecurityGroupMappingStrategy
        /// </summary>
        public static readonly SecurityGroupMappingStrategy MAP_DHCP = new SecurityGroupMappingStrategy("MAP_DHCP");

        /// <summary>
        /// Constant SKIP for SecurityGroupMappingStrategy
        /// </summary>
        public static readonly SecurityGroupMappingStrategy SKIP = new SecurityGroupMappingStrategy("SKIP");

        /// <summary>
        /// Constructs a custom SecurityGroupMappingStrategy for a value not among the defined constants.
        /// </summary>
        public SecurityGroupMappingStrategy(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SecurityGroupMappingStrategy FindValue(string value)
        {
            return FindValue<SecurityGroupMappingStrategy>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SecurityGroupMappingStrategy(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SourceEnvironment.
    /// </summary>
    public class SourceEnvironment : ConstantClass
    {
        /// <summary>
        /// Constant AWS_DISCOVERY_COLLECTOR for SourceEnvironment
        /// </summary>
        public static readonly SourceEnvironment AWS_DISCOVERY_COLLECTOR = new SourceEnvironment("AWS_DISCOVERY_COLLECTOR");

        /// <summary>
        /// Constant CISCO_ACI for SourceEnvironment
        /// </summary>
        public static readonly SourceEnvironment CISCO_ACI = new SourceEnvironment("CISCO_ACI");

        /// <summary>
        /// Constant F5_BIGIP for SourceEnvironment
        /// </summary>
        public static readonly SourceEnvironment F5_BIGIP = new SourceEnvironment("F5_BIGIP");

        /// <summary>
        /// Constant FORTIGATE_FIREWALL for SourceEnvironment
        /// </summary>
        public static readonly SourceEnvironment FORTIGATE_FIREWALL = new SourceEnvironment("FORTIGATE_FIREWALL");

        /// <summary>
        /// Constant LOGICAL_MODEL for SourceEnvironment
        /// </summary>
        public static readonly SourceEnvironment LOGICAL_MODEL = new SourceEnvironment("LOGICAL_MODEL");

        /// <summary>
        /// Constant MIGRATION_PLANNING_ARTIFACTS for SourceEnvironment
        /// </summary>
        public static readonly SourceEnvironment MIGRATION_PLANNING_ARTIFACTS = new SourceEnvironment("MIGRATION_PLANNING_ARTIFACTS");

        /// <summary>
        /// Constant MODELIZE_IT for SourceEnvironment
        /// </summary>
        public static readonly SourceEnvironment MODELIZE_IT = new SourceEnvironment("MODELIZE_IT");

        /// <summary>
        /// Constant NSX for SourceEnvironment
        /// </summary>
        public static readonly SourceEnvironment NSX = new SourceEnvironment("NSX");

        /// <summary>
        /// Constant PALO_ALTO_FIREWALL for SourceEnvironment
        /// </summary>
        public static readonly SourceEnvironment PALO_ALTO_FIREWALL = new SourceEnvironment("PALO_ALTO_FIREWALL");

        /// <summary>
        /// Constant VSPHERE for SourceEnvironment
        /// </summary>
        public static readonly SourceEnvironment VSPHERE = new SourceEnvironment("VSPHERE");

        /// <summary>
        /// Constructs a custom SourceEnvironment for a value not among the defined constants.
        /// </summary>
        public SourceEnvironment(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SourceEnvironment FindValue(string value)
        {
            return FindValue<SourceEnvironment>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SourceEnvironment(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SsmDocumentType.
    /// </summary>
    public class SsmDocumentType : ConstantClass
    {
        /// <summary>
        /// Constant AUTOMATION for SsmDocumentType
        /// </summary>
        public static readonly SsmDocumentType AUTOMATION = new SsmDocumentType("AUTOMATION");

        /// <summary>
        /// Constant COMMAND for SsmDocumentType
        /// </summary>
        public static readonly SsmDocumentType COMMAND = new SsmDocumentType("COMMAND");

        /// <summary>
        /// Constructs a custom SsmDocumentType for a value not among the defined constants.
        /// </summary>
        public SsmDocumentType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SsmDocumentType FindValue(string value)
        {
            return FindValue<SsmDocumentType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SsmDocumentType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SsmParameterStoreParameterType.
    /// </summary>
    public class SsmParameterStoreParameterType : ConstantClass
    {
        /// <summary>
        /// Constant SECURE_STRING for SsmParameterStoreParameterType
        /// </summary>
        public static readonly SsmParameterStoreParameterType SECURE_STRING = new SsmParameterStoreParameterType("SECURE_STRING");

        /// <summary>
        /// Constant STRING for SsmParameterStoreParameterType
        /// </summary>
        public static readonly SsmParameterStoreParameterType STRING = new SsmParameterStoreParameterType("STRING");

        /// <summary>
        /// Constructs a custom SsmParameterStoreParameterType for a value not among the defined constants.
        /// </summary>
        public SsmParameterStoreParameterType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SsmParameterStoreParameterType FindValue(string value)
        {
            return FindValue<SsmParameterStoreParameterType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SsmParameterStoreParameterType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type StorageType.
    /// </summary>
    public class StorageType : ConstantClass
    {
        /// <summary>
        /// Constant EBS for StorageType
        /// </summary>
        public static readonly StorageType EBS = new StorageType("EBS");

        /// <summary>
        /// Constant FSX_ONTAP for StorageType
        /// </summary>
        public static readonly StorageType FSX_ONTAP = new StorageType("FSX_ONTAP");

        /// <summary>
        /// Constructs a custom StorageType for a value not among the defined constants.
        /// </summary>
        public StorageType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static StorageType FindValue(string value)
        {
            return FindValue<StorageType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator StorageType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type TargetDeployment.
    /// </summary>
    public class TargetDeployment : ConstantClass
    {
        /// <summary>
        /// Constant MULTI_ACCOUNT for TargetDeployment
        /// </summary>
        public static readonly TargetDeployment MULTI_ACCOUNT = new TargetDeployment("MULTI_ACCOUNT");

        /// <summary>
        /// Constant SINGLE_ACCOUNT for TargetDeployment
        /// </summary>
        public static readonly TargetDeployment SINGLE_ACCOUNT = new TargetDeployment("SINGLE_ACCOUNT");

        /// <summary>
        /// Constructs a custom TargetDeployment for a value not among the defined constants.
        /// </summary>
        public TargetDeployment(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TargetDeployment FindValue(string value)
        {
            return FindValue<TargetDeployment>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TargetDeployment(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type TargetInstanceTypeRightSizingMethod.
    /// </summary>
    public class TargetInstanceTypeRightSizingMethod : ConstantClass
    {
        /// <summary>
        /// Constant BASIC for TargetInstanceTypeRightSizingMethod
        /// </summary>
        public static readonly TargetInstanceTypeRightSizingMethod BASIC = new TargetInstanceTypeRightSizingMethod("BASIC");

        /// <summary>
        /// Constant NONE for TargetInstanceTypeRightSizingMethod
        /// </summary>
        public static readonly TargetInstanceTypeRightSizingMethod NONE = new TargetInstanceTypeRightSizingMethod("NONE");

        /// <summary>
        /// Constructs a custom TargetInstanceTypeRightSizingMethod for a value not among the defined constants.
        /// </summary>
        public TargetInstanceTypeRightSizingMethod(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TargetInstanceTypeRightSizingMethod FindValue(string value)
        {
            return FindValue<TargetInstanceTypeRightSizingMethod>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TargetInstanceTypeRightSizingMethod(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type TargetNetworkTopology.
    /// </summary>
    public class TargetNetworkTopology : ConstantClass
    {
        /// <summary>
        /// Constant HUB_AND_SPOKE for TargetNetworkTopology
        /// </summary>
        public static readonly TargetNetworkTopology HUB_AND_SPOKE = new TargetNetworkTopology("HUB_AND_SPOKE");

        /// <summary>
        /// Constant ISOLATED_VPC for TargetNetworkTopology
        /// </summary>
        public static readonly TargetNetworkTopology ISOLATED_VPC = new TargetNetworkTopology("ISOLATED_VPC");

        /// <summary>
        /// Constructs a custom TargetNetworkTopology for a value not among the defined constants.
        /// </summary>
        public TargetNetworkTopology(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TargetNetworkTopology FindValue(string value)
        {
            return FindValue<TargetNetworkTopology>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TargetNetworkTopology(string value)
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
    /// Constants used for properties of type VolumeType.
    /// </summary>
    public class VolumeType : ConstantClass
    {
        /// <summary>
        /// Constant Gp2 for VolumeType
        /// </summary>
        public static readonly VolumeType Gp2 = new VolumeType("gp2");

        /// <summary>
        /// Constant Gp3 for VolumeType
        /// </summary>
        public static readonly VolumeType Gp3 = new VolumeType("gp3");

        /// <summary>
        /// Constant Gp3a for VolumeType
        /// </summary>
        public static readonly VolumeType Gp3a = new VolumeType("gp3a");

        /// <summary>
        /// Constant Io1 for VolumeType
        /// </summary>
        public static readonly VolumeType Io1 = new VolumeType("io1");

        /// <summary>
        /// Constant Io2 for VolumeType
        /// </summary>
        public static readonly VolumeType Io2 = new VolumeType("io2");

        /// <summary>
        /// Constant Io2a for VolumeType
        /// </summary>
        public static readonly VolumeType Io2a = new VolumeType("io2a");

        /// <summary>
        /// Constant Sc1 for VolumeType
        /// </summary>
        public static readonly VolumeType Sc1 = new VolumeType("sc1");

        /// <summary>
        /// Constant St1 for VolumeType
        /// </summary>
        public static readonly VolumeType St1 = new VolumeType("st1");

        /// <summary>
        /// Constant Standard for VolumeType
        /// </summary>
        public static readonly VolumeType Standard = new VolumeType("standard");

        /// <summary>
        /// Constructs a custom VolumeType for a value not among the defined constants.
        /// </summary>
        public VolumeType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static VolumeType FindValue(string value)
        {
            return FindValue<VolumeType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator VolumeType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type VpcProvisioningStrategy.
    /// </summary>
    public class VpcProvisioningStrategy : ConstantClass
    {
        /// <summary>
        /// Constant CREATE_NEW for VpcProvisioningStrategy
        /// </summary>
        public static readonly VpcProvisioningStrategy CREATE_NEW = new VpcProvisioningStrategy("CREATE_NEW");

        /// <summary>
        /// Constant USE_EXISTING for VpcProvisioningStrategy
        /// </summary>
        public static readonly VpcProvisioningStrategy USE_EXISTING = new VpcProvisioningStrategy("USE_EXISTING");

        /// <summary>
        /// Constructs a custom VpcProvisioningStrategy for a value not among the defined constants.
        /// </summary>
        public VpcProvisioningStrategy(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static VpcProvisioningStrategy FindValue(string value)
        {
            return FindValue<VpcProvisioningStrategy>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator VpcProvisioningStrategy(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type WaveHealthStatus.
    /// </summary>
    public class WaveHealthStatus : ConstantClass
    {
        /// <summary>
        /// Constant ERROR for WaveHealthStatus
        /// </summary>
        public static readonly WaveHealthStatus ERROR = new WaveHealthStatus("ERROR");

        /// <summary>
        /// Constant HEALTHY for WaveHealthStatus
        /// </summary>
        public static readonly WaveHealthStatus HEALTHY = new WaveHealthStatus("HEALTHY");

        /// <summary>
        /// Constant LAGGING for WaveHealthStatus
        /// </summary>
        public static readonly WaveHealthStatus LAGGING = new WaveHealthStatus("LAGGING");

        /// <summary>
        /// Constructs a custom WaveHealthStatus for a value not among the defined constants.
        /// </summary>
        public WaveHealthStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static WaveHealthStatus FindValue(string value)
        {
            return FindValue<WaveHealthStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator WaveHealthStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type WaveProgressStatus.
    /// </summary>
    public class WaveProgressStatus : ConstantClass
    {
        /// <summary>
        /// Constant COMPLETED for WaveProgressStatus
        /// </summary>
        public static readonly WaveProgressStatus COMPLETED = new WaveProgressStatus("COMPLETED");

        /// <summary>
        /// Constant IN_PROGRESS for WaveProgressStatus
        /// </summary>
        public static readonly WaveProgressStatus IN_PROGRESS = new WaveProgressStatus("IN_PROGRESS");

        /// <summary>
        /// Constant NOT_STARTED for WaveProgressStatus
        /// </summary>
        public static readonly WaveProgressStatus NOT_STARTED = new WaveProgressStatus("NOT_STARTED");

        /// <summary>
        /// Constructs a custom WaveProgressStatus for a value not among the defined constants.
        /// </summary>
        public WaveProgressStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static WaveProgressStatus FindValue(string value)
        {
            return FindValue<WaveProgressStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator WaveProgressStatus(string value)
        {
            return FindValue(value);
        }
    }
}
