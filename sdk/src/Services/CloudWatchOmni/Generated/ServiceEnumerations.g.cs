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

namespace Amazon.CloudWatchOmni
{
    /// <summary>
    /// Constants used for properties of type AccessGrantPermission.
    /// </summary>
    public class AccessGrantPermission : ConstantClass
    {
        /// <summary>
        /// Constant CUSTOM for AccessGrantPermission
        /// </summary>
        public static readonly AccessGrantPermission CUSTOM = new AccessGrantPermission("CUSTOM");

        /// <summary>
        /// Constant READ for AccessGrantPermission
        /// </summary>
        public static readonly AccessGrantPermission READ = new AccessGrantPermission("READ");

        /// <summary>
        /// Constant READ_WRITE_DELETE for AccessGrantPermission
        /// </summary>
        public static readonly AccessGrantPermission READ_WRITE_DELETE = new AccessGrantPermission("READ_WRITE_DELETE");

        /// <summary>
        /// Constant SPACE_ADMIN for AccessGrantPermission
        /// </summary>
        public static readonly AccessGrantPermission SPACE_ADMIN = new AccessGrantPermission("SPACE_ADMIN");

        /// <summary>
        /// Constructs a custom AccessGrantPermission for a value not among the defined constants.
        /// </summary>
        public AccessGrantPermission(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AccessGrantPermission FindValue(string value)
        {
            return FindValue<AccessGrantPermission>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AccessGrantPermission(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AccessGrantPrincipalType.
    /// </summary>
    public class AccessGrantPrincipalType : ConstantClass
    {
        /// <summary>
        /// Constant ACCESS_PROFILE for AccessGrantPrincipalType
        /// </summary>
        public static readonly AccessGrantPrincipalType ACCESS_PROFILE = new AccessGrantPrincipalType("ACCESS_PROFILE");

        /// <summary>
        /// Constant AGENT for AccessGrantPrincipalType
        /// </summary>
        public static readonly AccessGrantPrincipalType AGENT = new AccessGrantPrincipalType("AGENT");

        /// <summary>
        /// Constant ALERT for AccessGrantPrincipalType
        /// </summary>
        public static readonly AccessGrantPrincipalType ALERT = new AccessGrantPrincipalType("ALERT");

        /// <summary>
        /// Constant IAM_ROLE for AccessGrantPrincipalType
        /// </summary>
        public static readonly AccessGrantPrincipalType IAM_ROLE = new AccessGrantPrincipalType("IAM_ROLE");

        /// <summary>
        /// Constant IAM_ROOT for AccessGrantPrincipalType
        /// </summary>
        public static readonly AccessGrantPrincipalType IAM_ROOT = new AccessGrantPrincipalType("IAM_ROOT");

        /// <summary>
        /// Constant IAM_USER for AccessGrantPrincipalType
        /// </summary>
        public static readonly AccessGrantPrincipalType IAM_USER = new AccessGrantPrincipalType("IAM_USER");

        /// <summary>
        /// Constant IDC_GROUP for AccessGrantPrincipalType
        /// </summary>
        public static readonly AccessGrantPrincipalType IDC_GROUP = new AccessGrantPrincipalType("IDC_GROUP");

        /// <summary>
        /// Constant IDC_USER for AccessGrantPrincipalType
        /// </summary>
        public static readonly AccessGrantPrincipalType IDC_USER = new AccessGrantPrincipalType("IDC_USER");

        /// <summary>
        /// Constant SLO for AccessGrantPrincipalType
        /// </summary>
        public static readonly AccessGrantPrincipalType SLO = new AccessGrantPrincipalType("SLO");

        /// <summary>
        /// Constructs a custom AccessGrantPrincipalType for a value not among the defined constants.
        /// </summary>
        public AccessGrantPrincipalType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AccessGrantPrincipalType FindValue(string value)
        {
            return FindValue<AccessGrantPrincipalType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AccessGrantPrincipalType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AccessGrantType.
    /// </summary>
    public class AccessGrantType : ConstantClass
    {
        /// <summary>
        /// Constant CUSTOMER_MANAGED for AccessGrantType
        /// </summary>
        public static readonly AccessGrantType CUSTOMER_MANAGED = new AccessGrantType("CUSTOMER_MANAGED");

        /// <summary>
        /// Constant SERVICE_MANAGED for AccessGrantType
        /// </summary>
        public static readonly AccessGrantType SERVICE_MANAGED = new AccessGrantType("SERVICE_MANAGED");

        /// <summary>
        /// Constructs a custom AccessGrantType for a value not among the defined constants.
        /// </summary>
        public AccessGrantType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AccessGrantType FindValue(string value)
        {
            return FindValue<AccessGrantType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AccessGrantType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AccessProfileType.
    /// </summary>
    public class AccessProfileType : ConstantClass
    {
        /// <summary>
        /// Constant CUSTOMER_MANAGED for AccessProfileType
        /// </summary>
        public static readonly AccessProfileType CUSTOMER_MANAGED = new AccessProfileType("CUSTOMER_MANAGED");

        /// <summary>
        /// Constant SERVICE_MANAGED for AccessProfileType
        /// </summary>
        public static readonly AccessProfileType SERVICE_MANAGED = new AccessProfileType("SERVICE_MANAGED");

        /// <summary>
        /// Constructs a custom AccessProfileType for a value not among the defined constants.
        /// </summary>
        public AccessProfileType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AccessProfileType FindValue(string value)
        {
            return FindValue<AccessProfileType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AccessProfileType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AlertSortField.
    /// </summary>
    public class AlertSortField : ConstantClass
    {
        /// <summary>
        /// Constant NAME for AlertSortField
        /// </summary>
        public static readonly AlertSortField NAME = new AlertSortField("NAME");

        /// <summary>
        /// Constant STATE for AlertSortField
        /// </summary>
        public static readonly AlertSortField STATE = new AlertSortField("STATE");

        /// <summary>
        /// Constructs a custom AlertSortField for a value not among the defined constants.
        /// </summary>
        public AlertSortField(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AlertSortField FindValue(string value)
        {
            return FindValue<AlertSortField>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AlertSortField(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AlertSortOrder.
    /// </summary>
    public class AlertSortOrder : ConstantClass
    {
        /// <summary>
        /// Constant ASC for AlertSortOrder
        /// </summary>
        public static readonly AlertSortOrder ASC = new AlertSortOrder("ASC");

        /// <summary>
        /// Constant DESC for AlertSortOrder
        /// </summary>
        public static readonly AlertSortOrder DESC = new AlertSortOrder("DESC");

        /// <summary>
        /// Constructs a custom AlertSortOrder for a value not among the defined constants.
        /// </summary>
        public AlertSortOrder(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AlertSortOrder FindValue(string value)
        {
            return FindValue<AlertSortOrder>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AlertSortOrder(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AlertState.
    /// </summary>
    public class AlertState : ConstantClass
    {
        /// <summary>
        /// Constant CRITICAL for AlertState
        /// </summary>
        public static readonly AlertState CRITICAL = new AlertState("CRITICAL");

        /// <summary>
        /// Constant NODATA for AlertState
        /// </summary>
        public static readonly AlertState NODATA = new AlertState("NODATA");

        /// <summary>
        /// Constant OK for AlertState
        /// </summary>
        public static readonly AlertState OK = new AlertState("OK");

        /// <summary>
        /// Constant WARNING for AlertState
        /// </summary>
        public static readonly AlertState WARNING = new AlertState("WARNING");

        /// <summary>
        /// Constructs a custom AlertState for a value not among the defined constants.
        /// </summary>
        public AlertState(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AlertState FindValue(string value)
        {
            return FindValue<AlertState>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AlertState(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AnomalySignalType.
    /// </summary>
    public class AnomalySignalType : ConstantClass
    {
        /// <summary>
        /// Constant Logs for AnomalySignalType
        /// </summary>
        public static readonly AnomalySignalType Logs = new AnomalySignalType("logs");

        /// <summary>
        /// Constant Metrics for AnomalySignalType
        /// </summary>
        public static readonly AnomalySignalType Metrics = new AnomalySignalType("metrics");

        /// <summary>
        /// Constant Traces for AnomalySignalType
        /// </summary>
        public static readonly AnomalySignalType Traces = new AnomalySignalType("traces");

        /// <summary>
        /// Constructs a custom AnomalySignalType for a value not among the defined constants.
        /// </summary>
        public AnomalySignalType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AnomalySignalType FindValue(string value)
        {
            return FindValue<AnomalySignalType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AnomalySignalType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AssumeStatus.
    /// </summary>
    public class AssumeStatus : ConstantClass
    {
        /// <summary>
        /// Constant ALLOWED for AssumeStatus
        /// </summary>
        public static readonly AssumeStatus ALLOWED = new AssumeStatus("ALLOWED");

        /// <summary>
        /// Constant DENIED for AssumeStatus
        /// </summary>
        public static readonly AssumeStatus DENIED = new AssumeStatus("DENIED");

        /// <summary>
        /// Constructs a custom AssumeStatus for a value not among the defined constants.
        /// </summary>
        public AssumeStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AssumeStatus FindValue(string value)
        {
            return FindValue<AssumeStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AssumeStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AuthType.
    /// </summary>
    public class AuthType : ConstantClass
    {
        /// <summary>
        /// Constant API_KEY for AuthType
        /// </summary>
        public static readonly AuthType API_KEY = new AuthType("API_KEY");

        /// <summary>
        /// Constant NONE for AuthType
        /// </summary>
        public static readonly AuthType NONE = new AuthType("NONE");

        /// <summary>
        /// Constant OAUTH2 for AuthType
        /// </summary>
        public static readonly AuthType OAUTH2 = new AuthType("OAUTH2");

        /// <summary>
        /// Constructs a custom AuthType for a value not among the defined constants.
        /// </summary>
        public AuthType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AuthType FindValue(string value)
        {
            return FindValue<AuthType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AuthType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type CaseExecutionStatus.
    /// </summary>
    public class CaseExecutionStatus : ConstantClass
    {
        /// <summary>
        /// Constant COMPLETED for CaseExecutionStatus
        /// </summary>
        public static readonly CaseExecutionStatus COMPLETED = new CaseExecutionStatus("COMPLETED");

        /// <summary>
        /// Constant NOT_RUN for CaseExecutionStatus
        /// </summary>
        public static readonly CaseExecutionStatus NOT_RUN = new CaseExecutionStatus("NOT_RUN");

        /// <summary>
        /// Constant TARGET_ERROR for CaseExecutionStatus
        /// </summary>
        public static readonly CaseExecutionStatus TARGET_ERROR = new CaseExecutionStatus("TARGET_ERROR");

        /// <summary>
        /// Constant TIMED_OUT for CaseExecutionStatus
        /// </summary>
        public static readonly CaseExecutionStatus TIMED_OUT = new CaseExecutionStatus("TIMED_OUT");

        /// <summary>
        /// Constructs a custom CaseExecutionStatus for a value not among the defined constants.
        /// </summary>
        public CaseExecutionStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static CaseExecutionStatus FindValue(string value)
        {
            return FindValue<CaseExecutionStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator CaseExecutionStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type CaseStatus.
    /// </summary>
    public class CaseStatus : ConstantClass
    {
        /// <summary>
        /// Constant COMPLETED for CaseStatus
        /// </summary>
        public static readonly CaseStatus COMPLETED = new CaseStatus("COMPLETED");

        /// <summary>
        /// Constant FAILED for CaseStatus
        /// </summary>
        public static readonly CaseStatus FAILED = new CaseStatus("FAILED");

        /// <summary>
        /// Constant NOT_RUN for CaseStatus
        /// </summary>
        public static readonly CaseStatus NOT_RUN = new CaseStatus("NOT_RUN");

        /// <summary>
        /// Constant NOT_SCORED for CaseStatus
        /// </summary>
        public static readonly CaseStatus NOT_SCORED = new CaseStatus("NOT_SCORED");

        /// <summary>
        /// Constant PASSED for CaseStatus
        /// </summary>
        public static readonly CaseStatus PASSED = new CaseStatus("PASSED");

        /// <summary>
        /// Constant TARGET_ERROR for CaseStatus
        /// </summary>
        public static readonly CaseStatus TARGET_ERROR = new CaseStatus("TARGET_ERROR");

        /// <summary>
        /// Constant TIMED_OUT for CaseStatus
        /// </summary>
        public static readonly CaseStatus TIMED_OUT = new CaseStatus("TIMED_OUT");

        /// <summary>
        /// Constructs a custom CaseStatus for a value not among the defined constants.
        /// </summary>
        public CaseStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static CaseStatus FindValue(string value)
        {
            return FindValue<CaseStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator CaseStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type CaseStatusReason.
    /// </summary>
    public class CaseStatusReason : ConstantClass
    {
        /// <summary>
        /// Constant EVALUATOR_ERROR for CaseStatusReason
        /// </summary>
        public static readonly CaseStatusReason EVALUATOR_ERROR = new CaseStatusReason("EVALUATOR_ERROR");

        /// <summary>
        /// Constant RUN_STOPPED for CaseStatusReason
        /// </summary>
        public static readonly CaseStatusReason RUN_STOPPED = new CaseStatusReason("RUN_STOPPED");

        /// <summary>
        /// Constant SCORING_ERROR for CaseStatusReason
        /// </summary>
        public static readonly CaseStatusReason SCORING_ERROR = new CaseStatusReason("SCORING_ERROR");

        /// <summary>
        /// Constant SCORING_THROTTLED for CaseStatusReason
        /// </summary>
        public static readonly CaseStatusReason SCORING_THROTTLED = new CaseStatusReason("SCORING_THROTTLED");

        /// <summary>
        /// Constant SPANS_MISSING for CaseStatusReason
        /// </summary>
        public static readonly CaseStatusReason SPANS_MISSING = new CaseStatusReason("SPANS_MISSING");

        /// <summary>
        /// Constant TARGET_INVOKE_ERROR for CaseStatusReason
        /// </summary>
        public static readonly CaseStatusReason TARGET_INVOKE_ERROR = new CaseStatusReason("TARGET_INVOKE_ERROR");

        /// <summary>
        /// Constant TARGET_RESPONSE_INVALID for CaseStatusReason
        /// </summary>
        public static readonly CaseStatusReason TARGET_RESPONSE_INVALID = new CaseStatusReason("TARGET_RESPONSE_INVALID");

        /// <summary>
        /// Constant TURN_TIME_LIMIT for CaseStatusReason
        /// </summary>
        public static readonly CaseStatusReason TURN_TIME_LIMIT = new CaseStatusReason("TURN_TIME_LIMIT");

        /// <summary>
        /// Constructs a custom CaseStatusReason for a value not among the defined constants.
        /// </summary>
        public CaseStatusReason(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static CaseStatusReason FindValue(string value)
        {
            return FindValue<CaseStatusReason>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator CaseStatusReason(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type Comparator.
    /// </summary>
    public class Comparator : ConstantClass
    {
        /// <summary>
        /// Constant GT for Comparator
        /// </summary>
        public static readonly Comparator GT = new Comparator("GT");

        /// <summary>
        /// Constant GTE for Comparator
        /// </summary>
        public static readonly Comparator GTE = new Comparator("GTE");

        /// <summary>
        /// Constant LT for Comparator
        /// </summary>
        public static readonly Comparator LT = new Comparator("LT");

        /// <summary>
        /// Constant LTE for Comparator
        /// </summary>
        public static readonly Comparator LTE = new Comparator("LTE");

        /// <summary>
        /// Constructs a custom Comparator for a value not among the defined constants.
        /// </summary>
        public Comparator(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static Comparator FindValue(string value)
        {
            return FindValue<Comparator>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator Comparator(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DatasetSourceType.
    /// </summary>
    public class DatasetSourceType : ConstantClass
    {
        /// <summary>
        /// Constant AGENTCORE for DatasetSourceType
        /// </summary>
        public static readonly DatasetSourceType AGENTCORE = new DatasetSourceType("AGENTCORE");

        /// <summary>
        /// Constant FILE for DatasetSourceType
        /// </summary>
        public static readonly DatasetSourceType FILE = new DatasetSourceType("FILE");

        /// <summary>
        /// Constant OTHER for DatasetSourceType
        /// </summary>
        public static readonly DatasetSourceType OTHER = new DatasetSourceType("OTHER");

        /// <summary>
        /// Constructs a custom DatasetSourceType for a value not among the defined constants.
        /// </summary>
        public DatasetSourceType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DatasetSourceType FindValue(string value)
        {
            return FindValue<DatasetSourceType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DatasetSourceType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DeltaMode.
    /// </summary>
    public class DeltaMode : ConstantClass
    {
        /// <summary>
        /// Constant ABSOLUTE for DeltaMode
        /// </summary>
        public static readonly DeltaMode ABSOLUTE = new DeltaMode("ABSOLUTE");

        /// <summary>
        /// Constant RATIO for DeltaMode
        /// </summary>
        public static readonly DeltaMode RATIO = new DeltaMode("RATIO");

        /// <summary>
        /// Constructs a custom DeltaMode for a value not among the defined constants.
        /// </summary>
        public DeltaMode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DeltaMode FindValue(string value)
        {
            return FindValue<DeltaMode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DeltaMode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DomainStatus.
    /// </summary>
    public class DomainStatus : ConstantClass
    {
        /// <summary>
        /// Constant ACTIVE for DomainStatus
        /// </summary>
        public static readonly DomainStatus ACTIVE = new DomainStatus("ACTIVE");

        /// <summary>
        /// Constructs a custom DomainStatus for a value not among the defined constants.
        /// </summary>
        public DomainStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DomainStatus FindValue(string value)
        {
            return FindValue<DomainStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DomainStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type EdgeType.
    /// </summary>
    public class EdgeType : ConstantClass
    {
        /// <summary>
        /// Constant ACCESSES for EdgeType
        /// </summary>
        public static readonly EdgeType ACCESSES = new EdgeType("ACCESSES");

        /// <summary>
        /// Constant CALLS for EdgeType
        /// </summary>
        public static readonly EdgeType CALLS = new EdgeType("CALLS");

        /// <summary>
        /// Constant RUNS_ON for EdgeType
        /// </summary>
        public static readonly EdgeType RUNS_ON = new EdgeType("RUNS_ON");

        /// <summary>
        /// Constructs a custom EdgeType for a value not among the defined constants.
        /// </summary>
        public EdgeType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static EdgeType FindValue(string value)
        {
            return FindValue<EdgeType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator EdgeType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type EncryptionStrategy.
    /// </summary>
    public class EncryptionStrategy : ConstantClass
    {
        /// <summary>
        /// Constant AWS_OWNED for EncryptionStrategy
        /// </summary>
        public static readonly EncryptionStrategy AWS_OWNED = new EncryptionStrategy("AWS_OWNED");

        /// <summary>
        /// Constant CUSTOMER_MANAGED for EncryptionStrategy
        /// </summary>
        public static readonly EncryptionStrategy CUSTOMER_MANAGED = new EncryptionStrategy("CUSTOMER_MANAGED");

        /// <summary>
        /// Constructs a custom EncryptionStrategy for a value not among the defined constants.
        /// </summary>
        public EncryptionStrategy(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static EncryptionStrategy FindValue(string value)
        {
            return FindValue<EncryptionStrategy>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator EncryptionStrategy(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ExperimentRunSource.
    /// </summary>
    public class ExperimentRunSource : ConstantClass
    {
        /// <summary>
        /// Constant HOSTED for ExperimentRunSource
        /// </summary>
        public static readonly ExperimentRunSource HOSTED = new ExperimentRunSource("HOSTED");

        /// <summary>
        /// Constant REPORTED for ExperimentRunSource
        /// </summary>
        public static readonly ExperimentRunSource REPORTED = new ExperimentRunSource("REPORTED");

        /// <summary>
        /// Constructs a custom ExperimentRunSource for a value not among the defined constants.
        /// </summary>
        public ExperimentRunSource(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ExperimentRunSource FindValue(string value)
        {
            return FindValue<ExperimentRunSource>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ExperimentRunSource(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ExperimentRunStatus.
    /// </summary>
    public class ExperimentRunStatus : ConstantClass
    {
        /// <summary>
        /// Constant COMPLETED for ExperimentRunStatus
        /// </summary>
        public static readonly ExperimentRunStatus COMPLETED = new ExperimentRunStatus("COMPLETED");

        /// <summary>
        /// Constant DID_NOT_FINISH for ExperimentRunStatus
        /// </summary>
        public static readonly ExperimentRunStatus DID_NOT_FINISH = new ExperimentRunStatus("DID_NOT_FINISH");

        /// <summary>
        /// Constant RUNNING for ExperimentRunStatus
        /// </summary>
        public static readonly ExperimentRunStatus RUNNING = new ExperimentRunStatus("RUNNING");

        /// <summary>
        /// Constant STOPPING for ExperimentRunStatus
        /// </summary>
        public static readonly ExperimentRunStatus STOPPING = new ExperimentRunStatus("STOPPING");

        /// <summary>
        /// Constructs a custom ExperimentRunStatus for a value not among the defined constants.
        /// </summary>
        public ExperimentRunStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ExperimentRunStatus FindValue(string value)
        {
            return FindValue<ExperimentRunStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ExperimentRunStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ExperimentRunStatusReason.
    /// </summary>
    public class ExperimentRunStatusReason : ConstantClass
    {
        /// <summary>
        /// Constant INTERNAL_ERROR for ExperimentRunStatusReason
        /// </summary>
        public static readonly ExperimentRunStatusReason INTERNAL_ERROR = new ExperimentRunStatusReason("INTERNAL_ERROR");

        /// <summary>
        /// Constant RESULTS_WRITE_DENIED for ExperimentRunStatusReason
        /// </summary>
        public static readonly ExperimentRunStatusReason RESULTS_WRITE_DENIED = new ExperimentRunStatusReason("RESULTS_WRITE_DENIED");

        /// <summary>
        /// Constant RESULTS_WRITE_FAILED for ExperimentRunStatusReason
        /// </summary>
        public static readonly ExperimentRunStatusReason RESULTS_WRITE_FAILED = new ExperimentRunStatusReason("RESULTS_WRITE_FAILED");

        /// <summary>
        /// Constant RUNNER_FAILED for ExperimentRunStatusReason
        /// </summary>
        public static readonly ExperimentRunStatusReason RUNNER_FAILED = new ExperimentRunStatusReason("RUNNER_FAILED");

        /// <summary>
        /// Constant STOPPED for ExperimentRunStatusReason
        /// </summary>
        public static readonly ExperimentRunStatusReason STOPPED = new ExperimentRunStatusReason("STOPPED");

        /// <summary>
        /// Constructs a custom ExperimentRunStatusReason for a value not among the defined constants.
        /// </summary>
        public ExperimentRunStatusReason(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ExperimentRunStatusReason FindValue(string value)
        {
            return FindValue<ExperimentRunStatusReason>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ExperimentRunStatusReason(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ExperimentType.
    /// </summary>
    public class ExperimentType : ConstantClass
    {
        /// <summary>
        /// Constant DATASET for ExperimentType
        /// </summary>
        public static readonly ExperimentType DATASET = new ExperimentType("DATASET");

        /// <summary>
        /// Constructs a custom ExperimentType for a value not among the defined constants.
        /// </summary>
        public ExperimentType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ExperimentType FindValue(string value)
        {
            return FindValue<ExperimentType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ExperimentType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type IdentityProvider.
    /// </summary>
    public class IdentityProvider : ConstantClass
    {
        /// <summary>
        /// Constant IAM for IdentityProvider
        /// </summary>
        public static readonly IdentityProvider IAM = new IdentityProvider("IAM");

        /// <summary>
        /// Constant IDC for IdentityProvider
        /// </summary>
        public static readonly IdentityProvider IDC = new IdentityProvider("IDC");

        /// <summary>
        /// Constructs a custom IdentityProvider for a value not among the defined constants.
        /// </summary>
        public IdentityProvider(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static IdentityProvider FindValue(string value)
        {
            return FindValue<IdentityProvider>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator IdentityProvider(string value)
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
        /// Constant ACTIVE for IntegrationStatus
        /// </summary>
        public static readonly IntegrationStatus ACTIVE = new IntegrationStatus("ACTIVE");

        /// <summary>
        /// Constant DELETED for IntegrationStatus
        /// </summary>
        public static readonly IntegrationStatus DELETED = new IntegrationStatus("DELETED");

        /// <summary>
        /// Constant ERROR for IntegrationStatus
        /// </summary>
        public static readonly IntegrationStatus ERROR = new IntegrationStatus("ERROR");

        /// <summary>
        /// Constant FAILED for IntegrationStatus
        /// </summary>
        public static readonly IntegrationStatus FAILED = new IntegrationStatus("FAILED");

        /// <summary>
        /// Constant PENDING for IntegrationStatus
        /// </summary>
        public static readonly IntegrationStatus PENDING = new IntegrationStatus("PENDING");

        /// <summary>
        /// Constant PENDING_OAUTH for IntegrationStatus
        /// </summary>
        public static readonly IntegrationStatus PENDING_OAUTH = new IntegrationStatus("PENDING_OAUTH");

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
    /// Constants used for properties of type IntegrationType.
    /// </summary>
    public class IntegrationType : ConstantClass
    {
        /// <summary>
        /// Constant AWS_CONFIG_AZURE_SLREC for IntegrationType
        /// </summary>
        public static readonly IntegrationType AWS_CONFIG_AZURE_SLREC = new IntegrationType("AWS_CONFIG_AZURE_SLREC");

        /// <summary>
        /// Constant AWS_CONFIG_SLREC for IntegrationType
        /// </summary>
        public static readonly IntegrationType AWS_CONFIG_SLREC = new IntegrationType("AWS_CONFIG_SLREC");

        /// <summary>
        /// Constant AWS_INTEGRATION for IntegrationType
        /// </summary>
        public static readonly IntegrationType AWS_INTEGRATION = new IntegrationType("AWS_INTEGRATION");

        /// <summary>
        /// Constant EXTERNAL_AGENT for IntegrationType
        /// </summary>
        public static readonly IntegrationType EXTERNAL_AGENT = new IntegrationType("EXTERNAL_AGENT");

        /// <summary>
        /// Constant GITHUB for IntegrationType
        /// </summary>
        public static readonly IntegrationType GITHUB = new IntegrationType("GITHUB");

        /// <summary>
        /// Constant GITHUB_ENTERPRISE for IntegrationType
        /// </summary>
        public static readonly IntegrationType GITHUB_ENTERPRISE = new IntegrationType("GITHUB_ENTERPRISE");

        /// <summary>
        /// Constant PAGERDUTY for IntegrationType
        /// </summary>
        public static readonly IntegrationType PAGERDUTY = new IntegrationType("PAGERDUTY");

        /// <summary>
        /// Constant SLACK for IntegrationType
        /// </summary>
        public static readonly IntegrationType SLACK = new IntegrationType("SLACK");

        /// <summary>
        /// Constructs a custom IntegrationType for a value not among the defined constants.
        /// </summary>
        public IntegrationType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static IntegrationType FindValue(string value)
        {
            return FindValue<IntegrationType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator IntegrationType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type IntelligenceNotificationTargetType.
    /// </summary>
    public class IntelligenceNotificationTargetType : ConstantClass
    {
        /// <summary>
        /// Constant Pagerduty for IntelligenceNotificationTargetType
        /// </summary>
        public static readonly IntelligenceNotificationTargetType Pagerduty = new IntelligenceNotificationTargetType("pagerduty");

        /// <summary>
        /// Constant Slack for IntelligenceNotificationTargetType
        /// </summary>
        public static readonly IntelligenceNotificationTargetType Slack = new IntelligenceNotificationTargetType("slack");

        /// <summary>
        /// Constant Sns for IntelligenceNotificationTargetType
        /// </summary>
        public static readonly IntelligenceNotificationTargetType Sns = new IntelligenceNotificationTargetType("sns");

        /// <summary>
        /// Constructs a custom IntelligenceNotificationTargetType for a value not among the defined constants.
        /// </summary>
        public IntelligenceNotificationTargetType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static IntelligenceNotificationTargetType FindValue(string value)
        {
            return FindValue<IntelligenceNotificationTargetType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator IntelligenceNotificationTargetType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type MetricAggregationTemporality.
    /// </summary>
    public class MetricAggregationTemporality : ConstantClass
    {
        /// <summary>
        /// Constant Cumulative for MetricAggregationTemporality
        /// </summary>
        public static readonly MetricAggregationTemporality Cumulative = new MetricAggregationTemporality("cumulative");

        /// <summary>
        /// Constant Delta for MetricAggregationTemporality
        /// </summary>
        public static readonly MetricAggregationTemporality Delta = new MetricAggregationTemporality("delta");

        /// <summary>
        /// Constructs a custom MetricAggregationTemporality for a value not among the defined constants.
        /// </summary>
        public MetricAggregationTemporality(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static MetricAggregationTemporality FindValue(string value)
        {
            return FindValue<MetricAggregationTemporality>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator MetricAggregationTemporality(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type MetricMonotonicity.
    /// </summary>
    public class MetricMonotonicity : ConstantClass
    {
        /// <summary>
        /// Constant Monotonic for MetricMonotonicity
        /// </summary>
        public static readonly MetricMonotonicity Monotonic = new MetricMonotonicity("monotonic");

        /// <summary>
        /// Constant Non_monotonic for MetricMonotonicity
        /// </summary>
        public static readonly MetricMonotonicity Non_monotonic = new MetricMonotonicity("non_monotonic");

        /// <summary>
        /// Constructs a custom MetricMonotonicity for a value not among the defined constants.
        /// </summary>
        public MetricMonotonicity(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static MetricMonotonicity FindValue(string value)
        {
            return FindValue<MetricMonotonicity>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator MetricMonotonicity(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type NodeCategory.
    /// </summary>
    public class NodeCategory : ConstantClass
    {
        /// <summary>
        /// Constant COMPUTE for NodeCategory
        /// </summary>
        public static readonly NodeCategory COMPUTE = new NodeCategory("COMPUTE");

        /// <summary>
        /// Constant DATABASE for NodeCategory
        /// </summary>
        public static readonly NodeCategory DATABASE = new NodeCategory("DATABASE");

        /// <summary>
        /// Constant GEN_AI_AGENT for NodeCategory
        /// </summary>
        public static readonly NodeCategory GEN_AI_AGENT = new NodeCategory("GEN_AI_AGENT");

        /// <summary>
        /// Constant GEN_AI_MODEL for NodeCategory
        /// </summary>
        public static readonly NodeCategory GEN_AI_MODEL = new NodeCategory("GEN_AI_MODEL");

        /// <summary>
        /// Constant MESSAGING_QUEUE for NodeCategory
        /// </summary>
        public static readonly NodeCategory MESSAGING_QUEUE = new NodeCategory("MESSAGING_QUEUE");

        /// <summary>
        /// Constant NETWORK for NodeCategory
        /// </summary>
        public static readonly NodeCategory NETWORK = new NodeCategory("NETWORK");

        /// <summary>
        /// Constant STORAGE for NodeCategory
        /// </summary>
        public static readonly NodeCategory STORAGE = new NodeCategory("STORAGE");

        /// <summary>
        /// Constructs a custom NodeCategory for a value not among the defined constants.
        /// </summary>
        public NodeCategory(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static NodeCategory FindValue(string value)
        {
            return FindValue<NodeCategory>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator NodeCategory(string value)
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
        /// Constant REMOTE_SERVICE for NodeType
        /// </summary>
        public static readonly NodeType REMOTE_SERVICE = new NodeType("REMOTE_SERVICE");

        /// <summary>
        /// Constant RESOURCE for NodeType
        /// </summary>
        public static readonly NodeType RESOURCE = new NodeType("RESOURCE");

        /// <summary>
        /// Constant SERVICE for NodeType
        /// </summary>
        public static readonly NodeType SERVICE = new NodeType("SERVICE");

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
    /// Constants used for properties of type NotificationStatus.
    /// </summary>
    public class NotificationStatus : ConstantClass
    {
        /// <summary>
        /// Constant DISABLED for NotificationStatus
        /// </summary>
        public static readonly NotificationStatus DISABLED = new NotificationStatus("DISABLED");

        /// <summary>
        /// Constant ENABLED for NotificationStatus
        /// </summary>
        public static readonly NotificationStatus ENABLED = new NotificationStatus("ENABLED");

        /// <summary>
        /// Constructs a custom NotificationStatus for a value not among the defined constants.
        /// </summary>
        public NotificationStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static NotificationStatus FindValue(string value)
        {
            return FindValue<NotificationStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator NotificationStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type NotificationTargetType.
    /// </summary>
    public class NotificationTargetType : ConstantClass
    {
        /// <summary>
        /// Constant Investigation for NotificationTargetType
        /// </summary>
        public static readonly NotificationTargetType Investigation = new NotificationTargetType("investigation");

        /// <summary>
        /// Constant Pagerduty for NotificationTargetType
        /// </summary>
        public static readonly NotificationTargetType Pagerduty = new NotificationTargetType("pagerduty");

        /// <summary>
        /// Constant Slack for NotificationTargetType
        /// </summary>
        public static readonly NotificationTargetType Slack = new NotificationTargetType("slack");

        /// <summary>
        /// Constant Sns for NotificationTargetType
        /// </summary>
        public static readonly NotificationTargetType Sns = new NotificationTargetType("sns");

        /// <summary>
        /// Constructs a custom NotificationTargetType for a value not among the defined constants.
        /// </summary>
        public NotificationTargetType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static NotificationTargetType FindValue(string value)
        {
            return FindValue<NotificationTargetType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator NotificationTargetType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ObservationSeverity.
    /// </summary>
    public class ObservationSeverity : ConstantClass
    {
        /// <summary>
        /// Constant HIGH for ObservationSeverity
        /// </summary>
        public static readonly ObservationSeverity HIGH = new ObservationSeverity("HIGH");

        /// <summary>
        /// Constant LOW for ObservationSeverity
        /// </summary>
        public static readonly ObservationSeverity LOW = new ObservationSeverity("LOW");

        /// <summary>
        /// Constant MEDIUM for ObservationSeverity
        /// </summary>
        public static readonly ObservationSeverity MEDIUM = new ObservationSeverity("MEDIUM");

        /// <summary>
        /// Constructs a custom ObservationSeverity for a value not among the defined constants.
        /// </summary>
        public ObservationSeverity(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ObservationSeverity FindValue(string value)
        {
            return FindValue<ObservationSeverity>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ObservationSeverity(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ObservationStatus.
    /// </summary>
    public class ObservationStatus : ConstantClass
    {
        /// <summary>
        /// Constant ACTIVE for ObservationStatus
        /// </summary>
        public static readonly ObservationStatus ACTIVE = new ObservationStatus("ACTIVE");

        /// <summary>
        /// Constant INACTIVE for ObservationStatus
        /// </summary>
        public static readonly ObservationStatus INACTIVE = new ObservationStatus("INACTIVE");

        /// <summary>
        /// Constructs a custom ObservationStatus for a value not among the defined constants.
        /// </summary>
        public ObservationStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ObservationStatus FindValue(string value)
        {
            return FindValue<ObservationStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ObservationStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type OrganizationCredentialType.
    /// </summary>
    public class OrganizationCredentialType : ConstantClass
    {
        /// <summary>
        /// Constant PROVISIONING for OrganizationCredentialType
        /// </summary>
        public static readonly OrganizationCredentialType PROVISIONING = new OrganizationCredentialType("PROVISIONING");

        /// <summary>
        /// Constant SPACE_OPERATION for OrganizationCredentialType
        /// </summary>
        public static readonly OrganizationCredentialType SPACE_OPERATION = new OrganizationCredentialType("SPACE_OPERATION");

        /// <summary>
        /// Constructs a custom OrganizationCredentialType for a value not among the defined constants.
        /// </summary>
        public OrganizationCredentialType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static OrganizationCredentialType FindValue(string value)
        {
            return FindValue<OrganizationCredentialType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator OrganizationCredentialType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type OrganizationGrantPermission.
    /// </summary>
    public class OrganizationGrantPermission : ConstantClass
    {
        /// <summary>
        /// Constant ADMIN for OrganizationGrantPermission
        /// </summary>
        public static readonly OrganizationGrantPermission ADMIN = new OrganizationGrantPermission("ADMIN");

        /// <summary>
        /// Constructs a custom OrganizationGrantPermission for a value not among the defined constants.
        /// </summary>
        public OrganizationGrantPermission(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static OrganizationGrantPermission FindValue(string value)
        {
            return FindValue<OrganizationGrantPermission>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator OrganizationGrantPermission(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type OrganizationGrantPrincipalType.
    /// </summary>
    public class OrganizationGrantPrincipalType : ConstantClass
    {
        /// <summary>
        /// Constant IAM_ROLE for OrganizationGrantPrincipalType
        /// </summary>
        public static readonly OrganizationGrantPrincipalType IAM_ROLE = new OrganizationGrantPrincipalType("IAM_ROLE");

        /// <summary>
        /// Constant IAM_ROOT for OrganizationGrantPrincipalType
        /// </summary>
        public static readonly OrganizationGrantPrincipalType IAM_ROOT = new OrganizationGrantPrincipalType("IAM_ROOT");

        /// <summary>
        /// Constant IAM_USER for OrganizationGrantPrincipalType
        /// </summary>
        public static readonly OrganizationGrantPrincipalType IAM_USER = new OrganizationGrantPrincipalType("IAM_USER");

        /// <summary>
        /// Constant IDC_GROUP for OrganizationGrantPrincipalType
        /// </summary>
        public static readonly OrganizationGrantPrincipalType IDC_GROUP = new OrganizationGrantPrincipalType("IDC_GROUP");

        /// <summary>
        /// Constant IDC_USER for OrganizationGrantPrincipalType
        /// </summary>
        public static readonly OrganizationGrantPrincipalType IDC_USER = new OrganizationGrantPrincipalType("IDC_USER");

        /// <summary>
        /// Constructs a custom OrganizationGrantPrincipalType for a value not among the defined constants.
        /// </summary>
        public OrganizationGrantPrincipalType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static OrganizationGrantPrincipalType FindValue(string value)
        {
            return FindValue<OrganizationGrantPrincipalType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator OrganizationGrantPrincipalType(string value)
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
    /// Constants used for properties of type ProducerKind.
    /// </summary>
    public class ProducerKind : ConstantClass
    {
        /// <summary>
        /// Constant CUSTOM for ProducerKind
        /// </summary>
        public static readonly ProducerKind CUSTOM = new ProducerKind("CUSTOM");

        /// <summary>
        /// Constant SDK for ProducerKind
        /// </summary>
        public static readonly ProducerKind SDK = new ProducerKind("SDK");

        /// <summary>
        /// Constructs a custom ProducerKind for a value not among the defined constants.
        /// </summary>
        public ProducerKind(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ProducerKind FindValue(string value)
        {
            return FindValue<ProducerKind>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ProducerKind(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type QueryLanguage.
    /// </summary>
    public class QueryLanguage : ConstantClass
    {
        /// <summary>
        /// Constant PROMQL for QueryLanguage
        /// </summary>
        public static readonly QueryLanguage PROMQL = new QueryLanguage("PROMQL");

        /// <summary>
        /// Constant SQL for QueryLanguage
        /// </summary>
        public static readonly QueryLanguage SQL = new QueryLanguage("SQL");

        /// <summary>
        /// Constructs a custom QueryLanguage for a value not among the defined constants.
        /// </summary>
        public QueryLanguage(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static QueryLanguage FindValue(string value)
        {
            return FindValue<QueryLanguage>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator QueryLanguage(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type QueryStatus.
    /// </summary>
    public class QueryStatus : ConstantClass
    {
        /// <summary>
        /// Constant Cancelled for QueryStatus
        /// </summary>
        public static readonly QueryStatus Cancelled = new QueryStatus("Cancelled");

        /// <summary>
        /// Constant Complete for QueryStatus
        /// </summary>
        public static readonly QueryStatus Complete = new QueryStatus("Complete");

        /// <summary>
        /// Constant Failed for QueryStatus
        /// </summary>
        public static readonly QueryStatus Failed = new QueryStatus("Failed");

        /// <summary>
        /// Constant Running for QueryStatus
        /// </summary>
        public static readonly QueryStatus Running = new QueryStatus("Running");

        /// <summary>
        /// Constructs a custom QueryStatus for a value not among the defined constants.
        /// </summary>
        public QueryStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static QueryStatus FindValue(string value)
        {
            return FindValue<QueryStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator QueryStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type RatingScale.
    /// </summary>
    public class RatingScale : ConstantClass
    {
        /// <summary>
        /// Constant CATEGORICAL for RatingScale
        /// </summary>
        public static readonly RatingScale CATEGORICAL = new RatingScale("CATEGORICAL");

        /// <summary>
        /// Constant NUMERIC for RatingScale
        /// </summary>
        public static readonly RatingScale NUMERIC = new RatingScale("NUMERIC");

        /// <summary>
        /// Constructs a custom RatingScale for a value not among the defined constants.
        /// </summary>
        public RatingScale(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RatingScale FindValue(string value)
        {
            return FindValue<RatingScale>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RatingScale(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type RelatedChangeType.
    /// </summary>
    public class RelatedChangeType : ConstantClass
    {
        /// <summary>
        /// Constant CONFIG_CHANGE for RelatedChangeType
        /// </summary>
        public static readonly RelatedChangeType CONFIG_CHANGE = new RelatedChangeType("CONFIG_CHANGE");

        /// <summary>
        /// Constant DEPLOY for RelatedChangeType
        /// </summary>
        public static readonly RelatedChangeType DEPLOY = new RelatedChangeType("DEPLOY");

        /// <summary>
        /// Constructs a custom RelatedChangeType for a value not among the defined constants.
        /// </summary>
        public RelatedChangeType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RelatedChangeType FindValue(string value)
        {
            return FindValue<RelatedChangeType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RelatedChangeType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type RowScopeOperator.
    /// </summary>
    public class RowScopeOperator : ConstantClass
    {
        /// <summary>
        /// Constant IN for RowScopeOperator
        /// </summary>
        public static readonly RowScopeOperator IN = new RowScopeOperator("IN");

        /// <summary>
        /// Constructs a custom RowScopeOperator for a value not among the defined constants.
        /// </summary>
        public RowScopeOperator(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RowScopeOperator FindValue(string value)
        {
            return FindValue<RowScopeOperator>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RowScopeOperator(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type RuleSource.
    /// </summary>
    public class RuleSource : ConstantClass
    {
        /// <summary>
        /// Constant FILE for RuleSource
        /// </summary>
        public static readonly RuleSource FILE = new RuleSource("FILE");

        /// <summary>
        /// Constant INLINE for RuleSource
        /// </summary>
        public static readonly RuleSource INLINE = new RuleSource("INLINE");

        /// <summary>
        /// Constructs a custom RuleSource for a value not among the defined constants.
        /// </summary>
        public RuleSource(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RuleSource FindValue(string value)
        {
            return FindValue<RuleSource>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RuleSource(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type RunRole.
    /// </summary>
    public class RunRole : ConstantClass
    {
        /// <summary>
        /// Constant CONTROL for RunRole
        /// </summary>
        public static readonly RunRole CONTROL = new RunRole("CONTROL");

        /// <summary>
        /// Constant TARGET for RunRole
        /// </summary>
        public static readonly RunRole TARGET = new RunRole("TARGET");

        /// <summary>
        /// Constructs a custom RunRole for a value not among the defined constants.
        /// </summary>
        public RunRole(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RunRole FindValue(string value)
        {
            return FindValue<RunRole>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RunRole(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type Scope.
    /// </summary>
    public class Scope : ConstantClass
    {
        /// <summary>
        /// Constant ACCOUNT for Scope
        /// </summary>
        public static readonly Scope ACCOUNT = new Scope("ACCOUNT");

        /// <summary>
        /// Constant ORGANIZATION for Scope
        /// </summary>
        public static readonly Scope ORGANIZATION = new Scope("ORGANIZATION");

        /// <summary>
        /// Constructs a custom Scope for a value not among the defined constants.
        /// </summary>
        public Scope(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static Scope FindValue(string value)
        {
            return FindValue<Scope>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator Scope(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ScoreDirection.
    /// </summary>
    public class ScoreDirection : ConstantClass
    {
        /// <summary>
        /// Constant HIGHER_IS_BETTER for ScoreDirection
        /// </summary>
        public static readonly ScoreDirection HIGHER_IS_BETTER = new ScoreDirection("HIGHER_IS_BETTER");

        /// <summary>
        /// Constant LOWER_IS_BETTER for ScoreDirection
        /// </summary>
        public static readonly ScoreDirection LOWER_IS_BETTER = new ScoreDirection("LOWER_IS_BETTER");

        /// <summary>
        /// Constructs a custom ScoreDirection for a value not among the defined constants.
        /// </summary>
        public ScoreDirection(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ScoreDirection FindValue(string value)
        {
            return FindValue<ScoreDirection>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ScoreDirection(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ScoringErrorCode.
    /// </summary>
    public class ScoringErrorCode : ConstantClass
    {
        /// <summary>
        /// Constant EVALUATOR_ERROR for ScoringErrorCode
        /// </summary>
        public static readonly ScoringErrorCode EVALUATOR_ERROR = new ScoringErrorCode("EVALUATOR_ERROR");

        /// <summary>
        /// Constant SCORING_ERROR for ScoringErrorCode
        /// </summary>
        public static readonly ScoringErrorCode SCORING_ERROR = new ScoringErrorCode("SCORING_ERROR");

        /// <summary>
        /// Constant SCORING_THROTTLED for ScoringErrorCode
        /// </summary>
        public static readonly ScoringErrorCode SCORING_THROTTLED = new ScoringErrorCode("SCORING_THROTTLED");

        /// <summary>
        /// Constant SPANS_MISSING for ScoringErrorCode
        /// </summary>
        public static readonly ScoringErrorCode SPANS_MISSING = new ScoringErrorCode("SPANS_MISSING");

        /// <summary>
        /// Constructs a custom ScoringErrorCode for a value not among the defined constants.
        /// </summary>
        public ScoringErrorCode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ScoringErrorCode FindValue(string value)
        {
            return FindValue<ScoringErrorCode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ScoringErrorCode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type Severity.
    /// </summary>
    public class Severity : ConstantClass
    {
        /// <summary>
        /// Constant Critical for Severity
        /// </summary>
        public static readonly Severity Critical = new Severity("critical");

        /// <summary>
        /// Constant High for Severity
        /// </summary>
        public static readonly Severity High = new Severity("high");

        /// <summary>
        /// Constant Info for Severity
        /// </summary>
        public static readonly Severity Info = new Severity("info");

        /// <summary>
        /// Constant Low for Severity
        /// </summary>
        public static readonly Severity Low = new Severity("low");

        /// <summary>
        /// Constant Medium for Severity
        /// </summary>
        public static readonly Severity Medium = new Severity("medium");

        /// <summary>
        /// Constructs a custom Severity for a value not among the defined constants.
        /// </summary>
        public Severity(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static Severity FindValue(string value)
        {
            return FindValue<Severity>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator Severity(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type Signal.
    /// </summary>
    public class Signal : ConstantClass
    {
        /// <summary>
        /// Constant CONFIG for Signal
        /// </summary>
        public static readonly Signal CONFIG = new Signal("CONFIG");

        /// <summary>
        /// Constant LOGS for Signal
        /// </summary>
        public static readonly Signal LOGS = new Signal("LOGS");

        /// <summary>
        /// Constant METRICS for Signal
        /// </summary>
        public static readonly Signal METRICS = new Signal("METRICS");

        /// <summary>
        /// Constant PROFILES for Signal
        /// </summary>
        public static readonly Signal PROFILES = new Signal("PROFILES");

        /// <summary>
        /// Constant TRACES for Signal
        /// </summary>
        public static readonly Signal TRACES = new Signal("TRACES");

        /// <summary>
        /// Constant UNKNOWN for Signal
        /// </summary>
        public static readonly Signal UNKNOWN = new Signal("UNKNOWN");

        /// <summary>
        /// Constructs a custom Signal for a value not among the defined constants.
        /// </summary>
        public Signal(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static Signal FindValue(string value)
        {
            return FindValue<Signal>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator Signal(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SignalType.
    /// </summary>
    public class SignalType : ConstantClass
    {
        /// <summary>
        /// Constant LOGS for SignalType
        /// </summary>
        public static readonly SignalType LOGS = new SignalType("LOGS");

        /// <summary>
        /// Constant TRACES for SignalType
        /// </summary>
        public static readonly SignalType TRACES = new SignalType("TRACES");

        /// <summary>
        /// Constructs a custom SignalType for a value not among the defined constants.
        /// </summary>
        public SignalType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SignalType FindValue(string value)
        {
            return FindValue<SignalType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SignalType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SloBudgetUnit.
    /// </summary>
    public class SloBudgetUnit : ConstantClass
    {
        /// <summary>
        /// Constant EVENTS for SloBudgetUnit
        /// </summary>
        public static readonly SloBudgetUnit EVENTS = new SloBudgetUnit("EVENTS");

        /// <summary>
        /// Constant PERIODS for SloBudgetUnit
        /// </summary>
        public static readonly SloBudgetUnit PERIODS = new SloBudgetUnit("PERIODS");

        /// <summary>
        /// Constructs a custom SloBudgetUnit for a value not among the defined constants.
        /// </summary>
        public SloBudgetUnit(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SloBudgetUnit FindValue(string value)
        {
            return FindValue<SloBudgetUnit>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SloBudgetUnit(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SloCalendarUnit.
    /// </summary>
    public class SloCalendarUnit : ConstantClass
    {
        /// <summary>
        /// Constant MONTH for SloCalendarUnit
        /// </summary>
        public static readonly SloCalendarUnit MONTH = new SloCalendarUnit("MONTH");

        /// <summary>
        /// Constant WEEK for SloCalendarUnit
        /// </summary>
        public static readonly SloCalendarUnit WEEK = new SloCalendarUnit("WEEK");

        /// <summary>
        /// Constructs a custom SloCalendarUnit for a value not among the defined constants.
        /// </summary>
        public SloCalendarUnit(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SloCalendarUnit FindValue(string value)
        {
            return FindValue<SloCalendarUnit>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SloCalendarUnit(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SloReportErrorCode.
    /// </summary>
    public class SloReportErrorCode : ConstantClass
    {
        /// <summary>
        /// Constant NOT_FOUND for SloReportErrorCode
        /// </summary>
        public static readonly SloReportErrorCode NOT_FOUND = new SloReportErrorCode("NOT_FOUND");

        /// <summary>
        /// Constructs a custom SloReportErrorCode for a value not among the defined constants.
        /// </summary>
        public SloReportErrorCode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SloReportErrorCode FindValue(string value)
        {
            return FindValue<SloReportErrorCode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SloReportErrorCode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SloSortField.
    /// </summary>
    public class SloSortField : ConstantClass
    {
        /// <summary>
        /// Constant NAME for SloSortField
        /// </summary>
        public static readonly SloSortField NAME = new SloSortField("NAME");

        /// <summary>
        /// Constant STATE for SloSortField
        /// </summary>
        public static readonly SloSortField STATE = new SloSortField("STATE");

        /// <summary>
        /// Constructs a custom SloSortField for a value not among the defined constants.
        /// </summary>
        public SloSortField(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SloSortField FindValue(string value)
        {
            return FindValue<SloSortField>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SloSortField(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SloSortOrder.
    /// </summary>
    public class SloSortOrder : ConstantClass
    {
        /// <summary>
        /// Constant ASC for SloSortOrder
        /// </summary>
        public static readonly SloSortOrder ASC = new SloSortOrder("ASC");

        /// <summary>
        /// Constant DESC for SloSortOrder
        /// </summary>
        public static readonly SloSortOrder DESC = new SloSortOrder("DESC");

        /// <summary>
        /// Constructs a custom SloSortOrder for a value not among the defined constants.
        /// </summary>
        public SloSortOrder(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SloSortOrder FindValue(string value)
        {
            return FindValue<SloSortOrder>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SloSortOrder(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SloState.
    /// </summary>
    public class SloState : ConstantClass
    {
        /// <summary>
        /// Constant CRITICAL for SloState
        /// </summary>
        public static readonly SloState CRITICAL = new SloState("CRITICAL");

        /// <summary>
        /// Constant NODATA for SloState
        /// </summary>
        public static readonly SloState NODATA = new SloState("NODATA");

        /// <summary>
        /// Constant OK for SloState
        /// </summary>
        public static readonly SloState OK = new SloState("OK");

        /// <summary>
        /// Constant WARNING for SloState
        /// </summary>
        public static readonly SloState WARNING = new SloState("WARNING");

        /// <summary>
        /// Constructs a custom SloState for a value not among the defined constants.
        /// </summary>
        public SloState(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SloState FindValue(string value)
        {
            return FindValue<SloState>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SloState(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SloWeekDay.
    /// </summary>
    public class SloWeekDay : ConstantClass
    {
        /// <summary>
        /// Constant FRIDAY for SloWeekDay
        /// </summary>
        public static readonly SloWeekDay FRIDAY = new SloWeekDay("FRIDAY");

        /// <summary>
        /// Constant MONDAY for SloWeekDay
        /// </summary>
        public static readonly SloWeekDay MONDAY = new SloWeekDay("MONDAY");

        /// <summary>
        /// Constant SATURDAY for SloWeekDay
        /// </summary>
        public static readonly SloWeekDay SATURDAY = new SloWeekDay("SATURDAY");

        /// <summary>
        /// Constant SUNDAY for SloWeekDay
        /// </summary>
        public static readonly SloWeekDay SUNDAY = new SloWeekDay("SUNDAY");

        /// <summary>
        /// Constant THURSDAY for SloWeekDay
        /// </summary>
        public static readonly SloWeekDay THURSDAY = new SloWeekDay("THURSDAY");

        /// <summary>
        /// Constant TUESDAY for SloWeekDay
        /// </summary>
        public static readonly SloWeekDay TUESDAY = new SloWeekDay("TUESDAY");

        /// <summary>
        /// Constant WEDNESDAY for SloWeekDay
        /// </summary>
        public static readonly SloWeekDay WEDNESDAY = new SloWeekDay("WEDNESDAY");

        /// <summary>
        /// Constructs a custom SloWeekDay for a value not among the defined constants.
        /// </summary>
        public SloWeekDay(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SloWeekDay FindValue(string value)
        {
            return FindValue<SloWeekDay>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SloWeekDay(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type Source.
    /// </summary>
    public class Source : ConstantClass
    {
        /// <summary>
        /// Constant AWS_INTEGRATION for Source
        /// </summary>
        public static readonly Source AWS_INTEGRATION = new Source("AWS_INTEGRATION");

        /// <summary>
        /// Constant AZURE_VNET_FLOW_LOG for Source
        /// </summary>
        public static readonly Source AZURE_VNET_FLOW_LOG = new Source("AZURE_VNET_FLOW_LOG");

        /// <summary>
        /// Constant CLOUDFRONT_ACCESS_LOG for Source
        /// </summary>
        public static readonly Source CLOUDFRONT_ACCESS_LOG = new Source("CLOUDFRONT_ACCESS_LOG");

        /// <summary>
        /// Constant CLOUDTRAIL for Source
        /// </summary>
        public static readonly Source CLOUDTRAIL = new Source("CLOUDTRAIL");

        /// <summary>
        /// Constant CODE_SEMANTICS for Source
        /// </summary>
        public static readonly Source CODE_SEMANTICS = new Source("CODE_SEMANTICS");

        /// <summary>
        /// Constant CONFIG for Source
        /// </summary>
        public static readonly Source CONFIG = new Source("CONFIG");

        /// <summary>
        /// Constant ELB_ACCESS_LOG for Source
        /// </summary>
        public static readonly Source ELB_ACCESS_LOG = new Source("ELB_ACCESS_LOG");

        /// <summary>
        /// Constant IAM_POLICY for Source
        /// </summary>
        public static readonly Source IAM_POLICY = new Source("IAM_POLICY");

        /// <summary>
        /// Constant S3_ACCESS_LOG for Source
        /// </summary>
        public static readonly Source S3_ACCESS_LOG = new Source("S3_ACCESS_LOG");

        /// <summary>
        /// Constant TELEMETRY for Source
        /// </summary>
        public static readonly Source TELEMETRY = new Source("TELEMETRY");

        /// <summary>
        /// Constant VPC_FLOW_LOG for Source
        /// </summary>
        public static readonly Source VPC_FLOW_LOG = new Source("VPC_FLOW_LOG");

        /// <summary>
        /// Constant WAF_ACCESS_LOG for Source
        /// </summary>
        public static readonly Source WAF_ACCESS_LOG = new Source("WAF_ACCESS_LOG");

        /// <summary>
        /// Constructs a custom Source for a value not among the defined constants.
        /// </summary>
        public Source(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static Source FindValue(string value)
        {
            return FindValue<Source>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator Source(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SpaceDataAccessRoleManagedPolicy.
    /// </summary>
    public class SpaceDataAccessRoleManagedPolicy : ConstantClass
    {
        /// <summary>
        /// Constant AWS_INTEGRATION for SpaceDataAccessRoleManagedPolicy
        /// </summary>
        public static readonly SpaceDataAccessRoleManagedPolicy AWS_INTEGRATION = new SpaceDataAccessRoleManagedPolicy("AWS_INTEGRATION");

        /// <summary>
        /// Constant DEVOPS_AGENT for SpaceDataAccessRoleManagedPolicy
        /// </summary>
        public static readonly SpaceDataAccessRoleManagedPolicy DEVOPS_AGENT = new SpaceDataAccessRoleManagedPolicy("DEVOPS_AGENT");

        /// <summary>
        /// Constant MODEL_INFERENCE for SpaceDataAccessRoleManagedPolicy
        /// </summary>
        public static readonly SpaceDataAccessRoleManagedPolicy MODEL_INFERENCE = new SpaceDataAccessRoleManagedPolicy("MODEL_INFERENCE");

        /// <summary>
        /// Constructs a custom SpaceDataAccessRoleManagedPolicy for a value not among the defined constants.
        /// </summary>
        public SpaceDataAccessRoleManagedPolicy(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SpaceDataAccessRoleManagedPolicy FindValue(string value)
        {
            return FindValue<SpaceDataAccessRoleManagedPolicy>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SpaceDataAccessRoleManagedPolicy(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SpaceStatus.
    /// </summary>
    public class SpaceStatus : ConstantClass
    {
        /// <summary>
        /// Constant ACTIVE for SpaceStatus
        /// </summary>
        public static readonly SpaceStatus ACTIVE = new SpaceStatus("ACTIVE");

        /// <summary>
        /// Constant MOVING for SpaceStatus
        /// </summary>
        public static readonly SpaceStatus MOVING = new SpaceStatus("MOVING");

        /// <summary>
        /// Constant SUSPENDED for SpaceStatus
        /// </summary>
        public static readonly SpaceStatus SUSPENDED = new SpaceStatus("SUSPENDED");

        /// <summary>
        /// Constructs a custom SpaceStatus for a value not among the defined constants.
        /// </summary>
        public SpaceStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SpaceStatus FindValue(string value)
        {
            return FindValue<SpaceStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SpaceStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type TelemetryType.
    /// </summary>
    public class TelemetryType : ConstantClass
    {
        /// <summary>
        /// Constant LOGS for TelemetryType
        /// </summary>
        public static readonly TelemetryType LOGS = new TelemetryType("LOGS");

        /// <summary>
        /// Constant TRACES for TelemetryType
        /// </summary>
        public static readonly TelemetryType TRACES = new TelemetryType("TRACES");

        /// <summary>
        /// Constructs a custom TelemetryType for a value not among the defined constants.
        /// </summary>
        public TelemetryType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TelemetryType FindValue(string value)
        {
            return FindValue<TelemetryType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TelemetryType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ThresholdMode.
    /// </summary>
    public class ThresholdMode : ConstantClass
    {
        /// <summary>
        /// Constant COUNT_OF_RESULTS for ThresholdMode
        /// </summary>
        public static readonly ThresholdMode COUNT_OF_RESULTS = new ThresholdMode("COUNT_OF_RESULTS");

        /// <summary>
        /// Constant FIELD_VALUE for ThresholdMode
        /// </summary>
        public static readonly ThresholdMode FIELD_VALUE = new ThresholdMode("FIELD_VALUE");

        /// <summary>
        /// Constructs a custom ThresholdMode for a value not among the defined constants.
        /// </summary>
        public ThresholdMode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ThresholdMode FindValue(string value)
        {
            return FindValue<ThresholdMode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ThresholdMode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type TraceAttributeName.
    /// </summary>
    public class TraceAttributeName : ConstantClass
    {
        /// <summary>
        /// Constant MODEL for TraceAttributeName
        /// </summary>
        public static readonly TraceAttributeName MODEL = new TraceAttributeName("MODEL");

        /// <summary>
        /// Constant SYSTEM_INSTRUCTIONS for TraceAttributeName
        /// </summary>
        public static readonly TraceAttributeName SYSTEM_INSTRUCTIONS = new TraceAttributeName("SYSTEM_INSTRUCTIONS");

        /// <summary>
        /// Constant TOOL_NAME for TraceAttributeName
        /// </summary>
        public static readonly TraceAttributeName TOOL_NAME = new TraceAttributeName("TOOL_NAME");

        /// <summary>
        /// Constructs a custom TraceAttributeName for a value not among the defined constants.
        /// </summary>
        public TraceAttributeName(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TraceAttributeName FindValue(string value)
        {
            return FindValue<TraceAttributeName>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TraceAttributeName(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type TraceMetricName.
    /// </summary>
    public class TraceMetricName : ConstantClass
    {
        /// <summary>
        /// Constant FAILED for TraceMetricName
        /// </summary>
        public static readonly TraceMetricName FAILED = new TraceMetricName("FAILED");

        /// <summary>
        /// Constant INPUT_TOKENS for TraceMetricName
        /// </summary>
        public static readonly TraceMetricName INPUT_TOKENS = new TraceMetricName("INPUT_TOKENS");

        /// <summary>
        /// Constant MODEL_CALLS for TraceMetricName
        /// </summary>
        public static readonly TraceMetricName MODEL_CALLS = new TraceMetricName("MODEL_CALLS");

        /// <summary>
        /// Constant OUTPUT_TOKENS for TraceMetricName
        /// </summary>
        public static readonly TraceMetricName OUTPUT_TOKENS = new TraceMetricName("OUTPUT_TOKENS");

        /// <summary>
        /// Constant TOOL_CALLS for TraceMetricName
        /// </summary>
        public static readonly TraceMetricName TOOL_CALLS = new TraceMetricName("TOOL_CALLS");

        /// <summary>
        /// Constant TURN_LATENCY_MS for TraceMetricName
        /// </summary>
        public static readonly TraceMetricName TURN_LATENCY_MS = new TraceMetricName("TURN_LATENCY_MS");

        /// <summary>
        /// Constructs a custom TraceMetricName for a value not among the defined constants.
        /// </summary>
        public TraceMetricName(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TraceMetricName FindValue(string value)
        {
            return FindValue<TraceMetricName>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TraceMetricName(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type TraceStatsStatus.
    /// </summary>
    public class TraceStatsStatus : ConstantClass
    {
        /// <summary>
        /// Constant AVAILABLE for TraceStatsStatus
        /// </summary>
        public static readonly TraceStatsStatus AVAILABLE = new TraceStatsStatus("AVAILABLE");

        /// <summary>
        /// Constant PENDING for TraceStatsStatus
        /// </summary>
        public static readonly TraceStatsStatus PENDING = new TraceStatsStatus("PENDING");

        /// <summary>
        /// Constant UNAVAILABLE for TraceStatsStatus
        /// </summary>
        public static readonly TraceStatsStatus UNAVAILABLE = new TraceStatsStatus("UNAVAILABLE");

        /// <summary>
        /// Constructs a custom TraceStatsStatus for a value not among the defined constants.
        /// </summary>
        public TraceStatsStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TraceStatsStatus FindValue(string value)
        {
            return FindValue<TraceStatsStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TraceStatsStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type TraceStatsStatusReason.
    /// </summary>
    public class TraceStatsStatusReason : ConstantClass
    {
        /// <summary>
        /// Constant ACCESS_DENIED for TraceStatsStatusReason
        /// </summary>
        public static readonly TraceStatsStatusReason ACCESS_DENIED = new TraceStatsStatusReason("ACCESS_DENIED");

        /// <summary>
        /// Constant INTERNAL_ERROR for TraceStatsStatusReason
        /// </summary>
        public static readonly TraceStatsStatusReason INTERNAL_ERROR = new TraceStatsStatusReason("INTERNAL_ERROR");

        /// <summary>
        /// Constant NO_TRACES for TraceStatsStatusReason
        /// </summary>
        public static readonly TraceStatsStatusReason NO_TRACES = new TraceStatsStatusReason("NO_TRACES");

        /// <summary>
        /// Constant QUERY_FAILED for TraceStatsStatusReason
        /// </summary>
        public static readonly TraceStatsStatusReason QUERY_FAILED = new TraceStatsStatusReason("QUERY_FAILED");

        /// <summary>
        /// Constant SCAN_LIMIT for TraceStatsStatusReason
        /// </summary>
        public static readonly TraceStatsStatusReason SCAN_LIMIT = new TraceStatsStatusReason("SCAN_LIMIT");

        /// <summary>
        /// Constant SPANS_NOT_FOUND for TraceStatsStatusReason
        /// </summary>
        public static readonly TraceStatsStatusReason SPANS_NOT_FOUND = new TraceStatsStatusReason("SPANS_NOT_FOUND");

        /// <summary>
        /// Constructs a custom TraceStatsStatusReason for a value not among the defined constants.
        /// </summary>
        public TraceStatsStatusReason(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TraceStatsStatusReason FindValue(string value)
        {
            return FindValue<TraceStatsStatusReason>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TraceStatsStatusReason(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type TruncatedField.
    /// </summary>
    public class TruncatedField : ConstantClass
    {
        /// <summary>
        /// Constant Input for TruncatedField
        /// </summary>
        public static readonly TruncatedField Input = new TruncatedField("input");

        /// <summary>
        /// Constant Output for TruncatedField
        /// </summary>
        public static readonly TruncatedField Output = new TruncatedField("output");

        /// <summary>
        /// Constructs a custom TruncatedField for a value not among the defined constants.
        /// </summary>
        public TruncatedField(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TruncatedField FindValue(string value)
        {
            return FindValue<TruncatedField>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TruncatedField(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type Verdict.
    /// </summary>
    public class Verdict : ConstantClass
    {
        /// <summary>
        /// Constant DID_NOT_FINISH for Verdict
        /// </summary>
        public static readonly Verdict DID_NOT_FINISH = new Verdict("DID_NOT_FINISH");

        /// <summary>
        /// Constant FAILED for Verdict
        /// </summary>
        public static readonly Verdict FAILED = new Verdict("FAILED");

        /// <summary>
        /// Constant PASSED for Verdict
        /// </summary>
        public static readonly Verdict PASSED = new Verdict("PASSED");

        /// <summary>
        /// Constructs a custom Verdict for a value not among the defined constants.
        /// </summary>
        public Verdict(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static Verdict FindValue(string value)
        {
            return FindValue<Verdict>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator Verdict(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type VerdictReasonCode.
    /// </summary>
    public class VerdictReasonCode : ConstantClass
    {
        /// <summary>
        /// Constant AVERAGE_ABOVE_MAX for VerdictReasonCode
        /// </summary>
        public static readonly VerdictReasonCode AVERAGE_ABOVE_MAX = new VerdictReasonCode("AVERAGE_ABOVE_MAX");

        /// <summary>
        /// Constant AVERAGE_BELOW_MIN for VerdictReasonCode
        /// </summary>
        public static readonly VerdictReasonCode AVERAGE_BELOW_MIN = new VerdictReasonCode("AVERAGE_BELOW_MIN");

        /// <summary>
        /// Constant BELOW_CONTROL for VerdictReasonCode
        /// </summary>
        public static readonly VerdictReasonCode BELOW_CONTROL = new VerdictReasonCode("BELOW_CONTROL");

        /// <summary>
        /// Constant CONTROL_DID_NOT_FINISH for VerdictReasonCode
        /// </summary>
        public static readonly VerdictReasonCode CONTROL_DID_NOT_FINISH = new VerdictReasonCode("CONTROL_DID_NOT_FINISH");

        /// <summary>
        /// Constant FIXED_CASES_BELOW_MIN for VerdictReasonCode
        /// </summary>
        public static readonly VerdictReasonCode FIXED_CASES_BELOW_MIN = new VerdictReasonCode("FIXED_CASES_BELOW_MIN");

        /// <summary>
        /// Constant INTERNAL_ERROR for VerdictReasonCode
        /// </summary>
        public static readonly VerdictReasonCode INTERNAL_ERROR = new VerdictReasonCode("INTERNAL_ERROR");

        /// <summary>
        /// Constant NOT_SCORED_RATE_ABOVE_MAX for VerdictReasonCode
        /// </summary>
        public static readonly VerdictReasonCode NOT_SCORED_RATE_ABOVE_MAX = new VerdictReasonCode("NOT_SCORED_RATE_ABOVE_MAX");

        /// <summary>
        /// Constant PASSED for VerdictReasonCode
        /// </summary>
        public static readonly VerdictReasonCode PASSED = new VerdictReasonCode("PASSED");

        /// <summary>
        /// Constant PASS_RATE_BELOW_MIN for VerdictReasonCode
        /// </summary>
        public static readonly VerdictReasonCode PASS_RATE_BELOW_MIN = new VerdictReasonCode("PASS_RATE_BELOW_MIN");

        /// <summary>
        /// Constant REGRESSED_CASES_ABOVE_MAX for VerdictReasonCode
        /// </summary>
        public static readonly VerdictReasonCode REGRESSED_CASES_ABOVE_MAX = new VerdictReasonCode("REGRESSED_CASES_ABOVE_MAX");

        /// <summary>
        /// Constant RESULTS_WRITE_DENIED for VerdictReasonCode
        /// </summary>
        public static readonly VerdictReasonCode RESULTS_WRITE_DENIED = new VerdictReasonCode("RESULTS_WRITE_DENIED");

        /// <summary>
        /// Constant RESULTS_WRITE_FAILED for VerdictReasonCode
        /// </summary>
        public static readonly VerdictReasonCode RESULTS_WRITE_FAILED = new VerdictReasonCode("RESULTS_WRITE_FAILED");

        /// <summary>
        /// Constant RUNNER_FAILED for VerdictReasonCode
        /// </summary>
        public static readonly VerdictReasonCode RUNNER_FAILED = new VerdictReasonCode("RUNNER_FAILED");

        /// <summary>
        /// Constant SCORE_REGRESSED for VerdictReasonCode
        /// </summary>
        public static readonly VerdictReasonCode SCORE_REGRESSED = new VerdictReasonCode("SCORE_REGRESSED");

        /// <summary>
        /// Constant STOPPED for VerdictReasonCode
        /// </summary>
        public static readonly VerdictReasonCode STOPPED = new VerdictReasonCode("STOPPED");

        /// <summary>
        /// Constant UNPAIRED_CASE_RATE_ABOVE_MAX for VerdictReasonCode
        /// </summary>
        public static readonly VerdictReasonCode UNPAIRED_CASE_RATE_ABOVE_MAX = new VerdictReasonCode("UNPAIRED_CASE_RATE_ABOVE_MAX");

        /// <summary>
        /// Constructs a custom VerdictReasonCode for a value not among the defined constants.
        /// </summary>
        public VerdictReasonCode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static VerdictReasonCode FindValue(string value)
        {
            return FindValue<VerdictReasonCode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator VerdictReasonCode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ViewType.
    /// </summary>
    public class ViewType : ConstantClass
    {
        /// <summary>
        /// Constant MANAGED for ViewType
        /// </summary>
        public static readonly ViewType MANAGED = new ViewType("MANAGED");

        /// <summary>
        /// Constant USER for ViewType
        /// </summary>
        public static readonly ViewType USER = new ViewType("USER");

        /// <summary>
        /// Constructs a custom ViewType for a value not among the defined constants.
        /// </summary>
        public ViewType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ViewType FindValue(string value)
        {
            return FindValue<ViewType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ViewType(string value)
        {
            return FindValue(value);
        }
    }
}
