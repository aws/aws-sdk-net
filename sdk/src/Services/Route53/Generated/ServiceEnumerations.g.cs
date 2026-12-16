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

namespace Amazon.Route53
{
    /// <summary>
    /// Constants used for properties of type AZAffinityLocationType.
    /// </summary>
    public class AZAffinityLocationType : ConstantClass
    {
        /// <summary>
        /// Constant AvailabilityZone for AZAffinityLocationType
        /// </summary>
        public static readonly AZAffinityLocationType AvailabilityZone = new AZAffinityLocationType("AvailabilityZone");

        /// <summary>
        /// Constant AvailabilityZoneGroup for AZAffinityLocationType
        /// </summary>
        public static readonly AZAffinityLocationType AvailabilityZoneGroup = new AZAffinityLocationType("AvailabilityZoneGroup");

        /// <summary>
        /// Constant Global for AZAffinityLocationType
        /// </summary>
        public static readonly AZAffinityLocationType Global = new AZAffinityLocationType("Global");

        /// <summary>
        /// Constant Partition for AZAffinityLocationType
        /// </summary>
        public static readonly AZAffinityLocationType Partition = new AZAffinityLocationType("Partition");

        /// <summary>
        /// Constant Region for AZAffinityLocationType
        /// </summary>
        public static readonly AZAffinityLocationType Region = new AZAffinityLocationType("Region");

        /// <summary>
        /// Constructs a custom AZAffinityLocationType for a value not among the defined constants.
        /// </summary>
        public AZAffinityLocationType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AZAffinityLocationType FindValue(string value)
        {
            return FindValue<AZAffinityLocationType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AZAffinityLocationType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AcceleratedRecoveryStatus.
    /// </summary>
    public class AcceleratedRecoveryStatus : ConstantClass
    {
        /// <summary>
        /// Constant DISABLED for AcceleratedRecoveryStatus
        /// </summary>
        public static readonly AcceleratedRecoveryStatus DISABLED = new AcceleratedRecoveryStatus("DISABLED");

        /// <summary>
        /// Constant DISABLE_FAILED for AcceleratedRecoveryStatus
        /// </summary>
        public static readonly AcceleratedRecoveryStatus DISABLE_FAILED = new AcceleratedRecoveryStatus("DISABLE_FAILED");

        /// <summary>
        /// Constant DISABLING for AcceleratedRecoveryStatus
        /// </summary>
        public static readonly AcceleratedRecoveryStatus DISABLING = new AcceleratedRecoveryStatus("DISABLING");

        /// <summary>
        /// Constant DISABLING_HOSTED_ZONE_LOCKED for AcceleratedRecoveryStatus
        /// </summary>
        public static readonly AcceleratedRecoveryStatus DISABLING_HOSTED_ZONE_LOCKED = new AcceleratedRecoveryStatus("DISABLING_HOSTED_ZONE_LOCKED");

        /// <summary>
        /// Constant ENABLED for AcceleratedRecoveryStatus
        /// </summary>
        public static readonly AcceleratedRecoveryStatus ENABLED = new AcceleratedRecoveryStatus("ENABLED");

        /// <summary>
        /// Constant ENABLE_FAILED for AcceleratedRecoveryStatus
        /// </summary>
        public static readonly AcceleratedRecoveryStatus ENABLE_FAILED = new AcceleratedRecoveryStatus("ENABLE_FAILED");

        /// <summary>
        /// Constant ENABLING for AcceleratedRecoveryStatus
        /// </summary>
        public static readonly AcceleratedRecoveryStatus ENABLING = new AcceleratedRecoveryStatus("ENABLING");

        /// <summary>
        /// Constant ENABLING_HOSTED_ZONE_LOCKED for AcceleratedRecoveryStatus
        /// </summary>
        public static readonly AcceleratedRecoveryStatus ENABLING_HOSTED_ZONE_LOCKED = new AcceleratedRecoveryStatus("ENABLING_HOSTED_ZONE_LOCKED");

        /// <summary>
        /// Constructs a custom AcceleratedRecoveryStatus for a value not among the defined constants.
        /// </summary>
        public AcceleratedRecoveryStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AcceleratedRecoveryStatus FindValue(string value)
        {
            return FindValue<AcceleratedRecoveryStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AcceleratedRecoveryStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AccountLimitType.
    /// </summary>
    public class AccountLimitType : ConstantClass
    {
        /// <summary>
        /// Constant MAX_HEALTH_CHECKS_BY_OWNER for AccountLimitType
        /// </summary>
        public static readonly AccountLimitType MAX_HEALTH_CHECKS_BY_OWNER = new AccountLimitType("MAX_HEALTH_CHECKS_BY_OWNER");

        /// <summary>
        /// Constant MAX_HEALTH_CHECK_SOURCES_BY_OWNER for AccountLimitType
        /// </summary>
        public static readonly AccountLimitType MAX_HEALTH_CHECK_SOURCES_BY_OWNER = new AccountLimitType("MAX_HEALTH_CHECK_SOURCES_BY_OWNER");

        /// <summary>
        /// Constant MAX_HOSTED_ZONES_BY_OWNER for AccountLimitType
        /// </summary>
        public static readonly AccountLimitType MAX_HOSTED_ZONES_BY_OWNER = new AccountLimitType("MAX_HOSTED_ZONES_BY_OWNER");

        /// <summary>
        /// Constant MAX_REUSABLE_DELEGATION_SETS_BY_OWNER for AccountLimitType
        /// </summary>
        public static readonly AccountLimitType MAX_REUSABLE_DELEGATION_SETS_BY_OWNER = new AccountLimitType("MAX_REUSABLE_DELEGATION_SETS_BY_OWNER");

        /// <summary>
        /// Constant MAX_TRAFFIC_POLICIES_BY_OWNER for AccountLimitType
        /// </summary>
        public static readonly AccountLimitType MAX_TRAFFIC_POLICIES_BY_OWNER = new AccountLimitType("MAX_TRAFFIC_POLICIES_BY_OWNER");

        /// <summary>
        /// Constant MAX_TRAFFIC_POLICY_INSTANCES_BY_OWNER for AccountLimitType
        /// </summary>
        public static readonly AccountLimitType MAX_TRAFFIC_POLICY_INSTANCES_BY_OWNER = new AccountLimitType("MAX_TRAFFIC_POLICY_INSTANCES_BY_OWNER");

        /// <summary>
        /// Constructs a custom AccountLimitType for a value not among the defined constants.
        /// </summary>
        public AccountLimitType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AccountLimitType FindValue(string value)
        {
            return FindValue<AccountLimitType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AccountLimitType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ChangeAction.
    /// </summary>
    public class ChangeAction : ConstantClass
    {
        /// <summary>
        /// Constant CREATE for ChangeAction
        /// </summary>
        public static readonly ChangeAction CREATE = new ChangeAction("CREATE");

        /// <summary>
        /// Constant DELETE for ChangeAction
        /// </summary>
        public static readonly ChangeAction DELETE = new ChangeAction("DELETE");

        /// <summary>
        /// Constant UPSERT for ChangeAction
        /// </summary>
        public static readonly ChangeAction UPSERT = new ChangeAction("UPSERT");

        /// <summary>
        /// Constructs a custom ChangeAction for a value not among the defined constants.
        /// </summary>
        public ChangeAction(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ChangeAction FindValue(string value)
        {
            return FindValue<ChangeAction>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ChangeAction(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ChangeGuardrailName.
    /// </summary>
    public class ChangeGuardrailName : ConstantClass
    {
        /// <summary>
        /// Constant ACTIVE_DELEGATION_CHECK for ChangeGuardrailName
        /// </summary>
        public static readonly ChangeGuardrailName ACTIVE_DELEGATION_CHECK = new ChangeGuardrailName("ACTIVE_DELEGATION_CHECK");

        /// <summary>
        /// Constant ACTIVE_RECORD_CHECK for ChangeGuardrailName
        /// </summary>
        public static readonly ChangeGuardrailName ACTIVE_RECORD_CHECK = new ChangeGuardrailName("ACTIVE_RECORD_CHECK");

        /// <summary>
        /// Constant ALIAS_TARGET_CHECK for ChangeGuardrailName
        /// </summary>
        public static readonly ChangeGuardrailName ALIAS_TARGET_CHECK = new ChangeGuardrailName("ALIAS_TARGET_CHECK");

        /// <summary>
        /// Constant NS_DELEGATION_AUTHORITY_CHECK for ChangeGuardrailName
        /// </summary>
        public static readonly ChangeGuardrailName NS_DELEGATION_AUTHORITY_CHECK = new ChangeGuardrailName("NS_DELEGATION_AUTHORITY_CHECK");

        /// <summary>
        /// Constant NS_FORMAT_CHECK for ChangeGuardrailName
        /// </summary>
        public static readonly ChangeGuardrailName NS_FORMAT_CHECK = new ChangeGuardrailName("NS_FORMAT_CHECK");

        /// <summary>
        /// Constant NS_OCCLUSION_CHECK for ChangeGuardrailName
        /// </summary>
        public static readonly ChangeGuardrailName NS_OCCLUSION_CHECK = new ChangeGuardrailName("NS_OCCLUSION_CHECK");

        /// <summary>
        /// Constructs a custom ChangeGuardrailName for a value not among the defined constants.
        /// </summary>
        public ChangeGuardrailName(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ChangeGuardrailName FindValue(string value)
        {
            return FindValue<ChangeGuardrailName>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ChangeGuardrailName(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ChangeGuardrailStatus.
    /// </summary>
    public class ChangeGuardrailStatus : ConstantClass
    {
        /// <summary>
        /// Constant DISABLED for ChangeGuardrailStatus
        /// </summary>
        public static readonly ChangeGuardrailStatus DISABLED = new ChangeGuardrailStatus("DISABLED");

        /// <summary>
        /// Constant ENABLED for ChangeGuardrailStatus
        /// </summary>
        public static readonly ChangeGuardrailStatus ENABLED = new ChangeGuardrailStatus("ENABLED");

        /// <summary>
        /// Constructs a custom ChangeGuardrailStatus for a value not among the defined constants.
        /// </summary>
        public ChangeGuardrailStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ChangeGuardrailStatus FindValue(string value)
        {
            return FindValue<ChangeGuardrailStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ChangeGuardrailStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ChangeHistoryOperation.
    /// </summary>
    public class ChangeHistoryOperation : ConstantClass
    {
        /// <summary>
        /// Constant ChangeResourceRecordSets for ChangeHistoryOperation
        /// </summary>
        public static readonly ChangeHistoryOperation ChangeResourceRecordSets = new ChangeHistoryOperation("ChangeResourceRecordSets");

        /// <summary>
        /// Constant CreateHostedZone for ChangeHistoryOperation
        /// </summary>
        public static readonly ChangeHistoryOperation CreateHostedZone = new ChangeHistoryOperation("CreateHostedZone");

        /// <summary>
        /// Constant DeleteHostedZone for ChangeHistoryOperation
        /// </summary>
        public static readonly ChangeHistoryOperation DeleteHostedZone = new ChangeHistoryOperation("DeleteHostedZone");

        /// <summary>
        /// Constructs a custom ChangeHistoryOperation for a value not among the defined constants.
        /// </summary>
        public ChangeHistoryOperation(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ChangeHistoryOperation FindValue(string value)
        {
            return FindValue<ChangeHistoryOperation>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ChangeHistoryOperation(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ChangeHistorySortOrder.
    /// </summary>
    public class ChangeHistorySortOrder : ConstantClass
    {
        /// <summary>
        /// Constant ASCENDING for ChangeHistorySortOrder
        /// </summary>
        public static readonly ChangeHistorySortOrder ASCENDING = new ChangeHistorySortOrder("ASCENDING");

        /// <summary>
        /// Constant DESCENDING for ChangeHistorySortOrder
        /// </summary>
        public static readonly ChangeHistorySortOrder DESCENDING = new ChangeHistorySortOrder("DESCENDING");

        /// <summary>
        /// Constructs a custom ChangeHistorySortOrder for a value not among the defined constants.
        /// </summary>
        public ChangeHistorySortOrder(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ChangeHistorySortOrder FindValue(string value)
        {
            return FindValue<ChangeHistorySortOrder>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ChangeHistorySortOrder(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ChangeStatus.
    /// </summary>
    public class ChangeStatus : ConstantClass
    {
        /// <summary>
        /// Constant INSYNC for ChangeStatus
        /// </summary>
        public static readonly ChangeStatus INSYNC = new ChangeStatus("INSYNC");

        /// <summary>
        /// Constant PENDING for ChangeStatus
        /// </summary>
        public static readonly ChangeStatus PENDING = new ChangeStatus("PENDING");

        /// <summary>
        /// Constructs a custom ChangeStatus for a value not among the defined constants.
        /// </summary>
        public ChangeStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ChangeStatus FindValue(string value)
        {
            return FindValue<ChangeStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ChangeStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type CidrCollectionChangeAction.
    /// </summary>
    public class CidrCollectionChangeAction : ConstantClass
    {
        /// <summary>
        /// Constant DELETE_IF_EXISTS for CidrCollectionChangeAction
        /// </summary>
        public static readonly CidrCollectionChangeAction DELETE_IF_EXISTS = new CidrCollectionChangeAction("DELETE_IF_EXISTS");

        /// <summary>
        /// Constant PUT for CidrCollectionChangeAction
        /// </summary>
        public static readonly CidrCollectionChangeAction PUT = new CidrCollectionChangeAction("PUT");

        /// <summary>
        /// Constructs a custom CidrCollectionChangeAction for a value not among the defined constants.
        /// </summary>
        public CidrCollectionChangeAction(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static CidrCollectionChangeAction FindValue(string value)
        {
            return FindValue<CidrCollectionChangeAction>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator CidrCollectionChangeAction(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type CloudWatchRegion.
    /// </summary>
    public class CloudWatchRegion : ConstantClass
    {
        /// <summary>
        /// Constant AfSouth1 for CloudWatchRegion
        /// </summary>
        public static readonly CloudWatchRegion AfSouth1 = new CloudWatchRegion("af-south-1");

        /// <summary>
        /// Constant ApEast1 for CloudWatchRegion
        /// </summary>
        public static readonly CloudWatchRegion ApEast1 = new CloudWatchRegion("ap-east-1");

        /// <summary>
        /// Constant ApEast2 for CloudWatchRegion
        /// </summary>
        public static readonly CloudWatchRegion ApEast2 = new CloudWatchRegion("ap-east-2");

        /// <summary>
        /// Constant ApNortheast1 for CloudWatchRegion
        /// </summary>
        public static readonly CloudWatchRegion ApNortheast1 = new CloudWatchRegion("ap-northeast-1");

        /// <summary>
        /// Constant ApNortheast2 for CloudWatchRegion
        /// </summary>
        public static readonly CloudWatchRegion ApNortheast2 = new CloudWatchRegion("ap-northeast-2");

        /// <summary>
        /// Constant ApNortheast3 for CloudWatchRegion
        /// </summary>
        public static readonly CloudWatchRegion ApNortheast3 = new CloudWatchRegion("ap-northeast-3");

        /// <summary>
        /// Constant ApSouth1 for CloudWatchRegion
        /// </summary>
        public static readonly CloudWatchRegion ApSouth1 = new CloudWatchRegion("ap-south-1");

        /// <summary>
        /// Constant ApSouth2 for CloudWatchRegion
        /// </summary>
        public static readonly CloudWatchRegion ApSouth2 = new CloudWatchRegion("ap-south-2");

        /// <summary>
        /// Constant ApSoutheast1 for CloudWatchRegion
        /// </summary>
        public static readonly CloudWatchRegion ApSoutheast1 = new CloudWatchRegion("ap-southeast-1");

        /// <summary>
        /// Constant ApSoutheast2 for CloudWatchRegion
        /// </summary>
        public static readonly CloudWatchRegion ApSoutheast2 = new CloudWatchRegion("ap-southeast-2");

        /// <summary>
        /// Constant ApSoutheast3 for CloudWatchRegion
        /// </summary>
        public static readonly CloudWatchRegion ApSoutheast3 = new CloudWatchRegion("ap-southeast-3");

        /// <summary>
        /// Constant ApSoutheast4 for CloudWatchRegion
        /// </summary>
        public static readonly CloudWatchRegion ApSoutheast4 = new CloudWatchRegion("ap-southeast-4");

        /// <summary>
        /// Constant ApSoutheast5 for CloudWatchRegion
        /// </summary>
        public static readonly CloudWatchRegion ApSoutheast5 = new CloudWatchRegion("ap-southeast-5");

        /// <summary>
        /// Constant ApSoutheast6 for CloudWatchRegion
        /// </summary>
        public static readonly CloudWatchRegion ApSoutheast6 = new CloudWatchRegion("ap-southeast-6");

        /// <summary>
        /// Constant ApSoutheast7 for CloudWatchRegion
        /// </summary>
        public static readonly CloudWatchRegion ApSoutheast7 = new CloudWatchRegion("ap-southeast-7");

        /// <summary>
        /// Constant CaCentral1 for CloudWatchRegion
        /// </summary>
        public static readonly CloudWatchRegion CaCentral1 = new CloudWatchRegion("ca-central-1");

        /// <summary>
        /// Constant CaWest1 for CloudWatchRegion
        /// </summary>
        public static readonly CloudWatchRegion CaWest1 = new CloudWatchRegion("ca-west-1");

        /// <summary>
        /// Constant CnNorth1 for CloudWatchRegion
        /// </summary>
        public static readonly CloudWatchRegion CnNorth1 = new CloudWatchRegion("cn-north-1");

        /// <summary>
        /// Constant CnNorthwest1 for CloudWatchRegion
        /// </summary>
        public static readonly CloudWatchRegion CnNorthwest1 = new CloudWatchRegion("cn-northwest-1");

        /// <summary>
        /// Constant EuCentral1 for CloudWatchRegion
        /// </summary>
        public static readonly CloudWatchRegion EuCentral1 = new CloudWatchRegion("eu-central-1");

        /// <summary>
        /// Constant EuCentral2 for CloudWatchRegion
        /// </summary>
        public static readonly CloudWatchRegion EuCentral2 = new CloudWatchRegion("eu-central-2");

        /// <summary>
        /// Constant EuIsoeWest1 for CloudWatchRegion
        /// </summary>
        public static readonly CloudWatchRegion EuIsoeWest1 = new CloudWatchRegion("eu-isoe-west-1");

        /// <summary>
        /// Constant EuNorth1 for CloudWatchRegion
        /// </summary>
        public static readonly CloudWatchRegion EuNorth1 = new CloudWatchRegion("eu-north-1");

        /// <summary>
        /// Constant EuSouth1 for CloudWatchRegion
        /// </summary>
        public static readonly CloudWatchRegion EuSouth1 = new CloudWatchRegion("eu-south-1");

        /// <summary>
        /// Constant EuSouth2 for CloudWatchRegion
        /// </summary>
        public static readonly CloudWatchRegion EuSouth2 = new CloudWatchRegion("eu-south-2");

        /// <summary>
        /// Constant EuWest1 for CloudWatchRegion
        /// </summary>
        public static readonly CloudWatchRegion EuWest1 = new CloudWatchRegion("eu-west-1");

        /// <summary>
        /// Constant EuWest2 for CloudWatchRegion
        /// </summary>
        public static readonly CloudWatchRegion EuWest2 = new CloudWatchRegion("eu-west-2");

        /// <summary>
        /// Constant EuWest3 for CloudWatchRegion
        /// </summary>
        public static readonly CloudWatchRegion EuWest3 = new CloudWatchRegion("eu-west-3");

        /// <summary>
        /// Constant EuscDeEast1 for CloudWatchRegion
        /// </summary>
        public static readonly CloudWatchRegion EuscDeEast1 = new CloudWatchRegion("eusc-de-east-1");

        /// <summary>
        /// Constant IlCentral1 for CloudWatchRegion
        /// </summary>
        public static readonly CloudWatchRegion IlCentral1 = new CloudWatchRegion("il-central-1");

        /// <summary>
        /// Constant MeCentral1 for CloudWatchRegion
        /// </summary>
        public static readonly CloudWatchRegion MeCentral1 = new CloudWatchRegion("me-central-1");

        /// <summary>
        /// Constant MeSouth1 for CloudWatchRegion
        /// </summary>
        public static readonly CloudWatchRegion MeSouth1 = new CloudWatchRegion("me-south-1");

        /// <summary>
        /// Constant MxCentral1 for CloudWatchRegion
        /// </summary>
        public static readonly CloudWatchRegion MxCentral1 = new CloudWatchRegion("mx-central-1");

        /// <summary>
        /// Constant SaEast1 for CloudWatchRegion
        /// </summary>
        public static readonly CloudWatchRegion SaEast1 = new CloudWatchRegion("sa-east-1");

        /// <summary>
        /// Constant SaWest1 for CloudWatchRegion
        /// </summary>
        public static readonly CloudWatchRegion SaWest1 = new CloudWatchRegion("sa-west-1");

        /// <summary>
        /// Constant UsEast1 for CloudWatchRegion
        /// </summary>
        public static readonly CloudWatchRegion UsEast1 = new CloudWatchRegion("us-east-1");

        /// <summary>
        /// Constant UsEast2 for CloudWatchRegion
        /// </summary>
        public static readonly CloudWatchRegion UsEast2 = new CloudWatchRegion("us-east-2");

        /// <summary>
        /// Constant UsGovEast1 for CloudWatchRegion
        /// </summary>
        public static readonly CloudWatchRegion UsGovEast1 = new CloudWatchRegion("us-gov-east-1");

        /// <summary>
        /// Constant UsGovWest1 for CloudWatchRegion
        /// </summary>
        public static readonly CloudWatchRegion UsGovWest1 = new CloudWatchRegion("us-gov-west-1");

        /// <summary>
        /// Constant UsIsoEast1 for CloudWatchRegion
        /// </summary>
        public static readonly CloudWatchRegion UsIsoEast1 = new CloudWatchRegion("us-iso-east-1");

        /// <summary>
        /// Constant UsIsoWest1 for CloudWatchRegion
        /// </summary>
        public static readonly CloudWatchRegion UsIsoWest1 = new CloudWatchRegion("us-iso-west-1");

        /// <summary>
        /// Constant UsIsobEast1 for CloudWatchRegion
        /// </summary>
        public static readonly CloudWatchRegion UsIsobEast1 = new CloudWatchRegion("us-isob-east-1");

        /// <summary>
        /// Constant UsIsobWest1 for CloudWatchRegion
        /// </summary>
        public static readonly CloudWatchRegion UsIsobWest1 = new CloudWatchRegion("us-isob-west-1");

        /// <summary>
        /// Constant UsIsofEast1 for CloudWatchRegion
        /// </summary>
        public static readonly CloudWatchRegion UsIsofEast1 = new CloudWatchRegion("us-isof-east-1");

        /// <summary>
        /// Constant UsIsofSouth1 for CloudWatchRegion
        /// </summary>
        public static readonly CloudWatchRegion UsIsofSouth1 = new CloudWatchRegion("us-isof-south-1");

        /// <summary>
        /// Constant UsWest1 for CloudWatchRegion
        /// </summary>
        public static readonly CloudWatchRegion UsWest1 = new CloudWatchRegion("us-west-1");

        /// <summary>
        /// Constant UsWest2 for CloudWatchRegion
        /// </summary>
        public static readonly CloudWatchRegion UsWest2 = new CloudWatchRegion("us-west-2");

        /// <summary>
        /// Constructs a custom CloudWatchRegion for a value not among the defined constants.
        /// </summary>
        public CloudWatchRegion(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static CloudWatchRegion FindValue(string value)
        {
            return FindValue<CloudWatchRegion>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator CloudWatchRegion(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ComparisonOperator.
    /// </summary>
    public class ComparisonOperator : ConstantClass
    {
        /// <summary>
        /// Constant GreaterThanOrEqualToThreshold for ComparisonOperator
        /// </summary>
        public static readonly ComparisonOperator GreaterThanOrEqualToThreshold = new ComparisonOperator("GreaterThanOrEqualToThreshold");

        /// <summary>
        /// Constant GreaterThanThreshold for ComparisonOperator
        /// </summary>
        public static readonly ComparisonOperator GreaterThanThreshold = new ComparisonOperator("GreaterThanThreshold");

        /// <summary>
        /// Constant LessThanOrEqualToThreshold for ComparisonOperator
        /// </summary>
        public static readonly ComparisonOperator LessThanOrEqualToThreshold = new ComparisonOperator("LessThanOrEqualToThreshold");

        /// <summary>
        /// Constant LessThanThreshold for ComparisonOperator
        /// </summary>
        public static readonly ComparisonOperator LessThanThreshold = new ComparisonOperator("LessThanThreshold");

        /// <summary>
        /// Constructs a custom ComparisonOperator for a value not among the defined constants.
        /// </summary>
        public ComparisonOperator(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ComparisonOperator FindValue(string value)
        {
            return FindValue<ComparisonOperator>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ComparisonOperator(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type EndpointType.
    /// </summary>
    public class EndpointType : ConstantClass
    {
        /// <summary>
        /// Constant PRIVATE for EndpointType
        /// </summary>
        public static readonly EndpointType PRIVATE = new EndpointType("PRIVATE");

        /// <summary>
        /// Constant PUBLIC for EndpointType
        /// </summary>
        public static readonly EndpointType PUBLIC = new EndpointType("PUBLIC");

        /// <summary>
        /// Constructs a custom EndpointType for a value not among the defined constants.
        /// </summary>
        public EndpointType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static EndpointType FindValue(string value)
        {
            return FindValue<EndpointType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator EndpointType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type FeatureEnablement.
    /// </summary>
    public class FeatureEnablement : ConstantClass
    {
        /// <summary>
        /// Constant DISABLED for FeatureEnablement
        /// </summary>
        public static readonly FeatureEnablement DISABLED = new FeatureEnablement("DISABLED");

        /// <summary>
        /// Constant ENABLED for FeatureEnablement
        /// </summary>
        public static readonly FeatureEnablement ENABLED = new FeatureEnablement("ENABLED");

        /// <summary>
        /// Constructs a custom FeatureEnablement for a value not among the defined constants.
        /// </summary>
        public FeatureEnablement(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static FeatureEnablement FindValue(string value)
        {
            return FindValue<FeatureEnablement>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator FeatureEnablement(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type FeatureStatus.
    /// </summary>
    public class FeatureStatus : ConstantClass
    {
        /// <summary>
        /// Constant DISABLED for FeatureStatus
        /// </summary>
        public static readonly FeatureStatus DISABLED = new FeatureStatus("DISABLED");

        /// <summary>
        /// Constant DISABLING for FeatureStatus
        /// </summary>
        public static readonly FeatureStatus DISABLING = new FeatureStatus("DISABLING");

        /// <summary>
        /// Constant ENABLED for FeatureStatus
        /// </summary>
        public static readonly FeatureStatus ENABLED = new FeatureStatus("ENABLED");

        /// <summary>
        /// Constant ENABLING for FeatureStatus
        /// </summary>
        public static readonly FeatureStatus ENABLING = new FeatureStatus("ENABLING");

        /// <summary>
        /// Constructs a custom FeatureStatus for a value not among the defined constants.
        /// </summary>
        public FeatureStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static FeatureStatus FindValue(string value)
        {
            return FindValue<FeatureStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator FeatureStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type HealthCheckRegion.
    /// </summary>
    public class HealthCheckRegion : ConstantClass
    {
        /// <summary>
        /// Constant ApNortheast1 for HealthCheckRegion
        /// </summary>
        public static readonly HealthCheckRegion ApNortheast1 = new HealthCheckRegion("ap-northeast-1");

        /// <summary>
        /// Constant ApSoutheast1 for HealthCheckRegion
        /// </summary>
        public static readonly HealthCheckRegion ApSoutheast1 = new HealthCheckRegion("ap-southeast-1");

        /// <summary>
        /// Constant ApSoutheast2 for HealthCheckRegion
        /// </summary>
        public static readonly HealthCheckRegion ApSoutheast2 = new HealthCheckRegion("ap-southeast-2");

        /// <summary>
        /// Constant EuWest1 for HealthCheckRegion
        /// </summary>
        public static readonly HealthCheckRegion EuWest1 = new HealthCheckRegion("eu-west-1");

        /// <summary>
        /// Constant SaEast1 for HealthCheckRegion
        /// </summary>
        public static readonly HealthCheckRegion SaEast1 = new HealthCheckRegion("sa-east-1");

        /// <summary>
        /// Constant UsEast1 for HealthCheckRegion
        /// </summary>
        public static readonly HealthCheckRegion UsEast1 = new HealthCheckRegion("us-east-1");

        /// <summary>
        /// Constant UsWest1 for HealthCheckRegion
        /// </summary>
        public static readonly HealthCheckRegion UsWest1 = new HealthCheckRegion("us-west-1");

        /// <summary>
        /// Constant UsWest2 for HealthCheckRegion
        /// </summary>
        public static readonly HealthCheckRegion UsWest2 = new HealthCheckRegion("us-west-2");

        /// <summary>
        /// Constructs a custom HealthCheckRegion for a value not among the defined constants.
        /// </summary>
        public HealthCheckRegion(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static HealthCheckRegion FindValue(string value)
        {
            return FindValue<HealthCheckRegion>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator HealthCheckRegion(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type HealthCheckSourceStatus.
    /// </summary>
    public class HealthCheckSourceStatus : ConstantClass
    {
        /// <summary>
        /// Constant CREATE_COMPLETED for HealthCheckSourceStatus
        /// </summary>
        public static readonly HealthCheckSourceStatus CREATE_COMPLETED = new HealthCheckSourceStatus("CREATE_COMPLETED");

        /// <summary>
        /// Constant CREATE_FAILED for HealthCheckSourceStatus
        /// </summary>
        public static readonly HealthCheckSourceStatus CREATE_FAILED = new HealthCheckSourceStatus("CREATE_FAILED");

        /// <summary>
        /// Constant CREATE_IN_PROGRESS for HealthCheckSourceStatus
        /// </summary>
        public static readonly HealthCheckSourceStatus CREATE_IN_PROGRESS = new HealthCheckSourceStatus("CREATE_IN_PROGRESS");

        /// <summary>
        /// Constant CREATE_PENDING for HealthCheckSourceStatus
        /// </summary>
        public static readonly HealthCheckSourceStatus CREATE_PENDING = new HealthCheckSourceStatus("CREATE_PENDING");

        /// <summary>
        /// Constant DELETE_COMPLETED for HealthCheckSourceStatus
        /// </summary>
        public static readonly HealthCheckSourceStatus DELETE_COMPLETED = new HealthCheckSourceStatus("DELETE_COMPLETED");

        /// <summary>
        /// Constant DELETE_FAILED for HealthCheckSourceStatus
        /// </summary>
        public static readonly HealthCheckSourceStatus DELETE_FAILED = new HealthCheckSourceStatus("DELETE_FAILED");

        /// <summary>
        /// Constant DELETE_IN_PROGRESS for HealthCheckSourceStatus
        /// </summary>
        public static readonly HealthCheckSourceStatus DELETE_IN_PROGRESS = new HealthCheckSourceStatus("DELETE_IN_PROGRESS");

        /// <summary>
        /// Constant DELETE_PENDING for HealthCheckSourceStatus
        /// </summary>
        public static readonly HealthCheckSourceStatus DELETE_PENDING = new HealthCheckSourceStatus("DELETE_PENDING");

        /// <summary>
        /// Constructs a custom HealthCheckSourceStatus for a value not among the defined constants.
        /// </summary>
        public HealthCheckSourceStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static HealthCheckSourceStatus FindValue(string value)
        {
            return FindValue<HealthCheckSourceStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator HealthCheckSourceStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type HealthCheckSourceStatusReasonCode.
    /// </summary>
    public class HealthCheckSourceStatusReasonCode : ConstantClass
    {
        /// <summary>
        /// Constant EC2_LIMIT_EXCEEDED for HealthCheckSourceStatusReasonCode
        /// </summary>
        public static readonly HealthCheckSourceStatusReasonCode EC2_LIMIT_EXCEEDED = new HealthCheckSourceStatusReasonCode("EC2_LIMIT_EXCEEDED");

        /// <summary>
        /// Constant INSUFFICIENT_SUBNET_IPS for HealthCheckSourceStatusReasonCode
        /// </summary>
        public static readonly HealthCheckSourceStatusReasonCode INSUFFICIENT_SUBNET_IPS = new HealthCheckSourceStatusReasonCode("INSUFFICIENT_SUBNET_IPS");

        /// <summary>
        /// Constant INTERNAL_ERROR for HealthCheckSourceStatusReasonCode
        /// </summary>
        public static readonly HealthCheckSourceStatusReasonCode INTERNAL_ERROR = new HealthCheckSourceStatusReasonCode("INTERNAL_ERROR");

        /// <summary>
        /// Constant INVALID_CONFIGURATION for HealthCheckSourceStatusReasonCode
        /// </summary>
        public static readonly HealthCheckSourceStatusReasonCode INVALID_CONFIGURATION = new HealthCheckSourceStatusReasonCode("INVALID_CONFIGURATION");

        /// <summary>
        /// Constant INVALID_SECURITY_GROUP for HealthCheckSourceStatusReasonCode
        /// </summary>
        public static readonly HealthCheckSourceStatusReasonCode INVALID_SECURITY_GROUP = new HealthCheckSourceStatusReasonCode("INVALID_SECURITY_GROUP");

        /// <summary>
        /// Constant INVALID_SUBNET for HealthCheckSourceStatusReasonCode
        /// </summary>
        public static readonly HealthCheckSourceStatusReasonCode INVALID_SUBNET = new HealthCheckSourceStatusReasonCode("INVALID_SUBNET");

        /// <summary>
        /// Constant SLR_MISSING_OR_NOT_ASSUMABLE for HealthCheckSourceStatusReasonCode
        /// </summary>
        public static readonly HealthCheckSourceStatusReasonCode SLR_MISSING_OR_NOT_ASSUMABLE = new HealthCheckSourceStatusReasonCode("SLR_MISSING_OR_NOT_ASSUMABLE");

        /// <summary>
        /// Constructs a custom HealthCheckSourceStatusReasonCode for a value not among the defined constants.
        /// </summary>
        public HealthCheckSourceStatusReasonCode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static HealthCheckSourceStatusReasonCode FindValue(string value)
        {
            return FindValue<HealthCheckSourceStatusReasonCode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator HealthCheckSourceStatusReasonCode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type HealthCheckType.
    /// </summary>
    public class HealthCheckType : ConstantClass
    {
        /// <summary>
        /// Constant CALCULATED for HealthCheckType
        /// </summary>
        public static readonly HealthCheckType CALCULATED = new HealthCheckType("CALCULATED");

        /// <summary>
        /// Constant CLOUDWATCH_METRIC for HealthCheckType
        /// </summary>
        public static readonly HealthCheckType CLOUDWATCH_METRIC = new HealthCheckType("CLOUDWATCH_METRIC");

        /// <summary>
        /// Constant HTTP for HealthCheckType
        /// </summary>
        public static readonly HealthCheckType HTTP = new HealthCheckType("HTTP");

        /// <summary>
        /// Constant HTTPS for HealthCheckType
        /// </summary>
        public static readonly HealthCheckType HTTPS = new HealthCheckType("HTTPS");

        /// <summary>
        /// Constant HTTPS_STR_MATCH for HealthCheckType
        /// </summary>
        public static readonly HealthCheckType HTTPS_STR_MATCH = new HealthCheckType("HTTPS_STR_MATCH");

        /// <summary>
        /// Constant HTTP_STR_MATCH for HealthCheckType
        /// </summary>
        public static readonly HealthCheckType HTTP_STR_MATCH = new HealthCheckType("HTTP_STR_MATCH");

        /// <summary>
        /// Constant RECOVERY_CONTROL for HealthCheckType
        /// </summary>
        public static readonly HealthCheckType RECOVERY_CONTROL = new HealthCheckType("RECOVERY_CONTROL");

        /// <summary>
        /// Constant TCP for HealthCheckType
        /// </summary>
        public static readonly HealthCheckType TCP = new HealthCheckType("TCP");

        /// <summary>
        /// Constructs a custom HealthCheckType for a value not among the defined constants.
        /// </summary>
        public HealthCheckType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static HealthCheckType FindValue(string value)
        {
            return FindValue<HealthCheckType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator HealthCheckType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type HostedZoneLimitType.
    /// </summary>
    public class HostedZoneLimitType : ConstantClass
    {
        /// <summary>
        /// Constant MAX_RRSETS_BY_ZONE for HostedZoneLimitType
        /// </summary>
        public static readonly HostedZoneLimitType MAX_RRSETS_BY_ZONE = new HostedZoneLimitType("MAX_RRSETS_BY_ZONE");

        /// <summary>
        /// Constant MAX_VPCS_ASSOCIATED_BY_ZONE for HostedZoneLimitType
        /// </summary>
        public static readonly HostedZoneLimitType MAX_VPCS_ASSOCIATED_BY_ZONE = new HostedZoneLimitType("MAX_VPCS_ASSOCIATED_BY_ZONE");

        /// <summary>
        /// Constructs a custom HostedZoneLimitType for a value not among the defined constants.
        /// </summary>
        public HostedZoneLimitType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static HostedZoneLimitType FindValue(string value)
        {
            return FindValue<HostedZoneLimitType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator HostedZoneLimitType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type HostedZoneTier.
    /// </summary>
    public class HostedZoneTier : ConstantClass
    {
        /// <summary>
        /// Constant ADVANCED for HostedZoneTier
        /// </summary>
        public static readonly HostedZoneTier ADVANCED = new HostedZoneTier("ADVANCED");

        /// <summary>
        /// Constant STANDARD for HostedZoneTier
        /// </summary>
        public static readonly HostedZoneTier STANDARD = new HostedZoneTier("STANDARD");

        /// <summary>
        /// Constructs a custom HostedZoneTier for a value not among the defined constants.
        /// </summary>
        public HostedZoneTier(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static HostedZoneTier FindValue(string value)
        {
            return FindValue<HostedZoneTier>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator HostedZoneTier(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type HostedZoneType.
    /// </summary>
    public class HostedZoneType : ConstantClass
    {
        /// <summary>
        /// Constant PrivateHostedZone for HostedZoneType
        /// </summary>
        public static readonly HostedZoneType PrivateHostedZone = new HostedZoneType("PrivateHostedZone");

        /// <summary>
        /// Constructs a custom HostedZoneType for a value not among the defined constants.
        /// </summary>
        public HostedZoneType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static HostedZoneType FindValue(string value)
        {
            return FindValue<HostedZoneType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator HostedZoneType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type InsufficientDataHealthStatus.
    /// </summary>
    public class InsufficientDataHealthStatus : ConstantClass
    {
        /// <summary>
        /// Constant Healthy for InsufficientDataHealthStatus
        /// </summary>
        public static readonly InsufficientDataHealthStatus Healthy = new InsufficientDataHealthStatus("Healthy");

        /// <summary>
        /// Constant LastKnownStatus for InsufficientDataHealthStatus
        /// </summary>
        public static readonly InsufficientDataHealthStatus LastKnownStatus = new InsufficientDataHealthStatus("LastKnownStatus");

        /// <summary>
        /// Constant Unhealthy for InsufficientDataHealthStatus
        /// </summary>
        public static readonly InsufficientDataHealthStatus Unhealthy = new InsufficientDataHealthStatus("Unhealthy");

        /// <summary>
        /// Constructs a custom InsufficientDataHealthStatus for a value not among the defined constants.
        /// </summary>
        public InsufficientDataHealthStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static InsufficientDataHealthStatus FindValue(string value)
        {
            return FindValue<InsufficientDataHealthStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator InsufficientDataHealthStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type RRType.
    /// </summary>
    public class RRType : ConstantClass
    {
        /// <summary>
        /// Constant A for RRType
        /// </summary>
        public static readonly RRType A = new RRType("A");

        /// <summary>
        /// Constant AAAA for RRType
        /// </summary>
        public static readonly RRType AAAA = new RRType("AAAA");

        /// <summary>
        /// Constant CAA for RRType
        /// </summary>
        public static readonly RRType CAA = new RRType("CAA");

        /// <summary>
        /// Constant CNAME for RRType
        /// </summary>
        public static readonly RRType CNAME = new RRType("CNAME");

        /// <summary>
        /// Constant DS for RRType
        /// </summary>
        public static readonly RRType DS = new RRType("DS");

        /// <summary>
        /// Constant HTTPS for RRType
        /// </summary>
        public static readonly RRType HTTPS = new RRType("HTTPS");

        /// <summary>
        /// Constant MX for RRType
        /// </summary>
        public static readonly RRType MX = new RRType("MX");

        /// <summary>
        /// Constant NAPTR for RRType
        /// </summary>
        public static readonly RRType NAPTR = new RRType("NAPTR");

        /// <summary>
        /// Constant NS for RRType
        /// </summary>
        public static readonly RRType NS = new RRType("NS");

        /// <summary>
        /// Constant PTR for RRType
        /// </summary>
        public static readonly RRType PTR = new RRType("PTR");

        /// <summary>
        /// Constant SOA for RRType
        /// </summary>
        public static readonly RRType SOA = new RRType("SOA");

        /// <summary>
        /// Constant SPF for RRType
        /// </summary>
        public static readonly RRType SPF = new RRType("SPF");

        /// <summary>
        /// Constant SRV for RRType
        /// </summary>
        public static readonly RRType SRV = new RRType("SRV");

        /// <summary>
        /// Constant SSHFP for RRType
        /// </summary>
        public static readonly RRType SSHFP = new RRType("SSHFP");

        /// <summary>
        /// Constant SVCB for RRType
        /// </summary>
        public static readonly RRType SVCB = new RRType("SVCB");

        /// <summary>
        /// Constant TLSA for RRType
        /// </summary>
        public static readonly RRType TLSA = new RRType("TLSA");

        /// <summary>
        /// Constant TXT for RRType
        /// </summary>
        public static readonly RRType TXT = new RRType("TXT");

        /// <summary>
        /// Constructs a custom RRType for a value not among the defined constants.
        /// </summary>
        public RRType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RRType FindValue(string value)
        {
            return FindValue<RRType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RRType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ResettableElementName.
    /// </summary>
    public class ResettableElementName : ConstantClass
    {
        /// <summary>
        /// Constant ChildHealthChecks for ResettableElementName
        /// </summary>
        public static readonly ResettableElementName ChildHealthChecks = new ResettableElementName("ChildHealthChecks");

        /// <summary>
        /// Constant FullyQualifiedDomainName for ResettableElementName
        /// </summary>
        public static readonly ResettableElementName FullyQualifiedDomainName = new ResettableElementName("FullyQualifiedDomainName");

        /// <summary>
        /// Constant Regions for ResettableElementName
        /// </summary>
        public static readonly ResettableElementName Regions = new ResettableElementName("Regions");

        /// <summary>
        /// Constant ResourcePath for ResettableElementName
        /// </summary>
        public static readonly ResettableElementName ResourcePath = new ResettableElementName("ResourcePath");

        /// <summary>
        /// Constructs a custom ResettableElementName for a value not among the defined constants.
        /// </summary>
        public ResettableElementName(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ResettableElementName FindValue(string value)
        {
            return FindValue<ResettableElementName>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ResettableElementName(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ResourceRecordSetFailover.
    /// </summary>
    public class ResourceRecordSetFailover : ConstantClass
    {
        /// <summary>
        /// Constant PRIMARY for ResourceRecordSetFailover
        /// </summary>
        public static readonly ResourceRecordSetFailover PRIMARY = new ResourceRecordSetFailover("PRIMARY");

        /// <summary>
        /// Constant SECONDARY for ResourceRecordSetFailover
        /// </summary>
        public static readonly ResourceRecordSetFailover SECONDARY = new ResourceRecordSetFailover("SECONDARY");

        /// <summary>
        /// Constructs a custom ResourceRecordSetFailover for a value not among the defined constants.
        /// </summary>
        public ResourceRecordSetFailover(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ResourceRecordSetFailover FindValue(string value)
        {
            return FindValue<ResourceRecordSetFailover>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ResourceRecordSetFailover(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ResourceRecordSetRegion.
    /// </summary>
    public class ResourceRecordSetRegion : ConstantClass
    {
        /// <summary>
        /// Constant AfSouth1 for ResourceRecordSetRegion
        /// </summary>
        public static readonly ResourceRecordSetRegion AfSouth1 = new ResourceRecordSetRegion("af-south-1");

        /// <summary>
        /// Constant ApEast1 for ResourceRecordSetRegion
        /// </summary>
        public static readonly ResourceRecordSetRegion ApEast1 = new ResourceRecordSetRegion("ap-east-1");

        /// <summary>
        /// Constant ApEast2 for ResourceRecordSetRegion
        /// </summary>
        public static readonly ResourceRecordSetRegion ApEast2 = new ResourceRecordSetRegion("ap-east-2");

        /// <summary>
        /// Constant ApNortheast1 for ResourceRecordSetRegion
        /// </summary>
        public static readonly ResourceRecordSetRegion ApNortheast1 = new ResourceRecordSetRegion("ap-northeast-1");

        /// <summary>
        /// Constant ApNortheast2 for ResourceRecordSetRegion
        /// </summary>
        public static readonly ResourceRecordSetRegion ApNortheast2 = new ResourceRecordSetRegion("ap-northeast-2");

        /// <summary>
        /// Constant ApNortheast3 for ResourceRecordSetRegion
        /// </summary>
        public static readonly ResourceRecordSetRegion ApNortheast3 = new ResourceRecordSetRegion("ap-northeast-3");

        /// <summary>
        /// Constant ApSouth1 for ResourceRecordSetRegion
        /// </summary>
        public static readonly ResourceRecordSetRegion ApSouth1 = new ResourceRecordSetRegion("ap-south-1");

        /// <summary>
        /// Constant ApSouth2 for ResourceRecordSetRegion
        /// </summary>
        public static readonly ResourceRecordSetRegion ApSouth2 = new ResourceRecordSetRegion("ap-south-2");

        /// <summary>
        /// Constant ApSoutheast1 for ResourceRecordSetRegion
        /// </summary>
        public static readonly ResourceRecordSetRegion ApSoutheast1 = new ResourceRecordSetRegion("ap-southeast-1");

        /// <summary>
        /// Constant ApSoutheast2 for ResourceRecordSetRegion
        /// </summary>
        public static readonly ResourceRecordSetRegion ApSoutheast2 = new ResourceRecordSetRegion("ap-southeast-2");

        /// <summary>
        /// Constant ApSoutheast3 for ResourceRecordSetRegion
        /// </summary>
        public static readonly ResourceRecordSetRegion ApSoutheast3 = new ResourceRecordSetRegion("ap-southeast-3");

        /// <summary>
        /// Constant ApSoutheast4 for ResourceRecordSetRegion
        /// </summary>
        public static readonly ResourceRecordSetRegion ApSoutheast4 = new ResourceRecordSetRegion("ap-southeast-4");

        /// <summary>
        /// Constant ApSoutheast5 for ResourceRecordSetRegion
        /// </summary>
        public static readonly ResourceRecordSetRegion ApSoutheast5 = new ResourceRecordSetRegion("ap-southeast-5");

        /// <summary>
        /// Constant ApSoutheast6 for ResourceRecordSetRegion
        /// </summary>
        public static readonly ResourceRecordSetRegion ApSoutheast6 = new ResourceRecordSetRegion("ap-southeast-6");

        /// <summary>
        /// Constant ApSoutheast7 for ResourceRecordSetRegion
        /// </summary>
        public static readonly ResourceRecordSetRegion ApSoutheast7 = new ResourceRecordSetRegion("ap-southeast-7");

        /// <summary>
        /// Constant CaCentral1 for ResourceRecordSetRegion
        /// </summary>
        public static readonly ResourceRecordSetRegion CaCentral1 = new ResourceRecordSetRegion("ca-central-1");

        /// <summary>
        /// Constant CaWest1 for ResourceRecordSetRegion
        /// </summary>
        public static readonly ResourceRecordSetRegion CaWest1 = new ResourceRecordSetRegion("ca-west-1");

        /// <summary>
        /// Constant CnNorth1 for ResourceRecordSetRegion
        /// </summary>
        public static readonly ResourceRecordSetRegion CnNorth1 = new ResourceRecordSetRegion("cn-north-1");

        /// <summary>
        /// Constant CnNorthwest1 for ResourceRecordSetRegion
        /// </summary>
        public static readonly ResourceRecordSetRegion CnNorthwest1 = new ResourceRecordSetRegion("cn-northwest-1");

        /// <summary>
        /// Constant EuCentral1 for ResourceRecordSetRegion
        /// </summary>
        public static readonly ResourceRecordSetRegion EuCentral1 = new ResourceRecordSetRegion("eu-central-1");

        /// <summary>
        /// Constant EuCentral2 for ResourceRecordSetRegion
        /// </summary>
        public static readonly ResourceRecordSetRegion EuCentral2 = new ResourceRecordSetRegion("eu-central-2");

        /// <summary>
        /// Constant EuNorth1 for ResourceRecordSetRegion
        /// </summary>
        public static readonly ResourceRecordSetRegion EuNorth1 = new ResourceRecordSetRegion("eu-north-1");

        /// <summary>
        /// Constant EuSouth1 for ResourceRecordSetRegion
        /// </summary>
        public static readonly ResourceRecordSetRegion EuSouth1 = new ResourceRecordSetRegion("eu-south-1");

        /// <summary>
        /// Constant EuSouth2 for ResourceRecordSetRegion
        /// </summary>
        public static readonly ResourceRecordSetRegion EuSouth2 = new ResourceRecordSetRegion("eu-south-2");

        /// <summary>
        /// Constant EuWest1 for ResourceRecordSetRegion
        /// </summary>
        public static readonly ResourceRecordSetRegion EuWest1 = new ResourceRecordSetRegion("eu-west-1");

        /// <summary>
        /// Constant EuWest2 for ResourceRecordSetRegion
        /// </summary>
        public static readonly ResourceRecordSetRegion EuWest2 = new ResourceRecordSetRegion("eu-west-2");

        /// <summary>
        /// Constant EuWest3 for ResourceRecordSetRegion
        /// </summary>
        public static readonly ResourceRecordSetRegion EuWest3 = new ResourceRecordSetRegion("eu-west-3");

        /// <summary>
        /// Constant EuscDeEast1 for ResourceRecordSetRegion
        /// </summary>
        public static readonly ResourceRecordSetRegion EuscDeEast1 = new ResourceRecordSetRegion("eusc-de-east-1");

        /// <summary>
        /// Constant IlCentral1 for ResourceRecordSetRegion
        /// </summary>
        public static readonly ResourceRecordSetRegion IlCentral1 = new ResourceRecordSetRegion("il-central-1");

        /// <summary>
        /// Constant MeCentral1 for ResourceRecordSetRegion
        /// </summary>
        public static readonly ResourceRecordSetRegion MeCentral1 = new ResourceRecordSetRegion("me-central-1");

        /// <summary>
        /// Constant MeSouth1 for ResourceRecordSetRegion
        /// </summary>
        public static readonly ResourceRecordSetRegion MeSouth1 = new ResourceRecordSetRegion("me-south-1");

        /// <summary>
        /// Constant MxCentral1 for ResourceRecordSetRegion
        /// </summary>
        public static readonly ResourceRecordSetRegion MxCentral1 = new ResourceRecordSetRegion("mx-central-1");

        /// <summary>
        /// Constant SaEast1 for ResourceRecordSetRegion
        /// </summary>
        public static readonly ResourceRecordSetRegion SaEast1 = new ResourceRecordSetRegion("sa-east-1");

        /// <summary>
        /// Constant SaWest1 for ResourceRecordSetRegion
        /// </summary>
        public static readonly ResourceRecordSetRegion SaWest1 = new ResourceRecordSetRegion("sa-west-1");

        /// <summary>
        /// Constant UsEast1 for ResourceRecordSetRegion
        /// </summary>
        public static readonly ResourceRecordSetRegion UsEast1 = new ResourceRecordSetRegion("us-east-1");

        /// <summary>
        /// Constant UsEast2 for ResourceRecordSetRegion
        /// </summary>
        public static readonly ResourceRecordSetRegion UsEast2 = new ResourceRecordSetRegion("us-east-2");

        /// <summary>
        /// Constant UsGovEast1 for ResourceRecordSetRegion
        /// </summary>
        public static readonly ResourceRecordSetRegion UsGovEast1 = new ResourceRecordSetRegion("us-gov-east-1");

        /// <summary>
        /// Constant UsGovWest1 for ResourceRecordSetRegion
        /// </summary>
        public static readonly ResourceRecordSetRegion UsGovWest1 = new ResourceRecordSetRegion("us-gov-west-1");

        /// <summary>
        /// Constant UsWest1 for ResourceRecordSetRegion
        /// </summary>
        public static readonly ResourceRecordSetRegion UsWest1 = new ResourceRecordSetRegion("us-west-1");

        /// <summary>
        /// Constant UsWest2 for ResourceRecordSetRegion
        /// </summary>
        public static readonly ResourceRecordSetRegion UsWest2 = new ResourceRecordSetRegion("us-west-2");

        /// <summary>
        /// Constructs a custom ResourceRecordSetRegion for a value not among the defined constants.
        /// </summary>
        public ResourceRecordSetRegion(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ResourceRecordSetRegion FindValue(string value)
        {
            return FindValue<ResourceRecordSetRegion>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ResourceRecordSetRegion(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ReusableDelegationSetLimitType.
    /// </summary>
    public class ReusableDelegationSetLimitType : ConstantClass
    {
        /// <summary>
        /// Constant MAX_ZONES_BY_REUSABLE_DELEGATION_SET for ReusableDelegationSetLimitType
        /// </summary>
        public static readonly ReusableDelegationSetLimitType MAX_ZONES_BY_REUSABLE_DELEGATION_SET = new ReusableDelegationSetLimitType("MAX_ZONES_BY_REUSABLE_DELEGATION_SET");

        /// <summary>
        /// Constructs a custom ReusableDelegationSetLimitType for a value not among the defined constants.
        /// </summary>
        public ReusableDelegationSetLimitType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ReusableDelegationSetLimitType FindValue(string value)
        {
            return FindValue<ReusableDelegationSetLimitType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ReusableDelegationSetLimitType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type Statistic.
    /// </summary>
    public class Statistic : ConstantClass
    {
        /// <summary>
        /// Constant Average for Statistic
        /// </summary>
        public static readonly Statistic Average = new Statistic("Average");

        /// <summary>
        /// Constant Maximum for Statistic
        /// </summary>
        public static readonly Statistic Maximum = new Statistic("Maximum");

        /// <summary>
        /// Constant Minimum for Statistic
        /// </summary>
        public static readonly Statistic Minimum = new Statistic("Minimum");

        /// <summary>
        /// Constant SampleCount for Statistic
        /// </summary>
        public static readonly Statistic SampleCount = new Statistic("SampleCount");

        /// <summary>
        /// Constant Sum for Statistic
        /// </summary>
        public static readonly Statistic Sum = new Statistic("Sum");

        /// <summary>
        /// Constructs a custom Statistic for a value not among the defined constants.
        /// </summary>
        public Statistic(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static Statistic FindValue(string value)
        {
            return FindValue<Statistic>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator Statistic(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type TagResourceType.
    /// </summary>
    public class TagResourceType : ConstantClass
    {
        /// <summary>
        /// Constant Healthcheck for TagResourceType
        /// </summary>
        public static readonly TagResourceType Healthcheck = new TagResourceType("healthcheck");

        /// <summary>
        /// Constant Healthchecksource for TagResourceType
        /// </summary>
        public static readonly TagResourceType Healthchecksource = new TagResourceType("healthchecksource");

        /// <summary>
        /// Constant Hostedzone for TagResourceType
        /// </summary>
        public static readonly TagResourceType Hostedzone = new TagResourceType("hostedzone");

        /// <summary>
        /// Constructs a custom TagResourceType for a value not among the defined constants.
        /// </summary>
        public TagResourceType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TagResourceType FindValue(string value)
        {
            return FindValue<TagResourceType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TagResourceType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type VPCRegion.
    /// </summary>
    public class VPCRegion : ConstantClass
    {
        /// <summary>
        /// Constant AfSouth1 for VPCRegion
        /// </summary>
        public static readonly VPCRegion AfSouth1 = new VPCRegion("af-south-1");

        /// <summary>
        /// Constant ApEast1 for VPCRegion
        /// </summary>
        public static readonly VPCRegion ApEast1 = new VPCRegion("ap-east-1");

        /// <summary>
        /// Constant ApEast2 for VPCRegion
        /// </summary>
        public static readonly VPCRegion ApEast2 = new VPCRegion("ap-east-2");

        /// <summary>
        /// Constant ApNortheast1 for VPCRegion
        /// </summary>
        public static readonly VPCRegion ApNortheast1 = new VPCRegion("ap-northeast-1");

        /// <summary>
        /// Constant ApNortheast2 for VPCRegion
        /// </summary>
        public static readonly VPCRegion ApNortheast2 = new VPCRegion("ap-northeast-2");

        /// <summary>
        /// Constant ApNortheast3 for VPCRegion
        /// </summary>
        public static readonly VPCRegion ApNortheast3 = new VPCRegion("ap-northeast-3");

        /// <summary>
        /// Constant ApSouth1 for VPCRegion
        /// </summary>
        public static readonly VPCRegion ApSouth1 = new VPCRegion("ap-south-1");

        /// <summary>
        /// Constant ApSouth2 for VPCRegion
        /// </summary>
        public static readonly VPCRegion ApSouth2 = new VPCRegion("ap-south-2");

        /// <summary>
        /// Constant ApSoutheast1 for VPCRegion
        /// </summary>
        public static readonly VPCRegion ApSoutheast1 = new VPCRegion("ap-southeast-1");

        /// <summary>
        /// Constant ApSoutheast2 for VPCRegion
        /// </summary>
        public static readonly VPCRegion ApSoutheast2 = new VPCRegion("ap-southeast-2");

        /// <summary>
        /// Constant ApSoutheast3 for VPCRegion
        /// </summary>
        public static readonly VPCRegion ApSoutheast3 = new VPCRegion("ap-southeast-3");

        /// <summary>
        /// Constant ApSoutheast4 for VPCRegion
        /// </summary>
        public static readonly VPCRegion ApSoutheast4 = new VPCRegion("ap-southeast-4");

        /// <summary>
        /// Constant ApSoutheast5 for VPCRegion
        /// </summary>
        public static readonly VPCRegion ApSoutheast5 = new VPCRegion("ap-southeast-5");

        /// <summary>
        /// Constant ApSoutheast6 for VPCRegion
        /// </summary>
        public static readonly VPCRegion ApSoutheast6 = new VPCRegion("ap-southeast-6");

        /// <summary>
        /// Constant ApSoutheast7 for VPCRegion
        /// </summary>
        public static readonly VPCRegion ApSoutheast7 = new VPCRegion("ap-southeast-7");

        /// <summary>
        /// Constant CaCentral1 for VPCRegion
        /// </summary>
        public static readonly VPCRegion CaCentral1 = new VPCRegion("ca-central-1");

        /// <summary>
        /// Constant CaWest1 for VPCRegion
        /// </summary>
        public static readonly VPCRegion CaWest1 = new VPCRegion("ca-west-1");

        /// <summary>
        /// Constant CnNorth1 for VPCRegion
        /// </summary>
        public static readonly VPCRegion CnNorth1 = new VPCRegion("cn-north-1");

        /// <summary>
        /// Constant CnNorthwest1 for VPCRegion
        /// </summary>
        public static readonly VPCRegion CnNorthwest1 = new VPCRegion("cn-northwest-1");

        /// <summary>
        /// Constant EuCentral1 for VPCRegion
        /// </summary>
        public static readonly VPCRegion EuCentral1 = new VPCRegion("eu-central-1");

        /// <summary>
        /// Constant EuCentral2 for VPCRegion
        /// </summary>
        public static readonly VPCRegion EuCentral2 = new VPCRegion("eu-central-2");

        /// <summary>
        /// Constant EuIsoeWest1 for VPCRegion
        /// </summary>
        public static readonly VPCRegion EuIsoeWest1 = new VPCRegion("eu-isoe-west-1");

        /// <summary>
        /// Constant EuNorth1 for VPCRegion
        /// </summary>
        public static readonly VPCRegion EuNorth1 = new VPCRegion("eu-north-1");

        /// <summary>
        /// Constant EuSouth1 for VPCRegion
        /// </summary>
        public static readonly VPCRegion EuSouth1 = new VPCRegion("eu-south-1");

        /// <summary>
        /// Constant EuSouth2 for VPCRegion
        /// </summary>
        public static readonly VPCRegion EuSouth2 = new VPCRegion("eu-south-2");

        /// <summary>
        /// Constant EuWest1 for VPCRegion
        /// </summary>
        public static readonly VPCRegion EuWest1 = new VPCRegion("eu-west-1");

        /// <summary>
        /// Constant EuWest2 for VPCRegion
        /// </summary>
        public static readonly VPCRegion EuWest2 = new VPCRegion("eu-west-2");

        /// <summary>
        /// Constant EuWest3 for VPCRegion
        /// </summary>
        public static readonly VPCRegion EuWest3 = new VPCRegion("eu-west-3");

        /// <summary>
        /// Constant EuscDeEast1 for VPCRegion
        /// </summary>
        public static readonly VPCRegion EuscDeEast1 = new VPCRegion("eusc-de-east-1");

        /// <summary>
        /// Constant IlCentral1 for VPCRegion
        /// </summary>
        public static readonly VPCRegion IlCentral1 = new VPCRegion("il-central-1");

        /// <summary>
        /// Constant MeCentral1 for VPCRegion
        /// </summary>
        public static readonly VPCRegion MeCentral1 = new VPCRegion("me-central-1");

        /// <summary>
        /// Constant MeSouth1 for VPCRegion
        /// </summary>
        public static readonly VPCRegion MeSouth1 = new VPCRegion("me-south-1");

        /// <summary>
        /// Constant MxCentral1 for VPCRegion
        /// </summary>
        public static readonly VPCRegion MxCentral1 = new VPCRegion("mx-central-1");

        /// <summary>
        /// Constant SaEast1 for VPCRegion
        /// </summary>
        public static readonly VPCRegion SaEast1 = new VPCRegion("sa-east-1");

        /// <summary>
        /// Constant SaWest1 for VPCRegion
        /// </summary>
        public static readonly VPCRegion SaWest1 = new VPCRegion("sa-west-1");

        /// <summary>
        /// Constant UsEast1 for VPCRegion
        /// </summary>
        public static readonly VPCRegion UsEast1 = new VPCRegion("us-east-1");

        /// <summary>
        /// Constant UsEast2 for VPCRegion
        /// </summary>
        public static readonly VPCRegion UsEast2 = new VPCRegion("us-east-2");

        /// <summary>
        /// Constant UsGovEast1 for VPCRegion
        /// </summary>
        public static readonly VPCRegion UsGovEast1 = new VPCRegion("us-gov-east-1");

        /// <summary>
        /// Constant UsGovWest1 for VPCRegion
        /// </summary>
        public static readonly VPCRegion UsGovWest1 = new VPCRegion("us-gov-west-1");

        /// <summary>
        /// Constant UsIsoEast1 for VPCRegion
        /// </summary>
        public static readonly VPCRegion UsIsoEast1 = new VPCRegion("us-iso-east-1");

        /// <summary>
        /// Constant UsIsoWest1 for VPCRegion
        /// </summary>
        public static readonly VPCRegion UsIsoWest1 = new VPCRegion("us-iso-west-1");

        /// <summary>
        /// Constant UsIsobEast1 for VPCRegion
        /// </summary>
        public static readonly VPCRegion UsIsobEast1 = new VPCRegion("us-isob-east-1");

        /// <summary>
        /// Constant UsIsobWest1 for VPCRegion
        /// </summary>
        public static readonly VPCRegion UsIsobWest1 = new VPCRegion("us-isob-west-1");

        /// <summary>
        /// Constant UsIsofEast1 for VPCRegion
        /// </summary>
        public static readonly VPCRegion UsIsofEast1 = new VPCRegion("us-isof-east-1");

        /// <summary>
        /// Constant UsIsofSouth1 for VPCRegion
        /// </summary>
        public static readonly VPCRegion UsIsofSouth1 = new VPCRegion("us-isof-south-1");

        /// <summary>
        /// Constant UsWest1 for VPCRegion
        /// </summary>
        public static readonly VPCRegion UsWest1 = new VPCRegion("us-west-1");

        /// <summary>
        /// Constant UsWest2 for VPCRegion
        /// </summary>
        public static readonly VPCRegion UsWest2 = new VPCRegion("us-west-2");

        /// <summary>
        /// Constructs a custom VPCRegion for a value not among the defined constants.
        /// </summary>
        public VPCRegion(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static VPCRegion FindValue(string value)
        {
            return FindValue<VPCRegion>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator VPCRegion(string value)
        {
            return FindValue(value);
        }
    }
}
