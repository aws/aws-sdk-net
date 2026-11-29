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

namespace Amazon.BackupExternal
{
    /// <summary>
    /// Constants used for properties of type AgentPlatform.
    /// </summary>
    public class AgentPlatform : ConstantClass
    {
        /// <summary>
        /// Constant LINUX_DEB for AgentPlatform
        /// </summary>
        public static readonly AgentPlatform LINUX_DEB = new AgentPlatform("LINUX_DEB");

        /// <summary>
        /// Constant LINUX_RPM for AgentPlatform
        /// </summary>
        public static readonly AgentPlatform LINUX_RPM = new AgentPlatform("LINUX_RPM");

        /// <summary>
        /// Constant LINUX_SCRIPT for AgentPlatform
        /// </summary>
        public static readonly AgentPlatform LINUX_SCRIPT = new AgentPlatform("LINUX_SCRIPT");

        /// <summary>
        /// Constant LINUX_SUSE_RPM for AgentPlatform
        /// </summary>
        public static readonly AgentPlatform LINUX_SUSE_RPM = new AgentPlatform("LINUX_SUSE_RPM");

        /// <summary>
        /// Constant WINDOWS for AgentPlatform
        /// </summary>
        public static readonly AgentPlatform WINDOWS = new AgentPlatform("WINDOWS");

        /// <summary>
        /// Constructs a custom AgentPlatform for a value not among the defined constants.
        /// </summary>
        public AgentPlatform(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AgentPlatform FindValue(string value)
        {
            return FindValue<AgentPlatform>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AgentPlatform(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ApplianceEnvironmentType.
    /// </summary>
    public class ApplianceEnvironmentType : ConstantClass
    {
        /// <summary>
        /// Constant EC2 for ApplianceEnvironmentType
        /// </summary>
        public static readonly ApplianceEnvironmentType EC2 = new ApplianceEnvironmentType("EC2");

        /// <summary>
        /// Constant VMWARE for ApplianceEnvironmentType
        /// </summary>
        public static readonly ApplianceEnvironmentType VMWARE = new ApplianceEnvironmentType("VMWARE");

        /// <summary>
        /// Constructs a custom ApplianceEnvironmentType for a value not among the defined constants.
        /// </summary>
        public ApplianceEnvironmentType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ApplianceEnvironmentType FindValue(string value)
        {
            return FindValue<ApplianceEnvironmentType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ApplianceEnvironmentType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ApplianceHealthStatus.
    /// </summary>
    public class ApplianceHealthStatus : ConstantClass
    {
        /// <summary>
        /// Constant CRITICAL for ApplianceHealthStatus
        /// </summary>
        public static readonly ApplianceHealthStatus CRITICAL = new ApplianceHealthStatus("CRITICAL");

        /// <summary>
        /// Constant HEALTHY for ApplianceHealthStatus
        /// </summary>
        public static readonly ApplianceHealthStatus HEALTHY = new ApplianceHealthStatus("HEALTHY");

        /// <summary>
        /// Constant UNKNOWN for ApplianceHealthStatus
        /// </summary>
        public static readonly ApplianceHealthStatus UNKNOWN = new ApplianceHealthStatus("UNKNOWN");

        /// <summary>
        /// Constant WARNING for ApplianceHealthStatus
        /// </summary>
        public static readonly ApplianceHealthStatus WARNING = new ApplianceHealthStatus("WARNING");

        /// <summary>
        /// Constructs a custom ApplianceHealthStatus for a value not among the defined constants.
        /// </summary>
        public ApplianceHealthStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ApplianceHealthStatus FindValue(string value)
        {
            return FindValue<ApplianceHealthStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ApplianceHealthStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ApplianceManagementStatus.
    /// </summary>
    public class ApplianceManagementStatus : ConstantClass
    {
        /// <summary>
        /// Constant AVAILABLE for ApplianceManagementStatus
        /// </summary>
        public static readonly ApplianceManagementStatus AVAILABLE = new ApplianceManagementStatus("AVAILABLE");

        /// <summary>
        /// Constant DELETED for ApplianceManagementStatus
        /// </summary>
        public static readonly ApplianceManagementStatus DELETED = new ApplianceManagementStatus("DELETED");

        /// <summary>
        /// Constant DELETE_FAILED for ApplianceManagementStatus
        /// </summary>
        public static readonly ApplianceManagementStatus DELETE_FAILED = new ApplianceManagementStatus("DELETE_FAILED");

        /// <summary>
        /// Constant DELETING for ApplianceManagementStatus
        /// </summary>
        public static readonly ApplianceManagementStatus DELETING = new ApplianceManagementStatus("DELETING");

        /// <summary>
        /// Constant DISCONNECTED for ApplianceManagementStatus
        /// </summary>
        public static readonly ApplianceManagementStatus DISCONNECTED = new ApplianceManagementStatus("DISCONNECTED");

        /// <summary>
        /// Constant PENDING for ApplianceManagementStatus
        /// </summary>
        public static readonly ApplianceManagementStatus PENDING = new ApplianceManagementStatus("PENDING");

        /// <summary>
        /// Constant SUSPENDED for ApplianceManagementStatus
        /// </summary>
        public static readonly ApplianceManagementStatus SUSPENDED = new ApplianceManagementStatus("SUSPENDED");

        /// <summary>
        /// Constant UPDATING for ApplianceManagementStatus
        /// </summary>
        public static readonly ApplianceManagementStatus UPDATING = new ApplianceManagementStatus("UPDATING");

        /// <summary>
        /// Constructs a custom ApplianceManagementStatus for a value not among the defined constants.
        /// </summary>
        public ApplianceManagementStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ApplianceManagementStatus FindValue(string value)
        {
            return FindValue<ApplianceManagementStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ApplianceManagementStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ApplianceOperationMode.
    /// </summary>
    public class ApplianceOperationMode : ConstantClass
    {
        /// <summary>
        /// Constant PAUSED for ApplianceOperationMode
        /// </summary>
        public static readonly ApplianceOperationMode PAUSED = new ApplianceOperationMode("PAUSED");

        /// <summary>
        /// Constant PENDING for ApplianceOperationMode
        /// </summary>
        public static readonly ApplianceOperationMode PENDING = new ApplianceOperationMode("PENDING");

        /// <summary>
        /// Constant RUNNING for ApplianceOperationMode
        /// </summary>
        public static readonly ApplianceOperationMode RUNNING = new ApplianceOperationMode("RUNNING");

        /// <summary>
        /// Constructs a custom ApplianceOperationMode for a value not among the defined constants.
        /// </summary>
        public ApplianceOperationMode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ApplianceOperationMode FindValue(string value)
        {
            return FindValue<ApplianceOperationMode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ApplianceOperationMode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ApplianceOperationModeForUpdate.
    /// </summary>
    public class ApplianceOperationModeForUpdate : ConstantClass
    {
        /// <summary>
        /// Constant PAUSED for ApplianceOperationModeForUpdate
        /// </summary>
        public static readonly ApplianceOperationModeForUpdate PAUSED = new ApplianceOperationModeForUpdate("PAUSED");

        /// <summary>
        /// Constant RUNNING for ApplianceOperationModeForUpdate
        /// </summary>
        public static readonly ApplianceOperationModeForUpdate RUNNING = new ApplianceOperationModeForUpdate("RUNNING");

        /// <summary>
        /// Constructs a custom ApplianceOperationModeForUpdate for a value not among the defined constants.
        /// </summary>
        public ApplianceOperationModeForUpdate(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ApplianceOperationModeForUpdate FindValue(string value)
        {
            return FindValue<ApplianceOperationModeForUpdate>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ApplianceOperationModeForUpdate(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DiskStatus.
    /// </summary>
    public class DiskStatus : ConstantClass
    {
        /// <summary>
        /// Constant ASSOCIATED for DiskStatus
        /// </summary>
        public static readonly DiskStatus ASSOCIATED = new DiskStatus("ASSOCIATED");

        /// <summary>
        /// Constant AVAILABLE for DiskStatus
        /// </summary>
        public static readonly DiskStatus AVAILABLE = new DiskStatus("AVAILABLE");

        /// <summary>
        /// Constructs a custom DiskStatus for a value not among the defined constants.
        /// </summary>
        public DiskStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DiskStatus FindValue(string value)
        {
            return FindValue<DiskStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DiskStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DiskType.
    /// </summary>
    public class DiskType : ConstantClass
    {
        /// <summary>
        /// Constant DATA for DiskType
        /// </summary>
        public static readonly DiskType DATA = new DiskType("DATA");

        /// <summary>
        /// Constant METADATA for DiskType
        /// </summary>
        public static readonly DiskType METADATA = new DiskType("METADATA");

        /// <summary>
        /// Constructs a custom DiskType for a value not among the defined constants.
        /// </summary>
        public DiskType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DiskType FindValue(string value)
        {
            return FindValue<DiskType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DiskType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type MssqlDatabaseRecoveryModel.
    /// </summary>
    public class MssqlDatabaseRecoveryModel : ConstantClass
    {
        /// <summary>
        /// Constant BULK_LOGGED for MssqlDatabaseRecoveryModel
        /// </summary>
        public static readonly MssqlDatabaseRecoveryModel BULK_LOGGED = new MssqlDatabaseRecoveryModel("BULK_LOGGED");

        /// <summary>
        /// Constant FULL for MssqlDatabaseRecoveryModel
        /// </summary>
        public static readonly MssqlDatabaseRecoveryModel FULL = new MssqlDatabaseRecoveryModel("FULL");

        /// <summary>
        /// Constant SIMPLE for MssqlDatabaseRecoveryModel
        /// </summary>
        public static readonly MssqlDatabaseRecoveryModel SIMPLE = new MssqlDatabaseRecoveryModel("SIMPLE");

        /// <summary>
        /// Constructs a custom MssqlDatabaseRecoveryModel for a value not among the defined constants.
        /// </summary>
        public MssqlDatabaseRecoveryModel(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static MssqlDatabaseRecoveryModel FindValue(string value)
        {
            return FindValue<MssqlDatabaseRecoveryModel>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator MssqlDatabaseRecoveryModel(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type NasProtocol.
    /// </summary>
    public class NasProtocol : ConstantClass
    {
        /// <summary>
        /// Constant NFS_3 for NasProtocol
        /// </summary>
        public static readonly NasProtocol NFS_3 = new NasProtocol("NFS_3");

        /// <summary>
        /// Constant NFS_4_1 for NasProtocol
        /// </summary>
        public static readonly NasProtocol NFS_4_1 = new NasProtocol("NFS_4_1");

        /// <summary>
        /// Constant SMB for NasProtocol
        /// </summary>
        public static readonly NasProtocol SMB = new NasProtocol("SMB");

        /// <summary>
        /// Constructs a custom NasProtocol for a value not among the defined constants.
        /// </summary>
        public NasProtocol(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static NasProtocol FindValue(string value)
        {
            return FindValue<NasProtocol>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator NasProtocol(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type NodeHealthStatus.
    /// </summary>
    public class NodeHealthStatus : ConstantClass
    {
        /// <summary>
        /// Constant CRITICAL for NodeHealthStatus
        /// </summary>
        public static readonly NodeHealthStatus CRITICAL = new NodeHealthStatus("CRITICAL");

        /// <summary>
        /// Constant HEALTHY for NodeHealthStatus
        /// </summary>
        public static readonly NodeHealthStatus HEALTHY = new NodeHealthStatus("HEALTHY");

        /// <summary>
        /// Constant UNKNOWN for NodeHealthStatus
        /// </summary>
        public static readonly NodeHealthStatus UNKNOWN = new NodeHealthStatus("UNKNOWN");

        /// <summary>
        /// Constant WARNING for NodeHealthStatus
        /// </summary>
        public static readonly NodeHealthStatus WARNING = new NodeHealthStatus("WARNING");

        /// <summary>
        /// Constructs a custom NodeHealthStatus for a value not among the defined constants.
        /// </summary>
        public NodeHealthStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static NodeHealthStatus FindValue(string value)
        {
            return FindValue<NodeHealthStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator NodeHealthStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type NodeManagementStatus.
    /// </summary>
    public class NodeManagementStatus : ConstantClass
    {
        /// <summary>
        /// Constant AVAILABLE for NodeManagementStatus
        /// </summary>
        public static readonly NodeManagementStatus AVAILABLE = new NodeManagementStatus("AVAILABLE");

        /// <summary>
        /// Constant DELETED for NodeManagementStatus
        /// </summary>
        public static readonly NodeManagementStatus DELETED = new NodeManagementStatus("DELETED");

        /// <summary>
        /// Constant DELETING for NodeManagementStatus
        /// </summary>
        public static readonly NodeManagementStatus DELETING = new NodeManagementStatus("DELETING");

        /// <summary>
        /// Constant FAILED for NodeManagementStatus
        /// </summary>
        public static readonly NodeManagementStatus FAILED = new NodeManagementStatus("FAILED");

        /// <summary>
        /// Constant PENDING_NODE_ADDITION for NodeManagementStatus
        /// </summary>
        public static readonly NodeManagementStatus PENDING_NODE_ADDITION = new NodeManagementStatus("PENDING_NODE_ADDITION");

        /// <summary>
        /// Constant PENDING_VERIFICATION for NodeManagementStatus
        /// </summary>
        public static readonly NodeManagementStatus PENDING_VERIFICATION = new NodeManagementStatus("PENDING_VERIFICATION");

        /// <summary>
        /// Constant UPDATING for NodeManagementStatus
        /// </summary>
        public static readonly NodeManagementStatus UPDATING = new NodeManagementStatus("UPDATING");

        /// <summary>
        /// Constructs a custom NodeManagementStatus for a value not among the defined constants.
        /// </summary>
        public NodeManagementStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static NodeManagementStatus FindValue(string value)
        {
            return FindValue<NodeManagementStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator NodeManagementStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ResourceProviderAgentComplianceStatus.
    /// </summary>
    public class ResourceProviderAgentComplianceStatus : ConstantClass
    {
        /// <summary>
        /// Constant NON_COMPLIANT for ResourceProviderAgentComplianceStatus
        /// </summary>
        public static readonly ResourceProviderAgentComplianceStatus NON_COMPLIANT = new ResourceProviderAgentComplianceStatus("NON_COMPLIANT");

        /// <summary>
        /// Constant UPGRADE_AVAILABLE for ResourceProviderAgentComplianceStatus
        /// </summary>
        public static readonly ResourceProviderAgentComplianceStatus UPGRADE_AVAILABLE = new ResourceProviderAgentComplianceStatus("UPGRADE_AVAILABLE");

        /// <summary>
        /// Constant UP_TO_DATE for ResourceProviderAgentComplianceStatus
        /// </summary>
        public static readonly ResourceProviderAgentComplianceStatus UP_TO_DATE = new ResourceProviderAgentComplianceStatus("UP_TO_DATE");

        /// <summary>
        /// Constructs a custom ResourceProviderAgentComplianceStatus for a value not among the defined constants.
        /// </summary>
        public ResourceProviderAgentComplianceStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ResourceProviderAgentComplianceStatus FindValue(string value)
        {
            return FindValue<ResourceProviderAgentComplianceStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ResourceProviderAgentComplianceStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ResourceProviderAgentUpgradeStatus.
    /// </summary>
    public class ResourceProviderAgentUpgradeStatus : ConstantClass
    {
        /// <summary>
        /// Constant COMPLETED for ResourceProviderAgentUpgradeStatus
        /// </summary>
        public static readonly ResourceProviderAgentUpgradeStatus COMPLETED = new ResourceProviderAgentUpgradeStatus("COMPLETED");

        /// <summary>
        /// Constant FAILED for ResourceProviderAgentUpgradeStatus
        /// </summary>
        public static readonly ResourceProviderAgentUpgradeStatus FAILED = new ResourceProviderAgentUpgradeStatus("FAILED");

        /// <summary>
        /// Constant PENDING for ResourceProviderAgentUpgradeStatus
        /// </summary>
        public static readonly ResourceProviderAgentUpgradeStatus PENDING = new ResourceProviderAgentUpgradeStatus("PENDING");

        /// <summary>
        /// Constant RUNNING for ResourceProviderAgentUpgradeStatus
        /// </summary>
        public static readonly ResourceProviderAgentUpgradeStatus RUNNING = new ResourceProviderAgentUpgradeStatus("RUNNING");

        /// <summary>
        /// Constructs a custom ResourceProviderAgentUpgradeStatus for a value not among the defined constants.
        /// </summary>
        public ResourceProviderAgentUpgradeStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ResourceProviderAgentUpgradeStatus FindValue(string value)
        {
            return FindValue<ResourceProviderAgentUpgradeStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ResourceProviderAgentUpgradeStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ResourceProviderStatus.
    /// </summary>
    public class ResourceProviderStatus : ConstantClass
    {
        /// <summary>
        /// Constant DELETING for ResourceProviderStatus
        /// </summary>
        public static readonly ResourceProviderStatus DELETING = new ResourceProviderStatus("DELETING");

        /// <summary>
        /// Constant DELETION_FAILED for ResourceProviderStatus
        /// </summary>
        public static readonly ResourceProviderStatus DELETION_FAILED = new ResourceProviderStatus("DELETION_FAILED");

        /// <summary>
        /// Constant MIGRATING for ResourceProviderStatus
        /// </summary>
        public static readonly ResourceProviderStatus MIGRATING = new ResourceProviderStatus("MIGRATING");

        /// <summary>
        /// Constant MIGRATION_FAILED for ResourceProviderStatus
        /// </summary>
        public static readonly ResourceProviderStatus MIGRATION_FAILED = new ResourceProviderStatus("MIGRATION_FAILED");

        /// <summary>
        /// Constant SYNCING for ResourceProviderStatus
        /// </summary>
        public static readonly ResourceProviderStatus SYNCING = new ResourceProviderStatus("SYNCING");

        /// <summary>
        /// Constant SYNC_COMPLETED for ResourceProviderStatus
        /// </summary>
        public static readonly ResourceProviderStatus SYNC_COMPLETED = new ResourceProviderStatus("SYNC_COMPLETED");

        /// <summary>
        /// Constant SYNC_FAILED for ResourceProviderStatus
        /// </summary>
        public static readonly ResourceProviderStatus SYNC_FAILED = new ResourceProviderStatus("SYNC_FAILED");

        /// <summary>
        /// Constructs a custom ResourceProviderStatus for a value not among the defined constants.
        /// </summary>
        public ResourceProviderStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ResourceProviderStatus FindValue(string value)
        {
            return FindValue<ResourceProviderStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ResourceProviderStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ResourceProviderType.
    /// </summary>
    public class ResourceProviderType : ConstantClass
    {
        /// <summary>
        /// Constant MSSQL_SERVER for ResourceProviderType
        /// </summary>
        public static readonly ResourceProviderType MSSQL_SERVER = new ResourceProviderType("MSSQL_SERVER");

        /// <summary>
        /// Constant NAS_SHARE for ResourceProviderType
        /// </summary>
        public static readonly ResourceProviderType NAS_SHARE = new ResourceProviderType("NAS_SHARE");

        /// <summary>
        /// Constant ORACLEDB_CLUSTER for ResourceProviderType
        /// </summary>
        public static readonly ResourceProviderType ORACLEDB_CLUSTER = new ResourceProviderType("ORACLEDB_CLUSTER");

        /// <summary>
        /// Constant ORACLEDB_SERVER for ResourceProviderType
        /// </summary>
        public static readonly ResourceProviderType ORACLEDB_SERVER = new ResourceProviderType("ORACLEDB_SERVER");

        /// <summary>
        /// Constant SERVER_HOST for ResourceProviderType
        /// </summary>
        public static readonly ResourceProviderType SERVER_HOST = new ResourceProviderType("SERVER_HOST");

        /// <summary>
        /// Constant VMWARE_ESXI for ResourceProviderType
        /// </summary>
        public static readonly ResourceProviderType VMWARE_ESXI = new ResourceProviderType("VMWARE_ESXI");

        /// <summary>
        /// Constant VMWARE_VCENTER for ResourceProviderType
        /// </summary>
        public static readonly ResourceProviderType VMWARE_VCENTER = new ResourceProviderType("VMWARE_VCENTER");

        /// <summary>
        /// Constructs a custom ResourceProviderType for a value not among the defined constants.
        /// </summary>
        public ResourceProviderType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ResourceProviderType FindValue(string value)
        {
            return FindValue<ResourceProviderType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ResourceProviderType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ResourceTargetConfigurationSource.
    /// </summary>
    public class ResourceTargetConfigurationSource : ConstantClass
    {
        /// <summary>
        /// Constant PROVIDER for ResourceTargetConfigurationSource
        /// </summary>
        public static readonly ResourceTargetConfigurationSource PROVIDER = new ResourceTargetConfigurationSource("PROVIDER");

        /// <summary>
        /// Constant TARGET for ResourceTargetConfigurationSource
        /// </summary>
        public static readonly ResourceTargetConfigurationSource TARGET = new ResourceTargetConfigurationSource("TARGET");

        /// <summary>
        /// Constructs a custom ResourceTargetConfigurationSource for a value not among the defined constants.
        /// </summary>
        public ResourceTargetConfigurationSource(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ResourceTargetConfigurationSource FindValue(string value)
        {
            return FindValue<ResourceTargetConfigurationSource>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ResourceTargetConfigurationSource(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ResourceTargetStatus.
    /// </summary>
    public class ResourceTargetStatus : ConstantClass
    {
        /// <summary>
        /// Constant AVAILABLE for ResourceTargetStatus
        /// </summary>
        public static readonly ResourceTargetStatus AVAILABLE = new ResourceTargetStatus("AVAILABLE");

        /// <summary>
        /// Constant DELETING for ResourceTargetStatus
        /// </summary>
        public static readonly ResourceTargetStatus DELETING = new ResourceTargetStatus("DELETING");

        /// <summary>
        /// Constant MIGRATING for ResourceTargetStatus
        /// </summary>
        public static readonly ResourceTargetStatus MIGRATING = new ResourceTargetStatus("MIGRATING");

        /// <summary>
        /// Constant NOT_FOUND for ResourceTargetStatus
        /// </summary>
        public static readonly ResourceTargetStatus NOT_FOUND = new ResourceTargetStatus("NOT_FOUND");

        /// <summary>
        /// Constant UNAVAILABLE for ResourceTargetStatus
        /// </summary>
        public static readonly ResourceTargetStatus UNAVAILABLE = new ResourceTargetStatus("UNAVAILABLE");

        /// <summary>
        /// Constructs a custom ResourceTargetStatus for a value not among the defined constants.
        /// </summary>
        public ResourceTargetStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ResourceTargetStatus FindValue(string value)
        {
            return FindValue<ResourceTargetStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ResourceTargetStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ResourceTargetType.
    /// </summary>
    public class ResourceTargetType : ConstantClass
    {
        /// <summary>
        /// Constant MSSQL_DATABASE for ResourceTargetType
        /// </summary>
        public static readonly ResourceTargetType MSSQL_DATABASE = new ResourceTargetType("MSSQL_DATABASE");

        /// <summary>
        /// Constant NAS_FILESYSTEM for ResourceTargetType
        /// </summary>
        public static readonly ResourceTargetType NAS_FILESYSTEM = new ResourceTargetType("NAS_FILESYSTEM");

        /// <summary>
        /// Constant ORACLEDB_DATABASE for ResourceTargetType
        /// </summary>
        public static readonly ResourceTargetType ORACLEDB_DATABASE = new ResourceTargetType("ORACLEDB_DATABASE");

        /// <summary>
        /// Constant SERVER_FILESYSTEM for ResourceTargetType
        /// </summary>
        public static readonly ResourceTargetType SERVER_FILESYSTEM = new ResourceTargetType("SERVER_FILESYSTEM");

        /// <summary>
        /// Constant VMWARE_VM for ResourceTargetType
        /// </summary>
        public static readonly ResourceTargetType VMWARE_VM = new ResourceTargetType("VMWARE_VM");

        /// <summary>
        /// Constructs a custom ResourceTargetType for a value not among the defined constants.
        /// </summary>
        public ResourceTargetType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ResourceTargetType FindValue(string value)
        {
            return FindValue<ResourceTargetType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ResourceTargetType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ServerFilesystemBackupConsistency.
    /// </summary>
    public class ServerFilesystemBackupConsistency : ConstantClass
    {
        /// <summary>
        /// Constant CRASH_CONSISTENT for ServerFilesystemBackupConsistency
        /// </summary>
        public static readonly ServerFilesystemBackupConsistency CRASH_CONSISTENT = new ServerFilesystemBackupConsistency("CRASH_CONSISTENT");

        /// <summary>
        /// Constant CRASH_CONSISTENT_FALLBACK_TO_NON_CONSISTENT for ServerFilesystemBackupConsistency
        /// </summary>
        public static readonly ServerFilesystemBackupConsistency CRASH_CONSISTENT_FALLBACK_TO_NON_CONSISTENT = new ServerFilesystemBackupConsistency("CRASH_CONSISTENT_FALLBACK_TO_NON_CONSISTENT");

        /// <summary>
        /// Constant NON_CONSISTENT for ServerFilesystemBackupConsistency
        /// </summary>
        public static readonly ServerFilesystemBackupConsistency NON_CONSISTENT = new ServerFilesystemBackupConsistency("NON_CONSISTENT");

        /// <summary>
        /// Constructs a custom ServerFilesystemBackupConsistency for a value not among the defined constants.
        /// </summary>
        public ServerFilesystemBackupConsistency(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ServerFilesystemBackupConsistency FindValue(string value)
        {
            return FindValue<ServerFilesystemBackupConsistency>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ServerFilesystemBackupConsistency(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ServiceQuotaResourceType.
    /// </summary>
    public class ServiceQuotaResourceType : ConstantClass
    {
        /// <summary>
        /// Constant ACCOUNT for ServiceQuotaResourceType
        /// </summary>
        public static readonly ServiceQuotaResourceType ACCOUNT = new ServiceQuotaResourceType("ACCOUNT");

        /// <summary>
        /// Constructs a custom ServiceQuotaResourceType for a value not among the defined constants.
        /// </summary>
        public ServiceQuotaResourceType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ServiceQuotaResourceType FindValue(string value)
        {
            return FindValue<ServiceQuotaResourceType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ServiceQuotaResourceType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SizingIntervalUnit.
    /// </summary>
    public class SizingIntervalUnit : ConstantClass
    {
        /// <summary>
        /// Constant DAYS for SizingIntervalUnit
        /// </summary>
        public static readonly SizingIntervalUnit DAYS = new SizingIntervalUnit("DAYS");

        /// <summary>
        /// Constant HOURS for SizingIntervalUnit
        /// </summary>
        public static readonly SizingIntervalUnit HOURS = new SizingIntervalUnit("HOURS");

        /// <summary>
        /// Constant MONTHS for SizingIntervalUnit
        /// </summary>
        public static readonly SizingIntervalUnit MONTHS = new SizingIntervalUnit("MONTHS");

        /// <summary>
        /// Constant WEEKS for SizingIntervalUnit
        /// </summary>
        public static readonly SizingIntervalUnit WEEKS = new SizingIntervalUnit("WEEKS");

        /// <summary>
        /// Constant YEARS for SizingIntervalUnit
        /// </summary>
        public static readonly SizingIntervalUnit YEARS = new SizingIntervalUnit("YEARS");

        /// <summary>
        /// Constructs a custom SizingIntervalUnit for a value not among the defined constants.
        /// </summary>
        public SizingIntervalUnit(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SizingIntervalUnit FindValue(string value)
        {
            return FindValue<SizingIntervalUnit>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SizingIntervalUnit(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SizingNasDataProfile.
    /// </summary>
    public class SizingNasDataProfile : ConstantClass
    {
        /// <summary>
        /// Constant NON_DEDUPABLE for SizingNasDataProfile
        /// </summary>
        public static readonly SizingNasDataProfile NON_DEDUPABLE = new SizingNasDataProfile("NON_DEDUPABLE");

        /// <summary>
        /// Constant STANDARD for SizingNasDataProfile
        /// </summary>
        public static readonly SizingNasDataProfile STANDARD = new SizingNasDataProfile("STANDARD");

        /// <summary>
        /// Constant STRUCTURED for SizingNasDataProfile
        /// </summary>
        public static readonly SizingNasDataProfile STRUCTURED = new SizingNasDataProfile("STRUCTURED");

        /// <summary>
        /// Constructs a custom SizingNasDataProfile for a value not among the defined constants.
        /// </summary>
        public SizingNasDataProfile(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SizingNasDataProfile FindValue(string value)
        {
            return FindValue<SizingNasDataProfile>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SizingNasDataProfile(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SizingNodeType.
    /// </summary>
    public class SizingNodeType : ConstantClass
    {
        /// <summary>
        /// Constant EC2 for SizingNodeType
        /// </summary>
        public static readonly SizingNodeType EC2 = new SizingNodeType("EC2");

        /// <summary>
        /// Constant VMWARE for SizingNodeType
        /// </summary>
        public static readonly SizingNodeType VMWARE = new SizingNodeType("VMWARE");

        /// <summary>
        /// Constructs a custom SizingNodeType for a value not among the defined constants.
        /// </summary>
        public SizingNodeType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SizingNodeType FindValue(string value)
        {
            return FindValue<SizingNodeType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SizingNodeType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type VmwareVmBackupConsistency.
    /// </summary>
    public class VmwareVmBackupConsistency : ConstantClass
    {
        /// <summary>
        /// Constant APP_CONSISTENT for VmwareVmBackupConsistency
        /// </summary>
        public static readonly VmwareVmBackupConsistency APP_CONSISTENT = new VmwareVmBackupConsistency("APP_CONSISTENT");

        /// <summary>
        /// Constant APP_CONSISTENT_FALLBACK_TO_CRASH_CONSISTENT for VmwareVmBackupConsistency
        /// </summary>
        public static readonly VmwareVmBackupConsistency APP_CONSISTENT_FALLBACK_TO_CRASH_CONSISTENT = new VmwareVmBackupConsistency("APP_CONSISTENT_FALLBACK_TO_CRASH_CONSISTENT");

        /// <summary>
        /// Constant CRASH_CONSISTENT for VmwareVmBackupConsistency
        /// </summary>
        public static readonly VmwareVmBackupConsistency CRASH_CONSISTENT = new VmwareVmBackupConsistency("CRASH_CONSISTENT");

        /// <summary>
        /// Constructs a custom VmwareVmBackupConsistency for a value not among the defined constants.
        /// </summary>
        public VmwareVmBackupConsistency(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static VmwareVmBackupConsistency FindValue(string value)
        {
            return FindValue<VmwareVmBackupConsistency>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator VmwareVmBackupConsistency(string value)
        {
            return FindValue(value);
        }
    }
}
