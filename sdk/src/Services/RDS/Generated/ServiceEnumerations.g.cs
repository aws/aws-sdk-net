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

namespace Amazon.RDS
{
    /// <summary>
    /// Constants used for properties of type ActivityStreamMode.
    /// </summary>
    public class ActivityStreamMode : ConstantClass
    {
        /// <summary>
        /// Constant Async for ActivityStreamMode
        /// </summary>
        public static readonly ActivityStreamMode Async = new ActivityStreamMode("async");

        /// <summary>
        /// Constant Sync for ActivityStreamMode
        /// </summary>
        public static readonly ActivityStreamMode Sync = new ActivityStreamMode("sync");

        /// <summary>
        /// Constructs a custom ActivityStreamMode for a value not among the defined constants.
        /// </summary>
        public ActivityStreamMode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ActivityStreamMode FindValue(string value)
        {
            return FindValue<ActivityStreamMode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ActivityStreamMode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ActivityStreamPolicyStatus.
    /// </summary>
    public class ActivityStreamPolicyStatus : ConstantClass
    {
        /// <summary>
        /// Constant Locked for ActivityStreamPolicyStatus
        /// </summary>
        public static readonly ActivityStreamPolicyStatus Locked = new ActivityStreamPolicyStatus("locked");

        /// <summary>
        /// Constant LockingPolicy for ActivityStreamPolicyStatus
        /// </summary>
        public static readonly ActivityStreamPolicyStatus LockingPolicy = new ActivityStreamPolicyStatus("locking-policy");

        /// <summary>
        /// Constant Unlocked for ActivityStreamPolicyStatus
        /// </summary>
        public static readonly ActivityStreamPolicyStatus Unlocked = new ActivityStreamPolicyStatus("unlocked");

        /// <summary>
        /// Constant UnlockingPolicy for ActivityStreamPolicyStatus
        /// </summary>
        public static readonly ActivityStreamPolicyStatus UnlockingPolicy = new ActivityStreamPolicyStatus("unlocking-policy");

        /// <summary>
        /// Constructs a custom ActivityStreamPolicyStatus for a value not among the defined constants.
        /// </summary>
        public ActivityStreamPolicyStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ActivityStreamPolicyStatus FindValue(string value)
        {
            return FindValue<ActivityStreamPolicyStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ActivityStreamPolicyStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ActivityStreamStatus.
    /// </summary>
    public class ActivityStreamStatus : ConstantClass
    {
        /// <summary>
        /// Constant Started for ActivityStreamStatus
        /// </summary>
        public static readonly ActivityStreamStatus Started = new ActivityStreamStatus("started");

        /// <summary>
        /// Constant Starting for ActivityStreamStatus
        /// </summary>
        public static readonly ActivityStreamStatus Starting = new ActivityStreamStatus("starting");

        /// <summary>
        /// Constant Stopped for ActivityStreamStatus
        /// </summary>
        public static readonly ActivityStreamStatus Stopped = new ActivityStreamStatus("stopped");

        /// <summary>
        /// Constant Stopping for ActivityStreamStatus
        /// </summary>
        public static readonly ActivityStreamStatus Stopping = new ActivityStreamStatus("stopping");

        /// <summary>
        /// Constructs a custom ActivityStreamStatus for a value not among the defined constants.
        /// </summary>
        public ActivityStreamStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ActivityStreamStatus FindValue(string value)
        {
            return FindValue<ActivityStreamStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ActivityStreamStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ApplyMethod.
    /// </summary>
    public class ApplyMethod : ConstantClass
    {
        /// <summary>
        /// Constant Immediate for ApplyMethod
        /// </summary>
        public static readonly ApplyMethod Immediate = new ApplyMethod("immediate");

        /// <summary>
        /// Constant PendingReboot for ApplyMethod
        /// </summary>
        public static readonly ApplyMethod PendingReboot = new ApplyMethod("pending-reboot");

        /// <summary>
        /// Constructs a custom ApplyMethod for a value not among the defined constants.
        /// </summary>
        public ApplyMethod(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ApplyMethod FindValue(string value)
        {
            return FindValue<ApplyMethod>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ApplyMethod(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AuditPolicyState.
    /// </summary>
    public class AuditPolicyState : ConstantClass
    {
        /// <summary>
        /// Constant Locked for AuditPolicyState
        /// </summary>
        public static readonly AuditPolicyState Locked = new AuditPolicyState("locked");

        /// <summary>
        /// Constant Unlocked for AuditPolicyState
        /// </summary>
        public static readonly AuditPolicyState Unlocked = new AuditPolicyState("unlocked");

        /// <summary>
        /// Constructs a custom AuditPolicyState for a value not among the defined constants.
        /// </summary>
        public AuditPolicyState(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AuditPolicyState FindValue(string value)
        {
            return FindValue<AuditPolicyState>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AuditPolicyState(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AuthScheme.
    /// </summary>
    public class AuthScheme : ConstantClass
    {
        /// <summary>
        /// Constant SECRETS for AuthScheme
        /// </summary>
        public static readonly AuthScheme SECRETS = new AuthScheme("SECRETS");

        /// <summary>
        /// Constructs a custom AuthScheme for a value not among the defined constants.
        /// </summary>
        public AuthScheme(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AuthScheme FindValue(string value)
        {
            return FindValue<AuthScheme>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AuthScheme(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AutomationMode.
    /// </summary>
    public class AutomationMode : ConstantClass
    {
        /// <summary>
        /// Constant AllPaused for AutomationMode
        /// </summary>
        public static readonly AutomationMode AllPaused = new AutomationMode("all-paused");

        /// <summary>
        /// Constant Full for AutomationMode
        /// </summary>
        public static readonly AutomationMode Full = new AutomationMode("full");

        /// <summary>
        /// Constructs a custom AutomationMode for a value not among the defined constants.
        /// </summary>
        public AutomationMode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AutomationMode FindValue(string value)
        {
            return FindValue<AutomationMode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AutomationMode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type BranchStatus.
    /// </summary>
    public class BranchStatus : ConstantClass
    {
        /// <summary>
        /// Constant Available for BranchStatus
        /// </summary>
        public static readonly BranchStatus Available = new BranchStatus("available");

        /// <summary>
        /// Constant Creating for BranchStatus
        /// </summary>
        public static readonly BranchStatus Creating = new BranchStatus("creating");

        /// <summary>
        /// Constant Deleting for BranchStatus
        /// </summary>
        public static readonly BranchStatus Deleting = new BranchStatus("deleting");

        /// <summary>
        /// Constant Failed for BranchStatus
        /// </summary>
        public static readonly BranchStatus Failed = new BranchStatus("failed");

        /// <summary>
        /// Constant IncompatibleNetwork for BranchStatus
        /// </summary>
        public static readonly BranchStatus IncompatibleNetwork = new BranchStatus("incompatible-network");

        /// <summary>
        /// Constant InsufficientCapacity for BranchStatus
        /// </summary>
        public static readonly BranchStatus InsufficientCapacity = new BranchStatus("insufficient-capacity");

        /// <summary>
        /// Constructs a custom BranchStatus for a value not among the defined constants.
        /// </summary>
        public BranchStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static BranchStatus FindValue(string value)
        {
            return FindValue<BranchStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator BranchStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ClientPasswordAuthType.
    /// </summary>
    public class ClientPasswordAuthType : ConstantClass
    {
        /// <summary>
        /// Constant MYSQL_CACHING_SHA2_PASSWORD for ClientPasswordAuthType
        /// </summary>
        public static readonly ClientPasswordAuthType MYSQL_CACHING_SHA2_PASSWORD = new ClientPasswordAuthType("MYSQL_CACHING_SHA2_PASSWORD");

        /// <summary>
        /// Constant MYSQL_NATIVE_PASSWORD for ClientPasswordAuthType
        /// </summary>
        public static readonly ClientPasswordAuthType MYSQL_NATIVE_PASSWORD = new ClientPasswordAuthType("MYSQL_NATIVE_PASSWORD");

        /// <summary>
        /// Constant POSTGRES_MD5 for ClientPasswordAuthType
        /// </summary>
        public static readonly ClientPasswordAuthType POSTGRES_MD5 = new ClientPasswordAuthType("POSTGRES_MD5");

        /// <summary>
        /// Constant POSTGRES_SCRAM_SHA_256 for ClientPasswordAuthType
        /// </summary>
        public static readonly ClientPasswordAuthType POSTGRES_SCRAM_SHA_256 = new ClientPasswordAuthType("POSTGRES_SCRAM_SHA_256");

        /// <summary>
        /// Constant SQL_SERVER_AUTHENTICATION for ClientPasswordAuthType
        /// </summary>
        public static readonly ClientPasswordAuthType SQL_SERVER_AUTHENTICATION = new ClientPasswordAuthType("SQL_SERVER_AUTHENTICATION");

        /// <summary>
        /// Constructs a custom ClientPasswordAuthType for a value not among the defined constants.
        /// </summary>
        public ClientPasswordAuthType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ClientPasswordAuthType FindValue(string value)
        {
            return FindValue<ClientPasswordAuthType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ClientPasswordAuthType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ClusterScalabilityType.
    /// </summary>
    public class ClusterScalabilityType : ConstantClass
    {
        /// <summary>
        /// Constant Limitless for ClusterScalabilityType
        /// </summary>
        public static readonly ClusterScalabilityType Limitless = new ClusterScalabilityType("limitless");

        /// <summary>
        /// Constant Standard for ClusterScalabilityType
        /// </summary>
        public static readonly ClusterScalabilityType Standard = new ClusterScalabilityType("standard");

        /// <summary>
        /// Constructs a custom ClusterScalabilityType for a value not among the defined constants.
        /// </summary>
        public ClusterScalabilityType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ClusterScalabilityType FindValue(string value)
        {
            return FindValue<ClusterScalabilityType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ClusterScalabilityType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type CustomEngineVersionStatus.
    /// </summary>
    public class CustomEngineVersionStatus : ConstantClass
    {
        /// <summary>
        /// Constant Available for CustomEngineVersionStatus
        /// </summary>
        public static readonly CustomEngineVersionStatus Available = new CustomEngineVersionStatus("available");

        /// <summary>
        /// Constant Inactive for CustomEngineVersionStatus
        /// </summary>
        public static readonly CustomEngineVersionStatus Inactive = new CustomEngineVersionStatus("inactive");

        /// <summary>
        /// Constant InactiveExceptRestore for CustomEngineVersionStatus
        /// </summary>
        public static readonly CustomEngineVersionStatus InactiveExceptRestore = new CustomEngineVersionStatus("inactive-except-restore");

        /// <summary>
        /// Constructs a custom CustomEngineVersionStatus for a value not among the defined constants.
        /// </summary>
        public CustomEngineVersionStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static CustomEngineVersionStatus FindValue(string value)
        {
            return FindValue<CustomEngineVersionStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator CustomEngineVersionStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DBCapacityReservationState.
    /// </summary>
    public class DBCapacityReservationState : ConstantClass
    {
        /// <summary>
        /// Constant Active for DBCapacityReservationState
        /// </summary>
        public static readonly DBCapacityReservationState Active = new DBCapacityReservationState("active");

        /// <summary>
        /// Constant Assessing for DBCapacityReservationState
        /// </summary>
        public static readonly DBCapacityReservationState Assessing = new DBCapacityReservationState("assessing");

        /// <summary>
        /// Constant Cancelled for DBCapacityReservationState
        /// </summary>
        public static readonly DBCapacityReservationState Cancelled = new DBCapacityReservationState("cancelled");

        /// <summary>
        /// Constant Delayed for DBCapacityReservationState
        /// </summary>
        public static readonly DBCapacityReservationState Delayed = new DBCapacityReservationState("delayed");

        /// <summary>
        /// Constant Expired for DBCapacityReservationState
        /// </summary>
        public static readonly DBCapacityReservationState Expired = new DBCapacityReservationState("expired");

        /// <summary>
        /// Constant Failed for DBCapacityReservationState
        /// </summary>
        public static readonly DBCapacityReservationState Failed = new DBCapacityReservationState("failed");

        /// <summary>
        /// Constant Pending for DBCapacityReservationState
        /// </summary>
        public static readonly DBCapacityReservationState Pending = new DBCapacityReservationState("pending");

        /// <summary>
        /// Constant Scheduled for DBCapacityReservationState
        /// </summary>
        public static readonly DBCapacityReservationState Scheduled = new DBCapacityReservationState("scheduled");

        /// <summary>
        /// Constant Unsupported for DBCapacityReservationState
        /// </summary>
        public static readonly DBCapacityReservationState Unsupported = new DBCapacityReservationState("unsupported");

        /// <summary>
        /// Constructs a custom DBCapacityReservationState for a value not among the defined constants.
        /// </summary>
        public DBCapacityReservationState(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DBCapacityReservationState FindValue(string value)
        {
            return FindValue<DBCapacityReservationState>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DBCapacityReservationState(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DBClusterGroupAutomatedBackupStatus.
    /// </summary>
    public class DBClusterGroupAutomatedBackupStatus : ConstantClass
    {
        /// <summary>
        /// Constant Active for DBClusterGroupAutomatedBackupStatus
        /// </summary>
        public static readonly DBClusterGroupAutomatedBackupStatus Active = new DBClusterGroupAutomatedBackupStatus("active");

        /// <summary>
        /// Constant Creating for DBClusterGroupAutomatedBackupStatus
        /// </summary>
        public static readonly DBClusterGroupAutomatedBackupStatus Creating = new DBClusterGroupAutomatedBackupStatus("creating");

        /// <summary>
        /// Constant Deleting for DBClusterGroupAutomatedBackupStatus
        /// </summary>
        public static readonly DBClusterGroupAutomatedBackupStatus Deleting = new DBClusterGroupAutomatedBackupStatus("deleting");

        /// <summary>
        /// Constant Retained for DBClusterGroupAutomatedBackupStatus
        /// </summary>
        public static readonly DBClusterGroupAutomatedBackupStatus Retained = new DBClusterGroupAutomatedBackupStatus("retained");

        /// <summary>
        /// Constructs a custom DBClusterGroupAutomatedBackupStatus for a value not among the defined constants.
        /// </summary>
        public DBClusterGroupAutomatedBackupStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DBClusterGroupAutomatedBackupStatus FindValue(string value)
        {
            return FindValue<DBClusterGroupAutomatedBackupStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DBClusterGroupAutomatedBackupStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DBClusterGroupEngine.
    /// </summary>
    public class DBClusterGroupEngine : ConstantClass
    {
        /// <summary>
        /// Constant AuroraMysql for DBClusterGroupEngine
        /// </summary>
        public static readonly DBClusterGroupEngine AuroraMysql = new DBClusterGroupEngine("aurora-mysql");

        /// <summary>
        /// Constant AuroraPostgresql for DBClusterGroupEngine
        /// </summary>
        public static readonly DBClusterGroupEngine AuroraPostgresql = new DBClusterGroupEngine("aurora-postgresql");

        /// <summary>
        /// Constructs a custom DBClusterGroupEngine for a value not among the defined constants.
        /// </summary>
        public DBClusterGroupEngine(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DBClusterGroupEngine FindValue(string value)
        {
            return FindValue<DBClusterGroupEngine>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DBClusterGroupEngine(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DBClusterGroupSnapshotStatus.
    /// </summary>
    public class DBClusterGroupSnapshotStatus : ConstantClass
    {
        /// <summary>
        /// Constant Available for DBClusterGroupSnapshotStatus
        /// </summary>
        public static readonly DBClusterGroupSnapshotStatus Available = new DBClusterGroupSnapshotStatus("available");

        /// <summary>
        /// Constant Creating for DBClusterGroupSnapshotStatus
        /// </summary>
        public static readonly DBClusterGroupSnapshotStatus Creating = new DBClusterGroupSnapshotStatus("creating");

        /// <summary>
        /// Constant Deleting for DBClusterGroupSnapshotStatus
        /// </summary>
        public static readonly DBClusterGroupSnapshotStatus Deleting = new DBClusterGroupSnapshotStatus("deleting");

        /// <summary>
        /// Constant Failed for DBClusterGroupSnapshotStatus
        /// </summary>
        public static readonly DBClusterGroupSnapshotStatus Failed = new DBClusterGroupSnapshotStatus("failed");

        /// <summary>
        /// Constructs a custom DBClusterGroupSnapshotStatus for a value not among the defined constants.
        /// </summary>
        public DBClusterGroupSnapshotStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DBClusterGroupSnapshotStatus FindValue(string value)
        {
            return FindValue<DBClusterGroupSnapshotStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DBClusterGroupSnapshotStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DBClusterGroupSnapshotType.
    /// </summary>
    public class DBClusterGroupSnapshotType : ConstantClass
    {
        /// <summary>
        /// Constant Automated for DBClusterGroupSnapshotType
        /// </summary>
        public static readonly DBClusterGroupSnapshotType Automated = new DBClusterGroupSnapshotType("automated");

        /// <summary>
        /// Constant Awsbackup for DBClusterGroupSnapshotType
        /// </summary>
        public static readonly DBClusterGroupSnapshotType Awsbackup = new DBClusterGroupSnapshotType("awsbackup");

        /// <summary>
        /// Constant Manual for DBClusterGroupSnapshotType
        /// </summary>
        public static readonly DBClusterGroupSnapshotType Manual = new DBClusterGroupSnapshotType("manual");

        /// <summary>
        /// Constructs a custom DBClusterGroupSnapshotType for a value not among the defined constants.
        /// </summary>
        public DBClusterGroupSnapshotType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DBClusterGroupSnapshotType FindValue(string value)
        {
            return FindValue<DBClusterGroupSnapshotType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DBClusterGroupSnapshotType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DBClusterGroupStatus.
    /// </summary>
    public class DBClusterGroupStatus : ConstantClass
    {
        /// <summary>
        /// Constant Available for DBClusterGroupStatus
        /// </summary>
        public static readonly DBClusterGroupStatus Available = new DBClusterGroupStatus("available");

        /// <summary>
        /// Constant Creating for DBClusterGroupStatus
        /// </summary>
        public static readonly DBClusterGroupStatus Creating = new DBClusterGroupStatus("creating");

        /// <summary>
        /// Constant Deleting for DBClusterGroupStatus
        /// </summary>
        public static readonly DBClusterGroupStatus Deleting = new DBClusterGroupStatus("deleting");

        /// <summary>
        /// Constant IncompatibleRestore for DBClusterGroupStatus
        /// </summary>
        public static readonly DBClusterGroupStatus IncompatibleRestore = new DBClusterGroupStatus("incompatible-restore");

        /// <summary>
        /// Constant Modifying for DBClusterGroupStatus
        /// </summary>
        public static readonly DBClusterGroupStatus Modifying = new DBClusterGroupStatus("modifying");

        /// <summary>
        /// Constant Upgrading for DBClusterGroupStatus
        /// </summary>
        public static readonly DBClusterGroupStatus Upgrading = new DBClusterGroupStatus("upgrading");

        /// <summary>
        /// Constructs a custom DBClusterGroupStatus for a value not among the defined constants.
        /// </summary>
        public DBClusterGroupStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DBClusterGroupStatus FindValue(string value)
        {
            return FindValue<DBClusterGroupStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DBClusterGroupStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DBProxyEndpointStatus.
    /// </summary>
    public class DBProxyEndpointStatus : ConstantClass
    {
        /// <summary>
        /// Constant Available for DBProxyEndpointStatus
        /// </summary>
        public static readonly DBProxyEndpointStatus Available = new DBProxyEndpointStatus("available");

        /// <summary>
        /// Constant Creating for DBProxyEndpointStatus
        /// </summary>
        public static readonly DBProxyEndpointStatus Creating = new DBProxyEndpointStatus("creating");

        /// <summary>
        /// Constant Deleting for DBProxyEndpointStatus
        /// </summary>
        public static readonly DBProxyEndpointStatus Deleting = new DBProxyEndpointStatus("deleting");

        /// <summary>
        /// Constant IncompatibleNetwork for DBProxyEndpointStatus
        /// </summary>
        public static readonly DBProxyEndpointStatus IncompatibleNetwork = new DBProxyEndpointStatus("incompatible-network");

        /// <summary>
        /// Constant InsufficientResourceLimits for DBProxyEndpointStatus
        /// </summary>
        public static readonly DBProxyEndpointStatus InsufficientResourceLimits = new DBProxyEndpointStatus("insufficient-resource-limits");

        /// <summary>
        /// Constant Modifying for DBProxyEndpointStatus
        /// </summary>
        public static readonly DBProxyEndpointStatus Modifying = new DBProxyEndpointStatus("modifying");

        /// <summary>
        /// Constructs a custom DBProxyEndpointStatus for a value not among the defined constants.
        /// </summary>
        public DBProxyEndpointStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DBProxyEndpointStatus FindValue(string value)
        {
            return FindValue<DBProxyEndpointStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DBProxyEndpointStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DBProxyEndpointTargetRole.
    /// </summary>
    public class DBProxyEndpointTargetRole : ConstantClass
    {
        /// <summary>
        /// Constant READ_ONLY for DBProxyEndpointTargetRole
        /// </summary>
        public static readonly DBProxyEndpointTargetRole READ_ONLY = new DBProxyEndpointTargetRole("READ_ONLY");

        /// <summary>
        /// Constant READ_WRITE for DBProxyEndpointTargetRole
        /// </summary>
        public static readonly DBProxyEndpointTargetRole READ_WRITE = new DBProxyEndpointTargetRole("READ_WRITE");

        /// <summary>
        /// Constructs a custom DBProxyEndpointTargetRole for a value not among the defined constants.
        /// </summary>
        public DBProxyEndpointTargetRole(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DBProxyEndpointTargetRole FindValue(string value)
        {
            return FindValue<DBProxyEndpointTargetRole>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DBProxyEndpointTargetRole(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DBProxyStatus.
    /// </summary>
    public class DBProxyStatus : ConstantClass
    {
        /// <summary>
        /// Constant Available for DBProxyStatus
        /// </summary>
        public static readonly DBProxyStatus Available = new DBProxyStatus("available");

        /// <summary>
        /// Constant Creating for DBProxyStatus
        /// </summary>
        public static readonly DBProxyStatus Creating = new DBProxyStatus("creating");

        /// <summary>
        /// Constant Deleting for DBProxyStatus
        /// </summary>
        public static readonly DBProxyStatus Deleting = new DBProxyStatus("deleting");

        /// <summary>
        /// Constant IncompatibleNetwork for DBProxyStatus
        /// </summary>
        public static readonly DBProxyStatus IncompatibleNetwork = new DBProxyStatus("incompatible-network");

        /// <summary>
        /// Constant InsufficientResourceLimits for DBProxyStatus
        /// </summary>
        public static readonly DBProxyStatus InsufficientResourceLimits = new DBProxyStatus("insufficient-resource-limits");

        /// <summary>
        /// Constant Modifying for DBProxyStatus
        /// </summary>
        public static readonly DBProxyStatus Modifying = new DBProxyStatus("modifying");

        /// <summary>
        /// Constant Reactivating for DBProxyStatus
        /// </summary>
        public static readonly DBProxyStatus Reactivating = new DBProxyStatus("reactivating");

        /// <summary>
        /// Constant Suspended for DBProxyStatus
        /// </summary>
        public static readonly DBProxyStatus Suspended = new DBProxyStatus("suspended");

        /// <summary>
        /// Constant Suspending for DBProxyStatus
        /// </summary>
        public static readonly DBProxyStatus Suspending = new DBProxyStatus("suspending");

        /// <summary>
        /// Constructs a custom DBProxyStatus for a value not among the defined constants.
        /// </summary>
        public DBProxyStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DBProxyStatus FindValue(string value)
        {
            return FindValue<DBProxyStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DBProxyStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DataGroupStatus.
    /// </summary>
    public class DataGroupStatus : ConstantClass
    {
        /// <summary>
        /// Constant Active for DataGroupStatus
        /// </summary>
        public static readonly DataGroupStatus Active = new DataGroupStatus("active");

        /// <summary>
        /// Constant CancellingMove for DataGroupStatus
        /// </summary>
        public static readonly DataGroupStatus CancellingMove = new DataGroupStatus("cancelling-move");

        /// <summary>
        /// Constant CreateFailed for DataGroupStatus
        /// </summary>
        public static readonly DataGroupStatus CreateFailed = new DataGroupStatus("create-failed");

        /// <summary>
        /// Constant Creating for DataGroupStatus
        /// </summary>
        public static readonly DataGroupStatus Creating = new DataGroupStatus("creating");

        /// <summary>
        /// Constant Deleting for DataGroupStatus
        /// </summary>
        public static readonly DataGroupStatus Deleting = new DataGroupStatus("deleting");

        /// <summary>
        /// Constant InaccessibleEncryptionCredentials for DataGroupStatus
        /// </summary>
        public static readonly DataGroupStatus InaccessibleEncryptionCredentials = new DataGroupStatus("inaccessible-encryption-credentials");

        /// <summary>
        /// Constant Modifying for DataGroupStatus
        /// </summary>
        public static readonly DataGroupStatus Modifying = new DataGroupStatus("modifying");

        /// <summary>
        /// Constant MoveInProgress for DataGroupStatus
        /// </summary>
        public static readonly DataGroupStatus MoveInProgress = new DataGroupStatus("move-in-progress");

        /// <summary>
        /// Constant PreparingForMove for DataGroupStatus
        /// </summary>
        public static readonly DataGroupStatus PreparingForMove = new DataGroupStatus("preparing-for-move");

        /// <summary>
        /// Constant ReadyToMove for DataGroupStatus
        /// </summary>
        public static readonly DataGroupStatus ReadyToMove = new DataGroupStatus("ready-to-move");

        /// <summary>
        /// Constant Restoring for DataGroupStatus
        /// </summary>
        public static readonly DataGroupStatus Restoring = new DataGroupStatus("restoring");

        /// <summary>
        /// Constructs a custom DataGroupStatus for a value not among the defined constants.
        /// </summary>
        public DataGroupStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DataGroupStatus FindValue(string value)
        {
            return FindValue<DataGroupStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DataGroupStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DatabaseInsightsMode.
    /// </summary>
    public class DatabaseInsightsMode : ConstantClass
    {
        /// <summary>
        /// Constant Advanced for DatabaseInsightsMode
        /// </summary>
        public static readonly DatabaseInsightsMode Advanced = new DatabaseInsightsMode("advanced");

        /// <summary>
        /// Constant Standard for DatabaseInsightsMode
        /// </summary>
        public static readonly DatabaseInsightsMode Standard = new DatabaseInsightsMode("standard");

        /// <summary>
        /// Constructs a custom DatabaseInsightsMode for a value not among the defined constants.
        /// </summary>
        public DatabaseInsightsMode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DatabaseInsightsMode FindValue(string value)
        {
            return FindValue<DatabaseInsightsMode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DatabaseInsightsMode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DefaultAuthScheme.
    /// </summary>
    public class DefaultAuthScheme : ConstantClass
    {
        /// <summary>
        /// Constant IAM_AUTH for DefaultAuthScheme
        /// </summary>
        public static readonly DefaultAuthScheme IAM_AUTH = new DefaultAuthScheme("IAM_AUTH");

        /// <summary>
        /// Constant NONE for DefaultAuthScheme
        /// </summary>
        public static readonly DefaultAuthScheme NONE = new DefaultAuthScheme("NONE");

        /// <summary>
        /// Constructs a custom DefaultAuthScheme for a value not among the defined constants.
        /// </summary>
        public DefaultAuthScheme(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DefaultAuthScheme FindValue(string value)
        {
            return FindValue<DefaultAuthScheme>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DefaultAuthScheme(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type EndDateType.
    /// </summary>
    public class EndDateType : ConstantClass
    {
        /// <summary>
        /// Constant Limited for EndDateType
        /// </summary>
        public static readonly EndDateType Limited = new EndDateType("limited");

        /// <summary>
        /// Constant Unlimited for EndDateType
        /// </summary>
        public static readonly EndDateType Unlimited = new EndDateType("unlimited");

        /// <summary>
        /// Constructs a custom EndDateType for a value not among the defined constants.
        /// </summary>
        public EndDateType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static EndDateType FindValue(string value)
        {
            return FindValue<EndDateType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator EndDateType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type EndpointNetworkType.
    /// </summary>
    public class EndpointNetworkType : ConstantClass
    {
        /// <summary>
        /// Constant DUAL for EndpointNetworkType
        /// </summary>
        public static readonly EndpointNetworkType DUAL = new EndpointNetworkType("DUAL");

        /// <summary>
        /// Constant IPV4 for EndpointNetworkType
        /// </summary>
        public static readonly EndpointNetworkType IPV4 = new EndpointNetworkType("IPV4");

        /// <summary>
        /// Constant IPV6 for EndpointNetworkType
        /// </summary>
        public static readonly EndpointNetworkType IPV6 = new EndpointNetworkType("IPV6");

        /// <summary>
        /// Constructs a custom EndpointNetworkType for a value not among the defined constants.
        /// </summary>
        public EndpointNetworkType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static EndpointNetworkType FindValue(string value)
        {
            return FindValue<EndpointNetworkType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator EndpointNetworkType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type EngineFamily.
    /// </summary>
    public class EngineFamily : ConstantClass
    {
        /// <summary>
        /// Constant MYSQL for EngineFamily
        /// </summary>
        public static readonly EngineFamily MYSQL = new EngineFamily("MYSQL");

        /// <summary>
        /// Constant POSTGRESQL for EngineFamily
        /// </summary>
        public static readonly EngineFamily POSTGRESQL = new EngineFamily("POSTGRESQL");

        /// <summary>
        /// Constant SQLSERVER for EngineFamily
        /// </summary>
        public static readonly EngineFamily SQLSERVER = new EngineFamily("SQLSERVER");

        /// <summary>
        /// Constructs a custom EngineFamily for a value not among the defined constants.
        /// </summary>
        public EngineFamily(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static EngineFamily FindValue(string value)
        {
            return FindValue<EngineFamily>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator EngineFamily(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ExportSourceType.
    /// </summary>
    public class ExportSourceType : ConstantClass
    {
        /// <summary>
        /// Constant CLUSTER for ExportSourceType
        /// </summary>
        public static readonly ExportSourceType CLUSTER = new ExportSourceType("CLUSTER");

        /// <summary>
        /// Constant SNAPSHOT for ExportSourceType
        /// </summary>
        public static readonly ExportSourceType SNAPSHOT = new ExportSourceType("SNAPSHOT");

        /// <summary>
        /// Constructs a custom ExportSourceType for a value not among the defined constants.
        /// </summary>
        public ExportSourceType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ExportSourceType FindValue(string value)
        {
            return FindValue<ExportSourceType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ExportSourceType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type FailoverStatus.
    /// </summary>
    public class FailoverStatus : ConstantClass
    {
        /// <summary>
        /// Constant Cancelling for FailoverStatus
        /// </summary>
        public static readonly FailoverStatus Cancelling = new FailoverStatus("cancelling");

        /// <summary>
        /// Constant FailingOver for FailoverStatus
        /// </summary>
        public static readonly FailoverStatus FailingOver = new FailoverStatus("failing-over");

        /// <summary>
        /// Constant Pending for FailoverStatus
        /// </summary>
        public static readonly FailoverStatus Pending = new FailoverStatus("pending");

        /// <summary>
        /// Constructs a custom FailoverStatus for a value not among the defined constants.
        /// </summary>
        public FailoverStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static FailoverStatus FindValue(string value)
        {
            return FindValue<FailoverStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator FailoverStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type GlobalClusterMemberSynchronizationStatus.
    /// </summary>
    public class GlobalClusterMemberSynchronizationStatus : ConstantClass
    {
        /// <summary>
        /// Constant Connected for GlobalClusterMemberSynchronizationStatus
        /// </summary>
        public static readonly GlobalClusterMemberSynchronizationStatus Connected = new GlobalClusterMemberSynchronizationStatus("connected");

        /// <summary>
        /// Constant PendingResync for GlobalClusterMemberSynchronizationStatus
        /// </summary>
        public static readonly GlobalClusterMemberSynchronizationStatus PendingResync = new GlobalClusterMemberSynchronizationStatus("pending-resync");

        /// <summary>
        /// Constructs a custom GlobalClusterMemberSynchronizationStatus for a value not among the defined constants.
        /// </summary>
        public GlobalClusterMemberSynchronizationStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static GlobalClusterMemberSynchronizationStatus FindValue(string value)
        {
            return FindValue<GlobalClusterMemberSynchronizationStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator GlobalClusterMemberSynchronizationStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type IAMAuthMode.
    /// </summary>
    public class IAMAuthMode : ConstantClass
    {
        /// <summary>
        /// Constant DISABLED for IAMAuthMode
        /// </summary>
        public static readonly IAMAuthMode DISABLED = new IAMAuthMode("DISABLED");

        /// <summary>
        /// Constant ENABLED for IAMAuthMode
        /// </summary>
        public static readonly IAMAuthMode ENABLED = new IAMAuthMode("ENABLED");

        /// <summary>
        /// Constant REQUIRED for IAMAuthMode
        /// </summary>
        public static readonly IAMAuthMode REQUIRED = new IAMAuthMode("REQUIRED");

        /// <summary>
        /// Constructs a custom IAMAuthMode for a value not among the defined constants.
        /// </summary>
        public IAMAuthMode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static IAMAuthMode FindValue(string value)
        {
            return FindValue<IAMAuthMode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator IAMAuthMode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type IntegrationStatus.
    /// </summary>
    public class IntegrationStatus : ConstantClass
    {
        /// <summary>
        /// Constant Active for IntegrationStatus
        /// </summary>
        public static readonly IntegrationStatus Active = new IntegrationStatus("active");

        /// <summary>
        /// Constant Creating for IntegrationStatus
        /// </summary>
        public static readonly IntegrationStatus Creating = new IntegrationStatus("creating");

        /// <summary>
        /// Constant Deleting for IntegrationStatus
        /// </summary>
        public static readonly IntegrationStatus Deleting = new IntegrationStatus("deleting");

        /// <summary>
        /// Constant Failed for IntegrationStatus
        /// </summary>
        public static readonly IntegrationStatus Failed = new IntegrationStatus("failed");

        /// <summary>
        /// Constant Modifying for IntegrationStatus
        /// </summary>
        public static readonly IntegrationStatus Modifying = new IntegrationStatus("modifying");

        /// <summary>
        /// Constant Needs_attention for IntegrationStatus
        /// </summary>
        public static readonly IntegrationStatus Needs_attention = new IntegrationStatus("needs_attention");

        /// <summary>
        /// Constant Syncing for IntegrationStatus
        /// </summary>
        public static readonly IntegrationStatus Syncing = new IntegrationStatus("syncing");

        /// <summary>
        /// Constructs a custom IntegrationStatus for a value not among the defined constants.
        /// </summary>
        public IntegrationStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static IntegrationStatus FindValue(string value)
        {
            return FindValue<IntegrationStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator IntegrationStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type LifecycleSupportName.
    /// </summary>
    public class LifecycleSupportName : ConstantClass
    {
        /// <summary>
        /// Constant OpenSourceRdsExtendedSupport for LifecycleSupportName
        /// </summary>
        public static readonly LifecycleSupportName OpenSourceRdsExtendedSupport = new LifecycleSupportName("open-source-rds-extended-support");

        /// <summary>
        /// Constant OpenSourceRdsStandardSupport for LifecycleSupportName
        /// </summary>
        public static readonly LifecycleSupportName OpenSourceRdsStandardSupport = new LifecycleSupportName("open-source-rds-standard-support");

        /// <summary>
        /// Constructs a custom LifecycleSupportName for a value not among the defined constants.
        /// </summary>
        public LifecycleSupportName(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static LifecycleSupportName FindValue(string value)
        {
            return FindValue<LifecycleSupportName>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator LifecycleSupportName(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type LimitlessDatabaseStatus.
    /// </summary>
    public class LimitlessDatabaseStatus : ConstantClass
    {
        /// <summary>
        /// Constant Active for LimitlessDatabaseStatus
        /// </summary>
        public static readonly LimitlessDatabaseStatus Active = new LimitlessDatabaseStatus("active");

        /// <summary>
        /// Constant Disabled for LimitlessDatabaseStatus
        /// </summary>
        public static readonly LimitlessDatabaseStatus Disabled = new LimitlessDatabaseStatus("disabled");

        /// <summary>
        /// Constant Disabling for LimitlessDatabaseStatus
        /// </summary>
        public static readonly LimitlessDatabaseStatus Disabling = new LimitlessDatabaseStatus("disabling");

        /// <summary>
        /// Constant Enabled for LimitlessDatabaseStatus
        /// </summary>
        public static readonly LimitlessDatabaseStatus Enabled = new LimitlessDatabaseStatus("enabled");

        /// <summary>
        /// Constant Enabling for LimitlessDatabaseStatus
        /// </summary>
        public static readonly LimitlessDatabaseStatus Enabling = new LimitlessDatabaseStatus("enabling");

        /// <summary>
        /// Constant Error for LimitlessDatabaseStatus
        /// </summary>
        public static readonly LimitlessDatabaseStatus Error = new LimitlessDatabaseStatus("error");

        /// <summary>
        /// Constant ModifyingMaxCapacity for LimitlessDatabaseStatus
        /// </summary>
        public static readonly LimitlessDatabaseStatus ModifyingMaxCapacity = new LimitlessDatabaseStatus("modifying-max-capacity");

        /// <summary>
        /// Constant NotInUse for LimitlessDatabaseStatus
        /// </summary>
        public static readonly LimitlessDatabaseStatus NotInUse = new LimitlessDatabaseStatus("not-in-use");

        /// <summary>
        /// Constructs a custom LimitlessDatabaseStatus for a value not among the defined constants.
        /// </summary>
        public LimitlessDatabaseStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static LimitlessDatabaseStatus FindValue(string value)
        {
            return FindValue<LimitlessDatabaseStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator LimitlessDatabaseStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type LocalWriteForwardingStatus.
    /// </summary>
    public class LocalWriteForwardingStatus : ConstantClass
    {
        /// <summary>
        /// Constant Disabled for LocalWriteForwardingStatus
        /// </summary>
        public static readonly LocalWriteForwardingStatus Disabled = new LocalWriteForwardingStatus("disabled");

        /// <summary>
        /// Constant Disabling for LocalWriteForwardingStatus
        /// </summary>
        public static readonly LocalWriteForwardingStatus Disabling = new LocalWriteForwardingStatus("disabling");

        /// <summary>
        /// Constant Enabled for LocalWriteForwardingStatus
        /// </summary>
        public static readonly LocalWriteForwardingStatus Enabled = new LocalWriteForwardingStatus("enabled");

        /// <summary>
        /// Constant Enabling for LocalWriteForwardingStatus
        /// </summary>
        public static readonly LocalWriteForwardingStatus Enabling = new LocalWriteForwardingStatus("enabling");

        /// <summary>
        /// Constant Requested for LocalWriteForwardingStatus
        /// </summary>
        public static readonly LocalWriteForwardingStatus Requested = new LocalWriteForwardingStatus("requested");

        /// <summary>
        /// Constructs a custom LocalWriteForwardingStatus for a value not among the defined constants.
        /// </summary>
        public LocalWriteForwardingStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static LocalWriteForwardingStatus FindValue(string value)
        {
            return FindValue<LocalWriteForwardingStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator LocalWriteForwardingStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type MasterUserAuthenticationType.
    /// </summary>
    public class MasterUserAuthenticationType : ConstantClass
    {
        /// <summary>
        /// Constant IamDbAuth for MasterUserAuthenticationType
        /// </summary>
        public static readonly MasterUserAuthenticationType IamDbAuth = new MasterUserAuthenticationType("iam-db-auth");

        /// <summary>
        /// Constant Password for MasterUserAuthenticationType
        /// </summary>
        public static readonly MasterUserAuthenticationType Password = new MasterUserAuthenticationType("password");

        /// <summary>
        /// Constructs a custom MasterUserAuthenticationType for a value not among the defined constants.
        /// </summary>
        public MasterUserAuthenticationType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static MasterUserAuthenticationType FindValue(string value)
        {
            return FindValue<MasterUserAuthenticationType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator MasterUserAuthenticationType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type MoveDataGroupOperation.
    /// </summary>
    public class MoveDataGroupOperation : ConstantClass
    {
        /// <summary>
        /// Constant CancelMove for MoveDataGroupOperation
        /// </summary>
        public static readonly MoveDataGroupOperation CancelMove = new MoveDataGroupOperation("cancel-move");

        /// <summary>
        /// Constant ExecuteMove for MoveDataGroupOperation
        /// </summary>
        public static readonly MoveDataGroupOperation ExecuteMove = new MoveDataGroupOperation("execute-move");

        /// <summary>
        /// Constant PrepareMove for MoveDataGroupOperation
        /// </summary>
        public static readonly MoveDataGroupOperation PrepareMove = new MoveDataGroupOperation("prepare-move");

        /// <summary>
        /// Constructs a custom MoveDataGroupOperation for a value not among the defined constants.
        /// </summary>
        public MoveDataGroupOperation(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static MoveDataGroupOperation FindValue(string value)
        {
            return FindValue<MoveDataGroupOperation>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator MoveDataGroupOperation(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ReplicaMode.
    /// </summary>
    public class ReplicaMode : ConstantClass
    {
        /// <summary>
        /// Constant Mounted for ReplicaMode
        /// </summary>
        public static readonly ReplicaMode Mounted = new ReplicaMode("mounted");

        /// <summary>
        /// Constant OpenReadOnly for ReplicaMode
        /// </summary>
        public static readonly ReplicaMode OpenReadOnly = new ReplicaMode("open-read-only");

        /// <summary>
        /// Constructs a custom ReplicaMode for a value not among the defined constants.
        /// </summary>
        public ReplicaMode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ReplicaMode FindValue(string value)
        {
            return FindValue<ReplicaMode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ReplicaMode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type RoutingEndpointStatus.
    /// </summary>
    public class RoutingEndpointStatus : ConstantClass
    {
        /// <summary>
        /// Constant Available for RoutingEndpointStatus
        /// </summary>
        public static readonly RoutingEndpointStatus Available = new RoutingEndpointStatus("available");

        /// <summary>
        /// Constant Creating for RoutingEndpointStatus
        /// </summary>
        public static readonly RoutingEndpointStatus Creating = new RoutingEndpointStatus("creating");

        /// <summary>
        /// Constant Deleting for RoutingEndpointStatus
        /// </summary>
        public static readonly RoutingEndpointStatus Deleting = new RoutingEndpointStatus("deleting");

        /// <summary>
        /// Constant IncompatibleNetwork for RoutingEndpointStatus
        /// </summary>
        public static readonly RoutingEndpointStatus IncompatibleNetwork = new RoutingEndpointStatus("incompatible-network");

        /// <summary>
        /// Constant InsufficientResourceLimits for RoutingEndpointStatus
        /// </summary>
        public static readonly RoutingEndpointStatus InsufficientResourceLimits = new RoutingEndpointStatus("insufficient-resource-limits");

        /// <summary>
        /// Constant Modifying for RoutingEndpointStatus
        /// </summary>
        public static readonly RoutingEndpointStatus Modifying = new RoutingEndpointStatus("modifying");

        /// <summary>
        /// Constructs a custom RoutingEndpointStatus for a value not among the defined constants.
        /// </summary>
        public RoutingEndpointStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RoutingEndpointStatus FindValue(string value)
        {
            return FindValue<RoutingEndpointStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RoutingEndpointStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SourceType.
    /// </summary>
    public class SourceType : ConstantClass
    {
        /// <summary>
        /// Constant BlueGreenDeployment for SourceType
        /// </summary>
        public static readonly SourceType BlueGreenDeployment = new SourceType("blue-green-deployment");

        /// <summary>
        /// Constant CustomEngineVersion for SourceType
        /// </summary>
        public static readonly SourceType CustomEngineVersion = new SourceType("custom-engine-version");

        /// <summary>
        /// Constant DataGroup for SourceType
        /// </summary>
        public static readonly SourceType DataGroup = new SourceType("data-group");

        /// <summary>
        /// Constant DbCluster for SourceType
        /// </summary>
        public static readonly SourceType DbCluster = new SourceType("db-cluster");

        /// <summary>
        /// Constant DbClusterGroup for SourceType
        /// </summary>
        public static readonly SourceType DbClusterGroup = new SourceType("db-cluster-group");

        /// <summary>
        /// Constant DbClusterGroupSnapshot for SourceType
        /// </summary>
        public static readonly SourceType DbClusterGroupSnapshot = new SourceType("db-cluster-group-snapshot");

        /// <summary>
        /// Constant DbClusterSnapshot for SourceType
        /// </summary>
        public static readonly SourceType DbClusterSnapshot = new SourceType("db-cluster-snapshot");

        /// <summary>
        /// Constant DbInstance for SourceType
        /// </summary>
        public static readonly SourceType DbInstance = new SourceType("db-instance");

        /// <summary>
        /// Constant DbParameterGroup for SourceType
        /// </summary>
        public static readonly SourceType DbParameterGroup = new SourceType("db-parameter-group");

        /// <summary>
        /// Constant DbProxy for SourceType
        /// </summary>
        public static readonly SourceType DbProxy = new SourceType("db-proxy");

        /// <summary>
        /// Constant DbSecurityGroup for SourceType
        /// </summary>
        public static readonly SourceType DbSecurityGroup = new SourceType("db-security-group");

        /// <summary>
        /// Constant DbShardGroup for SourceType
        /// </summary>
        public static readonly SourceType DbShardGroup = new SourceType("db-shard-group");

        /// <summary>
        /// Constant DbSnapshot for SourceType
        /// </summary>
        public static readonly SourceType DbSnapshot = new SourceType("db-snapshot");

        /// <summary>
        /// Constant IntegrationS3tables for SourceType
        /// </summary>
        public static readonly SourceType IntegrationS3tables = new SourceType("integration-s3tables");

        /// <summary>
        /// Constant ZeroEtl for SourceType
        /// </summary>
        public static readonly SourceType ZeroEtl = new SourceType("zero-etl");

        /// <summary>
        /// Constructs a custom SourceType for a value not among the defined constants.
        /// </summary>
        public SourceType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SourceType FindValue(string value)
        {
            return FindValue<SourceType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SourceType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type StorageEncryptionType.
    /// </summary>
    public class StorageEncryptionType : ConstantClass
    {
        /// <summary>
        /// Constant None for StorageEncryptionType
        /// </summary>
        public static readonly StorageEncryptionType None = new StorageEncryptionType("none");

        /// <summary>
        /// Constant SseKms for StorageEncryptionType
        /// </summary>
        public static readonly StorageEncryptionType SseKms = new StorageEncryptionType("sse-kms");

        /// <summary>
        /// Constant SseRds for StorageEncryptionType
        /// </summary>
        public static readonly StorageEncryptionType SseRds = new StorageEncryptionType("sse-rds");

        /// <summary>
        /// Constructs a custom StorageEncryptionType for a value not among the defined constants.
        /// </summary>
        public StorageEncryptionType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static StorageEncryptionType FindValue(string value)
        {
            return FindValue<StorageEncryptionType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator StorageEncryptionType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type TargetConnectionNetworkType.
    /// </summary>
    public class TargetConnectionNetworkType : ConstantClass
    {
        /// <summary>
        /// Constant IPV4 for TargetConnectionNetworkType
        /// </summary>
        public static readonly TargetConnectionNetworkType IPV4 = new TargetConnectionNetworkType("IPV4");

        /// <summary>
        /// Constant IPV6 for TargetConnectionNetworkType
        /// </summary>
        public static readonly TargetConnectionNetworkType IPV6 = new TargetConnectionNetworkType("IPV6");

        /// <summary>
        /// Constructs a custom TargetConnectionNetworkType for a value not among the defined constants.
        /// </summary>
        public TargetConnectionNetworkType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TargetConnectionNetworkType FindValue(string value)
        {
            return FindValue<TargetConnectionNetworkType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TargetConnectionNetworkType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type TargetHealthReason.
    /// </summary>
    public class TargetHealthReason : ConstantClass
    {
        /// <summary>
        /// Constant AUTH_FAILURE for TargetHealthReason
        /// </summary>
        public static readonly TargetHealthReason AUTH_FAILURE = new TargetHealthReason("AUTH_FAILURE");

        /// <summary>
        /// Constant CONNECTION_FAILED for TargetHealthReason
        /// </summary>
        public static readonly TargetHealthReason CONNECTION_FAILED = new TargetHealthReason("CONNECTION_FAILED");

        /// <summary>
        /// Constant INVALID_REPLICATION_STATE for TargetHealthReason
        /// </summary>
        public static readonly TargetHealthReason INVALID_REPLICATION_STATE = new TargetHealthReason("INVALID_REPLICATION_STATE");

        /// <summary>
        /// Constant PENDING_PROXY_CAPACITY for TargetHealthReason
        /// </summary>
        public static readonly TargetHealthReason PENDING_PROXY_CAPACITY = new TargetHealthReason("PENDING_PROXY_CAPACITY");

        /// <summary>
        /// Constant PROMOTED for TargetHealthReason
        /// </summary>
        public static readonly TargetHealthReason PROMOTED = new TargetHealthReason("PROMOTED");

        /// <summary>
        /// Constant UNREACHABLE for TargetHealthReason
        /// </summary>
        public static readonly TargetHealthReason UNREACHABLE = new TargetHealthReason("UNREACHABLE");

        /// <summary>
        /// Constructs a custom TargetHealthReason for a value not among the defined constants.
        /// </summary>
        public TargetHealthReason(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TargetHealthReason FindValue(string value)
        {
            return FindValue<TargetHealthReason>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TargetHealthReason(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type TargetRole.
    /// </summary>
    public class TargetRole : ConstantClass
    {
        /// <summary>
        /// Constant READ_ONLY for TargetRole
        /// </summary>
        public static readonly TargetRole READ_ONLY = new TargetRole("READ_ONLY");

        /// <summary>
        /// Constant READ_WRITE for TargetRole
        /// </summary>
        public static readonly TargetRole READ_WRITE = new TargetRole("READ_WRITE");

        /// <summary>
        /// Constant UNKNOWN for TargetRole
        /// </summary>
        public static readonly TargetRole UNKNOWN = new TargetRole("UNKNOWN");

        /// <summary>
        /// Constructs a custom TargetRole for a value not among the defined constants.
        /// </summary>
        public TargetRole(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TargetRole FindValue(string value)
        {
            return FindValue<TargetRole>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TargetRole(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type TargetState.
    /// </summary>
    public class TargetState : ConstantClass
    {
        /// <summary>
        /// Constant AVAILABLE for TargetState
        /// </summary>
        public static readonly TargetState AVAILABLE = new TargetState("AVAILABLE");

        /// <summary>
        /// Constant REGISTERING for TargetState
        /// </summary>
        public static readonly TargetState REGISTERING = new TargetState("REGISTERING");

        /// <summary>
        /// Constant UNAVAILABLE for TargetState
        /// </summary>
        public static readonly TargetState UNAVAILABLE = new TargetState("UNAVAILABLE");

        /// <summary>
        /// Constant UNUSED for TargetState
        /// </summary>
        public static readonly TargetState UNUSED = new TargetState("UNUSED");

        /// <summary>
        /// Constructs a custom TargetState for a value not among the defined constants.
        /// </summary>
        public TargetState(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TargetState FindValue(string value)
        {
            return FindValue<TargetState>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TargetState(string value)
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
        /// Constant RDS_INSTANCE for TargetType
        /// </summary>
        public static readonly TargetType RDS_INSTANCE = new TargetType("RDS_INSTANCE");

        /// <summary>
        /// Constant RDS_SERVERLESS_ENDPOINT for TargetType
        /// </summary>
        public static readonly TargetType RDS_SERVERLESS_ENDPOINT = new TargetType("RDS_SERVERLESS_ENDPOINT");

        /// <summary>
        /// Constant TRACKED_CLUSTER for TargetType
        /// </summary>
        public static readonly TargetType TRACKED_CLUSTER = new TargetType("TRACKED_CLUSTER");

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
    /// Constants used for properties of type UpgradeRolloutOrder.
    /// </summary>
    public class UpgradeRolloutOrder : ConstantClass
    {
        /// <summary>
        /// Constant First for UpgradeRolloutOrder
        /// </summary>
        public static readonly UpgradeRolloutOrder First = new UpgradeRolloutOrder("first");

        /// <summary>
        /// Constant Last for UpgradeRolloutOrder
        /// </summary>
        public static readonly UpgradeRolloutOrder Last = new UpgradeRolloutOrder("last");

        /// <summary>
        /// Constant Second for UpgradeRolloutOrder
        /// </summary>
        public static readonly UpgradeRolloutOrder Second = new UpgradeRolloutOrder("second");

        /// <summary>
        /// Constructs a custom UpgradeRolloutOrder for a value not among the defined constants.
        /// </summary>
        public UpgradeRolloutOrder(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static UpgradeRolloutOrder FindValue(string value)
        {
            return FindValue<UpgradeRolloutOrder>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator UpgradeRolloutOrder(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type WriteForwardingStatus.
    /// </summary>
    public class WriteForwardingStatus : ConstantClass
    {
        /// <summary>
        /// Constant Disabled for WriteForwardingStatus
        /// </summary>
        public static readonly WriteForwardingStatus Disabled = new WriteForwardingStatus("disabled");

        /// <summary>
        /// Constant Disabling for WriteForwardingStatus
        /// </summary>
        public static readonly WriteForwardingStatus Disabling = new WriteForwardingStatus("disabling");

        /// <summary>
        /// Constant Enabled for WriteForwardingStatus
        /// </summary>
        public static readonly WriteForwardingStatus Enabled = new WriteForwardingStatus("enabled");

        /// <summary>
        /// Constant Enabling for WriteForwardingStatus
        /// </summary>
        public static readonly WriteForwardingStatus Enabling = new WriteForwardingStatus("enabling");

        /// <summary>
        /// Constant Unknown for WriteForwardingStatus
        /// </summary>
        public static readonly WriteForwardingStatus Unknown = new WriteForwardingStatus("unknown");

        /// <summary>
        /// Constructs a custom WriteForwardingStatus for a value not among the defined constants.
        /// </summary>
        public WriteForwardingStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static WriteForwardingStatus FindValue(string value)
        {
            return FindValue<WriteForwardingStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator WriteForwardingStatus(string value)
        {
            return FindValue(value);
        }
    }
}
