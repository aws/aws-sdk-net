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

namespace Amazon.AmplifyGen3
{
    /// <summary>
    /// Constants used for properties of type AccessControlGrantType.
    /// </summary>
    public class AccessControlGrantType : ConstantClass
    {
        /// <summary>
        /// Constant CODE for AccessControlGrantType
        /// </summary>
        public static readonly AccessControlGrantType CODE = new AccessControlGrantType("CODE");

        /// <summary>
        /// Constant CODE_WITH_PKCE for AccessControlGrantType
        /// </summary>
        public static readonly AccessControlGrantType CODE_WITH_PKCE = new AccessControlGrantType("CODE_WITH_PKCE");

        /// <summary>
        /// Constructs a custom AccessControlGrantType for a value not among the defined constants.
        /// </summary>
        public AccessControlGrantType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AccessControlGrantType FindValue(string value)
        {
            return FindValue<AccessControlGrantType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AccessControlGrantType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AccessControlScope.
    /// </summary>
    public class AccessControlScope : ConstantClass
    {
        /// <summary>
        /// Constant ALL_DEPLOYMENTS for AccessControlScope
        /// </summary>
        public static readonly AccessControlScope ALL_DEPLOYMENTS = new AccessControlScope("ALL_DEPLOYMENTS");

        /// <summary>
        /// Constant NON_ACTIVE_DEPLOYMENTS for AccessControlScope
        /// </summary>
        public static readonly AccessControlScope NON_ACTIVE_DEPLOYMENTS = new AccessControlScope("NON_ACTIVE_DEPLOYMENTS");

        /// <summary>
        /// Constructs a custom AccessControlScope for a value not among the defined constants.
        /// </summary>
        public AccessControlScope(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AccessControlScope FindValue(string value)
        {
            return FindValue<AccessControlScope>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AccessControlScope(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AccessControlStatus.
    /// </summary>
    public class AccessControlStatus : ConstantClass
    {
        /// <summary>
        /// Constant DISABLED for AccessControlStatus
        /// </summary>
        public static readonly AccessControlStatus DISABLED = new AccessControlStatus("DISABLED");

        /// <summary>
        /// Constant DISABLE_FAILED for AccessControlStatus
        /// </summary>
        public static readonly AccessControlStatus DISABLE_FAILED = new AccessControlStatus("DISABLE_FAILED");

        /// <summary>
        /// Constant DISABLING for AccessControlStatus
        /// </summary>
        public static readonly AccessControlStatus DISABLING = new AccessControlStatus("DISABLING");

        /// <summary>
        /// Constant ENABLED for AccessControlStatus
        /// </summary>
        public static readonly AccessControlStatus ENABLED = new AccessControlStatus("ENABLED");

        /// <summary>
        /// Constant ENABLE_FAILED for AccessControlStatus
        /// </summary>
        public static readonly AccessControlStatus ENABLE_FAILED = new AccessControlStatus("ENABLE_FAILED");

        /// <summary>
        /// Constant ENABLING for AccessControlStatus
        /// </summary>
        public static readonly AccessControlStatus ENABLING = new AccessControlStatus("ENABLING");

        /// <summary>
        /// Constant UPDATE_FAILED for AccessControlStatus
        /// </summary>
        public static readonly AccessControlStatus UPDATE_FAILED = new AccessControlStatus("UPDATE_FAILED");

        /// <summary>
        /// Constant UPDATING for AccessControlStatus
        /// </summary>
        public static readonly AccessControlStatus UPDATING = new AccessControlStatus("UPDATING");

        /// <summary>
        /// Constructs a custom AccessControlStatus for a value not among the defined constants.
        /// </summary>
        public AccessControlStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AccessControlStatus FindValue(string value)
        {
            return FindValue<AccessControlStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AccessControlStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AccessControlTokenType.
    /// </summary>
    public class AccessControlTokenType : ConstantClass
    {
        /// <summary>
        /// Constant ACCESS for AccessControlTokenType
        /// </summary>
        public static readonly AccessControlTokenType ACCESS = new AccessControlTokenType("ACCESS");

        /// <summary>
        /// Constant ID for AccessControlTokenType
        /// </summary>
        public static readonly AccessControlTokenType ID = new AccessControlTokenType("ID");

        /// <summary>
        /// Constructs a custom AccessControlTokenType for a value not among the defined constants.
        /// </summary>
        public AccessControlTokenType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AccessControlTokenType FindValue(string value)
        {
            return FindValue<AccessControlTokenType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AccessControlTokenType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AccessRuleOperator.
    /// </summary>
    public class AccessRuleOperator : ConstantClass
    {
        /// <summary>
        /// Constant BEGINS_WITH for AccessRuleOperator
        /// </summary>
        public static readonly AccessRuleOperator BEGINS_WITH = new AccessRuleOperator("BEGINS_WITH");

        /// <summary>
        /// Constant CONTAINS for AccessRuleOperator
        /// </summary>
        public static readonly AccessRuleOperator CONTAINS = new AccessRuleOperator("CONTAINS");

        /// <summary>
        /// Constant ENDS_WITH for AccessRuleOperator
        /// </summary>
        public static readonly AccessRuleOperator ENDS_WITH = new AccessRuleOperator("ENDS_WITH");

        /// <summary>
        /// Constant EQUALS for AccessRuleOperator
        /// </summary>
        public static readonly AccessRuleOperator EQUALS = new AccessRuleOperator("EQUALS");

        /// <summary>
        /// Constructs a custom AccessRuleOperator for a value not among the defined constants.
        /// </summary>
        public AccessRuleOperator(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AccessRuleOperator FindValue(string value)
        {
            return FindValue<AccessRuleOperator>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AccessRuleOperator(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AliasType.
    /// </summary>
    public class AliasType : ConstantClass
    {
        /// <summary>
        /// Constant BRANCH for AliasType
        /// </summary>
        public static readonly AliasType BRANCH = new AliasType("BRANCH");

        /// <summary>
        /// Constant ENVIRONMENT for AliasType
        /// </summary>
        public static readonly AliasType ENVIRONMENT = new AliasType("ENVIRONMENT");

        /// <summary>
        /// Constant PULL_REQUEST for AliasType
        /// </summary>
        public static readonly AliasType PULL_REQUEST = new AliasType("PULL_REQUEST");

        /// <summary>
        /// Constructs a custom AliasType for a value not among the defined constants.
        /// </summary>
        public AliasType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AliasType FindValue(string value)
        {
            return FindValue<AliasType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AliasType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ApiKeyStatus.
    /// </summary>
    public class ApiKeyStatus : ConstantClass
    {
        /// <summary>
        /// Constant ACTIVE for ApiKeyStatus
        /// </summary>
        public static readonly ApiKeyStatus ACTIVE = new ApiKeyStatus("ACTIVE");

        /// <summary>
        /// Constant INACTIVE for ApiKeyStatus
        /// </summary>
        public static readonly ApiKeyStatus INACTIVE = new ApiKeyStatus("INACTIVE");

        /// <summary>
        /// Constructs a custom ApiKeyStatus for a value not among the defined constants.
        /// </summary>
        public ApiKeyStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ApiKeyStatus FindValue(string value)
        {
            return FindValue<ApiKeyStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ApiKeyStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AppEnvironmentType.
    /// </summary>
    public class AppEnvironmentType : ConstantClass
    {
        /// <summary>
        /// Constant PREVIEW for AppEnvironmentType
        /// </summary>
        public static readonly AppEnvironmentType PREVIEW = new AppEnvironmentType("PREVIEW");

        /// <summary>
        /// Constant PRODUCTION for AppEnvironmentType
        /// </summary>
        public static readonly AppEnvironmentType PRODUCTION = new AppEnvironmentType("PRODUCTION");

        /// <summary>
        /// Constructs a custom AppEnvironmentType for a value not among the defined constants.
        /// </summary>
        public AppEnvironmentType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AppEnvironmentType FindValue(string value)
        {
            return FindValue<AppEnvironmentType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AppEnvironmentType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type BackendStatus.
    /// </summary>
    public class BackendStatus : ConstantClass
    {
        /// <summary>
        /// Constant CREATING for BackendStatus
        /// </summary>
        public static readonly BackendStatus CREATING = new BackendStatus("CREATING");

        /// <summary>
        /// Constant DELETING for BackendStatus
        /// </summary>
        public static readonly BackendStatus DELETING = new BackendStatus("DELETING");

        /// <summary>
        /// Constant PAUSED for BackendStatus
        /// </summary>
        public static readonly BackendStatus PAUSED = new BackendStatus("PAUSED");

        /// <summary>
        /// Constant PAUSING for BackendStatus
        /// </summary>
        public static readonly BackendStatus PAUSING = new BackendStatus("PAUSING");

        /// <summary>
        /// Constant READY for BackendStatus
        /// </summary>
        public static readonly BackendStatus READY = new BackendStatus("READY");

        /// <summary>
        /// Constant RESUMING for BackendStatus
        /// </summary>
        public static readonly BackendStatus RESUMING = new BackendStatus("RESUMING");

        /// <summary>
        /// Constructs a custom BackendStatus for a value not among the defined constants.
        /// </summary>
        public BackendStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static BackendStatus FindValue(string value)
        {
            return FindValue<BackendStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator BackendStatus(string value)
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
        /// Constant CREATING for BranchStatus
        /// </summary>
        public static readonly BranchStatus CREATING = new BranchStatus("CREATING");

        /// <summary>
        /// Constant DELETING for BranchStatus
        /// </summary>
        public static readonly BranchStatus DELETING = new BranchStatus("DELETING");

        /// <summary>
        /// Constant FAILED_TO_CREATE for BranchStatus
        /// </summary>
        public static readonly BranchStatus FAILED_TO_CREATE = new BranchStatus("FAILED_TO_CREATE");

        /// <summary>
        /// Constant PAUSED for BranchStatus
        /// </summary>
        public static readonly BranchStatus PAUSED = new BranchStatus("PAUSED");

        /// <summary>
        /// Constant PAUSING for BranchStatus
        /// </summary>
        public static readonly BranchStatus PAUSING = new BranchStatus("PAUSING");

        /// <summary>
        /// Constant READY for BranchStatus
        /// </summary>
        public static readonly BranchStatus READY = new BranchStatus("READY");

        /// <summary>
        /// Constant RESUMING for BranchStatus
        /// </summary>
        public static readonly BranchStatus RESUMING = new BranchStatus("RESUMING");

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
    /// Constants used for properties of type CertificateStatus.
    /// </summary>
    public class CertificateStatus : ConstantClass
    {
        /// <summary>
        /// Constant FAILED for CertificateStatus
        /// </summary>
        public static readonly CertificateStatus FAILED = new CertificateStatus("FAILED");

        /// <summary>
        /// Constant ISSUED for CertificateStatus
        /// </summary>
        public static readonly CertificateStatus ISSUED = new CertificateStatus("ISSUED");

        /// <summary>
        /// Constant PENDING_VERIFICATION for CertificateStatus
        /// </summary>
        public static readonly CertificateStatus PENDING_VERIFICATION = new CertificateStatus("PENDING_VERIFICATION");

        /// <summary>
        /// Constructs a custom CertificateStatus for a value not among the defined constants.
        /// </summary>
        public CertificateStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static CertificateStatus FindValue(string value)
        {
            return FindValue<CertificateStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator CertificateStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type CloudWatchLogsDeliveryStatus.
    /// </summary>
    public class CloudWatchLogsDeliveryStatus : ConstantClass
    {
        /// <summary>
        /// Constant DISABLED for CloudWatchLogsDeliveryStatus
        /// </summary>
        public static readonly CloudWatchLogsDeliveryStatus DISABLED = new CloudWatchLogsDeliveryStatus("DISABLED");

        /// <summary>
        /// Constant ENABLED for CloudWatchLogsDeliveryStatus
        /// </summary>
        public static readonly CloudWatchLogsDeliveryStatus ENABLED = new CloudWatchLogsDeliveryStatus("ENABLED");

        /// <summary>
        /// Constructs a custom CloudWatchLogsDeliveryStatus for a value not among the defined constants.
        /// </summary>
        public CloudWatchLogsDeliveryStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static CloudWatchLogsDeliveryStatus FindValue(string value)
        {
            return FindValue<CloudWatchLogsDeliveryStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator CloudWatchLogsDeliveryStatus(string value)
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
        /// Constant BUILD for ConnectionType
        /// </summary>
        public static readonly ConnectionType BUILD = new ConnectionType("BUILD");

        /// <summary>
        /// Constant COMPUTE for ConnectionType
        /// </summary>
        public static readonly ConnectionType COMPUTE = new ConnectionType("COMPUTE");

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
    /// Constants used for properties of type DatabaseCloudWatchLogsDeliveryStatus.
    /// </summary>
    public class DatabaseCloudWatchLogsDeliveryStatus : ConstantClass
    {
        /// <summary>
        /// Constant DISABLED for DatabaseCloudWatchLogsDeliveryStatus
        /// </summary>
        public static readonly DatabaseCloudWatchLogsDeliveryStatus DISABLED = new DatabaseCloudWatchLogsDeliveryStatus("DISABLED");

        /// <summary>
        /// Constant ENABLED for DatabaseCloudWatchLogsDeliveryStatus
        /// </summary>
        public static readonly DatabaseCloudWatchLogsDeliveryStatus ENABLED = new DatabaseCloudWatchLogsDeliveryStatus("ENABLED");

        /// <summary>
        /// Constructs a custom DatabaseCloudWatchLogsDeliveryStatus for a value not among the defined constants.
        /// </summary>
        public DatabaseCloudWatchLogsDeliveryStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DatabaseCloudWatchLogsDeliveryStatus FindValue(string value)
        {
            return FindValue<DatabaseCloudWatchLogsDeliveryStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DatabaseCloudWatchLogsDeliveryStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DatabaseS3DeliveryStatus.
    /// </summary>
    public class DatabaseS3DeliveryStatus : ConstantClass
    {
        /// <summary>
        /// Constant DISABLED for DatabaseS3DeliveryStatus
        /// </summary>
        public static readonly DatabaseS3DeliveryStatus DISABLED = new DatabaseS3DeliveryStatus("DISABLED");

        /// <summary>
        /// Constant ENABLED for DatabaseS3DeliveryStatus
        /// </summary>
        public static readonly DatabaseS3DeliveryStatus ENABLED = new DatabaseS3DeliveryStatus("ENABLED");

        /// <summary>
        /// Constructs a custom DatabaseS3DeliveryStatus for a value not among the defined constants.
        /// </summary>
        public DatabaseS3DeliveryStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DatabaseS3DeliveryStatus FindValue(string value)
        {
            return FindValue<DatabaseS3DeliveryStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DatabaseS3DeliveryStatus(string value)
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
        /// Constant CANCELLED for DeploymentStatus
        /// </summary>
        public static readonly DeploymentStatus CANCELLED = new DeploymentStatus("CANCELLED");

        /// <summary>
        /// Constant EXPIRED for DeploymentStatus
        /// </summary>
        public static readonly DeploymentStatus EXPIRED = new DeploymentStatus("EXPIRED");

        /// <summary>
        /// Constant FAILED for DeploymentStatus
        /// </summary>
        public static readonly DeploymentStatus FAILED = new DeploymentStatus("FAILED");

        /// <summary>
        /// Constant IN_PROGRESS for DeploymentStatus
        /// </summary>
        public static readonly DeploymentStatus IN_PROGRESS = new DeploymentStatus("IN_PROGRESS");

        /// <summary>
        /// Constant QUEUED for DeploymentStatus
        /// </summary>
        public static readonly DeploymentStatus QUEUED = new DeploymentStatus("QUEUED");

        /// <summary>
        /// Constant SUCCEEDED for DeploymentStatus
        /// </summary>
        public static readonly DeploymentStatus SUCCEEDED = new DeploymentStatus("SUCCEEDED");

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
    /// Constants used for properties of type DeploymentStatusReasonCode.
    /// </summary>
    public class DeploymentStatusReasonCode : ConstantClass
    {
        /// <summary>
        /// Constant AT_ACCOUNT_CONCURRENCY_LIMIT for DeploymentStatusReasonCode
        /// </summary>
        public static readonly DeploymentStatusReasonCode AT_ACCOUNT_CONCURRENCY_LIMIT = new DeploymentStatusReasonCode("AT_ACCOUNT_CONCURRENCY_LIMIT");

        /// <summary>
        /// Constant BINDING_RESOLUTION_FAILED for DeploymentStatusReasonCode
        /// </summary>
        public static readonly DeploymentStatusReasonCode BINDING_RESOLUTION_FAILED = new DeploymentStatusReasonCode("BINDING_RESOLUTION_FAILED");

        /// <summary>
        /// Constant BRANCH_LIMIT_EXCEEDED for DeploymentStatusReasonCode
        /// </summary>
        public static readonly DeploymentStatusReasonCode BRANCH_LIMIT_EXCEEDED = new DeploymentStatusReasonCode("BRANCH_LIMIT_EXCEEDED");

        /// <summary>
        /// Constant BUILD_FAILED for DeploymentStatusReasonCode
        /// </summary>
        public static readonly DeploymentStatusReasonCode BUILD_FAILED = new DeploymentStatusReasonCode("BUILD_FAILED");

        /// <summary>
        /// Constant BUILD_TIMEOUT for DeploymentStatusReasonCode
        /// </summary>
        public static readonly DeploymentStatusReasonCode BUILD_TIMEOUT = new DeploymentStatusReasonCode("BUILD_TIMEOUT");

        /// <summary>
        /// Constant COLLAPSED for DeploymentStatusReasonCode
        /// </summary>
        public static readonly DeploymentStatusReasonCode COLLAPSED = new DeploymentStatusReasonCode("COLLAPSED");

        /// <summary>
        /// Constant CONFIG_RETRIEVAL_FAILED for DeploymentStatusReasonCode
        /// </summary>
        public static readonly DeploymentStatusReasonCode CONFIG_RETRIEVAL_FAILED = new DeploymentStatusReasonCode("CONFIG_RETRIEVAL_FAILED");

        /// <summary>
        /// Constant GIT_CLONE_FAILED for DeploymentStatusReasonCode
        /// </summary>
        public static readonly DeploymentStatusReasonCode GIT_CLONE_FAILED = new DeploymentStatusReasonCode("GIT_CLONE_FAILED");

        /// <summary>
        /// Constant INTERNAL_SERVICE_ERROR for DeploymentStatusReasonCode
        /// </summary>
        public static readonly DeploymentStatusReasonCode INTERNAL_SERVICE_ERROR = new DeploymentStatusReasonCode("INTERNAL_SERVICE_ERROR");

        /// <summary>
        /// Constant MIGRATION_FAILED for DeploymentStatusReasonCode
        /// </summary>
        public static readonly DeploymentStatusReasonCode MIGRATION_FAILED = new DeploymentStatusReasonCode("MIGRATION_FAILED");

        /// <summary>
        /// Constant OTHER_DEPLOYMENT_IN_PROGRESS for DeploymentStatusReasonCode
        /// </summary>
        public static readonly DeploymentStatusReasonCode OTHER_DEPLOYMENT_IN_PROGRESS = new DeploymentStatusReasonCode("OTHER_DEPLOYMENT_IN_PROGRESS");

        /// <summary>
        /// Constant OUTPUT_DIRECTORY_NOT_FOUND for DeploymentStatusReasonCode
        /// </summary>
        public static readonly DeploymentStatusReasonCode OUTPUT_DIRECTORY_NOT_FOUND = new DeploymentStatusReasonCode("OUTPUT_DIRECTORY_NOT_FOUND");

        /// <summary>
        /// Constant PUBLISHABLE_KEY_LIMIT_EXCEEDED for DeploymentStatusReasonCode
        /// </summary>
        public static readonly DeploymentStatusReasonCode PUBLISHABLE_KEY_LIMIT_EXCEEDED = new DeploymentStatusReasonCode("PUBLISHABLE_KEY_LIMIT_EXCEEDED");

        /// <summary>
        /// Constant RESOURCE_DELETED for DeploymentStatusReasonCode
        /// </summary>
        public static readonly DeploymentStatusReasonCode RESOURCE_DELETED = new DeploymentStatusReasonCode("RESOURCE_DELETED");

        /// <summary>
        /// Constant ROLE_NOT_ASSUMABLE for DeploymentStatusReasonCode
        /// </summary>
        public static readonly DeploymentStatusReasonCode ROLE_NOT_ASSUMABLE = new DeploymentStatusReasonCode("ROLE_NOT_ASSUMABLE");

        /// <summary>
        /// Constant SOURCE_DOWNLOAD_FAILED for DeploymentStatusReasonCode
        /// </summary>
        public static readonly DeploymentStatusReasonCode SOURCE_DOWNLOAD_FAILED = new DeploymentStatusReasonCode("SOURCE_DOWNLOAD_FAILED");

        /// <summary>
        /// Constructs a custom DeploymentStatusReasonCode for a value not among the defined constants.
        /// </summary>
        public DeploymentStatusReasonCode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DeploymentStatusReasonCode FindValue(string value)
        {
            return FindValue<DeploymentStatusReasonCode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DeploymentStatusReasonCode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DeploymentStepStatus.
    /// </summary>
    public class DeploymentStepStatus : ConstantClass
    {
        /// <summary>
        /// Constant FAILED for DeploymentStepStatus
        /// </summary>
        public static readonly DeploymentStepStatus FAILED = new DeploymentStepStatus("FAILED");

        /// <summary>
        /// Constant IN_PROGRESS for DeploymentStepStatus
        /// </summary>
        public static readonly DeploymentStepStatus IN_PROGRESS = new DeploymentStepStatus("IN_PROGRESS");

        /// <summary>
        /// Constant NOT_STARTED for DeploymentStepStatus
        /// </summary>
        public static readonly DeploymentStepStatus NOT_STARTED = new DeploymentStepStatus("NOT_STARTED");

        /// <summary>
        /// Constant SUCCEEDED for DeploymentStepStatus
        /// </summary>
        public static readonly DeploymentStepStatus SUCCEEDED = new DeploymentStepStatus("SUCCEEDED");

        /// <summary>
        /// Constructs a custom DeploymentStepStatus for a value not among the defined constants.
        /// </summary>
        public DeploymentStepStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DeploymentStepStatus FindValue(string value)
        {
            return FindValue<DeploymentStepStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DeploymentStepStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DeploymentTriggerEvent.
    /// </summary>
    public class DeploymentTriggerEvent : ConstantClass
    {
        /// <summary>
        /// Constant FORK_PULL_REQUEST for DeploymentTriggerEvent
        /// </summary>
        public static readonly DeploymentTriggerEvent FORK_PULL_REQUEST = new DeploymentTriggerEvent("FORK_PULL_REQUEST");

        /// <summary>
        /// Constant PULL_REQUEST for DeploymentTriggerEvent
        /// </summary>
        public static readonly DeploymentTriggerEvent PULL_REQUEST = new DeploymentTriggerEvent("PULL_REQUEST");

        /// <summary>
        /// Constant PUSH for DeploymentTriggerEvent
        /// </summary>
        public static readonly DeploymentTriggerEvent PUSH = new DeploymentTriggerEvent("PUSH");

        /// <summary>
        /// Constructs a custom DeploymentTriggerEvent for a value not among the defined constants.
        /// </summary>
        public DeploymentTriggerEvent(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DeploymentTriggerEvent FindValue(string value)
        {
            return FindValue<DeploymentTriggerEvent>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DeploymentTriggerEvent(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DnsManagementType.
    /// </summary>
    public class DnsManagementType : ConstantClass
    {
        /// <summary>
        /// Constant MANUAL for DnsManagementType
        /// </summary>
        public static readonly DnsManagementType MANUAL = new DnsManagementType("MANUAL");

        /// <summary>
        /// Constant NS_DELEGATION for DnsManagementType
        /// </summary>
        public static readonly DnsManagementType NS_DELEGATION = new DnsManagementType("NS_DELEGATION");

        /// <summary>
        /// Constant ROUTE_53 for DnsManagementType
        /// </summary>
        public static readonly DnsManagementType ROUTE_53 = new DnsManagementType("ROUTE_53");

        /// <summary>
        /// Constructs a custom DnsManagementType for a value not among the defined constants.
        /// </summary>
        public DnsManagementType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DnsManagementType FindValue(string value)
        {
            return FindValue<DnsManagementType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DnsManagementType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DnsRecordPurpose.
    /// </summary>
    public class DnsRecordPurpose : ConstantClass
    {
        /// <summary>
        /// Constant CERTIFICATE_VALIDATION for DnsRecordPurpose
        /// </summary>
        public static readonly DnsRecordPurpose CERTIFICATE_VALIDATION = new DnsRecordPurpose("CERTIFICATE_VALIDATION");

        /// <summary>
        /// Constant DNS_VALIDATION for DnsRecordPurpose
        /// </summary>
        public static readonly DnsRecordPurpose DNS_VALIDATION = new DnsRecordPurpose("DNS_VALIDATION");

        /// <summary>
        /// Constant NAMESERVER_DELEGATION for DnsRecordPurpose
        /// </summary>
        public static readonly DnsRecordPurpose NAMESERVER_DELEGATION = new DnsRecordPurpose("NAMESERVER_DELEGATION");

        /// <summary>
        /// Constant OWNERSHIP_VERIFICATION for DnsRecordPurpose
        /// </summary>
        public static readonly DnsRecordPurpose OWNERSHIP_VERIFICATION = new DnsRecordPurpose("OWNERSHIP_VERIFICATION");

        /// <summary>
        /// Constructs a custom DnsRecordPurpose for a value not among the defined constants.
        /// </summary>
        public DnsRecordPurpose(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DnsRecordPurpose FindValue(string value)
        {
            return FindValue<DnsRecordPurpose>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DnsRecordPurpose(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DnsRecordType.
    /// </summary>
    public class DnsRecordType : ConstantClass
    {
        /// <summary>
        /// Constant A for DnsRecordType
        /// </summary>
        public static readonly DnsRecordType A = new DnsRecordType("A");

        /// <summary>
        /// Constant AAAA for DnsRecordType
        /// </summary>
        public static readonly DnsRecordType AAAA = new DnsRecordType("AAAA");

        /// <summary>
        /// Constant CNAME for DnsRecordType
        /// </summary>
        public static readonly DnsRecordType CNAME = new DnsRecordType("CNAME");

        /// <summary>
        /// Constant NS for DnsRecordType
        /// </summary>
        public static readonly DnsRecordType NS = new DnsRecordType("NS");

        /// <summary>
        /// Constant TXT for DnsRecordType
        /// </summary>
        public static readonly DnsRecordType TXT = new DnsRecordType("TXT");

        /// <summary>
        /// Constructs a custom DnsRecordType for a value not among the defined constants.
        /// </summary>
        public DnsRecordType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DnsRecordType FindValue(string value)
        {
            return FindValue<DnsRecordType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DnsRecordType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DomainAssociationStatus.
    /// </summary>
    public class DomainAssociationStatus : ConstantClass
    {
        /// <summary>
        /// Constant ACTIVE for DomainAssociationStatus
        /// </summary>
        public static readonly DomainAssociationStatus ACTIVE = new DomainAssociationStatus("ACTIVE");

        /// <summary>
        /// Constant CREATE_FAILED for DomainAssociationStatus
        /// </summary>
        public static readonly DomainAssociationStatus CREATE_FAILED = new DomainAssociationStatus("CREATE_FAILED");

        /// <summary>
        /// Constant CREATING for DomainAssociationStatus
        /// </summary>
        public static readonly DomainAssociationStatus CREATING = new DomainAssociationStatus("CREATING");

        /// <summary>
        /// Constant DELETE_FAILED for DomainAssociationStatus
        /// </summary>
        public static readonly DomainAssociationStatus DELETE_FAILED = new DomainAssociationStatus("DELETE_FAILED");

        /// <summary>
        /// Constant DELETING for DomainAssociationStatus
        /// </summary>
        public static readonly DomainAssociationStatus DELETING = new DomainAssociationStatus("DELETING");

        /// <summary>
        /// Constant PENDING_CERTIFICATE_VALIDATION for DomainAssociationStatus
        /// </summary>
        public static readonly DomainAssociationStatus PENDING_CERTIFICATE_VALIDATION = new DomainAssociationStatus("PENDING_CERTIFICATE_VALIDATION");

        /// <summary>
        /// Constant PENDING_DNS_VALIDATION for DomainAssociationStatus
        /// </summary>
        public static readonly DomainAssociationStatus PENDING_DNS_VALIDATION = new DomainAssociationStatus("PENDING_DNS_VALIDATION");

        /// <summary>
        /// Constant PENDING_NS_DELEGATION for DomainAssociationStatus
        /// </summary>
        public static readonly DomainAssociationStatus PENDING_NS_DELEGATION = new DomainAssociationStatus("PENDING_NS_DELEGATION");

        /// <summary>
        /// Constant PENDING_OWNERSHIP_VALIDATION for DomainAssociationStatus
        /// </summary>
        public static readonly DomainAssociationStatus PENDING_OWNERSHIP_VALIDATION = new DomainAssociationStatus("PENDING_OWNERSHIP_VALIDATION");

        /// <summary>
        /// Constant PROVISIONING for DomainAssociationStatus
        /// </summary>
        public static readonly DomainAssociationStatus PROVISIONING = new DomainAssociationStatus("PROVISIONING");

        /// <summary>
        /// Constant UPDATE_FAILED for DomainAssociationStatus
        /// </summary>
        public static readonly DomainAssociationStatus UPDATE_FAILED = new DomainAssociationStatus("UPDATE_FAILED");

        /// <summary>
        /// Constant UPDATING for DomainAssociationStatus
        /// </summary>
        public static readonly DomainAssociationStatus UPDATING = new DomainAssociationStatus("UPDATING");

        /// <summary>
        /// Constructs a custom DomainAssociationStatus for a value not among the defined constants.
        /// </summary>
        public DomainAssociationStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DomainAssociationStatus FindValue(string value)
        {
            return FindValue<DomainAssociationStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DomainAssociationStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DomainConnectStatus.
    /// </summary>
    public class DomainConnectStatus : ConstantClass
    {
        /// <summary>
        /// Constant SUPPORTED for DomainConnectStatus
        /// </summary>
        public static readonly DomainConnectStatus SUPPORTED = new DomainConnectStatus("SUPPORTED");

        /// <summary>
        /// Constant UNSUPPORTED for DomainConnectStatus
        /// </summary>
        public static readonly DomainConnectStatus UNSUPPORTED = new DomainConnectStatus("UNSUPPORTED");

        /// <summary>
        /// Constructs a custom DomainConnectStatus for a value not among the defined constants.
        /// </summary>
        public DomainConnectStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DomainConnectStatus FindValue(string value)
        {
            return FindValue<DomainConnectStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DomainConnectStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DomainStatusReasonCode.
    /// </summary>
    public class DomainStatusReasonCode : ConstantClass
    {
        /// <summary>
        /// Constant ALIAS_NOT_FOUND for DomainStatusReasonCode
        /// </summary>
        public static readonly DomainStatusReasonCode ALIAS_NOT_FOUND = new DomainStatusReasonCode("ALIAS_NOT_FOUND");

        /// <summary>
        /// Constant CAA_RECORD_BLOCKED for DomainStatusReasonCode
        /// </summary>
        public static readonly DomainStatusReasonCode CAA_RECORD_BLOCKED = new DomainStatusReasonCode("CAA_RECORD_BLOCKED");

        /// <summary>
        /// Constant CERTIFICATE_ISSUANCE_FAILED for DomainStatusReasonCode
        /// </summary>
        public static readonly DomainStatusReasonCode CERTIFICATE_ISSUANCE_FAILED = new DomainStatusReasonCode("CERTIFICATE_ISSUANCE_FAILED");

        /// <summary>
        /// Constant CERTIFICATE_VALIDATION_TIMEOUT for DomainStatusReasonCode
        /// </summary>
        public static readonly DomainStatusReasonCode CERTIFICATE_VALIDATION_TIMEOUT = new DomainStatusReasonCode("CERTIFICATE_VALIDATION_TIMEOUT");

        /// <summary>
        /// Constant CLOUDFRONT_CLEANUP_FAILED for DomainStatusReasonCode
        /// </summary>
        public static readonly DomainStatusReasonCode CLOUDFRONT_CLEANUP_FAILED = new DomainStatusReasonCode("CLOUDFRONT_CLEANUP_FAILED");

        /// <summary>
        /// Constant CLOUDFRONT_CONFIGURATION_FAILED for DomainStatusReasonCode
        /// </summary>
        public static readonly DomainStatusReasonCode CLOUDFRONT_CONFIGURATION_FAILED = new DomainStatusReasonCode("CLOUDFRONT_CONFIGURATION_FAILED");

        /// <summary>
        /// Constant CLOUDFRONT_LIMIT_EXCEEDED for DomainStatusReasonCode
        /// </summary>
        public static readonly DomainStatusReasonCode CLOUDFRONT_LIMIT_EXCEEDED = new DomainStatusReasonCode("CLOUDFRONT_LIMIT_EXCEEDED");

        /// <summary>
        /// Constant CLOUDFRONT_UPDATE_FAILED for DomainStatusReasonCode
        /// </summary>
        public static readonly DomainStatusReasonCode CLOUDFRONT_UPDATE_FAILED = new DomainStatusReasonCode("CLOUDFRONT_UPDATE_FAILED");

        /// <summary>
        /// Constant DNS_VALIDATION_TIMEOUT for DomainStatusReasonCode
        /// </summary>
        public static readonly DomainStatusReasonCode DNS_VALIDATION_TIMEOUT = new DomainStatusReasonCode("DNS_VALIDATION_TIMEOUT");

        /// <summary>
        /// Constant INTERNAL_ERROR for DomainStatusReasonCode
        /// </summary>
        public static readonly DomainStatusReasonCode INTERNAL_ERROR = new DomainStatusReasonCode("INTERNAL_ERROR");

        /// <summary>
        /// Constant NS_DELEGATION_TIMEOUT for DomainStatusReasonCode
        /// </summary>
        public static readonly DomainStatusReasonCode NS_DELEGATION_TIMEOUT = new DomainStatusReasonCode("NS_DELEGATION_TIMEOUT");

        /// <summary>
        /// Constant OWNERSHIP_VALIDATION_TIMEOUT for DomainStatusReasonCode
        /// </summary>
        public static readonly DomainStatusReasonCode OWNERSHIP_VALIDATION_TIMEOUT = new DomainStatusReasonCode("OWNERSHIP_VALIDATION_TIMEOUT");

        /// <summary>
        /// Constructs a custom DomainStatusReasonCode for a value not among the defined constants.
        /// </summary>
        public DomainStatusReasonCode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DomainStatusReasonCode FindValue(string value)
        {
            return FindValue<DomainStatusReasonCode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DomainStatusReasonCode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type EnvironmentAliasRoutingMode.
    /// </summary>
    public class EnvironmentAliasRoutingMode : ConstantClass
    {
        /// <summary>
        /// Constant AUTO_ROUTE_TO_LATEST for EnvironmentAliasRoutingMode
        /// </summary>
        public static readonly EnvironmentAliasRoutingMode AUTO_ROUTE_TO_LATEST = new EnvironmentAliasRoutingMode("AUTO_ROUTE_TO_LATEST");

        /// <summary>
        /// Constant MANUAL for EnvironmentAliasRoutingMode
        /// </summary>
        public static readonly EnvironmentAliasRoutingMode MANUAL = new EnvironmentAliasRoutingMode("MANUAL");

        /// <summary>
        /// Constructs a custom EnvironmentAliasRoutingMode for a value not among the defined constants.
        /// </summary>
        public EnvironmentAliasRoutingMode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static EnvironmentAliasRoutingMode FindValue(string value)
        {
            return FindValue<EnvironmentAliasRoutingMode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator EnvironmentAliasRoutingMode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type EnvironmentRolePermissionMode.
    /// </summary>
    public class EnvironmentRolePermissionMode : ConstantClass
    {
        /// <summary>
        /// Constant FULL for EnvironmentRolePermissionMode
        /// </summary>
        public static readonly EnvironmentRolePermissionMode FULL = new EnvironmentRolePermissionMode("FULL");

        /// <summary>
        /// Constant SCOPED for EnvironmentRolePermissionMode
        /// </summary>
        public static readonly EnvironmentRolePermissionMode SCOPED = new EnvironmentRolePermissionMode("SCOPED");

        /// <summary>
        /// Constructs a custom EnvironmentRolePermissionMode for a value not among the defined constants.
        /// </summary>
        public EnvironmentRolePermissionMode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static EnvironmentRolePermissionMode FindValue(string value)
        {
            return FindValue<EnvironmentRolePermissionMode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator EnvironmentRolePermissionMode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type EnvironmentType.
    /// </summary>
    public class EnvironmentType : ConstantClass
    {
        /// <summary>
        /// Constant CUSTOM for EnvironmentType
        /// </summary>
        public static readonly EnvironmentType CUSTOM = new EnvironmentType("CUSTOM");

        /// <summary>
        /// Constant PREVIEW for EnvironmentType
        /// </summary>
        public static readonly EnvironmentType PREVIEW = new EnvironmentType("PREVIEW");

        /// <summary>
        /// Constant PRODUCTION for EnvironmentType
        /// </summary>
        public static readonly EnvironmentType PRODUCTION = new EnvironmentType("PRODUCTION");

        /// <summary>
        /// Constructs a custom EnvironmentType for a value not among the defined constants.
        /// </summary>
        public EnvironmentType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static EnvironmentType FindValue(string value)
        {
            return FindValue<EnvironmentType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator EnvironmentType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type EnvironmentVariableScope.
    /// </summary>
    public class EnvironmentVariableScope : ConstantClass
    {
        /// <summary>
        /// Constant ALL for EnvironmentVariableScope
        /// </summary>
        public static readonly EnvironmentVariableScope ALL = new EnvironmentVariableScope("ALL");

        /// <summary>
        /// Constant BACKEND for EnvironmentVariableScope
        /// </summary>
        public static readonly EnvironmentVariableScope BACKEND = new EnvironmentVariableScope("BACKEND");

        /// <summary>
        /// Constant BUILD for EnvironmentVariableScope
        /// </summary>
        public static readonly EnvironmentVariableScope BUILD = new EnvironmentVariableScope("BUILD");

        /// <summary>
        /// Constant RUNTIME for EnvironmentVariableScope
        /// </summary>
        public static readonly EnvironmentVariableScope RUNTIME = new EnvironmentVariableScope("RUNTIME");

        /// <summary>
        /// Constructs a custom EnvironmentVariableScope for a value not among the defined constants.
        /// </summary>
        public EnvironmentVariableScope(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static EnvironmentVariableScope FindValue(string value)
        {
            return FindValue<EnvironmentVariableScope>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator EnvironmentVariableScope(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type EnvironmentVariableType.
    /// </summary>
    public class EnvironmentVariableType : ConstantClass
    {
        /// <summary>
        /// Constant PLAINTEXT for EnvironmentVariableType
        /// </summary>
        public static readonly EnvironmentVariableType PLAINTEXT = new EnvironmentVariableType("PLAINTEXT");

        /// <summary>
        /// Constant SENSITIVE for EnvironmentVariableType
        /// </summary>
        public static readonly EnvironmentVariableType SENSITIVE = new EnvironmentVariableType("SENSITIVE");

        /// <summary>
        /// Constructs a custom EnvironmentVariableType for a value not among the defined constants.
        /// </summary>
        public EnvironmentVariableType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static EnvironmentVariableType FindValue(string value)
        {
            return FindValue<EnvironmentVariableType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator EnvironmentVariableType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ForkPullRequestAcceptanceOutcome.
    /// </summary>
    public class ForkPullRequestAcceptanceOutcome : ConstantClass
    {
        /// <summary>
        /// Constant ACCEPTED for ForkPullRequestAcceptanceOutcome
        /// </summary>
        public static readonly ForkPullRequestAcceptanceOutcome ACCEPTED = new ForkPullRequestAcceptanceOutcome("ACCEPTED");

        /// <summary>
        /// Constant ALREADY_ACCEPTED for ForkPullRequestAcceptanceOutcome
        /// </summary>
        public static readonly ForkPullRequestAcceptanceOutcome ALREADY_ACCEPTED = new ForkPullRequestAcceptanceOutcome("ALREADY_ACCEPTED");

        /// <summary>
        /// Constructs a custom ForkPullRequestAcceptanceOutcome for a value not among the defined constants.
        /// </summary>
        public ForkPullRequestAcceptanceOutcome(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ForkPullRequestAcceptanceOutcome FindValue(string value)
        {
            return FindValue<ForkPullRequestAcceptanceOutcome>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ForkPullRequestAcceptanceOutcome(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type GitProvider.
    /// </summary>
    public class GitProvider : ConstantClass
    {
        /// <summary>
        /// Constant GITHUB for GitProvider
        /// </summary>
        public static readonly GitProvider GITHUB = new GitProvider("GITHUB");

        /// <summary>
        /// Constant GITLAB for GitProvider
        /// </summary>
        public static readonly GitProvider GITLAB = new GitProvider("GITLAB");

        /// <summary>
        /// Constructs a custom GitProvider for a value not among the defined constants.
        /// </summary>
        public GitProvider(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static GitProvider FindValue(string value)
        {
            return FindValue<GitProvider>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator GitProvider(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type GradualRolloutStatus.
    /// </summary>
    public class GradualRolloutStatus : ConstantClass
    {
        /// <summary>
        /// Constant CANCELLED for GradualRolloutStatus
        /// </summary>
        public static readonly GradualRolloutStatus CANCELLED = new GradualRolloutStatus("CANCELLED");

        /// <summary>
        /// Constant COMPLETED for GradualRolloutStatus
        /// </summary>
        public static readonly GradualRolloutStatus COMPLETED = new GradualRolloutStatus("COMPLETED");

        /// <summary>
        /// Constant IN_PROGRESS for GradualRolloutStatus
        /// </summary>
        public static readonly GradualRolloutStatus IN_PROGRESS = new GradualRolloutStatus("IN_PROGRESS");

        /// <summary>
        /// Constructs a custom GradualRolloutStatus for a value not among the defined constants.
        /// </summary>
        public GradualRolloutStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static GradualRolloutStatus FindValue(string value)
        {
            return FindValue<GradualRolloutStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator GradualRolloutStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type IdentityProviderStatus.
    /// </summary>
    public class IdentityProviderStatus : ConstantClass
    {
        /// <summary>
        /// Constant ACTIVE for IdentityProviderStatus
        /// </summary>
        public static readonly IdentityProviderStatus ACTIVE = new IdentityProviderStatus("ACTIVE");

        /// <summary>
        /// Constant ROLLED_BACK for IdentityProviderStatus
        /// </summary>
        public static readonly IdentityProviderStatus ROLLED_BACK = new IdentityProviderStatus("ROLLED_BACK");

        /// <summary>
        /// Constant UPDATING for IdentityProviderStatus
        /// </summary>
        public static readonly IdentityProviderStatus UPDATING = new IdentityProviderStatus("UPDATING");

        /// <summary>
        /// Constructs a custom IdentityProviderStatus for a value not among the defined constants.
        /// </summary>
        public IdentityProviderStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static IdentityProviderStatus FindValue(string value)
        {
            return FindValue<IdentityProviderStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator IdentityProviderStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type NetworkConnectorStatus.
    /// </summary>
    public class NetworkConnectorStatus : ConstantClass
    {
        /// <summary>
        /// Constant ACTIVE for NetworkConnectorStatus
        /// </summary>
        public static readonly NetworkConnectorStatus ACTIVE = new NetworkConnectorStatus("ACTIVE");

        /// <summary>
        /// Constant CREATE_FAILED for NetworkConnectorStatus
        /// </summary>
        public static readonly NetworkConnectorStatus CREATE_FAILED = new NetworkConnectorStatus("CREATE_FAILED");

        /// <summary>
        /// Constant CREATING for NetworkConnectorStatus
        /// </summary>
        public static readonly NetworkConnectorStatus CREATING = new NetworkConnectorStatus("CREATING");

        /// <summary>
        /// Constant DELETE_FAILED for NetworkConnectorStatus
        /// </summary>
        public static readonly NetworkConnectorStatus DELETE_FAILED = new NetworkConnectorStatus("DELETE_FAILED");

        /// <summary>
        /// Constant DELETING for NetworkConnectorStatus
        /// </summary>
        public static readonly NetworkConnectorStatus DELETING = new NetworkConnectorStatus("DELETING");

        /// <summary>
        /// Constant UPDATE_FAILED for NetworkConnectorStatus
        /// </summary>
        public static readonly NetworkConnectorStatus UPDATE_FAILED = new NetworkConnectorStatus("UPDATE_FAILED");

        /// <summary>
        /// Constant UPDATING for NetworkConnectorStatus
        /// </summary>
        public static readonly NetworkConnectorStatus UPDATING = new NetworkConnectorStatus("UPDATING");

        /// <summary>
        /// Constructs a custom NetworkConnectorStatus for a value not among the defined constants.
        /// </summary>
        public NetworkConnectorStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static NetworkConnectorStatus FindValue(string value)
        {
            return FindValue<NetworkConnectorStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator NetworkConnectorStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type OwnershipVerificationStatus.
    /// </summary>
    public class OwnershipVerificationStatus : ConstantClass
    {
        /// <summary>
        /// Constant FAILED for OwnershipVerificationStatus
        /// </summary>
        public static readonly OwnershipVerificationStatus FAILED = new OwnershipVerificationStatus("FAILED");

        /// <summary>
        /// Constant PENDING_VERIFICATION for OwnershipVerificationStatus
        /// </summary>
        public static readonly OwnershipVerificationStatus PENDING_VERIFICATION = new OwnershipVerificationStatus("PENDING_VERIFICATION");

        /// <summary>
        /// Constant VERIFIED for OwnershipVerificationStatus
        /// </summary>
        public static readonly OwnershipVerificationStatus VERIFIED = new OwnershipVerificationStatus("VERIFIED");

        /// <summary>
        /// Constructs a custom OwnershipVerificationStatus for a value not among the defined constants.
        /// </summary>
        public OwnershipVerificationStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static OwnershipVerificationStatus FindValue(string value)
        {
            return FindValue<OwnershipVerificationStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator OwnershipVerificationStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PlanTier.
    /// </summary>
    public class PlanTier : ConstantClass
    {
        /// <summary>
        /// Constant BASIC for PlanTier
        /// </summary>
        public static readonly PlanTier BASIC = new PlanTier("BASIC");

        /// <summary>
        /// Constant PRO for PlanTier
        /// </summary>
        public static readonly PlanTier PRO = new PlanTier("PRO");

        /// <summary>
        /// Constructs a custom PlanTier for a value not among the defined constants.
        /// </summary>
        public PlanTier(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PlanTier FindValue(string value)
        {
            return FindValue<PlanTier>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PlanTier(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ProviderType.
    /// </summary>
    public class ProviderType : ConstantClass
    {
        /// <summary>
        /// Constant IAM_IDENTITY_CENTER for ProviderType
        /// </summary>
        public static readonly ProviderType IAM_IDENTITY_CENTER = new ProviderType("IAM_IDENTITY_CENTER");

        /// <summary>
        /// Constant OIDC for ProviderType
        /// </summary>
        public static readonly ProviderType OIDC = new ProviderType("OIDC");

        /// <summary>
        /// Constructs a custom ProviderType for a value not among the defined constants.
        /// </summary>
        public ProviderType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ProviderType FindValue(string value)
        {
            return FindValue<ProviderType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ProviderType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PublishableKeyAction.
    /// </summary>
    public class PublishableKeyAction : ConstantClass
    {
        /// <summary>
        /// Constant CREATE_NEW for PublishableKeyAction
        /// </summary>
        public static readonly PublishableKeyAction CREATE_NEW = new PublishableKeyAction("CREATE_NEW");

        /// <summary>
        /// Constant REUSE for PublishableKeyAction
        /// </summary>
        public static readonly PublishableKeyAction REUSE = new PublishableKeyAction("REUSE");

        /// <summary>
        /// Constructs a custom PublishableKeyAction for a value not among the defined constants.
        /// </summary>
        public PublishableKeyAction(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PublishableKeyAction FindValue(string value)
        {
            return FindValue<PublishableKeyAction>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PublishableKeyAction(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type RedirectStatusCode.
    /// </summary>
    public class RedirectStatusCode : ConstantClass
    {
        /// <summary>
        /// Constant HTTP_301 for RedirectStatusCode
        /// </summary>
        public static readonly RedirectStatusCode HTTP_301 = new RedirectStatusCode("HTTP_301");

        /// <summary>
        /// Constant HTTP_302 for RedirectStatusCode
        /// </summary>
        public static readonly RedirectStatusCode HTTP_302 = new RedirectStatusCode("HTTP_302");

        /// <summary>
        /// Constant HTTP_307 for RedirectStatusCode
        /// </summary>
        public static readonly RedirectStatusCode HTTP_307 = new RedirectStatusCode("HTTP_307");

        /// <summary>
        /// Constant HTTP_308 for RedirectStatusCode
        /// </summary>
        public static readonly RedirectStatusCode HTTP_308 = new RedirectStatusCode("HTTP_308");

        /// <summary>
        /// Constructs a custom RedirectStatusCode for a value not among the defined constants.
        /// </summary>
        public RedirectStatusCode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RedirectStatusCode FindValue(string value)
        {
            return FindValue<RedirectStatusCode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RedirectStatusCode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type RefreshTokenStrategy.
    /// </summary>
    public class RefreshTokenStrategy : ConstantClass
    {
        /// <summary>
        /// Constant NO_SCOPE for RefreshTokenStrategy
        /// </summary>
        public static readonly RefreshTokenStrategy NO_SCOPE = new RefreshTokenStrategy("NO_SCOPE");

        /// <summary>
        /// Constant OFFLINE_ACCESS_SCOPE for RefreshTokenStrategy
        /// </summary>
        public static readonly RefreshTokenStrategy OFFLINE_ACCESS_SCOPE = new RefreshTokenStrategy("OFFLINE_ACCESS_SCOPE");

        /// <summary>
        /// Constructs a custom RefreshTokenStrategy for a value not among the defined constants.
        /// </summary>
        public RefreshTokenStrategy(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RefreshTokenStrategy FindValue(string value)
        {
            return FindValue<RefreshTokenStrategy>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RefreshTokenStrategy(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type RolloutPreset.
    /// </summary>
    public class RolloutPreset : ConstantClass
    {
        /// <summary>
        /// Constant ALL_AT_ONCE for RolloutPreset
        /// </summary>
        public static readonly RolloutPreset ALL_AT_ONCE = new RolloutPreset("ALL_AT_ONCE");

        /// <summary>
        /// Constant CANARY_10_PERCENT_15_MINUTES for RolloutPreset
        /// </summary>
        public static readonly RolloutPreset CANARY_10_PERCENT_15_MINUTES = new RolloutPreset("CANARY_10_PERCENT_15_MINUTES");

        /// <summary>
        /// Constant CANARY_10_PERCENT_30_MINUTES for RolloutPreset
        /// </summary>
        public static readonly RolloutPreset CANARY_10_PERCENT_30_MINUTES = new RolloutPreset("CANARY_10_PERCENT_30_MINUTES");

        /// <summary>
        /// Constant CANARY_10_PERCENT_5_MINUTES for RolloutPreset
        /// </summary>
        public static readonly RolloutPreset CANARY_10_PERCENT_5_MINUTES = new RolloutPreset("CANARY_10_PERCENT_5_MINUTES");

        /// <summary>
        /// Constant LINEAR_10_PERCENT_EVERY_10_MINUTES for RolloutPreset
        /// </summary>
        public static readonly RolloutPreset LINEAR_10_PERCENT_EVERY_10_MINUTES = new RolloutPreset("LINEAR_10_PERCENT_EVERY_10_MINUTES");

        /// <summary>
        /// Constant LINEAR_10_PERCENT_EVERY_1_MINUTE for RolloutPreset
        /// </summary>
        public static readonly RolloutPreset LINEAR_10_PERCENT_EVERY_1_MINUTE = new RolloutPreset("LINEAR_10_PERCENT_EVERY_1_MINUTE");

        /// <summary>
        /// Constant LINEAR_10_PERCENT_EVERY_3_MINUTES for RolloutPreset
        /// </summary>
        public static readonly RolloutPreset LINEAR_10_PERCENT_EVERY_3_MINUTES = new RolloutPreset("LINEAR_10_PERCENT_EVERY_3_MINUTES");

        /// <summary>
        /// Constructs a custom RolloutPreset for a value not among the defined constants.
        /// </summary>
        public RolloutPreset(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RolloutPreset FindValue(string value)
        {
            return FindValue<RolloutPreset>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RolloutPreset(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type S3DeliveryStatus.
    /// </summary>
    public class S3DeliveryStatus : ConstantClass
    {
        /// <summary>
        /// Constant DISABLED for S3DeliveryStatus
        /// </summary>
        public static readonly S3DeliveryStatus DISABLED = new S3DeliveryStatus("DISABLED");

        /// <summary>
        /// Constant ENABLED for S3DeliveryStatus
        /// </summary>
        public static readonly S3DeliveryStatus ENABLED = new S3DeliveryStatus("ENABLED");

        /// <summary>
        /// Constructs a custom S3DeliveryStatus for a value not among the defined constants.
        /// </summary>
        public S3DeliveryStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static S3DeliveryStatus FindValue(string value)
        {
            return FindValue<S3DeliveryStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator S3DeliveryStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SkewProtectionStatus.
    /// </summary>
    public class SkewProtectionStatus : ConstantClass
    {
        /// <summary>
        /// Constant DISABLED for SkewProtectionStatus
        /// </summary>
        public static readonly SkewProtectionStatus DISABLED = new SkewProtectionStatus("DISABLED");

        /// <summary>
        /// Constant ENABLED for SkewProtectionStatus
        /// </summary>
        public static readonly SkewProtectionStatus ENABLED = new SkewProtectionStatus("ENABLED");

        /// <summary>
        /// Constructs a custom SkewProtectionStatus for a value not among the defined constants.
        /// </summary>
        public SkewProtectionStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SkewProtectionStatus FindValue(string value)
        {
            return FindValue<SkewProtectionStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SkewProtectionStatus(string value)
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
        /// Constant PREBUILT_ARTIFACT for SourceType
        /// </summary>
        public static readonly SourceType PREBUILT_ARTIFACT = new SourceType("PREBUILT_ARTIFACT");

        /// <summary>
        /// Constant SOURCE_CODE for SourceType
        /// </summary>
        public static readonly SourceType SOURCE_CODE = new SourceType("SOURCE_CODE");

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
    /// Constants used for properties of type ViolationCode.
    /// </summary>
    public class ViolationCode : ConstantClass
    {
        /// <summary>
        /// Constant APP_LIMIT for ViolationCode
        /// </summary>
        public static readonly ViolationCode APP_LIMIT = new ViolationCode("APP_LIMIT");

        /// <summary>
        /// Constant BACKEND_LIMIT for ViolationCode
        /// </summary>
        public static readonly ViolationCode BACKEND_LIMIT = new ViolationCode("BACKEND_LIMIT");

        /// <summary>
        /// Constant BRANCH_LIMIT for ViolationCode
        /// </summary>
        public static readonly ViolationCode BRANCH_LIMIT = new ViolationCode("BRANCH_LIMIT");

        /// <summary>
        /// Constant BRANCH_STORAGE_LIMIT for ViolationCode
        /// </summary>
        public static readonly ViolationCode BRANCH_STORAGE_LIMIT = new ViolationCode("BRANCH_STORAGE_LIMIT");

        /// <summary>
        /// Constant DATABASE_BACKUP_RETENTION_LIMIT for ViolationCode
        /// </summary>
        public static readonly ViolationCode DATABASE_BACKUP_RETENTION_LIMIT = new ViolationCode("DATABASE_BACKUP_RETENTION_LIMIT");

        /// <summary>
        /// Constant DATABASE_MAX_CAPACITY_LIMIT for ViolationCode
        /// </summary>
        public static readonly ViolationCode DATABASE_MAX_CAPACITY_LIMIT = new ViolationCode("DATABASE_MAX_CAPACITY_LIMIT");

        /// <summary>
        /// Constant ENVIRONMENT_LIMIT for ViolationCode
        /// </summary>
        public static readonly ViolationCode ENVIRONMENT_LIMIT = new ViolationCode("ENVIRONMENT_LIMIT");

        /// <summary>
        /// Constant GRADUAL_DEPLOY for ViolationCode
        /// </summary>
        public static readonly ViolationCode GRADUAL_DEPLOY = new ViolationCode("GRADUAL_DEPLOY");

        /// <summary>
        /// Constant OIDC for ViolationCode
        /// </summary>
        public static readonly ViolationCode OIDC = new ViolationCode("OIDC");

        /// <summary>
        /// Constant VPC_BINDING for ViolationCode
        /// </summary>
        public static readonly ViolationCode VPC_BINDING = new ViolationCode("VPC_BINDING");

        /// <summary>
        /// Constructs a custom ViolationCode for a value not among the defined constants.
        /// </summary>
        public ViolationCode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ViolationCode FindValue(string value)
        {
            return FindValue<ViolationCode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ViolationCode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type WafCloudWatchLogsDeliveryStatus.
    /// </summary>
    public class WafCloudWatchLogsDeliveryStatus : ConstantClass
    {
        /// <summary>
        /// Constant DISABLED for WafCloudWatchLogsDeliveryStatus
        /// </summary>
        public static readonly WafCloudWatchLogsDeliveryStatus DISABLED = new WafCloudWatchLogsDeliveryStatus("DISABLED");

        /// <summary>
        /// Constant ENABLED for WafCloudWatchLogsDeliveryStatus
        /// </summary>
        public static readonly WafCloudWatchLogsDeliveryStatus ENABLED = new WafCloudWatchLogsDeliveryStatus("ENABLED");

        /// <summary>
        /// Constructs a custom WafCloudWatchLogsDeliveryStatus for a value not among the defined constants.
        /// </summary>
        public WafCloudWatchLogsDeliveryStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static WafCloudWatchLogsDeliveryStatus FindValue(string value)
        {
            return FindValue<WafCloudWatchLogsDeliveryStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator WafCloudWatchLogsDeliveryStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type WafLogScope.
    /// </summary>
    public class WafLogScope : ConstantClass
    {
        /// <summary>
        /// Constant ALL_REQUESTS for WafLogScope
        /// </summary>
        public static readonly WafLogScope ALL_REQUESTS = new WafLogScope("ALL_REQUESTS");

        /// <summary>
        /// Constant BLOCKED_ONLY for WafLogScope
        /// </summary>
        public static readonly WafLogScope BLOCKED_ONLY = new WafLogScope("BLOCKED_ONLY");

        /// <summary>
        /// Constructs a custom WafLogScope for a value not among the defined constants.
        /// </summary>
        public WafLogScope(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static WafLogScope FindValue(string value)
        {
            return FindValue<WafLogScope>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator WafLogScope(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type WafS3DeliveryStatus.
    /// </summary>
    public class WafS3DeliveryStatus : ConstantClass
    {
        /// <summary>
        /// Constant DISABLED for WafS3DeliveryStatus
        /// </summary>
        public static readonly WafS3DeliveryStatus DISABLED = new WafS3DeliveryStatus("DISABLED");

        /// <summary>
        /// Constant ENABLED for WafS3DeliveryStatus
        /// </summary>
        public static readonly WafS3DeliveryStatus ENABLED = new WafS3DeliveryStatus("ENABLED");

        /// <summary>
        /// Constructs a custom WafS3DeliveryStatus for a value not among the defined constants.
        /// </summary>
        public WafS3DeliveryStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static WafS3DeliveryStatus FindValue(string value)
        {
            return FindValue<WafS3DeliveryStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator WafS3DeliveryStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type WafStatus.
    /// </summary>
    public class WafStatus : ConstantClass
    {
        /// <summary>
        /// Constant ASSOCIATED for WafStatus
        /// </summary>
        public static readonly WafStatus ASSOCIATED = new WafStatus("ASSOCIATED");

        /// <summary>
        /// Constant ASSOCIATING for WafStatus
        /// </summary>
        public static readonly WafStatus ASSOCIATING = new WafStatus("ASSOCIATING");

        /// <summary>
        /// Constant ASSOCIATION_FAILED for WafStatus
        /// </summary>
        public static readonly WafStatus ASSOCIATION_FAILED = new WafStatus("ASSOCIATION_FAILED");

        /// <summary>
        /// Constant DISASSOCIATING for WafStatus
        /// </summary>
        public static readonly WafStatus DISASSOCIATING = new WafStatus("DISASSOCIATING");

        /// <summary>
        /// Constant DISASSOCIATION_FAILED for WafStatus
        /// </summary>
        public static readonly WafStatus DISASSOCIATION_FAILED = new WafStatus("DISASSOCIATION_FAILED");

        /// <summary>
        /// Constructs a custom WafStatus for a value not among the defined constants.
        /// </summary>
        public WafStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static WafStatus FindValue(string value)
        {
            return FindValue<WafStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator WafStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type WafStatusReasonCode.
    /// </summary>
    public class WafStatusReasonCode : ConstantClass
    {
        /// <summary>
        /// Constant ASSOCIATION_LIMIT_EXCEEDED for WafStatusReasonCode
        /// </summary>
        public static readonly WafStatusReasonCode ASSOCIATION_LIMIT_EXCEEDED = new WafStatusReasonCode("ASSOCIATION_LIMIT_EXCEEDED");

        /// <summary>
        /// Constant FIREWALL_UPDATE_FAILED for WafStatusReasonCode
        /// </summary>
        public static readonly WafStatusReasonCode FIREWALL_UPDATE_FAILED = new WafStatusReasonCode("FIREWALL_UPDATE_FAILED");

        /// <summary>
        /// Constant FIREWALL_UPDATE_TIMEOUT for WafStatusReasonCode
        /// </summary>
        public static readonly WafStatusReasonCode FIREWALL_UPDATE_TIMEOUT = new WafStatusReasonCode("FIREWALL_UPDATE_TIMEOUT");

        /// <summary>
        /// Constant INTERNAL_ERROR for WafStatusReasonCode
        /// </summary>
        public static readonly WafStatusReasonCode INTERNAL_ERROR = new WafStatusReasonCode("INTERNAL_ERROR");

        /// <summary>
        /// Constant WEBACL_NOT_FOUND for WafStatusReasonCode
        /// </summary>
        public static readonly WafStatusReasonCode WEBACL_NOT_FOUND = new WafStatusReasonCode("WEBACL_NOT_FOUND");

        /// <summary>
        /// Constructs a custom WafStatusReasonCode for a value not among the defined constants.
        /// </summary>
        public WafStatusReasonCode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static WafStatusReasonCode FindValue(string value)
        {
            return FindValue<WafStatusReasonCode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator WafStatusReasonCode(string value)
        {
            return FindValue(value);
        }
    }
}
