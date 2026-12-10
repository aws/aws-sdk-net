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

namespace Amazon.OpenSearchService
{
    /// <summary>
    /// Constants used for properties of type AWSServicePrincipal.
    /// </summary>
    public class AWSServicePrincipal : ConstantClass
    {
        /// <summary>
        /// Constant ApplicationOpensearchserviceAmazonawsCom for AWSServicePrincipal
        /// </summary>
        public static readonly AWSServicePrincipal ApplicationOpensearchserviceAmazonawsCom = new AWSServicePrincipal("application.opensearchservice.amazonaws.com");

        /// <summary>
        /// Constructs a custom AWSServicePrincipal for a value not among the defined constants.
        /// </summary>
        public AWSServicePrincipal(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AWSServicePrincipal FindValue(string value)
        {
            return FindValue<AWSServicePrincipal>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AWSServicePrincipal(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ActionSeverity.
    /// </summary>
    public class ActionSeverity : ConstantClass
    {
        /// <summary>
        /// Constant HIGH for ActionSeverity
        /// </summary>
        public static readonly ActionSeverity HIGH = new ActionSeverity("HIGH");

        /// <summary>
        /// Constant LOW for ActionSeverity
        /// </summary>
        public static readonly ActionSeverity LOW = new ActionSeverity("LOW");

        /// <summary>
        /// Constant MEDIUM for ActionSeverity
        /// </summary>
        public static readonly ActionSeverity MEDIUM = new ActionSeverity("MEDIUM");

        /// <summary>
        /// Constructs a custom ActionSeverity for a value not among the defined constants.
        /// </summary>
        public ActionSeverity(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ActionSeverity FindValue(string value)
        {
            return FindValue<ActionSeverity>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ActionSeverity(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ActionStatus.
    /// </summary>
    public class ActionStatus : ConstantClass
    {
        /// <summary>
        /// Constant COMPLETED for ActionStatus
        /// </summary>
        public static readonly ActionStatus COMPLETED = new ActionStatus("COMPLETED");

        /// <summary>
        /// Constant ELIGIBLE for ActionStatus
        /// </summary>
        public static readonly ActionStatus ELIGIBLE = new ActionStatus("ELIGIBLE");

        /// <summary>
        /// Constant FAILED for ActionStatus
        /// </summary>
        public static readonly ActionStatus FAILED = new ActionStatus("FAILED");

        /// <summary>
        /// Constant IN_PROGRESS for ActionStatus
        /// </summary>
        public static readonly ActionStatus IN_PROGRESS = new ActionStatus("IN_PROGRESS");

        /// <summary>
        /// Constant NOT_ELIGIBLE for ActionStatus
        /// </summary>
        public static readonly ActionStatus NOT_ELIGIBLE = new ActionStatus("NOT_ELIGIBLE");

        /// <summary>
        /// Constant PENDING_UPDATE for ActionStatus
        /// </summary>
        public static readonly ActionStatus PENDING_UPDATE = new ActionStatus("PENDING_UPDATE");

        /// <summary>
        /// Constructs a custom ActionStatus for a value not among the defined constants.
        /// </summary>
        public ActionStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ActionStatus FindValue(string value)
        {
            return FindValue<ActionStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ActionStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ActionType.
    /// </summary>
    public class ActionType : ConstantClass
    {
        /// <summary>
        /// Constant JVM_HEAP_SIZE_TUNING for ActionType
        /// </summary>
        public static readonly ActionType JVM_HEAP_SIZE_TUNING = new ActionType("JVM_HEAP_SIZE_TUNING");

        /// <summary>
        /// Constant JVM_YOUNG_GEN_TUNING for ActionType
        /// </summary>
        public static readonly ActionType JVM_YOUNG_GEN_TUNING = new ActionType("JVM_YOUNG_GEN_TUNING");

        /// <summary>
        /// Constant SERVICE_SOFTWARE_UPDATE for ActionType
        /// </summary>
        public static readonly ActionType SERVICE_SOFTWARE_UPDATE = new ActionType("SERVICE_SOFTWARE_UPDATE");

        /// <summary>
        /// Constructs a custom ActionType for a value not among the defined constants.
        /// </summary>
        public ActionType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ActionType FindValue(string value)
        {
            return FindValue<ActionType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ActionType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AppConfigType.
    /// </summary>
    public class AppConfigType : ConstantClass
    {
        /// <summary>
        /// Constant OpensearchDashboardsDashboardAdminGroups for AppConfigType
        /// </summary>
        public static readonly AppConfigType OpensearchDashboardsDashboardAdminGroups = new AppConfigType("opensearchDashboards.dashboardAdmin.groups");

        /// <summary>
        /// Constant OpensearchDashboardsDashboardAdminUsers for AppConfigType
        /// </summary>
        public static readonly AppConfigType OpensearchDashboardsDashboardAdminUsers = new AppConfigType("opensearchDashboards.dashboardAdmin.users");

        /// <summary>
        /// Constructs a custom AppConfigType for a value not among the defined constants.
        /// </summary>
        public AppConfigType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AppConfigType FindValue(string value)
        {
            return FindValue<AppConfigType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AppConfigType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ApplicationStatus.
    /// </summary>
    public class ApplicationStatus : ConstantClass
    {
        /// <summary>
        /// Constant ACTIVE for ApplicationStatus
        /// </summary>
        public static readonly ApplicationStatus ACTIVE = new ApplicationStatus("ACTIVE");

        /// <summary>
        /// Constant CREATING for ApplicationStatus
        /// </summary>
        public static readonly ApplicationStatus CREATING = new ApplicationStatus("CREATING");

        /// <summary>
        /// Constant DELETING for ApplicationStatus
        /// </summary>
        public static readonly ApplicationStatus DELETING = new ApplicationStatus("DELETING");

        /// <summary>
        /// Constant FAILED for ApplicationStatus
        /// </summary>
        public static readonly ApplicationStatus FAILED = new ApplicationStatus("FAILED");

        /// <summary>
        /// Constant UPDATING for ApplicationStatus
        /// </summary>
        public static readonly ApplicationStatus UPDATING = new ApplicationStatus("UPDATING");

        /// <summary>
        /// Constructs a custom ApplicationStatus for a value not among the defined constants.
        /// </summary>
        public ApplicationStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ApplicationStatus FindValue(string value)
        {
            return FindValue<ApplicationStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ApplicationStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AutoTuneDesiredState.
    /// </summary>
    public class AutoTuneDesiredState : ConstantClass
    {
        /// <summary>
        /// Constant DISABLED for AutoTuneDesiredState
        /// </summary>
        public static readonly AutoTuneDesiredState DISABLED = new AutoTuneDesiredState("DISABLED");

        /// <summary>
        /// Constant ENABLED for AutoTuneDesiredState
        /// </summary>
        public static readonly AutoTuneDesiredState ENABLED = new AutoTuneDesiredState("ENABLED");

        /// <summary>
        /// Constructs a custom AutoTuneDesiredState for a value not among the defined constants.
        /// </summary>
        public AutoTuneDesiredState(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AutoTuneDesiredState FindValue(string value)
        {
            return FindValue<AutoTuneDesiredState>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AutoTuneDesiredState(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AutoTuneState.
    /// </summary>
    public class AutoTuneState : ConstantClass
    {
        /// <summary>
        /// Constant DISABLED for AutoTuneState
        /// </summary>
        public static readonly AutoTuneState DISABLED = new AutoTuneState("DISABLED");

        /// <summary>
        /// Constant DISABLED_AND_ROLLBACK_COMPLETE for AutoTuneState
        /// </summary>
        public static readonly AutoTuneState DISABLED_AND_ROLLBACK_COMPLETE = new AutoTuneState("DISABLED_AND_ROLLBACK_COMPLETE");

        /// <summary>
        /// Constant DISABLED_AND_ROLLBACK_ERROR for AutoTuneState
        /// </summary>
        public static readonly AutoTuneState DISABLED_AND_ROLLBACK_ERROR = new AutoTuneState("DISABLED_AND_ROLLBACK_ERROR");

        /// <summary>
        /// Constant DISABLED_AND_ROLLBACK_IN_PROGRESS for AutoTuneState
        /// </summary>
        public static readonly AutoTuneState DISABLED_AND_ROLLBACK_IN_PROGRESS = new AutoTuneState("DISABLED_AND_ROLLBACK_IN_PROGRESS");

        /// <summary>
        /// Constant DISABLED_AND_ROLLBACK_SCHEDULED for AutoTuneState
        /// </summary>
        public static readonly AutoTuneState DISABLED_AND_ROLLBACK_SCHEDULED = new AutoTuneState("DISABLED_AND_ROLLBACK_SCHEDULED");

        /// <summary>
        /// Constant DISABLE_IN_PROGRESS for AutoTuneState
        /// </summary>
        public static readonly AutoTuneState DISABLE_IN_PROGRESS = new AutoTuneState("DISABLE_IN_PROGRESS");

        /// <summary>
        /// Constant ENABLED for AutoTuneState
        /// </summary>
        public static readonly AutoTuneState ENABLED = new AutoTuneState("ENABLED");

        /// <summary>
        /// Constant ENABLE_IN_PROGRESS for AutoTuneState
        /// </summary>
        public static readonly AutoTuneState ENABLE_IN_PROGRESS = new AutoTuneState("ENABLE_IN_PROGRESS");

        /// <summary>
        /// Constant ERROR for AutoTuneState
        /// </summary>
        public static readonly AutoTuneState ERROR = new AutoTuneState("ERROR");

        /// <summary>
        /// Constructs a custom AutoTuneState for a value not among the defined constants.
        /// </summary>
        public AutoTuneState(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AutoTuneState FindValue(string value)
        {
            return FindValue<AutoTuneState>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AutoTuneState(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AutoTuneType.
    /// </summary>
    public class AutoTuneType : ConstantClass
    {
        /// <summary>
        /// Constant SCHEDULED_ACTION for AutoTuneType
        /// </summary>
        public static readonly AutoTuneType SCHEDULED_ACTION = new AutoTuneType("SCHEDULED_ACTION");

        /// <summary>
        /// Constructs a custom AutoTuneType for a value not among the defined constants.
        /// </summary>
        public AutoTuneType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AutoTuneType FindValue(string value)
        {
            return FindValue<AutoTuneType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AutoTuneType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type CapabilityFailureReason.
    /// </summary>
    public class CapabilityFailureReason : ConstantClass
    {
        /// <summary>
        /// Constant KMS_KEY_INSUFFICIENT_PERMISSION for CapabilityFailureReason
        /// </summary>
        public static readonly CapabilityFailureReason KMS_KEY_INSUFFICIENT_PERMISSION = new CapabilityFailureReason("KMS_KEY_INSUFFICIENT_PERMISSION");

        /// <summary>
        /// Constructs a custom CapabilityFailureReason for a value not among the defined constants.
        /// </summary>
        public CapabilityFailureReason(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static CapabilityFailureReason FindValue(string value)
        {
            return FindValue<CapabilityFailureReason>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator CapabilityFailureReason(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type CapabilityStatus.
    /// </summary>
    public class CapabilityStatus : ConstantClass
    {
        /// <summary>
        /// Constant Active for CapabilityStatus
        /// </summary>
        public static readonly CapabilityStatus Active = new CapabilityStatus("active");

        /// <summary>
        /// Constant Create_failed for CapabilityStatus
        /// </summary>
        public static readonly CapabilityStatus Create_failed = new CapabilityStatus("create_failed");

        /// <summary>
        /// Constant Creating for CapabilityStatus
        /// </summary>
        public static readonly CapabilityStatus Creating = new CapabilityStatus("creating");

        /// <summary>
        /// Constant Delete_failed for CapabilityStatus
        /// </summary>
        public static readonly CapabilityStatus Delete_failed = new CapabilityStatus("delete_failed");

        /// <summary>
        /// Constant Deleting for CapabilityStatus
        /// </summary>
        public static readonly CapabilityStatus Deleting = new CapabilityStatus("deleting");

        /// <summary>
        /// Constant Update_failed for CapabilityStatus
        /// </summary>
        public static readonly CapabilityStatus Update_failed = new CapabilityStatus("update_failed");

        /// <summary>
        /// Constant Updating for CapabilityStatus
        /// </summary>
        public static readonly CapabilityStatus Updating = new CapabilityStatus("updating");

        /// <summary>
        /// Constructs a custom CapabilityStatus for a value not among the defined constants.
        /// </summary>
        public CapabilityStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static CapabilityStatus FindValue(string value)
        {
            return FindValue<CapabilityStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator CapabilityStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ClonedBlueGreenScheduledActionType.
    /// </summary>
    public class ClonedBlueGreenScheduledActionType : ConstantClass
    {
        /// <summary>
        /// Constant AutomaticCutoverToPrimaryCluster for ClonedBlueGreenScheduledActionType
        /// </summary>
        public static readonly ClonedBlueGreenScheduledActionType AutomaticCutoverToPrimaryCluster = new ClonedBlueGreenScheduledActionType("AutomaticCutoverToPrimaryCluster");

        /// <summary>
        /// Constant DeletePrimaryCluster for ClonedBlueGreenScheduledActionType
        /// </summary>
        public static readonly ClonedBlueGreenScheduledActionType DeletePrimaryCluster = new ClonedBlueGreenScheduledActionType("DeletePrimaryCluster");

        /// <summary>
        /// Constructs a custom ClonedBlueGreenScheduledActionType for a value not among the defined constants.
        /// </summary>
        public ClonedBlueGreenScheduledActionType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ClonedBlueGreenScheduledActionType FindValue(string value)
        {
            return FindValue<ClonedBlueGreenScheduledActionType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ClonedBlueGreenScheduledActionType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ConfigChangeStatus.
    /// </summary>
    public class ConfigChangeStatus : ConstantClass
    {
        /// <summary>
        /// Constant ApplyingChanges for ConfigChangeStatus
        /// </summary>
        public static readonly ConfigChangeStatus ApplyingChanges = new ConfigChangeStatus("ApplyingChanges");

        /// <summary>
        /// Constant Cancelled for ConfigChangeStatus
        /// </summary>
        public static readonly ConfigChangeStatus Cancelled = new ConfigChangeStatus("Cancelled");

        /// <summary>
        /// Constant Completed for ConfigChangeStatus
        /// </summary>
        public static readonly ConfigChangeStatus Completed = new ConfigChangeStatus("Completed");

        /// <summary>
        /// Constant Initializing for ConfigChangeStatus
        /// </summary>
        public static readonly ConfigChangeStatus Initializing = new ConfigChangeStatus("Initializing");

        /// <summary>
        /// Constant Pending for ConfigChangeStatus
        /// </summary>
        public static readonly ConfigChangeStatus Pending = new ConfigChangeStatus("Pending");

        /// <summary>
        /// Constant PendingUserInput for ConfigChangeStatus
        /// </summary>
        public static readonly ConfigChangeStatus PendingUserInput = new ConfigChangeStatus("PendingUserInput");

        /// <summary>
        /// Constant Validating for ConfigChangeStatus
        /// </summary>
        public static readonly ConfigChangeStatus Validating = new ConfigChangeStatus("Validating");

        /// <summary>
        /// Constant ValidationFailed for ConfigChangeStatus
        /// </summary>
        public static readonly ConfigChangeStatus ValidationFailed = new ConfigChangeStatus("ValidationFailed");

        /// <summary>
        /// Constructs a custom ConfigChangeStatus for a value not among the defined constants.
        /// </summary>
        public ConfigChangeStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ConfigChangeStatus FindValue(string value)
        {
            return FindValue<ConfigChangeStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ConfigChangeStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ConnectionMode.
    /// </summary>
    public class ConnectionMode : ConstantClass
    {
        /// <summary>
        /// Constant DIRECT for ConnectionMode
        /// </summary>
        public static readonly ConnectionMode DIRECT = new ConnectionMode("DIRECT");

        /// <summary>
        /// Constant VPC_ENDPOINT for ConnectionMode
        /// </summary>
        public static readonly ConnectionMode VPC_ENDPOINT = new ConnectionMode("VPC_ENDPOINT");

        /// <summary>
        /// Constructs a custom ConnectionMode for a value not among the defined constants.
        /// </summary>
        public ConnectionMode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ConnectionMode FindValue(string value)
        {
            return FindValue<ConnectionMode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ConnectionMode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type CutoverStatus.
    /// </summary>
    public class CutoverStatus : ConstantClass
    {
        /// <summary>
        /// Constant Completed for CutoverStatus
        /// </summary>
        public static readonly CutoverStatus Completed = new CutoverStatus("Completed");

        /// <summary>
        /// Constant Failed for CutoverStatus
        /// </summary>
        public static readonly CutoverStatus Failed = new CutoverStatus("Failed");

        /// <summary>
        /// Constant InProgress for CutoverStatus
        /// </summary>
        public static readonly CutoverStatus InProgress = new CutoverStatus("InProgress");

        /// <summary>
        /// Constructs a custom CutoverStatus for a value not among the defined constants.
        /// </summary>
        public CutoverStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static CutoverStatus FindValue(string value)
        {
            return FindValue<CutoverStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator CutoverStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type CutoverTarget.
    /// </summary>
    public class CutoverTarget : ConstantClass
    {
        /// <summary>
        /// Constant ClonedCluster for CutoverTarget
        /// </summary>
        public static readonly CutoverTarget ClonedCluster = new CutoverTarget("ClonedCluster");

        /// <summary>
        /// Constant PrimaryCluster for CutoverTarget
        /// </summary>
        public static readonly CutoverTarget PrimaryCluster = new CutoverTarget("PrimaryCluster");

        /// <summary>
        /// Constructs a custom CutoverTarget for a value not among the defined constants.
        /// </summary>
        public CutoverTarget(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static CutoverTarget FindValue(string value)
        {
            return FindValue<CutoverTarget>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator CutoverTarget(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DataSourceAttachmentStatus.
    /// </summary>
    public class DataSourceAttachmentStatus : ConstantClass
    {
        /// <summary>
        /// Constant ATTACHED for DataSourceAttachmentStatus
        /// </summary>
        public static readonly DataSourceAttachmentStatus ATTACHED = new DataSourceAttachmentStatus("ATTACHED");

        /// <summary>
        /// Constant FAILED for DataSourceAttachmentStatus
        /// </summary>
        public static readonly DataSourceAttachmentStatus FAILED = new DataSourceAttachmentStatus("FAILED");

        /// <summary>
        /// Constant PENDING for DataSourceAttachmentStatus
        /// </summary>
        public static readonly DataSourceAttachmentStatus PENDING = new DataSourceAttachmentStatus("PENDING");

        /// <summary>
        /// Constructs a custom DataSourceAttachmentStatus for a value not among the defined constants.
        /// </summary>
        public DataSourceAttachmentStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DataSourceAttachmentStatus FindValue(string value)
        {
            return FindValue<DataSourceAttachmentStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DataSourceAttachmentStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DataSourceStatus.
    /// </summary>
    public class DataSourceStatus : ConstantClass
    {
        /// <summary>
        /// Constant ACTIVE for DataSourceStatus
        /// </summary>
        public static readonly DataSourceStatus ACTIVE = new DataSourceStatus("ACTIVE");

        /// <summary>
        /// Constant DISABLED for DataSourceStatus
        /// </summary>
        public static readonly DataSourceStatus DISABLED = new DataSourceStatus("DISABLED");

        /// <summary>
        /// Constructs a custom DataSourceStatus for a value not among the defined constants.
        /// </summary>
        public DataSourceStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DataSourceStatus FindValue(string value)
        {
            return FindValue<DataSourceStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DataSourceStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DeploymentStatus.
    /// </summary>
    public class DeploymentStatus : ConstantClass
    {
        /// <summary>
        /// Constant COMPLETED for DeploymentStatus
        /// </summary>
        public static readonly DeploymentStatus COMPLETED = new DeploymentStatus("COMPLETED");

        /// <summary>
        /// Constant ELIGIBLE for DeploymentStatus
        /// </summary>
        public static readonly DeploymentStatus ELIGIBLE = new DeploymentStatus("ELIGIBLE");

        /// <summary>
        /// Constant IN_PROGRESS for DeploymentStatus
        /// </summary>
        public static readonly DeploymentStatus IN_PROGRESS = new DeploymentStatus("IN_PROGRESS");

        /// <summary>
        /// Constant NOT_ELIGIBLE for DeploymentStatus
        /// </summary>
        public static readonly DeploymentStatus NOT_ELIGIBLE = new DeploymentStatus("NOT_ELIGIBLE");

        /// <summary>
        /// Constant PENDING_UPDATE for DeploymentStatus
        /// </summary>
        public static readonly DeploymentStatus PENDING_UPDATE = new DeploymentStatus("PENDING_UPDATE");

        /// <summary>
        /// Constructs a custom DeploymentStatus for a value not among the defined constants.
        /// </summary>
        public DeploymentStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DeploymentStatus FindValue(string value)
        {
            return FindValue<DeploymentStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DeploymentStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DeploymentStrategy.
    /// </summary>
    public class DeploymentStrategy : ConstantClass
    {
        /// <summary>
        /// Constant CapacityOptimized for DeploymentStrategy
        /// </summary>
        public static readonly DeploymentStrategy CapacityOptimized = new DeploymentStrategy("CapacityOptimized");

        /// <summary>
        /// Constant Default for DeploymentStrategy
        /// </summary>
        public static readonly DeploymentStrategy Default = new DeploymentStrategy("Default");

        /// <summary>
        /// Constructs a custom DeploymentStrategy for a value not among the defined constants.
        /// </summary>
        public DeploymentStrategy(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DeploymentStrategy FindValue(string value)
        {
            return FindValue<DeploymentStrategy>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DeploymentStrategy(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DeploymentStrategyOverride.
    /// </summary>
    public class DeploymentStrategyOverride : ConstantClass
    {
        /// <summary>
        /// Constant ClonedBlueGreen for DeploymentStrategyOverride
        /// </summary>
        public static readonly DeploymentStrategyOverride ClonedBlueGreen = new DeploymentStrategyOverride("ClonedBlueGreen");

        /// <summary>
        /// Constructs a custom DeploymentStrategyOverride for a value not among the defined constants.
        /// </summary>
        public DeploymentStrategyOverride(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DeploymentStrategyOverride FindValue(string value)
        {
            return FindValue<DeploymentStrategyOverride>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DeploymentStrategyOverride(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DescribePackagesFilterName.
    /// </summary>
    public class DescribePackagesFilterName : ConstantClass
    {
        /// <summary>
        /// Constant EngineVersion for DescribePackagesFilterName
        /// </summary>
        public static readonly DescribePackagesFilterName EngineVersion = new DescribePackagesFilterName("EngineVersion");

        /// <summary>
        /// Constant PackageID for DescribePackagesFilterName
        /// </summary>
        public static readonly DescribePackagesFilterName PackageID = new DescribePackagesFilterName("PackageID");

        /// <summary>
        /// Constant PackageName for DescribePackagesFilterName
        /// </summary>
        public static readonly DescribePackagesFilterName PackageName = new DescribePackagesFilterName("PackageName");

        /// <summary>
        /// Constant PackageOwner for DescribePackagesFilterName
        /// </summary>
        public static readonly DescribePackagesFilterName PackageOwner = new DescribePackagesFilterName("PackageOwner");

        /// <summary>
        /// Constant PackageStatus for DescribePackagesFilterName
        /// </summary>
        public static readonly DescribePackagesFilterName PackageStatus = new DescribePackagesFilterName("PackageStatus");

        /// <summary>
        /// Constant PackageType for DescribePackagesFilterName
        /// </summary>
        public static readonly DescribePackagesFilterName PackageType = new DescribePackagesFilterName("PackageType");

        /// <summary>
        /// Constructs a custom DescribePackagesFilterName for a value not among the defined constants.
        /// </summary>
        public DescribePackagesFilterName(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DescribePackagesFilterName FindValue(string value)
        {
            return FindValue<DescribePackagesFilterName>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DescribePackagesFilterName(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DiffFieldPolicy.
    /// </summary>
    public class DiffFieldPolicy : ConstantClass
    {
        /// <summary>
        /// Constant Redacted for DiffFieldPolicy
        /// </summary>
        public static readonly DiffFieldPolicy Redacted = new DiffFieldPolicy("redacted");

        /// <summary>
        /// Constructs a custom DiffFieldPolicy for a value not among the defined constants.
        /// </summary>
        public DiffFieldPolicy(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DiffFieldPolicy FindValue(string value)
        {
            return FindValue<DiffFieldPolicy>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DiffFieldPolicy(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DiffStatus.
    /// </summary>
    public class DiffStatus : ConstantClass
    {
        /// <summary>
        /// Constant Compared for DiffStatus
        /// </summary>
        public static readonly DiffStatus Compared = new DiffStatus("compared");

        /// <summary>
        /// Constant Error for DiffStatus
        /// </summary>
        public static readonly DiffStatus Error = new DiffStatus("error");

        /// <summary>
        /// Constructs a custom DiffStatus for a value not among the defined constants.
        /// </summary>
        public DiffStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DiffStatus FindValue(string value)
        {
            return FindValue<DiffStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DiffStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DomainHealth.
    /// </summary>
    public class DomainHealth : ConstantClass
    {
        /// <summary>
        /// Constant Green for DomainHealth
        /// </summary>
        public static readonly DomainHealth Green = new DomainHealth("Green");

        /// <summary>
        /// Constant NotAvailable for DomainHealth
        /// </summary>
        public static readonly DomainHealth NotAvailable = new DomainHealth("NotAvailable");

        /// <summary>
        /// Constant Red for DomainHealth
        /// </summary>
        public static readonly DomainHealth Red = new DomainHealth("Red");

        /// <summary>
        /// Constant Yellow for DomainHealth
        /// </summary>
        public static readonly DomainHealth Yellow = new DomainHealth("Yellow");

        /// <summary>
        /// Constructs a custom DomainHealth for a value not among the defined constants.
        /// </summary>
        public DomainHealth(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DomainHealth FindValue(string value)
        {
            return FindValue<DomainHealth>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DomainHealth(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DomainPackageStatus.
    /// </summary>
    public class DomainPackageStatus : ConstantClass
    {
        /// <summary>
        /// Constant ACTIVE for DomainPackageStatus
        /// </summary>
        public static readonly DomainPackageStatus ACTIVE = new DomainPackageStatus("ACTIVE");

        /// <summary>
        /// Constant ASSOCIATING for DomainPackageStatus
        /// </summary>
        public static readonly DomainPackageStatus ASSOCIATING = new DomainPackageStatus("ASSOCIATING");

        /// <summary>
        /// Constant ASSOCIATION_FAILED for DomainPackageStatus
        /// </summary>
        public static readonly DomainPackageStatus ASSOCIATION_FAILED = new DomainPackageStatus("ASSOCIATION_FAILED");

        /// <summary>
        /// Constant DISSOCIATING for DomainPackageStatus
        /// </summary>
        public static readonly DomainPackageStatus DISSOCIATING = new DomainPackageStatus("DISSOCIATING");

        /// <summary>
        /// Constant DISSOCIATION_FAILED for DomainPackageStatus
        /// </summary>
        public static readonly DomainPackageStatus DISSOCIATION_FAILED = new DomainPackageStatus("DISSOCIATION_FAILED");

        /// <summary>
        /// Constructs a custom DomainPackageStatus for a value not among the defined constants.
        /// </summary>
        public DomainPackageStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DomainPackageStatus FindValue(string value)
        {
            return FindValue<DomainPackageStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DomainPackageStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DomainProcessingStatusType.
    /// </summary>
    public class DomainProcessingStatusType : ConstantClass
    {
        /// <summary>
        /// Constant Active for DomainProcessingStatusType
        /// </summary>
        public static readonly DomainProcessingStatusType Active = new DomainProcessingStatusType("Active");

        /// <summary>
        /// Constant Creating for DomainProcessingStatusType
        /// </summary>
        public static readonly DomainProcessingStatusType Creating = new DomainProcessingStatusType("Creating");

        /// <summary>
        /// Constant Deleting for DomainProcessingStatusType
        /// </summary>
        public static readonly DomainProcessingStatusType Deleting = new DomainProcessingStatusType("Deleting");

        /// <summary>
        /// Constant Isolated for DomainProcessingStatusType
        /// </summary>
        public static readonly DomainProcessingStatusType Isolated = new DomainProcessingStatusType("Isolated");

        /// <summary>
        /// Constant Modifying for DomainProcessingStatusType
        /// </summary>
        public static readonly DomainProcessingStatusType Modifying = new DomainProcessingStatusType("Modifying");

        /// <summary>
        /// Constant UpdatingServiceSoftware for DomainProcessingStatusType
        /// </summary>
        public static readonly DomainProcessingStatusType UpdatingServiceSoftware = new DomainProcessingStatusType("UpdatingServiceSoftware");

        /// <summary>
        /// Constant UpgradingEngineVersion for DomainProcessingStatusType
        /// </summary>
        public static readonly DomainProcessingStatusType UpgradingEngineVersion = new DomainProcessingStatusType("UpgradingEngineVersion");

        /// <summary>
        /// Constructs a custom DomainProcessingStatusType for a value not among the defined constants.
        /// </summary>
        public DomainProcessingStatusType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DomainProcessingStatusType FindValue(string value)
        {
            return FindValue<DomainProcessingStatusType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DomainProcessingStatusType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DomainState.
    /// </summary>
    public class DomainState : ConstantClass
    {
        /// <summary>
        /// Constant Active for DomainState
        /// </summary>
        public static readonly DomainState Active = new DomainState("Active");

        /// <summary>
        /// Constant NotAvailable for DomainState
        /// </summary>
        public static readonly DomainState NotAvailable = new DomainState("NotAvailable");

        /// <summary>
        /// Constant Processing for DomainState
        /// </summary>
        public static readonly DomainState Processing = new DomainState("Processing");

        /// <summary>
        /// Constructs a custom DomainState for a value not among the defined constants.
        /// </summary>
        public DomainState(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DomainState FindValue(string value)
        {
            return FindValue<DomainState>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DomainState(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DomainUseCase.
    /// </summary>
    public class DomainUseCase : ConstantClass
    {
        /// <summary>
        /// Constant MIXED for DomainUseCase
        /// </summary>
        public static readonly DomainUseCase MIXED = new DomainUseCase("MIXED");

        /// <summary>
        /// Constant OBSERVABILITY for DomainUseCase
        /// </summary>
        public static readonly DomainUseCase OBSERVABILITY = new DomainUseCase("OBSERVABILITY");

        /// <summary>
        /// Constant SEARCH for DomainUseCase
        /// </summary>
        public static readonly DomainUseCase SEARCH = new DomainUseCase("SEARCH");

        /// <summary>
        /// Constant VECTOR for DomainUseCase
        /// </summary>
        public static readonly DomainUseCase VECTOR = new DomainUseCase("VECTOR");

        /// <summary>
        /// Constructs a custom DomainUseCase for a value not among the defined constants.
        /// </summary>
        public DomainUseCase(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DomainUseCase FindValue(string value)
        {
            return FindValue<DomainUseCase>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DomainUseCase(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DryRunMode.
    /// </summary>
    public class DryRunMode : ConstantClass
    {
        /// <summary>
        /// Constant Basic for DryRunMode
        /// </summary>
        public static readonly DryRunMode Basic = new DryRunMode("Basic");

        /// <summary>
        /// Constant Verbose for DryRunMode
        /// </summary>
        public static readonly DryRunMode Verbose = new DryRunMode("Verbose");

        /// <summary>
        /// Constructs a custom DryRunMode for a value not among the defined constants.
        /// </summary>
        public DryRunMode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DryRunMode FindValue(string value)
        {
            return FindValue<DryRunMode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DryRunMode(string value)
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
        /// Constant DISK for EncryptionMode
        /// </summary>
        public static readonly EncryptionMode DISK = new EncryptionMode("DISK");

        /// <summary>
        /// Constant NATIVE for EncryptionMode
        /// </summary>
        public static readonly EncryptionMode NATIVE = new EncryptionMode("NATIVE");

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
    /// Constants used for properties of type EngineMode.
    /// </summary>
    public class EngineMode : ConstantClass
    {
        /// <summary>
        /// Constant GENERAL for EngineMode
        /// </summary>
        public static readonly EngineMode GENERAL = new EngineMode("GENERAL");

        /// <summary>
        /// Constant OPTIMIZED for EngineMode
        /// </summary>
        public static readonly EngineMode OPTIMIZED = new EngineMode("OPTIMIZED");

        /// <summary>
        /// Constructs a custom EngineMode for a value not among the defined constants.
        /// </summary>
        public EngineMode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static EngineMode FindValue(string value)
        {
            return FindValue<EngineMode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator EngineMode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type EngineType.
    /// </summary>
    public class EngineType : ConstantClass
    {
        /// <summary>
        /// Constant Elasticsearch for EngineType
        /// </summary>
        public static readonly EngineType Elasticsearch = new EngineType("Elasticsearch");

        /// <summary>
        /// Constant OpenSearch for EngineType
        /// </summary>
        public static readonly EngineType OpenSearch = new EngineType("OpenSearch");

        /// <summary>
        /// Constructs a custom EngineType for a value not among the defined constants.
        /// </summary>
        public EngineType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static EngineType FindValue(string value)
        {
            return FindValue<EngineType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator EngineType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type IPAddressType.
    /// </summary>
    public class IPAddressType : ConstantClass
    {
        /// <summary>
        /// Constant Dualstack for IPAddressType
        /// </summary>
        public static readonly IPAddressType Dualstack = new IPAddressType("dualstack");

        /// <summary>
        /// Constant Ipv4 for IPAddressType
        /// </summary>
        public static readonly IPAddressType Ipv4 = new IPAddressType("ipv4");

        /// <summary>
        /// Constructs a custom IPAddressType for a value not among the defined constants.
        /// </summary>
        public IPAddressType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static IPAddressType FindValue(string value)
        {
            return FindValue<IPAddressType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator IPAddressType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type InboundConnectionStatusCode.
    /// </summary>
    public class InboundConnectionStatusCode : ConstantClass
    {
        /// <summary>
        /// Constant ACTIVE for InboundConnectionStatusCode
        /// </summary>
        public static readonly InboundConnectionStatusCode ACTIVE = new InboundConnectionStatusCode("ACTIVE");

        /// <summary>
        /// Constant APPROVED for InboundConnectionStatusCode
        /// </summary>
        public static readonly InboundConnectionStatusCode APPROVED = new InboundConnectionStatusCode("APPROVED");

        /// <summary>
        /// Constant DELETED for InboundConnectionStatusCode
        /// </summary>
        public static readonly InboundConnectionStatusCode DELETED = new InboundConnectionStatusCode("DELETED");

        /// <summary>
        /// Constant DELETING for InboundConnectionStatusCode
        /// </summary>
        public static readonly InboundConnectionStatusCode DELETING = new InboundConnectionStatusCode("DELETING");

        /// <summary>
        /// Constant PENDING_ACCEPTANCE for InboundConnectionStatusCode
        /// </summary>
        public static readonly InboundConnectionStatusCode PENDING_ACCEPTANCE = new InboundConnectionStatusCode("PENDING_ACCEPTANCE");

        /// <summary>
        /// Constant PROVISIONING for InboundConnectionStatusCode
        /// </summary>
        public static readonly InboundConnectionStatusCode PROVISIONING = new InboundConnectionStatusCode("PROVISIONING");

        /// <summary>
        /// Constant REJECTED for InboundConnectionStatusCode
        /// </summary>
        public static readonly InboundConnectionStatusCode REJECTED = new InboundConnectionStatusCode("REJECTED");

        /// <summary>
        /// Constant REJECTING for InboundConnectionStatusCode
        /// </summary>
        public static readonly InboundConnectionStatusCode REJECTING = new InboundConnectionStatusCode("REJECTING");

        /// <summary>
        /// Constructs a custom InboundConnectionStatusCode for a value not among the defined constants.
        /// </summary>
        public InboundConnectionStatusCode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static InboundConnectionStatusCode FindValue(string value)
        {
            return FindValue<InboundConnectionStatusCode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator InboundConnectionStatusCode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type IndexStatus.
    /// </summary>
    public class IndexStatus : ConstantClass
    {
        /// <summary>
        /// Constant CREATED for IndexStatus
        /// </summary>
        public static readonly IndexStatus CREATED = new IndexStatus("CREATED");

        /// <summary>
        /// Constant DELETED for IndexStatus
        /// </summary>
        public static readonly IndexStatus DELETED = new IndexStatus("DELETED");

        /// <summary>
        /// Constant UPDATED for IndexStatus
        /// </summary>
        public static readonly IndexStatus UPDATED = new IndexStatus("UPDATED");

        /// <summary>
        /// Constructs a custom IndexStatus for a value not among the defined constants.
        /// </summary>
        public IndexStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static IndexStatus FindValue(string value)
        {
            return FindValue<IndexStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator IndexStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type IngestionInitialScan.
    /// </summary>
    public class IngestionInitialScan : ConstantClass
    {
        /// <summary>
        /// Constant DISABLED for IngestionInitialScan
        /// </summary>
        public static readonly IngestionInitialScan DISABLED = new IngestionInitialScan("DISABLED");

        /// <summary>
        /// Constant ENABLED for IngestionInitialScan
        /// </summary>
        public static readonly IngestionInitialScan ENABLED = new IngestionInitialScan("ENABLED");

        /// <summary>
        /// Constructs a custom IngestionInitialScan for a value not among the defined constants.
        /// </summary>
        public IngestionInitialScan(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static IngestionInitialScan FindValue(string value)
        {
            return FindValue<IngestionInitialScan>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator IngestionInitialScan(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type IngestionIssueCode.
    /// </summary>
    public class IngestionIssueCode : ConstantClass
    {
        /// <summary>
        /// Constant DESTINATION_ACCESS_DENIED for IngestionIssueCode
        /// </summary>
        public static readonly IngestionIssueCode DESTINATION_ACCESS_DENIED = new IngestionIssueCode("DESTINATION_ACCESS_DENIED");

        /// <summary>
        /// Constant DESTINATION_RESOURCE_NOT_FOUND for IngestionIssueCode
        /// </summary>
        public static readonly IngestionIssueCode DESTINATION_RESOURCE_NOT_FOUND = new IngestionIssueCode("DESTINATION_RESOURCE_NOT_FOUND");

        /// <summary>
        /// Constant INTERNAL_SERVER_ERROR for IngestionIssueCode
        /// </summary>
        public static readonly IngestionIssueCode INTERNAL_SERVER_ERROR = new IngestionIssueCode("INTERNAL_SERVER_ERROR");

        /// <summary>
        /// Constant SOURCE_ACCESS_DENIED for IngestionIssueCode
        /// </summary>
        public static readonly IngestionIssueCode SOURCE_ACCESS_DENIED = new IngestionIssueCode("SOURCE_ACCESS_DENIED");

        /// <summary>
        /// Constant SOURCE_RESOURCE_NOT_FOUND for IngestionIssueCode
        /// </summary>
        public static readonly IngestionIssueCode SOURCE_RESOURCE_NOT_FOUND = new IngestionIssueCode("SOURCE_RESOURCE_NOT_FOUND");

        /// <summary>
        /// Constructs a custom IngestionIssueCode for a value not among the defined constants.
        /// </summary>
        public IngestionIssueCode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static IngestionIssueCode FindValue(string value)
        {
            return FindValue<IngestionIssueCode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator IngestionIssueCode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type IngestionJobStatus.
    /// </summary>
    public class IngestionJobStatus : ConstantClass
    {
        /// <summary>
        /// Constant ACTIVE for IngestionJobStatus
        /// </summary>
        public static readonly IngestionJobStatus ACTIVE = new IngestionJobStatus("ACTIVE");

        /// <summary>
        /// Constant CANCELLED for IngestionJobStatus
        /// </summary>
        public static readonly IngestionJobStatus CANCELLED = new IngestionJobStatus("CANCELLED");

        /// <summary>
        /// Constant CANCELLING for IngestionJobStatus
        /// </summary>
        public static readonly IngestionJobStatus CANCELLING = new IngestionJobStatus("CANCELLING");

        /// <summary>
        /// Constant CANCEL_FAILED for IngestionJobStatus
        /// </summary>
        public static readonly IngestionJobStatus CANCEL_FAILED = new IngestionJobStatus("CANCEL_FAILED");

        /// <summary>
        /// Constant COMPLETED for IngestionJobStatus
        /// </summary>
        public static readonly IngestionJobStatus COMPLETED = new IngestionJobStatus("COMPLETED");

        /// <summary>
        /// Constant CREATE_FAILED for IngestionJobStatus
        /// </summary>
        public static readonly IngestionJobStatus CREATE_FAILED = new IngestionJobStatus("CREATE_FAILED");

        /// <summary>
        /// Constant CREATING for IngestionJobStatus
        /// </summary>
        public static readonly IngestionJobStatus CREATING = new IngestionJobStatus("CREATING");

        /// <summary>
        /// Constant FAILED for IngestionJobStatus
        /// </summary>
        public static readonly IngestionJobStatus FAILED = new IngestionJobStatus("FAILED");

        /// <summary>
        /// Constructs a custom IngestionJobStatus for a value not among the defined constants.
        /// </summary>
        public IngestionJobStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static IngestionJobStatus FindValue(string value)
        {
            return FindValue<IngestionJobStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator IngestionJobStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type IngestionState.
    /// </summary>
    public class IngestionState : ConstantClass
    {
        /// <summary>
        /// Constant FAILED for IngestionState
        /// </summary>
        public static readonly IngestionState FAILED = new IngestionState("FAILED");

        /// <summary>
        /// Constant INGESTION_COMPLETE for IngestionState
        /// </summary>
        public static readonly IngestionState INGESTION_COMPLETE = new IngestionState("INGESTION_COMPLETE");

        /// <summary>
        /// Constant INGESTION_IN_PROGRESS for IngestionState
        /// </summary>
        public static readonly IngestionState INGESTION_IN_PROGRESS = new IngestionState("INGESTION_IN_PROGRESS");

        /// <summary>
        /// Constant SCANNING for IngestionState
        /// </summary>
        public static readonly IngestionState SCANNING = new IngestionState("SCANNING");

        /// <summary>
        /// Constant STARTING for IngestionState
        /// </summary>
        public static readonly IngestionState STARTING = new IngestionState("STARTING");

        /// <summary>
        /// Constant STOPPED for IngestionState
        /// </summary>
        public static readonly IngestionState STOPPED = new IngestionState("STOPPED");

        /// <summary>
        /// Constructs a custom IngestionState for a value not among the defined constants.
        /// </summary>
        public IngestionState(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static IngestionState FindValue(string value)
        {
            return FindValue<IngestionState>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator IngestionState(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type IngestionStreamStatus.
    /// </summary>
    public class IngestionStreamStatus : ConstantClass
    {
        /// <summary>
        /// Constant ACTIVE for IngestionStreamStatus
        /// </summary>
        public static readonly IngestionStreamStatus ACTIVE = new IngestionStreamStatus("ACTIVE");

        /// <summary>
        /// Constant CREATE_FAILED for IngestionStreamStatus
        /// </summary>
        public static readonly IngestionStreamStatus CREATE_FAILED = new IngestionStreamStatus("CREATE_FAILED");

        /// <summary>
        /// Constant CREATING for IngestionStreamStatus
        /// </summary>
        public static readonly IngestionStreamStatus CREATING = new IngestionStreamStatus("CREATING");

        /// <summary>
        /// Constant DELETED for IngestionStreamStatus
        /// </summary>
        public static readonly IngestionStreamStatus DELETED = new IngestionStreamStatus("DELETED");

        /// <summary>
        /// Constant DELETE_FAILED for IngestionStreamStatus
        /// </summary>
        public static readonly IngestionStreamStatus DELETE_FAILED = new IngestionStreamStatus("DELETE_FAILED");

        /// <summary>
        /// Constant DELETING for IngestionStreamStatus
        /// </summary>
        public static readonly IngestionStreamStatus DELETING = new IngestionStreamStatus("DELETING");

        /// <summary>
        /// Constructs a custom IngestionStreamStatus for a value not among the defined constants.
        /// </summary>
        public IngestionStreamStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static IngestionStreamStatus FindValue(string value)
        {
            return FindValue<IngestionStreamStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator IngestionStreamStatus(string value)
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
        /// Constant CUSTOMER for InitiatedBy
        /// </summary>
        public static readonly InitiatedBy CUSTOMER = new InitiatedBy("CUSTOMER");

        /// <summary>
        /// Constant SERVICE for InitiatedBy
        /// </summary>
        public static readonly InitiatedBy SERVICE = new InitiatedBy("SERVICE");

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
    /// Constants used for properties of type InsightEntityType.
    /// </summary>
    public class InsightEntityType : ConstantClass
    {
        /// <summary>
        /// Constant Account for InsightEntityType
        /// </summary>
        public static readonly InsightEntityType Account = new InsightEntityType("Account");

        /// <summary>
        /// Constant DomainName for InsightEntityType
        /// </summary>
        public static readonly InsightEntityType DomainName = new InsightEntityType("DomainName");

        /// <summary>
        /// Constructs a custom InsightEntityType for a value not among the defined constants.
        /// </summary>
        public InsightEntityType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static InsightEntityType FindValue(string value)
        {
            return FindValue<InsightEntityType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator InsightEntityType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type InsightFeedbackEntityType.
    /// </summary>
    public class InsightFeedbackEntityType : ConstantClass
    {
        /// <summary>
        /// Constant DomainName for InsightFeedbackEntityType
        /// </summary>
        public static readonly InsightFeedbackEntityType DomainName = new InsightFeedbackEntityType("DomainName");

        /// <summary>
        /// Constructs a custom InsightFeedbackEntityType for a value not among the defined constants.
        /// </summary>
        public InsightFeedbackEntityType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static InsightFeedbackEntityType FindValue(string value)
        {
            return FindValue<InsightFeedbackEntityType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator InsightFeedbackEntityType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type InsightFeedbackThumbs.
    /// </summary>
    public class InsightFeedbackThumbs : ConstantClass
    {
        /// <summary>
        /// Constant Down for InsightFeedbackThumbs
        /// </summary>
        public static readonly InsightFeedbackThumbs Down = new InsightFeedbackThumbs("Down");

        /// <summary>
        /// Constant Up for InsightFeedbackThumbs
        /// </summary>
        public static readonly InsightFeedbackThumbs Up = new InsightFeedbackThumbs("Up");

        /// <summary>
        /// Constructs a custom InsightFeedbackThumbs for a value not among the defined constants.
        /// </summary>
        public InsightFeedbackThumbs(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static InsightFeedbackThumbs FindValue(string value)
        {
            return FindValue<InsightFeedbackThumbs>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator InsightFeedbackThumbs(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type InsightFieldType.
    /// </summary>
    public class InsightFieldType : ConstantClass
    {
        /// <summary>
        /// Constant Metric for InsightFieldType
        /// </summary>
        public static readonly InsightFieldType Metric = new InsightFieldType("metric");

        /// <summary>
        /// Constant Text for InsightFieldType
        /// </summary>
        public static readonly InsightFieldType Text = new InsightFieldType("text");

        /// <summary>
        /// Constructs a custom InsightFieldType for a value not among the defined constants.
        /// </summary>
        public InsightFieldType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static InsightFieldType FindValue(string value)
        {
            return FindValue<InsightFieldType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator InsightFieldType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type InsightPriorityLevel.
    /// </summary>
    public class InsightPriorityLevel : ConstantClass
    {
        /// <summary>
        /// Constant CRITICAL for InsightPriorityLevel
        /// </summary>
        public static readonly InsightPriorityLevel CRITICAL = new InsightPriorityLevel("CRITICAL");

        /// <summary>
        /// Constant HIGH for InsightPriorityLevel
        /// </summary>
        public static readonly InsightPriorityLevel HIGH = new InsightPriorityLevel("HIGH");

        /// <summary>
        /// Constant LOW for InsightPriorityLevel
        /// </summary>
        public static readonly InsightPriorityLevel LOW = new InsightPriorityLevel("LOW");

        /// <summary>
        /// Constant MEDIUM for InsightPriorityLevel
        /// </summary>
        public static readonly InsightPriorityLevel MEDIUM = new InsightPriorityLevel("MEDIUM");

        /// <summary>
        /// Constructs a custom InsightPriorityLevel for a value not among the defined constants.
        /// </summary>
        public InsightPriorityLevel(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static InsightPriorityLevel FindValue(string value)
        {
            return FindValue<InsightPriorityLevel>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator InsightPriorityLevel(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type InsightResponseStatus.
    /// </summary>
    public class InsightResponseStatus : ConstantClass
    {
        /// <summary>
        /// Constant ERROR for InsightResponseStatus
        /// </summary>
        public static readonly InsightResponseStatus ERROR = new InsightResponseStatus("ERROR");

        /// <summary>
        /// Constant SUCCESS for InsightResponseStatus
        /// </summary>
        public static readonly InsightResponseStatus SUCCESS = new InsightResponseStatus("SUCCESS");

        /// <summary>
        /// Constructs a custom InsightResponseStatus for a value not among the defined constants.
        /// </summary>
        public InsightResponseStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static InsightResponseStatus FindValue(string value)
        {
            return FindValue<InsightResponseStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator InsightResponseStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type InsightSortOrder.
    /// </summary>
    public class InsightSortOrder : ConstantClass
    {
        /// <summary>
        /// Constant ASC for InsightSortOrder
        /// </summary>
        public static readonly InsightSortOrder ASC = new InsightSortOrder("ASC");

        /// <summary>
        /// Constant DESC for InsightSortOrder
        /// </summary>
        public static readonly InsightSortOrder DESC = new InsightSortOrder("DESC");

        /// <summary>
        /// Constructs a custom InsightSortOrder for a value not among the defined constants.
        /// </summary>
        public InsightSortOrder(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static InsightSortOrder FindValue(string value)
        {
            return FindValue<InsightSortOrder>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator InsightSortOrder(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type InsightStatus.
    /// </summary>
    public class InsightStatus : ConstantClass
    {
        /// <summary>
        /// Constant ACTIVE for InsightStatus
        /// </summary>
        public static readonly InsightStatus ACTIVE = new InsightStatus("ACTIVE");

        /// <summary>
        /// Constant DISMISSED for InsightStatus
        /// </summary>
        public static readonly InsightStatus DISMISSED = new InsightStatus("DISMISSED");

        /// <summary>
        /// Constant RESOLVED for InsightStatus
        /// </summary>
        public static readonly InsightStatus RESOLVED = new InsightStatus("RESOLVED");

        /// <summary>
        /// Constructs a custom InsightStatus for a value not among the defined constants.
        /// </summary>
        public InsightStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static InsightStatus FindValue(string value)
        {
            return FindValue<InsightStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator InsightStatus(string value)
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
        /// Constant EVENT for InsightType
        /// </summary>
        public static readonly InsightType EVENT = new InsightType("EVENT");

        /// <summary>
        /// Constant RECOMMENDATION for InsightType
        /// </summary>
        public static readonly InsightType RECOMMENDATION = new InsightType("RECOMMENDATION");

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
    /// Constants used for properties of type LogType.
    /// </summary>
    public class LogType : ConstantClass
    {
        /// <summary>
        /// Constant AUDIT_LOGS for LogType
        /// </summary>
        public static readonly LogType AUDIT_LOGS = new LogType("AUDIT_LOGS");

        /// <summary>
        /// Constant ES_APPLICATION_LOGS for LogType
        /// </summary>
        public static readonly LogType ES_APPLICATION_LOGS = new LogType("ES_APPLICATION_LOGS");

        /// <summary>
        /// Constant INDEX_SLOW_LOGS for LogType
        /// </summary>
        public static readonly LogType INDEX_SLOW_LOGS = new LogType("INDEX_SLOW_LOGS");

        /// <summary>
        /// Constant SEARCH_SLOW_LOGS for LogType
        /// </summary>
        public static readonly LogType SEARCH_SLOW_LOGS = new LogType("SEARCH_SLOW_LOGS");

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
    /// Constants used for properties of type MaintenanceStatus.
    /// </summary>
    public class MaintenanceStatus : ConstantClass
    {
        /// <summary>
        /// Constant COMPLETED for MaintenanceStatus
        /// </summary>
        public static readonly MaintenanceStatus COMPLETED = new MaintenanceStatus("COMPLETED");

        /// <summary>
        /// Constant FAILED for MaintenanceStatus
        /// </summary>
        public static readonly MaintenanceStatus FAILED = new MaintenanceStatus("FAILED");

        /// <summary>
        /// Constant IN_PROGRESS for MaintenanceStatus
        /// </summary>
        public static readonly MaintenanceStatus IN_PROGRESS = new MaintenanceStatus("IN_PROGRESS");

        /// <summary>
        /// Constant PENDING for MaintenanceStatus
        /// </summary>
        public static readonly MaintenanceStatus PENDING = new MaintenanceStatus("PENDING");

        /// <summary>
        /// Constant TIMED_OUT for MaintenanceStatus
        /// </summary>
        public static readonly MaintenanceStatus TIMED_OUT = new MaintenanceStatus("TIMED_OUT");

        /// <summary>
        /// Constructs a custom MaintenanceStatus for a value not among the defined constants.
        /// </summary>
        public MaintenanceStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static MaintenanceStatus FindValue(string value)
        {
            return FindValue<MaintenanceStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator MaintenanceStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type MaintenanceType.
    /// </summary>
    public class MaintenanceType : ConstantClass
    {
        /// <summary>
        /// Constant REBOOT_NODE for MaintenanceType
        /// </summary>
        public static readonly MaintenanceType REBOOT_NODE = new MaintenanceType("REBOOT_NODE");

        /// <summary>
        /// Constant RESTART_DASHBOARD for MaintenanceType
        /// </summary>
        public static readonly MaintenanceType RESTART_DASHBOARD = new MaintenanceType("RESTART_DASHBOARD");

        /// <summary>
        /// Constant RESTART_SEARCH_PROCESS for MaintenanceType
        /// </summary>
        public static readonly MaintenanceType RESTART_SEARCH_PROCESS = new MaintenanceType("RESTART_SEARCH_PROCESS");

        /// <summary>
        /// Constructs a custom MaintenanceType for a value not among the defined constants.
        /// </summary>
        public MaintenanceType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static MaintenanceType FindValue(string value)
        {
            return FindValue<MaintenanceType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator MaintenanceType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type MasterNodeStatus.
    /// </summary>
    public class MasterNodeStatus : ConstantClass
    {
        /// <summary>
        /// Constant Available for MasterNodeStatus
        /// </summary>
        public static readonly MasterNodeStatus Available = new MasterNodeStatus("Available");

        /// <summary>
        /// Constant UnAvailable for MasterNodeStatus
        /// </summary>
        public static readonly MasterNodeStatus UnAvailable = new MasterNodeStatus("UnAvailable");

        /// <summary>
        /// Constructs a custom MasterNodeStatus for a value not among the defined constants.
        /// </summary>
        public MasterNodeStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static MasterNodeStatus FindValue(string value)
        {
            return FindValue<MasterNodeStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator MasterNodeStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type NaturalLanguageQueryGenerationCurrentState.
    /// </summary>
    public class NaturalLanguageQueryGenerationCurrentState : ConstantClass
    {
        /// <summary>
        /// Constant DISABLE_COMPLETE for NaturalLanguageQueryGenerationCurrentState
        /// </summary>
        public static readonly NaturalLanguageQueryGenerationCurrentState DISABLE_COMPLETE = new NaturalLanguageQueryGenerationCurrentState("DISABLE_COMPLETE");

        /// <summary>
        /// Constant DISABLE_FAILED for NaturalLanguageQueryGenerationCurrentState
        /// </summary>
        public static readonly NaturalLanguageQueryGenerationCurrentState DISABLE_FAILED = new NaturalLanguageQueryGenerationCurrentState("DISABLE_FAILED");

        /// <summary>
        /// Constant DISABLE_IN_PROGRESS for NaturalLanguageQueryGenerationCurrentState
        /// </summary>
        public static readonly NaturalLanguageQueryGenerationCurrentState DISABLE_IN_PROGRESS = new NaturalLanguageQueryGenerationCurrentState("DISABLE_IN_PROGRESS");

        /// <summary>
        /// Constant ENABLE_COMPLETE for NaturalLanguageQueryGenerationCurrentState
        /// </summary>
        public static readonly NaturalLanguageQueryGenerationCurrentState ENABLE_COMPLETE = new NaturalLanguageQueryGenerationCurrentState("ENABLE_COMPLETE");

        /// <summary>
        /// Constant ENABLE_FAILED for NaturalLanguageQueryGenerationCurrentState
        /// </summary>
        public static readonly NaturalLanguageQueryGenerationCurrentState ENABLE_FAILED = new NaturalLanguageQueryGenerationCurrentState("ENABLE_FAILED");

        /// <summary>
        /// Constant ENABLE_IN_PROGRESS for NaturalLanguageQueryGenerationCurrentState
        /// </summary>
        public static readonly NaturalLanguageQueryGenerationCurrentState ENABLE_IN_PROGRESS = new NaturalLanguageQueryGenerationCurrentState("ENABLE_IN_PROGRESS");

        /// <summary>
        /// Constant NOT_ENABLED for NaturalLanguageQueryGenerationCurrentState
        /// </summary>
        public static readonly NaturalLanguageQueryGenerationCurrentState NOT_ENABLED = new NaturalLanguageQueryGenerationCurrentState("NOT_ENABLED");

        /// <summary>
        /// Constructs a custom NaturalLanguageQueryGenerationCurrentState for a value not among the defined constants.
        /// </summary>
        public NaturalLanguageQueryGenerationCurrentState(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static NaturalLanguageQueryGenerationCurrentState FindValue(string value)
        {
            return FindValue<NaturalLanguageQueryGenerationCurrentState>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator NaturalLanguageQueryGenerationCurrentState(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type NaturalLanguageQueryGenerationDesiredState.
    /// </summary>
    public class NaturalLanguageQueryGenerationDesiredState : ConstantClass
    {
        /// <summary>
        /// Constant DISABLED for NaturalLanguageQueryGenerationDesiredState
        /// </summary>
        public static readonly NaturalLanguageQueryGenerationDesiredState DISABLED = new NaturalLanguageQueryGenerationDesiredState("DISABLED");

        /// <summary>
        /// Constant ENABLED for NaturalLanguageQueryGenerationDesiredState
        /// </summary>
        public static readonly NaturalLanguageQueryGenerationDesiredState ENABLED = new NaturalLanguageQueryGenerationDesiredState("ENABLED");

        /// <summary>
        /// Constructs a custom NaturalLanguageQueryGenerationDesiredState for a value not among the defined constants.
        /// </summary>
        public NaturalLanguageQueryGenerationDesiredState(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static NaturalLanguageQueryGenerationDesiredState FindValue(string value)
        {
            return FindValue<NaturalLanguageQueryGenerationDesiredState>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator NaturalLanguageQueryGenerationDesiredState(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type NodeOptionsNodeType.
    /// </summary>
    public class NodeOptionsNodeType : ConstantClass
    {
        /// <summary>
        /// Constant Coordinator for NodeOptionsNodeType
        /// </summary>
        public static readonly NodeOptionsNodeType Coordinator = new NodeOptionsNodeType("coordinator");

        /// <summary>
        /// Constructs a custom NodeOptionsNodeType for a value not among the defined constants.
        /// </summary>
        public NodeOptionsNodeType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static NodeOptionsNodeType FindValue(string value)
        {
            return FindValue<NodeOptionsNodeType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator NodeOptionsNodeType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type NodeStatus.
    /// </summary>
    public class NodeStatus : ConstantClass
    {
        /// <summary>
        /// Constant Active for NodeStatus
        /// </summary>
        public static readonly NodeStatus Active = new NodeStatus("Active");

        /// <summary>
        /// Constant NotAvailable for NodeStatus
        /// </summary>
        public static readonly NodeStatus NotAvailable = new NodeStatus("NotAvailable");

        /// <summary>
        /// Constant StandBy for NodeStatus
        /// </summary>
        public static readonly NodeStatus StandBy = new NodeStatus("StandBy");

        /// <summary>
        /// Constructs a custom NodeStatus for a value not among the defined constants.
        /// </summary>
        public NodeStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static NodeStatus FindValue(string value)
        {
            return FindValue<NodeStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator NodeStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type NodeType.
    /// </summary>
    public class NodeType : ConstantClass
    {
        /// <summary>
        /// Constant Data for NodeType
        /// </summary>
        public static readonly NodeType Data = new NodeType("Data");

        /// <summary>
        /// Constant Master for NodeType
        /// </summary>
        public static readonly NodeType Master = new NodeType("Master");

        /// <summary>
        /// Constant Ultrawarm for NodeType
        /// </summary>
        public static readonly NodeType Ultrawarm = new NodeType("Ultrawarm");

        /// <summary>
        /// Constant Warm for NodeType
        /// </summary>
        public static readonly NodeType Warm = new NodeType("Warm");

        /// <summary>
        /// Constructs a custom NodeType for a value not among the defined constants.
        /// </summary>
        public NodeType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static NodeType FindValue(string value)
        {
            return FindValue<NodeType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator NodeType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type OpenSearchPartitionInstanceType.
    /// </summary>
    public class OpenSearchPartitionInstanceType : ConstantClass
    {
        /// <summary>
        /// Constant C42xlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType C42xlargeSearch = new OpenSearchPartitionInstanceType("c4.2xlarge.search");

        /// <summary>
        /// Constant C44xlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType C44xlargeSearch = new OpenSearchPartitionInstanceType("c4.4xlarge.search");

        /// <summary>
        /// Constant C48xlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType C48xlargeSearch = new OpenSearchPartitionInstanceType("c4.8xlarge.search");

        /// <summary>
        /// Constant C4LargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType C4LargeSearch = new OpenSearchPartitionInstanceType("c4.large.search");

        /// <summary>
        /// Constant C4XlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType C4XlargeSearch = new OpenSearchPartitionInstanceType("c4.xlarge.search");

        /// <summary>
        /// Constant C518xlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType C518xlargeSearch = new OpenSearchPartitionInstanceType("c5.18xlarge.search");

        /// <summary>
        /// Constant C52xlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType C52xlargeSearch = new OpenSearchPartitionInstanceType("c5.2xlarge.search");

        /// <summary>
        /// Constant C54xlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType C54xlargeSearch = new OpenSearchPartitionInstanceType("c5.4xlarge.search");

        /// <summary>
        /// Constant C59xlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType C59xlargeSearch = new OpenSearchPartitionInstanceType("c5.9xlarge.search");

        /// <summary>
        /// Constant C5LargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType C5LargeSearch = new OpenSearchPartitionInstanceType("c5.large.search");

        /// <summary>
        /// Constant C5XlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType C5XlargeSearch = new OpenSearchPartitionInstanceType("c5.xlarge.search");

        /// <summary>
        /// Constant C6g12xlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType C6g12xlargeSearch = new OpenSearchPartitionInstanceType("c6g.12xlarge.search");

        /// <summary>
        /// Constant C6g2xlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType C6g2xlargeSearch = new OpenSearchPartitionInstanceType("c6g.2xlarge.search");

        /// <summary>
        /// Constant C6g4xlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType C6g4xlargeSearch = new OpenSearchPartitionInstanceType("c6g.4xlarge.search");

        /// <summary>
        /// Constant C6g8xlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType C6g8xlargeSearch = new OpenSearchPartitionInstanceType("c6g.8xlarge.search");

        /// <summary>
        /// Constant C6gLargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType C6gLargeSearch = new OpenSearchPartitionInstanceType("c6g.large.search");

        /// <summary>
        /// Constant C6gXlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType C6gXlargeSearch = new OpenSearchPartitionInstanceType("c6g.xlarge.search");

        /// <summary>
        /// Constant D22xlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType D22xlargeSearch = new OpenSearchPartitionInstanceType("d2.2xlarge.search");

        /// <summary>
        /// Constant D24xlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType D24xlargeSearch = new OpenSearchPartitionInstanceType("d2.4xlarge.search");

        /// <summary>
        /// Constant D28xlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType D28xlargeSearch = new OpenSearchPartitionInstanceType("d2.8xlarge.search");

        /// <summary>
        /// Constant D2XlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType D2XlargeSearch = new OpenSearchPartitionInstanceType("d2.xlarge.search");

        /// <summary>
        /// Constant I22xlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType I22xlargeSearch = new OpenSearchPartitionInstanceType("i2.2xlarge.search");

        /// <summary>
        /// Constant I2XlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType I2XlargeSearch = new OpenSearchPartitionInstanceType("i2.xlarge.search");

        /// <summary>
        /// Constant I316xlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType I316xlargeSearch = new OpenSearchPartitionInstanceType("i3.16xlarge.search");

        /// <summary>
        /// Constant I32xlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType I32xlargeSearch = new OpenSearchPartitionInstanceType("i3.2xlarge.search");

        /// <summary>
        /// Constant I34xlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType I34xlargeSearch = new OpenSearchPartitionInstanceType("i3.4xlarge.search");

        /// <summary>
        /// Constant I38xlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType I38xlargeSearch = new OpenSearchPartitionInstanceType("i3.8xlarge.search");

        /// <summary>
        /// Constant I3LargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType I3LargeSearch = new OpenSearchPartitionInstanceType("i3.large.search");

        /// <summary>
        /// Constant I3XlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType I3XlargeSearch = new OpenSearchPartitionInstanceType("i3.xlarge.search");

        /// <summary>
        /// Constant M32xlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType M32xlargeSearch = new OpenSearchPartitionInstanceType("m3.2xlarge.search");

        /// <summary>
        /// Constant M3LargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType M3LargeSearch = new OpenSearchPartitionInstanceType("m3.large.search");

        /// <summary>
        /// Constant M3MediumSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType M3MediumSearch = new OpenSearchPartitionInstanceType("m3.medium.search");

        /// <summary>
        /// Constant M3XlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType M3XlargeSearch = new OpenSearchPartitionInstanceType("m3.xlarge.search");

        /// <summary>
        /// Constant M410xlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType M410xlargeSearch = new OpenSearchPartitionInstanceType("m4.10xlarge.search");

        /// <summary>
        /// Constant M42xlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType M42xlargeSearch = new OpenSearchPartitionInstanceType("m4.2xlarge.search");

        /// <summary>
        /// Constant M44xlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType M44xlargeSearch = new OpenSearchPartitionInstanceType("m4.4xlarge.search");

        /// <summary>
        /// Constant M4LargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType M4LargeSearch = new OpenSearchPartitionInstanceType("m4.large.search");

        /// <summary>
        /// Constant M4XlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType M4XlargeSearch = new OpenSearchPartitionInstanceType("m4.xlarge.search");

        /// <summary>
        /// Constant M512xlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType M512xlargeSearch = new OpenSearchPartitionInstanceType("m5.12xlarge.search");

        /// <summary>
        /// Constant M524xlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType M524xlargeSearch = new OpenSearchPartitionInstanceType("m5.24xlarge.search");

        /// <summary>
        /// Constant M52xlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType M52xlargeSearch = new OpenSearchPartitionInstanceType("m5.2xlarge.search");

        /// <summary>
        /// Constant M54xlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType M54xlargeSearch = new OpenSearchPartitionInstanceType("m5.4xlarge.search");

        /// <summary>
        /// Constant M5LargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType M5LargeSearch = new OpenSearchPartitionInstanceType("m5.large.search");

        /// <summary>
        /// Constant M5XlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType M5XlargeSearch = new OpenSearchPartitionInstanceType("m5.xlarge.search");

        /// <summary>
        /// Constant M6g12xlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType M6g12xlargeSearch = new OpenSearchPartitionInstanceType("m6g.12xlarge.search");

        /// <summary>
        /// Constant M6g2xlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType M6g2xlargeSearch = new OpenSearchPartitionInstanceType("m6g.2xlarge.search");

        /// <summary>
        /// Constant M6g4xlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType M6g4xlargeSearch = new OpenSearchPartitionInstanceType("m6g.4xlarge.search");

        /// <summary>
        /// Constant M6g8xlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType M6g8xlargeSearch = new OpenSearchPartitionInstanceType("m6g.8xlarge.search");

        /// <summary>
        /// Constant M6gLargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType M6gLargeSearch = new OpenSearchPartitionInstanceType("m6g.large.search");

        /// <summary>
        /// Constant M6gXlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType M6gXlargeSearch = new OpenSearchPartitionInstanceType("m6g.xlarge.search");

        /// <summary>
        /// Constant Or112xlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType Or112xlargeSearch = new OpenSearchPartitionInstanceType("or1.12xlarge.search");

        /// <summary>
        /// Constant Or116xlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType Or116xlargeSearch = new OpenSearchPartitionInstanceType("or1.16xlarge.search");

        /// <summary>
        /// Constant Or12xlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType Or12xlargeSearch = new OpenSearchPartitionInstanceType("or1.2xlarge.search");

        /// <summary>
        /// Constant Or14xlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType Or14xlargeSearch = new OpenSearchPartitionInstanceType("or1.4xlarge.search");

        /// <summary>
        /// Constant Or18xlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType Or18xlargeSearch = new OpenSearchPartitionInstanceType("or1.8xlarge.search");

        /// <summary>
        /// Constant Or1LargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType Or1LargeSearch = new OpenSearchPartitionInstanceType("or1.large.search");

        /// <summary>
        /// Constant Or1MediumSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType Or1MediumSearch = new OpenSearchPartitionInstanceType("or1.medium.search");

        /// <summary>
        /// Constant Or1XlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType Or1XlargeSearch = new OpenSearchPartitionInstanceType("or1.xlarge.search");

        /// <summary>
        /// Constant R32xlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType R32xlargeSearch = new OpenSearchPartitionInstanceType("r3.2xlarge.search");

        /// <summary>
        /// Constant R34xlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType R34xlargeSearch = new OpenSearchPartitionInstanceType("r3.4xlarge.search");

        /// <summary>
        /// Constant R38xlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType R38xlargeSearch = new OpenSearchPartitionInstanceType("r3.8xlarge.search");

        /// <summary>
        /// Constant R3LargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType R3LargeSearch = new OpenSearchPartitionInstanceType("r3.large.search");

        /// <summary>
        /// Constant R3XlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType R3XlargeSearch = new OpenSearchPartitionInstanceType("r3.xlarge.search");

        /// <summary>
        /// Constant R416xlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType R416xlargeSearch = new OpenSearchPartitionInstanceType("r4.16xlarge.search");

        /// <summary>
        /// Constant R42xlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType R42xlargeSearch = new OpenSearchPartitionInstanceType("r4.2xlarge.search");

        /// <summary>
        /// Constant R44xlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType R44xlargeSearch = new OpenSearchPartitionInstanceType("r4.4xlarge.search");

        /// <summary>
        /// Constant R48xlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType R48xlargeSearch = new OpenSearchPartitionInstanceType("r4.8xlarge.search");

        /// <summary>
        /// Constant R4LargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType R4LargeSearch = new OpenSearchPartitionInstanceType("r4.large.search");

        /// <summary>
        /// Constant R4XlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType R4XlargeSearch = new OpenSearchPartitionInstanceType("r4.xlarge.search");

        /// <summary>
        /// Constant R512xlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType R512xlargeSearch = new OpenSearchPartitionInstanceType("r5.12xlarge.search");

        /// <summary>
        /// Constant R524xlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType R524xlargeSearch = new OpenSearchPartitionInstanceType("r5.24xlarge.search");

        /// <summary>
        /// Constant R52xlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType R52xlargeSearch = new OpenSearchPartitionInstanceType("r5.2xlarge.search");

        /// <summary>
        /// Constant R54xlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType R54xlargeSearch = new OpenSearchPartitionInstanceType("r5.4xlarge.search");

        /// <summary>
        /// Constant R5LargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType R5LargeSearch = new OpenSearchPartitionInstanceType("r5.large.search");

        /// <summary>
        /// Constant R5XlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType R5XlargeSearch = new OpenSearchPartitionInstanceType("r5.xlarge.search");

        /// <summary>
        /// Constant R6g12xlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType R6g12xlargeSearch = new OpenSearchPartitionInstanceType("r6g.12xlarge.search");

        /// <summary>
        /// Constant R6g2xlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType R6g2xlargeSearch = new OpenSearchPartitionInstanceType("r6g.2xlarge.search");

        /// <summary>
        /// Constant R6g4xlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType R6g4xlargeSearch = new OpenSearchPartitionInstanceType("r6g.4xlarge.search");

        /// <summary>
        /// Constant R6g8xlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType R6g8xlargeSearch = new OpenSearchPartitionInstanceType("r6g.8xlarge.search");

        /// <summary>
        /// Constant R6gLargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType R6gLargeSearch = new OpenSearchPartitionInstanceType("r6g.large.search");

        /// <summary>
        /// Constant R6gXlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType R6gXlargeSearch = new OpenSearchPartitionInstanceType("r6g.xlarge.search");

        /// <summary>
        /// Constant R6gd12xlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType R6gd12xlargeSearch = new OpenSearchPartitionInstanceType("r6gd.12xlarge.search");

        /// <summary>
        /// Constant R6gd16xlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType R6gd16xlargeSearch = new OpenSearchPartitionInstanceType("r6gd.16xlarge.search");

        /// <summary>
        /// Constant R6gd2xlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType R6gd2xlargeSearch = new OpenSearchPartitionInstanceType("r6gd.2xlarge.search");

        /// <summary>
        /// Constant R6gd4xlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType R6gd4xlargeSearch = new OpenSearchPartitionInstanceType("r6gd.4xlarge.search");

        /// <summary>
        /// Constant R6gd8xlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType R6gd8xlargeSearch = new OpenSearchPartitionInstanceType("r6gd.8xlarge.search");

        /// <summary>
        /// Constant R6gdLargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType R6gdLargeSearch = new OpenSearchPartitionInstanceType("r6gd.large.search");

        /// <summary>
        /// Constant R6gdXlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType R6gdXlargeSearch = new OpenSearchPartitionInstanceType("r6gd.xlarge.search");

        /// <summary>
        /// Constant T2MediumSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType T2MediumSearch = new OpenSearchPartitionInstanceType("t2.medium.search");

        /// <summary>
        /// Constant T2MicroSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType T2MicroSearch = new OpenSearchPartitionInstanceType("t2.micro.search");

        /// <summary>
        /// Constant T2SmallSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType T2SmallSearch = new OpenSearchPartitionInstanceType("t2.small.search");

        /// <summary>
        /// Constant T32xlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType T32xlargeSearch = new OpenSearchPartitionInstanceType("t3.2xlarge.search");

        /// <summary>
        /// Constant T3LargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType T3LargeSearch = new OpenSearchPartitionInstanceType("t3.large.search");

        /// <summary>
        /// Constant T3MediumSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType T3MediumSearch = new OpenSearchPartitionInstanceType("t3.medium.search");

        /// <summary>
        /// Constant T3MicroSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType T3MicroSearch = new OpenSearchPartitionInstanceType("t3.micro.search");

        /// <summary>
        /// Constant T3NanoSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType T3NanoSearch = new OpenSearchPartitionInstanceType("t3.nano.search");

        /// <summary>
        /// Constant T3SmallSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType T3SmallSearch = new OpenSearchPartitionInstanceType("t3.small.search");

        /// <summary>
        /// Constant T3XlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType T3XlargeSearch = new OpenSearchPartitionInstanceType("t3.xlarge.search");

        /// <summary>
        /// Constant T4gMediumSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType T4gMediumSearch = new OpenSearchPartitionInstanceType("t4g.medium.search");

        /// <summary>
        /// Constant T4gSmallSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType T4gSmallSearch = new OpenSearchPartitionInstanceType("t4g.small.search");

        /// <summary>
        /// Constant Ultrawarm1LargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType Ultrawarm1LargeSearch = new OpenSearchPartitionInstanceType("ultrawarm1.large.search");

        /// <summary>
        /// Constant Ultrawarm1MediumSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType Ultrawarm1MediumSearch = new OpenSearchPartitionInstanceType("ultrawarm1.medium.search");

        /// <summary>
        /// Constant Ultrawarm1XlargeSearch for OpenSearchPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchPartitionInstanceType Ultrawarm1XlargeSearch = new OpenSearchPartitionInstanceType("ultrawarm1.xlarge.search");

        /// <summary>
        /// Constructs a custom OpenSearchPartitionInstanceType for a value not among the defined constants.
        /// </summary>
        public OpenSearchPartitionInstanceType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static OpenSearchPartitionInstanceType FindValue(string value)
        {
            return FindValue<OpenSearchPartitionInstanceType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator OpenSearchPartitionInstanceType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type OpenSearchWarmPartitionInstanceType.
    /// </summary>
    public class OpenSearchWarmPartitionInstanceType : ConstantClass
    {
        /// <summary>
        /// Constant Ultrawarm1LargeSearch for OpenSearchWarmPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchWarmPartitionInstanceType Ultrawarm1LargeSearch = new OpenSearchWarmPartitionInstanceType("ultrawarm1.large.search");

        /// <summary>
        /// Constant Ultrawarm1MediumSearch for OpenSearchWarmPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchWarmPartitionInstanceType Ultrawarm1MediumSearch = new OpenSearchWarmPartitionInstanceType("ultrawarm1.medium.search");

        /// <summary>
        /// Constant Ultrawarm1XlargeSearch for OpenSearchWarmPartitionInstanceType
        /// </summary>
        public static readonly OpenSearchWarmPartitionInstanceType Ultrawarm1XlargeSearch = new OpenSearchWarmPartitionInstanceType("ultrawarm1.xlarge.search");

        /// <summary>
        /// Constructs a custom OpenSearchWarmPartitionInstanceType for a value not among the defined constants.
        /// </summary>
        public OpenSearchWarmPartitionInstanceType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static OpenSearchWarmPartitionInstanceType FindValue(string value)
        {
            return FindValue<OpenSearchWarmPartitionInstanceType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator OpenSearchWarmPartitionInstanceType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type OptionState.
    /// </summary>
    public class OptionState : ConstantClass
    {
        /// <summary>
        /// Constant Active for OptionState
        /// </summary>
        public static readonly OptionState Active = new OptionState("Active");

        /// <summary>
        /// Constant Processing for OptionState
        /// </summary>
        public static readonly OptionState Processing = new OptionState("Processing");

        /// <summary>
        /// Constant RequiresIndexDocuments for OptionState
        /// </summary>
        public static readonly OptionState RequiresIndexDocuments = new OptionState("RequiresIndexDocuments");

        /// <summary>
        /// Constructs a custom OptionState for a value not among the defined constants.
        /// </summary>
        public OptionState(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static OptionState FindValue(string value)
        {
            return FindValue<OptionState>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator OptionState(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type OutboundConnectionStatusCode.
    /// </summary>
    public class OutboundConnectionStatusCode : ConstantClass
    {
        /// <summary>
        /// Constant ACTIVE for OutboundConnectionStatusCode
        /// </summary>
        public static readonly OutboundConnectionStatusCode ACTIVE = new OutboundConnectionStatusCode("ACTIVE");

        /// <summary>
        /// Constant APPROVED for OutboundConnectionStatusCode
        /// </summary>
        public static readonly OutboundConnectionStatusCode APPROVED = new OutboundConnectionStatusCode("APPROVED");

        /// <summary>
        /// Constant DELETED for OutboundConnectionStatusCode
        /// </summary>
        public static readonly OutboundConnectionStatusCode DELETED = new OutboundConnectionStatusCode("DELETED");

        /// <summary>
        /// Constant DELETING for OutboundConnectionStatusCode
        /// </summary>
        public static readonly OutboundConnectionStatusCode DELETING = new OutboundConnectionStatusCode("DELETING");

        /// <summary>
        /// Constant PENDING_ACCEPTANCE for OutboundConnectionStatusCode
        /// </summary>
        public static readonly OutboundConnectionStatusCode PENDING_ACCEPTANCE = new OutboundConnectionStatusCode("PENDING_ACCEPTANCE");

        /// <summary>
        /// Constant PROVISIONING for OutboundConnectionStatusCode
        /// </summary>
        public static readonly OutboundConnectionStatusCode PROVISIONING = new OutboundConnectionStatusCode("PROVISIONING");

        /// <summary>
        /// Constant REJECTED for OutboundConnectionStatusCode
        /// </summary>
        public static readonly OutboundConnectionStatusCode REJECTED = new OutboundConnectionStatusCode("REJECTED");

        /// <summary>
        /// Constant REJECTING for OutboundConnectionStatusCode
        /// </summary>
        public static readonly OutboundConnectionStatusCode REJECTING = new OutboundConnectionStatusCode("REJECTING");

        /// <summary>
        /// Constant VALIDATING for OutboundConnectionStatusCode
        /// </summary>
        public static readonly OutboundConnectionStatusCode VALIDATING = new OutboundConnectionStatusCode("VALIDATING");

        /// <summary>
        /// Constant VALIDATION_FAILED for OutboundConnectionStatusCode
        /// </summary>
        public static readonly OutboundConnectionStatusCode VALIDATION_FAILED = new OutboundConnectionStatusCode("VALIDATION_FAILED");

        /// <summary>
        /// Constructs a custom OutboundConnectionStatusCode for a value not among the defined constants.
        /// </summary>
        public OutboundConnectionStatusCode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static OutboundConnectionStatusCode FindValue(string value)
        {
            return FindValue<OutboundConnectionStatusCode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator OutboundConnectionStatusCode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type OverallChangeStatus.
    /// </summary>
    public class OverallChangeStatus : ConstantClass
    {
        /// <summary>
        /// Constant COMPLETED for OverallChangeStatus
        /// </summary>
        public static readonly OverallChangeStatus COMPLETED = new OverallChangeStatus("COMPLETED");

        /// <summary>
        /// Constant FAILED for OverallChangeStatus
        /// </summary>
        public static readonly OverallChangeStatus FAILED = new OverallChangeStatus("FAILED");

        /// <summary>
        /// Constant PENDING for OverallChangeStatus
        /// </summary>
        public static readonly OverallChangeStatus PENDING = new OverallChangeStatus("PENDING");

        /// <summary>
        /// Constant PROCESSING for OverallChangeStatus
        /// </summary>
        public static readonly OverallChangeStatus PROCESSING = new OverallChangeStatus("PROCESSING");

        /// <summary>
        /// Constructs a custom OverallChangeStatus for a value not among the defined constants.
        /// </summary>
        public OverallChangeStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static OverallChangeStatus FindValue(string value)
        {
            return FindValue<OverallChangeStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator OverallChangeStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PackageScopeOperationEnum.
    /// </summary>
    public class PackageScopeOperationEnum : ConstantClass
    {
        /// <summary>
        /// Constant ADD for PackageScopeOperationEnum
        /// </summary>
        public static readonly PackageScopeOperationEnum ADD = new PackageScopeOperationEnum("ADD");

        /// <summary>
        /// Constant OVERRIDE for PackageScopeOperationEnum
        /// </summary>
        public static readonly PackageScopeOperationEnum OVERRIDE = new PackageScopeOperationEnum("OVERRIDE");

        /// <summary>
        /// Constant REMOVE for PackageScopeOperationEnum
        /// </summary>
        public static readonly PackageScopeOperationEnum REMOVE = new PackageScopeOperationEnum("REMOVE");

        /// <summary>
        /// Constructs a custom PackageScopeOperationEnum for a value not among the defined constants.
        /// </summary>
        public PackageScopeOperationEnum(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PackageScopeOperationEnum FindValue(string value)
        {
            return FindValue<PackageScopeOperationEnum>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PackageScopeOperationEnum(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PackageStatus.
    /// </summary>
    public class PackageStatus : ConstantClass
    {
        /// <summary>
        /// Constant AVAILABLE for PackageStatus
        /// </summary>
        public static readonly PackageStatus AVAILABLE = new PackageStatus("AVAILABLE");

        /// <summary>
        /// Constant COPYING for PackageStatus
        /// </summary>
        public static readonly PackageStatus COPYING = new PackageStatus("COPYING");

        /// <summary>
        /// Constant COPY_FAILED for PackageStatus
        /// </summary>
        public static readonly PackageStatus COPY_FAILED = new PackageStatus("COPY_FAILED");

        /// <summary>
        /// Constant DELETED for PackageStatus
        /// </summary>
        public static readonly PackageStatus DELETED = new PackageStatus("DELETED");

        /// <summary>
        /// Constant DELETE_FAILED for PackageStatus
        /// </summary>
        public static readonly PackageStatus DELETE_FAILED = new PackageStatus("DELETE_FAILED");

        /// <summary>
        /// Constant DELETING for PackageStatus
        /// </summary>
        public static readonly PackageStatus DELETING = new PackageStatus("DELETING");

        /// <summary>
        /// Constant VALIDATING for PackageStatus
        /// </summary>
        public static readonly PackageStatus VALIDATING = new PackageStatus("VALIDATING");

        /// <summary>
        /// Constant VALIDATION_FAILED for PackageStatus
        /// </summary>
        public static readonly PackageStatus VALIDATION_FAILED = new PackageStatus("VALIDATION_FAILED");

        /// <summary>
        /// Constructs a custom PackageStatus for a value not among the defined constants.
        /// </summary>
        public PackageStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PackageStatus FindValue(string value)
        {
            return FindValue<PackageStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PackageStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PackageType.
    /// </summary>
    public class PackageType : ConstantClass
    {
        /// <summary>
        /// Constant PACKAGECONFIG for PackageType
        /// </summary>
        public static readonly PackageType PACKAGECONFIG = new PackageType("PACKAGE-CONFIG");

        /// <summary>
        /// Constant PACKAGELICENSE for PackageType
        /// </summary>
        public static readonly PackageType PACKAGELICENSE = new PackageType("PACKAGE-LICENSE");

        /// <summary>
        /// Constant TXTDICTIONARY for PackageType
        /// </summary>
        public static readonly PackageType TXTDICTIONARY = new PackageType("TXT-DICTIONARY");

        /// <summary>
        /// Constant ZIPPLUGIN for PackageType
        /// </summary>
        public static readonly PackageType ZIPPLUGIN = new PackageType("ZIP-PLUGIN");

        /// <summary>
        /// Constructs a custom PackageType for a value not among the defined constants.
        /// </summary>
        public PackageType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PackageType FindValue(string value)
        {
            return FindValue<PackageType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PackageType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PauseState.
    /// </summary>
    public class PauseState : ConstantClass
    {
        /// <summary>
        /// Constant Active for PauseState
        /// </summary>
        public static readonly PauseState Active = new PauseState("Active");

        /// <summary>
        /// Constant Completed for PauseState
        /// </summary>
        public static readonly PauseState Completed = new PauseState("Completed");

        /// <summary>
        /// Constant Disabled for PauseState
        /// </summary>
        public static readonly PauseState Disabled = new PauseState("Disabled");

        /// <summary>
        /// Constant Scheduled for PauseState
        /// </summary>
        public static readonly PauseState Scheduled = new PauseState("Scheduled");

        /// <summary>
        /// Constructs a custom PauseState for a value not among the defined constants.
        /// </summary>
        public PauseState(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PauseState FindValue(string value)
        {
            return FindValue<PauseState>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PauseState(string value)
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
        /// Constant AWS_ACCOUNT for PrincipalType
        /// </summary>
        public static readonly PrincipalType AWS_ACCOUNT = new PrincipalType("AWS_ACCOUNT");

        /// <summary>
        /// Constant AWS_SERVICE for PrincipalType
        /// </summary>
        public static readonly PrincipalType AWS_SERVICE = new PrincipalType("AWS_SERVICE");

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
    /// Constants used for properties of type PropertyValueType.
    /// </summary>
    public class PropertyValueType : ConstantClass
    {
        /// <summary>
        /// Constant PLAIN_TEXT for PropertyValueType
        /// </summary>
        public static readonly PropertyValueType PLAIN_TEXT = new PropertyValueType("PLAIN_TEXT");

        /// <summary>
        /// Constant STRINGIFIED_JSON for PropertyValueType
        /// </summary>
        public static readonly PropertyValueType STRINGIFIED_JSON = new PropertyValueType("STRINGIFIED_JSON");

        /// <summary>
        /// Constructs a custom PropertyValueType for a value not among the defined constants.
        /// </summary>
        public PropertyValueType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PropertyValueType FindValue(string value)
        {
            return FindValue<PropertyValueType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PropertyValueType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ReplicationRole.
    /// </summary>
    public class ReplicationRole : ConstantClass
    {
        /// <summary>
        /// Constant PRIMARY for ReplicationRole
        /// </summary>
        public static readonly ReplicationRole PRIMARY = new ReplicationRole("PRIMARY");

        /// <summary>
        /// Constant SECONDARY for ReplicationRole
        /// </summary>
        public static readonly ReplicationRole SECONDARY = new ReplicationRole("SECONDARY");

        /// <summary>
        /// Constructs a custom ReplicationRole for a value not among the defined constants.
        /// </summary>
        public ReplicationRole(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ReplicationRole FindValue(string value)
        {
            return FindValue<ReplicationRole>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ReplicationRole(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ReplicationStatus.
    /// </summary>
    public class ReplicationStatus : ConstantClass
    {
        /// <summary>
        /// Constant ACTIVE for ReplicationStatus
        /// </summary>
        public static readonly ReplicationStatus ACTIVE = new ReplicationStatus("ACTIVE");

        /// <summary>
        /// Constant DETACHED for ReplicationStatus
        /// </summary>
        public static readonly ReplicationStatus DETACHED = new ReplicationStatus("DETACHED");

        /// <summary>
        /// Constant EJECTED for ReplicationStatus
        /// </summary>
        public static readonly ReplicationStatus EJECTED = new ReplicationStatus("EJECTED");

        /// <summary>
        /// Constant FAILED for ReplicationStatus
        /// </summary>
        public static readonly ReplicationStatus FAILED = new ReplicationStatus("FAILED");

        /// <summary>
        /// Constant FAILING_OVER for ReplicationStatus
        /// </summary>
        public static readonly ReplicationStatus FAILING_OVER = new ReplicationStatus("FAILING_OVER");

        /// <summary>
        /// Constant PENDING_REMOVAL for ReplicationStatus
        /// </summary>
        public static readonly ReplicationStatus PENDING_REMOVAL = new ReplicationStatus("PENDING_REMOVAL");

        /// <summary>
        /// Constant PENDING_SETUP for ReplicationStatus
        /// </summary>
        public static readonly ReplicationStatus PENDING_SETUP = new ReplicationStatus("PENDING_SETUP");

        /// <summary>
        /// Constant SWITCHING_OVER for ReplicationStatus
        /// </summary>
        public static readonly ReplicationStatus SWITCHING_OVER = new ReplicationStatus("SWITCHING_OVER");

        /// <summary>
        /// Constructs a custom ReplicationStatus for a value not among the defined constants.
        /// </summary>
        public ReplicationStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ReplicationStatus FindValue(string value)
        {
            return FindValue<ReplicationStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ReplicationStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type RequirementLevel.
    /// </summary>
    public class RequirementLevel : ConstantClass
    {
        /// <summary>
        /// Constant NONE for RequirementLevel
        /// </summary>
        public static readonly RequirementLevel NONE = new RequirementLevel("NONE");

        /// <summary>
        /// Constant OPTIONAL for RequirementLevel
        /// </summary>
        public static readonly RequirementLevel OPTIONAL = new RequirementLevel("OPTIONAL");

        /// <summary>
        /// Constant REQUIRED for RequirementLevel
        /// </summary>
        public static readonly RequirementLevel REQUIRED = new RequirementLevel("REQUIRED");

        /// <summary>
        /// Constructs a custom RequirementLevel for a value not among the defined constants.
        /// </summary>
        public RequirementLevel(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RequirementLevel FindValue(string value)
        {
            return FindValue<RequirementLevel>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RequirementLevel(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ReservedInstancePaymentOption.
    /// </summary>
    public class ReservedInstancePaymentOption : ConstantClass
    {
        /// <summary>
        /// Constant ALL_UPFRONT for ReservedInstancePaymentOption
        /// </summary>
        public static readonly ReservedInstancePaymentOption ALL_UPFRONT = new ReservedInstancePaymentOption("ALL_UPFRONT");

        /// <summary>
        /// Constant NO_UPFRONT for ReservedInstancePaymentOption
        /// </summary>
        public static readonly ReservedInstancePaymentOption NO_UPFRONT = new ReservedInstancePaymentOption("NO_UPFRONT");

        /// <summary>
        /// Constant PARTIAL_UPFRONT for ReservedInstancePaymentOption
        /// </summary>
        public static readonly ReservedInstancePaymentOption PARTIAL_UPFRONT = new ReservedInstancePaymentOption("PARTIAL_UPFRONT");

        /// <summary>
        /// Constructs a custom ReservedInstancePaymentOption for a value not among the defined constants.
        /// </summary>
        public ReservedInstancePaymentOption(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ReservedInstancePaymentOption FindValue(string value)
        {
            return FindValue<ReservedInstancePaymentOption>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ReservedInstancePaymentOption(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type RetentionAction.
    /// </summary>
    public class RetentionAction : ConstantClass
    {
        /// <summary>
        /// Constant DeletePrimaryCluster for RetentionAction
        /// </summary>
        public static readonly RetentionAction DeletePrimaryCluster = new RetentionAction("DeletePrimaryCluster");

        /// <summary>
        /// Constant RollbackToPrimaryCluster for RetentionAction
        /// </summary>
        public static readonly RetentionAction RollbackToPrimaryCluster = new RetentionAction("RollbackToPrimaryCluster");

        /// <summary>
        /// Constructs a custom RetentionAction for a value not among the defined constants.
        /// </summary>
        public RetentionAction(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RetentionAction FindValue(string value)
        {
            return FindValue<RetentionAction>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RetentionAction(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type RolesKeyIdCOption.
    /// </summary>
    public class RolesKeyIdCOption : ConstantClass
    {
        /// <summary>
        /// Constant GroupId for RolesKeyIdCOption
        /// </summary>
        public static readonly RolesKeyIdCOption GroupId = new RolesKeyIdCOption("GroupId");

        /// <summary>
        /// Constant GroupName for RolesKeyIdCOption
        /// </summary>
        public static readonly RolesKeyIdCOption GroupName = new RolesKeyIdCOption("GroupName");

        /// <summary>
        /// Constructs a custom RolesKeyIdCOption for a value not among the defined constants.
        /// </summary>
        public RolesKeyIdCOption(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RolesKeyIdCOption FindValue(string value)
        {
            return FindValue<RolesKeyIdCOption>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RolesKeyIdCOption(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type RollbackOnDisable.
    /// </summary>
    public class RollbackOnDisable : ConstantClass
    {
        /// <summary>
        /// Constant DEFAULT_ROLLBACK for RollbackOnDisable
        /// </summary>
        public static readonly RollbackOnDisable DEFAULT_ROLLBACK = new RollbackOnDisable("DEFAULT_ROLLBACK");

        /// <summary>
        /// Constant NO_ROLLBACK for RollbackOnDisable
        /// </summary>
        public static readonly RollbackOnDisable NO_ROLLBACK = new RollbackOnDisable("NO_ROLLBACK");

        /// <summary>
        /// Constructs a custom RollbackOnDisable for a value not among the defined constants.
        /// </summary>
        public RollbackOnDisable(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RollbackOnDisable FindValue(string value)
        {
            return FindValue<RollbackOnDisable>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RollbackOnDisable(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ScheduleAt.
    /// </summary>
    public class ScheduleAt : ConstantClass
    {
        /// <summary>
        /// Constant NOW for ScheduleAt
        /// </summary>
        public static readonly ScheduleAt NOW = new ScheduleAt("NOW");

        /// <summary>
        /// Constant OFF_PEAK_WINDOW for ScheduleAt
        /// </summary>
        public static readonly ScheduleAt OFF_PEAK_WINDOW = new ScheduleAt("OFF_PEAK_WINDOW");

        /// <summary>
        /// Constant TIMESTAMP for ScheduleAt
        /// </summary>
        public static readonly ScheduleAt TIMESTAMP = new ScheduleAt("TIMESTAMP");

        /// <summary>
        /// Constructs a custom ScheduleAt for a value not among the defined constants.
        /// </summary>
        public ScheduleAt(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ScheduleAt FindValue(string value)
        {
            return FindValue<ScheduleAt>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ScheduleAt(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ScheduledAutoTuneActionType.
    /// </summary>
    public class ScheduledAutoTuneActionType : ConstantClass
    {
        /// <summary>
        /// Constant JVM_HEAP_SIZE_TUNING for ScheduledAutoTuneActionType
        /// </summary>
        public static readonly ScheduledAutoTuneActionType JVM_HEAP_SIZE_TUNING = new ScheduledAutoTuneActionType("JVM_HEAP_SIZE_TUNING");

        /// <summary>
        /// Constant JVM_YOUNG_GEN_TUNING for ScheduledAutoTuneActionType
        /// </summary>
        public static readonly ScheduledAutoTuneActionType JVM_YOUNG_GEN_TUNING = new ScheduledAutoTuneActionType("JVM_YOUNG_GEN_TUNING");

        /// <summary>
        /// Constructs a custom ScheduledAutoTuneActionType for a value not among the defined constants.
        /// </summary>
        public ScheduledAutoTuneActionType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ScheduledAutoTuneActionType FindValue(string value)
        {
            return FindValue<ScheduledAutoTuneActionType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ScheduledAutoTuneActionType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ScheduledAutoTuneSeverityType.
    /// </summary>
    public class ScheduledAutoTuneSeverityType : ConstantClass
    {
        /// <summary>
        /// Constant HIGH for ScheduledAutoTuneSeverityType
        /// </summary>
        public static readonly ScheduledAutoTuneSeverityType HIGH = new ScheduledAutoTuneSeverityType("HIGH");

        /// <summary>
        /// Constant LOW for ScheduledAutoTuneSeverityType
        /// </summary>
        public static readonly ScheduledAutoTuneSeverityType LOW = new ScheduledAutoTuneSeverityType("LOW");

        /// <summary>
        /// Constant MEDIUM for ScheduledAutoTuneSeverityType
        /// </summary>
        public static readonly ScheduledAutoTuneSeverityType MEDIUM = new ScheduledAutoTuneSeverityType("MEDIUM");

        /// <summary>
        /// Constructs a custom ScheduledAutoTuneSeverityType for a value not among the defined constants.
        /// </summary>
        public ScheduledAutoTuneSeverityType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ScheduledAutoTuneSeverityType FindValue(string value)
        {
            return FindValue<ScheduledAutoTuneSeverityType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ScheduledAutoTuneSeverityType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ScheduledBy.
    /// </summary>
    public class ScheduledBy : ConstantClass
    {
        /// <summary>
        /// Constant CUSTOMER for ScheduledBy
        /// </summary>
        public static readonly ScheduledBy CUSTOMER = new ScheduledBy("CUSTOMER");

        /// <summary>
        /// Constant SYSTEM for ScheduledBy
        /// </summary>
        public static readonly ScheduledBy SYSTEM = new ScheduledBy("SYSTEM");

        /// <summary>
        /// Constructs a custom ScheduledBy for a value not among the defined constants.
        /// </summary>
        public ScheduledBy(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ScheduledBy FindValue(string value)
        {
            return FindValue<ScheduledBy>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ScheduledBy(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SkipUnavailableStatus.
    /// </summary>
    public class SkipUnavailableStatus : ConstantClass
    {
        /// <summary>
        /// Constant DISABLED for SkipUnavailableStatus
        /// </summary>
        public static readonly SkipUnavailableStatus DISABLED = new SkipUnavailableStatus("DISABLED");

        /// <summary>
        /// Constant ENABLED for SkipUnavailableStatus
        /// </summary>
        public static readonly SkipUnavailableStatus ENABLED = new SkipUnavailableStatus("ENABLED");

        /// <summary>
        /// Constructs a custom SkipUnavailableStatus for a value not among the defined constants.
        /// </summary>
        public SkipUnavailableStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SkipUnavailableStatus FindValue(string value)
        {
            return FindValue<SkipUnavailableStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SkipUnavailableStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SubjectKeyIdCOption.
    /// </summary>
    public class SubjectKeyIdCOption : ConstantClass
    {
        /// <summary>
        /// Constant Email for SubjectKeyIdCOption
        /// </summary>
        public static readonly SubjectKeyIdCOption Email = new SubjectKeyIdCOption("Email");

        /// <summary>
        /// Constant UserId for SubjectKeyIdCOption
        /// </summary>
        public static readonly SubjectKeyIdCOption UserId = new SubjectKeyIdCOption("UserId");

        /// <summary>
        /// Constant UserName for SubjectKeyIdCOption
        /// </summary>
        public static readonly SubjectKeyIdCOption UserName = new SubjectKeyIdCOption("UserName");

        /// <summary>
        /// Constructs a custom SubjectKeyIdCOption for a value not among the defined constants.
        /// </summary>
        public SubjectKeyIdCOption(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SubjectKeyIdCOption FindValue(string value)
        {
            return FindValue<SubjectKeyIdCOption>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SubjectKeyIdCOption(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type TLSSecurityPolicy.
    /// </summary>
    public class TLSSecurityPolicy : ConstantClass
    {
        /// <summary>
        /// Constant PolicyMinTLS10201907 for TLSSecurityPolicy
        /// </summary>
        public static readonly TLSSecurityPolicy PolicyMinTLS10201907 = new TLSSecurityPolicy("Policy-Min-TLS-1-0-2019-07");

        /// <summary>
        /// Constant PolicyMinTLS12201907 for TLSSecurityPolicy
        /// </summary>
        public static readonly TLSSecurityPolicy PolicyMinTLS12201907 = new TLSSecurityPolicy("Policy-Min-TLS-1-2-2019-07");

        /// <summary>
        /// Constant PolicyMinTLS12FIPSPQ202610 for TLSSecurityPolicy
        /// </summary>
        public static readonly TLSSecurityPolicy PolicyMinTLS12FIPSPQ202610 = new TLSSecurityPolicy("Policy-Min-TLS-1-2-FIPS-PQ-2026-10");

        /// <summary>
        /// Constant PolicyMinTLS12PFS202310 for TLSSecurityPolicy
        /// </summary>
        public static readonly TLSSecurityPolicy PolicyMinTLS12PFS202310 = new TLSSecurityPolicy("Policy-Min-TLS-1-2-PFS-2023-10");

        /// <summary>
        /// Constant PolicyMinTLS12RFC9151FIPS202408 for TLSSecurityPolicy
        /// </summary>
        public static readonly TLSSecurityPolicy PolicyMinTLS12RFC9151FIPS202408 = new TLSSecurityPolicy("Policy-Min-TLS-1-2-RFC9151-FIPS-2024-08");

        /// <summary>
        /// Constructs a custom TLSSecurityPolicy for a value not among the defined constants.
        /// </summary>
        public TLSSecurityPolicy(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TLSSecurityPolicy FindValue(string value)
        {
            return FindValue<TLSSecurityPolicy>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TLSSecurityPolicy(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type TimeUnit.
    /// </summary>
    public class TimeUnit : ConstantClass
    {
        /// <summary>
        /// Constant HOURS for TimeUnit
        /// </summary>
        public static readonly TimeUnit HOURS = new TimeUnit("HOURS");

        /// <summary>
        /// Constructs a custom TimeUnit for a value not among the defined constants.
        /// </summary>
        public TimeUnit(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TimeUnit FindValue(string value)
        {
            return FindValue<TimeUnit>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TimeUnit(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type TrafficSplitStatus.
    /// </summary>
    public class TrafficSplitStatus : ConstantClass
    {
        /// <summary>
        /// Constant Completed for TrafficSplitStatus
        /// </summary>
        public static readonly TrafficSplitStatus Completed = new TrafficSplitStatus("Completed");

        /// <summary>
        /// Constant Failed for TrafficSplitStatus
        /// </summary>
        public static readonly TrafficSplitStatus Failed = new TrafficSplitStatus("Failed");

        /// <summary>
        /// Constant InProgress for TrafficSplitStatus
        /// </summary>
        public static readonly TrafficSplitStatus InProgress = new TrafficSplitStatus("InProgress");

        /// <summary>
        /// Constructs a custom TrafficSplitStatus for a value not among the defined constants.
        /// </summary>
        public TrafficSplitStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TrafficSplitStatus FindValue(string value)
        {
            return FindValue<TrafficSplitStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TrafficSplitStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type TrafficStrategy.
    /// </summary>
    public class TrafficStrategy : ConstantClass
    {
        /// <summary>
        /// Constant ShiftReadTrafficPercent for TrafficStrategy
        /// </summary>
        public static readonly TrafficStrategy ShiftReadTrafficPercent = new TrafficStrategy("ShiftReadTrafficPercent");

        /// <summary>
        /// Constructs a custom TrafficStrategy for a value not among the defined constants.
        /// </summary>
        public TrafficStrategy(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TrafficStrategy FindValue(string value)
        {
            return FindValue<TrafficStrategy>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TrafficStrategy(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type UpgradeStatus.
    /// </summary>
    public class UpgradeStatus : ConstantClass
    {
        /// <summary>
        /// Constant FAILED for UpgradeStatus
        /// </summary>
        public static readonly UpgradeStatus FAILED = new UpgradeStatus("FAILED");

        /// <summary>
        /// Constant IN_PROGRESS for UpgradeStatus
        /// </summary>
        public static readonly UpgradeStatus IN_PROGRESS = new UpgradeStatus("IN_PROGRESS");

        /// <summary>
        /// Constant SUCCEEDED for UpgradeStatus
        /// </summary>
        public static readonly UpgradeStatus SUCCEEDED = new UpgradeStatus("SUCCEEDED");

        /// <summary>
        /// Constant SUCCEEDED_WITH_ISSUES for UpgradeStatus
        /// </summary>
        public static readonly UpgradeStatus SUCCEEDED_WITH_ISSUES = new UpgradeStatus("SUCCEEDED_WITH_ISSUES");

        /// <summary>
        /// Constructs a custom UpgradeStatus for a value not among the defined constants.
        /// </summary>
        public UpgradeStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static UpgradeStatus FindValue(string value)
        {
            return FindValue<UpgradeStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator UpgradeStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type UpgradeStep.
    /// </summary>
    public class UpgradeStep : ConstantClass
    {
        /// <summary>
        /// Constant PRE_UPGRADE_CHECK for UpgradeStep
        /// </summary>
        public static readonly UpgradeStep PRE_UPGRADE_CHECK = new UpgradeStep("PRE_UPGRADE_CHECK");

        /// <summary>
        /// Constant SNAPSHOT for UpgradeStep
        /// </summary>
        public static readonly UpgradeStep SNAPSHOT = new UpgradeStep("SNAPSHOT");

        /// <summary>
        /// Constant UPGRADE for UpgradeStep
        /// </summary>
        public static readonly UpgradeStep UPGRADE = new UpgradeStep("UPGRADE");

        /// <summary>
        /// Constructs a custom UpgradeStep for a value not among the defined constants.
        /// </summary>
        public UpgradeStep(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static UpgradeStep FindValue(string value)
        {
            return FindValue<UpgradeStep>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator UpgradeStep(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ValidationFailureSeverity.
    /// </summary>
    public class ValidationFailureSeverity : ConstantClass
    {
        /// <summary>
        /// Constant Critical for ValidationFailureSeverity
        /// </summary>
        public static readonly ValidationFailureSeverity Critical = new ValidationFailureSeverity("Critical");

        /// <summary>
        /// Constant Warning for ValidationFailureSeverity
        /// </summary>
        public static readonly ValidationFailureSeverity Warning = new ValidationFailureSeverity("Warning");

        /// <summary>
        /// Constructs a custom ValidationFailureSeverity for a value not among the defined constants.
        /// </summary>
        public ValidationFailureSeverity(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ValidationFailureSeverity FindValue(string value)
        {
            return FindValue<ValidationFailureSeverity>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ValidationFailureSeverity(string value)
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
        /// Constant Io1 for VolumeType
        /// </summary>
        public static readonly VolumeType Io1 = new VolumeType("io1");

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
    /// Constants used for properties of type VpcEndpointErrorCode.
    /// </summary>
    public class VpcEndpointErrorCode : ConstantClass
    {
        /// <summary>
        /// Constant ENDPOINT_NOT_FOUND for VpcEndpointErrorCode
        /// </summary>
        public static readonly VpcEndpointErrorCode ENDPOINT_NOT_FOUND = new VpcEndpointErrorCode("ENDPOINT_NOT_FOUND");

        /// <summary>
        /// Constant SERVER_ERROR for VpcEndpointErrorCode
        /// </summary>
        public static readonly VpcEndpointErrorCode SERVER_ERROR = new VpcEndpointErrorCode("SERVER_ERROR");

        /// <summary>
        /// Constructs a custom VpcEndpointErrorCode for a value not among the defined constants.
        /// </summary>
        public VpcEndpointErrorCode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static VpcEndpointErrorCode FindValue(string value)
        {
            return FindValue<VpcEndpointErrorCode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator VpcEndpointErrorCode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type VpcEndpointStatus.
    /// </summary>
    public class VpcEndpointStatus : ConstantClass
    {
        /// <summary>
        /// Constant ACTIVE for VpcEndpointStatus
        /// </summary>
        public static readonly VpcEndpointStatus ACTIVE = new VpcEndpointStatus("ACTIVE");

        /// <summary>
        /// Constant CREATE_FAILED for VpcEndpointStatus
        /// </summary>
        public static readonly VpcEndpointStatus CREATE_FAILED = new VpcEndpointStatus("CREATE_FAILED");

        /// <summary>
        /// Constant CREATING for VpcEndpointStatus
        /// </summary>
        public static readonly VpcEndpointStatus CREATING = new VpcEndpointStatus("CREATING");

        /// <summary>
        /// Constant DELETE_FAILED for VpcEndpointStatus
        /// </summary>
        public static readonly VpcEndpointStatus DELETE_FAILED = new VpcEndpointStatus("DELETE_FAILED");

        /// <summary>
        /// Constant DELETING for VpcEndpointStatus
        /// </summary>
        public static readonly VpcEndpointStatus DELETING = new VpcEndpointStatus("DELETING");

        /// <summary>
        /// Constant UPDATE_FAILED for VpcEndpointStatus
        /// </summary>
        public static readonly VpcEndpointStatus UPDATE_FAILED = new VpcEndpointStatus("UPDATE_FAILED");

        /// <summary>
        /// Constant UPDATING for VpcEndpointStatus
        /// </summary>
        public static readonly VpcEndpointStatus UPDATING = new VpcEndpointStatus("UPDATING");

        /// <summary>
        /// Constructs a custom VpcEndpointStatus for a value not among the defined constants.
        /// </summary>
        public VpcEndpointStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static VpcEndpointStatus FindValue(string value)
        {
            return FindValue<VpcEndpointStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator VpcEndpointStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ZoneStatus.
    /// </summary>
    public class ZoneStatus : ConstantClass
    {
        /// <summary>
        /// Constant Active for ZoneStatus
        /// </summary>
        public static readonly ZoneStatus Active = new ZoneStatus("Active");

        /// <summary>
        /// Constant NotAvailable for ZoneStatus
        /// </summary>
        public static readonly ZoneStatus NotAvailable = new ZoneStatus("NotAvailable");

        /// <summary>
        /// Constant StandBy for ZoneStatus
        /// </summary>
        public static readonly ZoneStatus StandBy = new ZoneStatus("StandBy");

        /// <summary>
        /// Constructs a custom ZoneStatus for a value not among the defined constants.
        /// </summary>
        public ZoneStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ZoneStatus FindValue(string value)
        {
            return FindValue<ZoneStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ZoneStatus(string value)
        {
            return FindValue(value);
        }
    }
}
