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

namespace Amazon.RedshiftServerless
{
    /// <summary>
    /// Constants used for properties of type ExpressS3TableGranularity.
    /// </summary>
    public class ExpressS3TableGranularity : ConstantClass
    {
        /// <summary>
        /// Constant Account for ExpressS3TableGranularity
        /// </summary>
        public static readonly ExpressS3TableGranularity Account = new ExpressS3TableGranularity("account");

        /// <summary>
        /// Constant Workgroup for ExpressS3TableGranularity
        /// </summary>
        public static readonly ExpressS3TableGranularity Workgroup = new ExpressS3TableGranularity("workgroup");

        /// <summary>
        /// Constructs a custom ExpressS3TableGranularity for a value not among the defined constants.
        /// </summary>
        public ExpressS3TableGranularity(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ExpressS3TableGranularity FindValue(string value)
        {
            return FindValue<ExpressS3TableGranularity>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ExpressS3TableGranularity(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type IdentityFederationMode.
    /// </summary>
    public class IdentityFederationMode : ConstantClass
    {
        /// <summary>
        /// Constant DEFAULT for IdentityFederationMode
        /// </summary>
        public static readonly IdentityFederationMode DEFAULT = new IdentityFederationMode("DEFAULT");

        /// <summary>
        /// Constant FEDERATED for IdentityFederationMode
        /// </summary>
        public static readonly IdentityFederationMode FEDERATED = new IdentityFederationMode("FEDERATED");

        /// <summary>
        /// Constant FEDERATED_WITH_GROUPS for IdentityFederationMode
        /// </summary>
        public static readonly IdentityFederationMode FEDERATED_WITH_GROUPS = new IdentityFederationMode("FEDERATED_WITH_GROUPS");

        /// <summary>
        /// Constructs a custom IdentityFederationMode for a value not among the defined constants.
        /// </summary>
        public IdentityFederationMode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static IdentityFederationMode FindValue(string value)
        {
            return FindValue<IdentityFederationMode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator IdentityFederationMode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type LakehouseIdcRegistration.
    /// </summary>
    public class LakehouseIdcRegistration : ConstantClass
    {
        /// <summary>
        /// Constant Associate for LakehouseIdcRegistration
        /// </summary>
        public static readonly LakehouseIdcRegistration Associate = new LakehouseIdcRegistration("Associate");

        /// <summary>
        /// Constant Disassociate for LakehouseIdcRegistration
        /// </summary>
        public static readonly LakehouseIdcRegistration Disassociate = new LakehouseIdcRegistration("Disassociate");

        /// <summary>
        /// Constructs a custom LakehouseIdcRegistration for a value not among the defined constants.
        /// </summary>
        public LakehouseIdcRegistration(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static LakehouseIdcRegistration FindValue(string value)
        {
            return FindValue<LakehouseIdcRegistration>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator LakehouseIdcRegistration(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type LakehouseRegistration.
    /// </summary>
    public class LakehouseRegistration : ConstantClass
    {
        /// <summary>
        /// Constant Deregister for LakehouseRegistration
        /// </summary>
        public static readonly LakehouseRegistration Deregister = new LakehouseRegistration("Deregister");

        /// <summary>
        /// Constant Register for LakehouseRegistration
        /// </summary>
        public static readonly LakehouseRegistration Register = new LakehouseRegistration("Register");

        /// <summary>
        /// Constructs a custom LakehouseRegistration for a value not among the defined constants.
        /// </summary>
        public LakehouseRegistration(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static LakehouseRegistration FindValue(string value)
        {
            return FindValue<LakehouseRegistration>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator LakehouseRegistration(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type LogDestinationType.
    /// </summary>
    public class LogDestinationType : ConstantClass
    {
        /// <summary>
        /// Constant Cloudwatch for LogDestinationType
        /// </summary>
        public static readonly LogDestinationType Cloudwatch = new LogDestinationType("cloudwatch");

        /// <summary>
        /// Constant S3table for LogDestinationType
        /// </summary>
        public static readonly LogDestinationType S3table = new LogDestinationType("s3table");

        /// <summary>
        /// Constructs a custom LogDestinationType for a value not among the defined constants.
        /// </summary>
        public LogDestinationType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static LogDestinationType FindValue(string value)
        {
            return FindValue<LogDestinationType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator LogDestinationType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type LogExport.
    /// </summary>
    public class LogExport : ConstantClass
    {
        /// <summary>
        /// Constant Connectionlog for LogExport
        /// </summary>
        public static readonly LogExport Connectionlog = new LogExport("connectionlog");

        /// <summary>
        /// Constant Useractivitylog for LogExport
        /// </summary>
        public static readonly LogExport Useractivitylog = new LogExport("useractivitylog");

        /// <summary>
        /// Constant Userlog for LogExport
        /// </summary>
        public static readonly LogExport Userlog = new LogExport("userlog");

        /// <summary>
        /// Constructs a custom LogExport for a value not among the defined constants.
        /// </summary>
        public LogExport(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static LogExport FindValue(string value)
        {
            return FindValue<LogExport>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator LogExport(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ManagedWorkgroupStatus.
    /// </summary>
    public class ManagedWorkgroupStatus : ConstantClass
    {
        /// <summary>
        /// Constant AVAILABLE for ManagedWorkgroupStatus
        /// </summary>
        public static readonly ManagedWorkgroupStatus AVAILABLE = new ManagedWorkgroupStatus("AVAILABLE");

        /// <summary>
        /// Constant CREATING for ManagedWorkgroupStatus
        /// </summary>
        public static readonly ManagedWorkgroupStatus CREATING = new ManagedWorkgroupStatus("CREATING");

        /// <summary>
        /// Constant DELETING for ManagedWorkgroupStatus
        /// </summary>
        public static readonly ManagedWorkgroupStatus DELETING = new ManagedWorkgroupStatus("DELETING");

        /// <summary>
        /// Constant MODIFYING for ManagedWorkgroupStatus
        /// </summary>
        public static readonly ManagedWorkgroupStatus MODIFYING = new ManagedWorkgroupStatus("MODIFYING");

        /// <summary>
        /// Constant NOT_AVAILABLE for ManagedWorkgroupStatus
        /// </summary>
        public static readonly ManagedWorkgroupStatus NOT_AVAILABLE = new ManagedWorkgroupStatus("NOT_AVAILABLE");

        /// <summary>
        /// Constructs a custom ManagedWorkgroupStatus for a value not among the defined constants.
        /// </summary>
        public ManagedWorkgroupStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ManagedWorkgroupStatus FindValue(string value)
        {
            return FindValue<ManagedWorkgroupStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ManagedWorkgroupStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type NamespaceStatus.
    /// </summary>
    public class NamespaceStatus : ConstantClass
    {
        /// <summary>
        /// Constant AVAILABLE for NamespaceStatus
        /// </summary>
        public static readonly NamespaceStatus AVAILABLE = new NamespaceStatus("AVAILABLE");

        /// <summary>
        /// Constant DELETING for NamespaceStatus
        /// </summary>
        public static readonly NamespaceStatus DELETING = new NamespaceStatus("DELETING");

        /// <summary>
        /// Constant MODIFYING for NamespaceStatus
        /// </summary>
        public static readonly NamespaceStatus MODIFYING = new NamespaceStatus("MODIFYING");

        /// <summary>
        /// Constructs a custom NamespaceStatus for a value not among the defined constants.
        /// </summary>
        public NamespaceStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static NamespaceStatus FindValue(string value)
        {
            return FindValue<NamespaceStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator NamespaceStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type OfferingType.
    /// </summary>
    public class OfferingType : ConstantClass
    {
        /// <summary>
        /// Constant ALL_UPFRONT for OfferingType
        /// </summary>
        public static readonly OfferingType ALL_UPFRONT = new OfferingType("ALL_UPFRONT");

        /// <summary>
        /// Constant NO_UPFRONT for OfferingType
        /// </summary>
        public static readonly OfferingType NO_UPFRONT = new OfferingType("NO_UPFRONT");

        /// <summary>
        /// Constructs a custom OfferingType for a value not among the defined constants.
        /// </summary>
        public OfferingType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static OfferingType FindValue(string value)
        {
            return FindValue<OfferingType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator OfferingType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PerformanceTargetStatus.
    /// </summary>
    public class PerformanceTargetStatus : ConstantClass
    {
        /// <summary>
        /// Constant DISABLED for PerformanceTargetStatus
        /// </summary>
        public static readonly PerformanceTargetStatus DISABLED = new PerformanceTargetStatus("DISABLED");

        /// <summary>
        /// Constant ENABLED for PerformanceTargetStatus
        /// </summary>
        public static readonly PerformanceTargetStatus ENABLED = new PerformanceTargetStatus("ENABLED");

        /// <summary>
        /// Constructs a custom PerformanceTargetStatus for a value not among the defined constants.
        /// </summary>
        public PerformanceTargetStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PerformanceTargetStatus FindValue(string value)
        {
            return FindValue<PerformanceTargetStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PerformanceTargetStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type S3TableAction.
    /// </summary>
    public class S3TableAction : ConstantClass
    {
        /// <summary>
        /// Constant Disable for S3TableAction
        /// </summary>
        public static readonly S3TableAction Disable = new S3TableAction("Disable");

        /// <summary>
        /// Constant Enable for S3TableAction
        /// </summary>
        public static readonly S3TableAction Enable = new S3TableAction("Enable");

        /// <summary>
        /// Constructs a custom S3TableAction for a value not among the defined constants.
        /// </summary>
        public S3TableAction(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static S3TableAction FindValue(string value)
        {
            return FindValue<S3TableAction>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator S3TableAction(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type S3TableGranularity.
    /// </summary>
    public class S3TableGranularity : ConstantClass
    {
        /// <summary>
        /// Constant Account for S3TableGranularity
        /// </summary>
        public static readonly S3TableGranularity Account = new S3TableGranularity("account");

        /// <summary>
        /// Constant Namespace for S3TableGranularity
        /// </summary>
        public static readonly S3TableGranularity Namespace = new S3TableGranularity("namespace");

        /// <summary>
        /// Constructs a custom S3TableGranularity for a value not among the defined constants.
        /// </summary>
        public S3TableGranularity(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static S3TableGranularity FindValue(string value)
        {
            return FindValue<S3TableGranularity>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator S3TableGranularity(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SnapshotStatus.
    /// </summary>
    public class SnapshotStatus : ConstantClass
    {
        /// <summary>
        /// Constant AVAILABLE for SnapshotStatus
        /// </summary>
        public static readonly SnapshotStatus AVAILABLE = new SnapshotStatus("AVAILABLE");

        /// <summary>
        /// Constant CANCELLED for SnapshotStatus
        /// </summary>
        public static readonly SnapshotStatus CANCELLED = new SnapshotStatus("CANCELLED");

        /// <summary>
        /// Constant COPYING for SnapshotStatus
        /// </summary>
        public static readonly SnapshotStatus COPYING = new SnapshotStatus("COPYING");

        /// <summary>
        /// Constant CREATING for SnapshotStatus
        /// </summary>
        public static readonly SnapshotStatus CREATING = new SnapshotStatus("CREATING");

        /// <summary>
        /// Constant DELETED for SnapshotStatus
        /// </summary>
        public static readonly SnapshotStatus DELETED = new SnapshotStatus("DELETED");

        /// <summary>
        /// Constant FAILED for SnapshotStatus
        /// </summary>
        public static readonly SnapshotStatus FAILED = new SnapshotStatus("FAILED");

        /// <summary>
        /// Constructs a custom SnapshotStatus for a value not among the defined constants.
        /// </summary>
        public SnapshotStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SnapshotStatus FindValue(string value)
        {
            return FindValue<SnapshotStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SnapshotStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type State.
    /// </summary>
    public class State : ConstantClass
    {
        /// <summary>
        /// Constant ACTIVE for State
        /// </summary>
        public static readonly State ACTIVE = new State("ACTIVE");

        /// <summary>
        /// Constant DISABLED for State
        /// </summary>
        public static readonly State DISABLED = new State("DISABLED");

        /// <summary>
        /// Constructs a custom State for a value not among the defined constants.
        /// </summary>
        public State(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static State FindValue(string value)
        {
            return FindValue<State>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator State(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type UsageLimitBreachAction.
    /// </summary>
    public class UsageLimitBreachAction : ConstantClass
    {
        /// <summary>
        /// Constant Deactivate for UsageLimitBreachAction
        /// </summary>
        public static readonly UsageLimitBreachAction Deactivate = new UsageLimitBreachAction("deactivate");

        /// <summary>
        /// Constant EmitMetric for UsageLimitBreachAction
        /// </summary>
        public static readonly UsageLimitBreachAction EmitMetric = new UsageLimitBreachAction("emit-metric");

        /// <summary>
        /// Constant Log for UsageLimitBreachAction
        /// </summary>
        public static readonly UsageLimitBreachAction Log = new UsageLimitBreachAction("log");

        /// <summary>
        /// Constructs a custom UsageLimitBreachAction for a value not among the defined constants.
        /// </summary>
        public UsageLimitBreachAction(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static UsageLimitBreachAction FindValue(string value)
        {
            return FindValue<UsageLimitBreachAction>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator UsageLimitBreachAction(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type UsageLimitPeriod.
    /// </summary>
    public class UsageLimitPeriod : ConstantClass
    {
        /// <summary>
        /// Constant Daily for UsageLimitPeriod
        /// </summary>
        public static readonly UsageLimitPeriod Daily = new UsageLimitPeriod("daily");

        /// <summary>
        /// Constant Monthly for UsageLimitPeriod
        /// </summary>
        public static readonly UsageLimitPeriod Monthly = new UsageLimitPeriod("monthly");

        /// <summary>
        /// Constant Weekly for UsageLimitPeriod
        /// </summary>
        public static readonly UsageLimitPeriod Weekly = new UsageLimitPeriod("weekly");

        /// <summary>
        /// Constructs a custom UsageLimitPeriod for a value not among the defined constants.
        /// </summary>
        public UsageLimitPeriod(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static UsageLimitPeriod FindValue(string value)
        {
            return FindValue<UsageLimitPeriod>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator UsageLimitPeriod(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type UsageLimitUsageType.
    /// </summary>
    public class UsageLimitUsageType : ConstantClass
    {
        /// <summary>
        /// Constant CrossRegionDatasharing for UsageLimitUsageType
        /// </summary>
        public static readonly UsageLimitUsageType CrossRegionDatasharing = new UsageLimitUsageType("cross-region-datasharing");

        /// <summary>
        /// Constant ServerlessCompute for UsageLimitUsageType
        /// </summary>
        public static readonly UsageLimitUsageType ServerlessCompute = new UsageLimitUsageType("serverless-compute");

        /// <summary>
        /// Constructs a custom UsageLimitUsageType for a value not among the defined constants.
        /// </summary>
        public UsageLimitUsageType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static UsageLimitUsageType FindValue(string value)
        {
            return FindValue<UsageLimitUsageType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator UsageLimitUsageType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type WorkgroupStatus.
    /// </summary>
    public class WorkgroupStatus : ConstantClass
    {
        /// <summary>
        /// Constant AVAILABLE for WorkgroupStatus
        /// </summary>
        public static readonly WorkgroupStatus AVAILABLE = new WorkgroupStatus("AVAILABLE");

        /// <summary>
        /// Constant CREATING for WorkgroupStatus
        /// </summary>
        public static readonly WorkgroupStatus CREATING = new WorkgroupStatus("CREATING");

        /// <summary>
        /// Constant DELETING for WorkgroupStatus
        /// </summary>
        public static readonly WorkgroupStatus DELETING = new WorkgroupStatus("DELETING");

        /// <summary>
        /// Constant MODIFYING for WorkgroupStatus
        /// </summary>
        public static readonly WorkgroupStatus MODIFYING = new WorkgroupStatus("MODIFYING");

        /// <summary>
        /// Constructs a custom WorkgroupStatus for a value not among the defined constants.
        /// </summary>
        public WorkgroupStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static WorkgroupStatus FindValue(string value)
        {
            return FindValue<WorkgroupStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator WorkgroupStatus(string value)
        {
            return FindValue(value);
        }
    }
}
