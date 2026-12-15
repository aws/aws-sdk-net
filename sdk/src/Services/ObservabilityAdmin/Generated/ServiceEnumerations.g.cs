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

namespace Amazon.ObservabilityAdmin
{
    /// <summary>
    /// Constants used for properties of type Action.
    /// </summary>
    public class Action : ConstantClass
    {
        /// <summary>
        /// Constant ALLOW for Action
        /// </summary>
        public static readonly Action ALLOW = new Action("ALLOW");

        /// <summary>
        /// Constant BLOCK for Action
        /// </summary>
        public static readonly Action BLOCK = new Action("BLOCK");

        /// <summary>
        /// Constant CAPTCHA for Action
        /// </summary>
        public static readonly Action CAPTCHA = new Action("CAPTCHA");

        /// <summary>
        /// Constant CHALLENGE for Action
        /// </summary>
        public static readonly Action CHALLENGE = new Action("CHALLENGE");

        /// <summary>
        /// Constant COUNT for Action
        /// </summary>
        public static readonly Action COUNT = new Action("COUNT");

        /// <summary>
        /// Constant EXCLUDED_AS_COUNT for Action
        /// </summary>
        public static readonly Action EXCLUDED_AS_COUNT = new Action("EXCLUDED_AS_COUNT");

        /// <summary>
        /// Constructs a custom Action for a value not among the defined constants.
        /// </summary>
        public Action(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static Action FindValue(string value)
        {
            return FindValue<Action>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator Action(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AzureEventHubTier.
    /// </summary>
    public class AzureEventHubTier : ConstantClass
    {
        /// <summary>
        /// Constant Premium for AzureEventHubTier
        /// </summary>
        public static readonly AzureEventHubTier Premium = new AzureEventHubTier("Premium");

        /// <summary>
        /// Constant Standard for AzureEventHubTier
        /// </summary>
        public static readonly AzureEventHubTier Standard = new AzureEventHubTier("Standard");

        /// <summary>
        /// Constructs a custom AzureEventHubTier for a value not among the defined constants.
        /// </summary>
        public AzureEventHubTier(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AzureEventHubTier FindValue(string value)
        {
            return FindValue<AzureEventHubTier>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AzureEventHubTier(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AzureTelemetryType.
    /// </summary>
    public class AzureTelemetryType : ConstantClass
    {
        /// <summary>
        /// Constant FlowLogs for AzureTelemetryType
        /// </summary>
        public static readonly AzureTelemetryType FlowLogs = new AzureTelemetryType("FlowLogs");

        /// <summary>
        /// Constant Metrics for AzureTelemetryType
        /// </summary>
        public static readonly AzureTelemetryType Metrics = new AzureTelemetryType("Metrics");

        /// <summary>
        /// Constant ResourceLogs for AzureTelemetryType
        /// </summary>
        public static readonly AzureTelemetryType ResourceLogs = new AzureTelemetryType("ResourceLogs");

        /// <summary>
        /// Constructs a custom AzureTelemetryType for a value not among the defined constants.
        /// </summary>
        public AzureTelemetryType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AzureTelemetryType FindValue(string value)
        {
            return FindValue<AzureTelemetryType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AzureTelemetryType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type CentralizationFailureReason.
    /// </summary>
    public class CentralizationFailureReason : ConstantClass
    {
        /// <summary>
        /// Constant DESTINATION_ACCOUNT_NOT_IN_ORGANIZATION for CentralizationFailureReason
        /// </summary>
        public static readonly CentralizationFailureReason DESTINATION_ACCOUNT_NOT_IN_ORGANIZATION = new CentralizationFailureReason("DESTINATION_ACCOUNT_NOT_IN_ORGANIZATION");

        /// <summary>
        /// Constant INTERNAL_SERVER_ERROR for CentralizationFailureReason
        /// </summary>
        public static readonly CentralizationFailureReason INTERNAL_SERVER_ERROR = new CentralizationFailureReason("INTERNAL_SERVER_ERROR");

        /// <summary>
        /// Constant TRUSTED_ACCESS_NOT_ENABLED for CentralizationFailureReason
        /// </summary>
        public static readonly CentralizationFailureReason TRUSTED_ACCESS_NOT_ENABLED = new CentralizationFailureReason("TRUSTED_ACCESS_NOT_ENABLED");

        /// <summary>
        /// Constructs a custom CentralizationFailureReason for a value not among the defined constants.
        /// </summary>
        public CentralizationFailureReason(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static CentralizationFailureReason FindValue(string value)
        {
            return FindValue<CentralizationFailureReason>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator CentralizationFailureReason(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type CentralizeWithDataProtection.
    /// </summary>
    public class CentralizeWithDataProtection : ConstantClass
    {
        /// <summary>
        /// Constant DISABLED for CentralizeWithDataProtection
        /// </summary>
        public static readonly CentralizeWithDataProtection DISABLED = new CentralizeWithDataProtection("DISABLED");

        /// <summary>
        /// Constant ENABLED for CentralizeWithDataProtection
        /// </summary>
        public static readonly CentralizeWithDataProtection ENABLED = new CentralizeWithDataProtection("ENABLED");

        /// <summary>
        /// Constructs a custom CentralizeWithDataProtection for a value not among the defined constants.
        /// </summary>
        public CentralizeWithDataProtection(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static CentralizeWithDataProtection FindValue(string value)
        {
            return FindValue<CentralizeWithDataProtection>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator CentralizeWithDataProtection(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ConnectorProvider.
    /// </summary>
    public class ConnectorProvider : ConstantClass
    {
        /// <summary>
        /// Constant AZURE for ConnectorProvider
        /// </summary>
        public static readonly ConnectorProvider AZURE = new ConnectorProvider("AZURE");

        /// <summary>
        /// Constructs a custom ConnectorProvider for a value not among the defined constants.
        /// </summary>
        public ConnectorProvider(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ConnectorProvider FindValue(string value)
        {
            return FindValue<ConnectorProvider>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ConnectorProvider(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ContextGraphStatus.
    /// </summary>
    public class ContextGraphStatus : ConstantClass
    {
        /// <summary>
        /// Constant Healthy for ContextGraphStatus
        /// </summary>
        public static readonly ContextGraphStatus Healthy = new ContextGraphStatus("Healthy");

        /// <summary>
        /// Constant Provisioning for ContextGraphStatus
        /// </summary>
        public static readonly ContextGraphStatus Provisioning = new ContextGraphStatus("Provisioning");

        /// <summary>
        /// Constant Unhealthy for ContextGraphStatus
        /// </summary>
        public static readonly ContextGraphStatus Unhealthy = new ContextGraphStatus("Unhealthy");

        /// <summary>
        /// Constructs a custom ContextGraphStatus for a value not among the defined constants.
        /// </summary>
        public ContextGraphStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ContextGraphStatus FindValue(string value)
        {
            return FindValue<ContextGraphStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ContextGraphStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DeletionProtection.
    /// </summary>
    public class DeletionProtection : ConstantClass
    {
        /// <summary>
        /// Constant ENABLED for DeletionProtection
        /// </summary>
        public static readonly DeletionProtection ENABLED = new DeletionProtection("ENABLED");

        /// <summary>
        /// Constructs a custom DeletionProtection for a value not among the defined constants.
        /// </summary>
        public DeletionProtection(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DeletionProtection FindValue(string value)
        {
            return FindValue<DeletionProtection>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DeletionProtection(string value)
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
        /// Constant CloudWatchLogs for DestinationType
        /// </summary>
        public static readonly DestinationType CloudWatchLogs = new DestinationType("cloud-watch-logs");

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
    /// Constants used for properties of type EncryptedLogGroupStrategy.
    /// </summary>
    public class EncryptedLogGroupStrategy : ConstantClass
    {
        /// <summary>
        /// Constant ALLOW for EncryptedLogGroupStrategy
        /// </summary>
        public static readonly EncryptedLogGroupStrategy ALLOW = new EncryptedLogGroupStrategy("ALLOW");

        /// <summary>
        /// Constant SKIP for EncryptedLogGroupStrategy
        /// </summary>
        public static readonly EncryptedLogGroupStrategy SKIP = new EncryptedLogGroupStrategy("SKIP");

        /// <summary>
        /// Constructs a custom EncryptedLogGroupStrategy for a value not among the defined constants.
        /// </summary>
        public EncryptedLogGroupStrategy(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static EncryptedLogGroupStrategy FindValue(string value)
        {
            return FindValue<EncryptedLogGroupStrategy>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator EncryptedLogGroupStrategy(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type EncryptionConflictResolutionStrategy.
    /// </summary>
    public class EncryptionConflictResolutionStrategy : ConstantClass
    {
        /// <summary>
        /// Constant ALLOW for EncryptionConflictResolutionStrategy
        /// </summary>
        public static readonly EncryptionConflictResolutionStrategy ALLOW = new EncryptionConflictResolutionStrategy("ALLOW");

        /// <summary>
        /// Constant SKIP for EncryptionConflictResolutionStrategy
        /// </summary>
        public static readonly EncryptionConflictResolutionStrategy SKIP = new EncryptionConflictResolutionStrategy("SKIP");

        /// <summary>
        /// Constructs a custom EncryptionConflictResolutionStrategy for a value not among the defined constants.
        /// </summary>
        public EncryptionConflictResolutionStrategy(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static EncryptionConflictResolutionStrategy FindValue(string value)
        {
            return FindValue<EncryptionConflictResolutionStrategy>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator EncryptionConflictResolutionStrategy(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type EncryptionScope.
    /// </summary>
    public class EncryptionScope : ConstantClass
    {
        /// <summary>
        /// Constant ENCRYPTED_SOURCE_ONLY for EncryptionScope
        /// </summary>
        public static readonly EncryptionScope ENCRYPTED_SOURCE_ONLY = new EncryptionScope("ENCRYPTED_SOURCE_ONLY");

        /// <summary>
        /// Constant NEW_DESTINATION_LOG_GROUPS for EncryptionScope
        /// </summary>
        public static readonly EncryptionScope NEW_DESTINATION_LOG_GROUPS = new EncryptionScope("NEW_DESTINATION_LOG_GROUPS");

        /// <summary>
        /// Constructs a custom EncryptionScope for a value not among the defined constants.
        /// </summary>
        public EncryptionScope(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static EncryptionScope FindValue(string value)
        {
            return FindValue<EncryptionScope>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator EncryptionScope(string value)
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
    /// Constants used for properties of type FilterBehavior.
    /// </summary>
    public class FilterBehavior : ConstantClass
    {
        /// <summary>
        /// Constant DROP for FilterBehavior
        /// </summary>
        public static readonly FilterBehavior DROP = new FilterBehavior("DROP");

        /// <summary>
        /// Constant KEEP for FilterBehavior
        /// </summary>
        public static readonly FilterBehavior KEEP = new FilterBehavior("KEEP");

        /// <summary>
        /// Constructs a custom FilterBehavior for a value not among the defined constants.
        /// </summary>
        public FilterBehavior(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static FilterBehavior FindValue(string value)
        {
            return FindValue<FilterBehavior>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator FilterBehavior(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type FilterRequirement.
    /// </summary>
    public class FilterRequirement : ConstantClass
    {
        /// <summary>
        /// Constant MEETS_ALL for FilterRequirement
        /// </summary>
        public static readonly FilterRequirement MEETS_ALL = new FilterRequirement("MEETS_ALL");

        /// <summary>
        /// Constant MEETS_ANY for FilterRequirement
        /// </summary>
        public static readonly FilterRequirement MEETS_ANY = new FilterRequirement("MEETS_ANY");

        /// <summary>
        /// Constructs a custom FilterRequirement for a value not among the defined constants.
        /// </summary>
        public FilterRequirement(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static FilterRequirement FindValue(string value)
        {
            return FindValue<FilterRequirement>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator FilterRequirement(string value)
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
        /// Constant DELETING for IntegrationStatus
        /// </summary>
        public static readonly IntegrationStatus DELETING = new IntegrationStatus("DELETING");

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
    /// Constants used for properties of type LogType.
    /// </summary>
    public class LogType : ConstantClass
    {
        /// <summary>
        /// Constant ACCESS_LOGS for LogType
        /// </summary>
        public static readonly LogType ACCESS_LOGS = new LogType("ACCESS_LOGS");

        /// <summary>
        /// Constant ALB_ACCESS_LOGS for LogType
        /// </summary>
        public static readonly LogType ALB_ACCESS_LOGS = new LogType("ALB_ACCESS_LOGS");

        /// <summary>
        /// Constant ALB_CONNECTION_LOGS for LogType
        /// </summary>
        public static readonly LogType ALB_CONNECTION_LOGS = new LogType("ALB_CONNECTION_LOGS");

        /// <summary>
        /// Constant ALB_HEALTH_CHECK_LOGS for LogType
        /// </summary>
        public static readonly LogType ALB_HEALTH_CHECK_LOGS = new LogType("ALB_HEALTH_CHECK_LOGS");

        /// <summary>
        /// Constant ALERT_LOGS for LogType
        /// </summary>
        public static readonly LogType ALERT_LOGS = new LogType("ALERT_LOGS");

        /// <summary>
        /// Constant APPLICATION_LOGS for LogType
        /// </summary>
        public static readonly LogType APPLICATION_LOGS = new LogType("APPLICATION_LOGS");

        /// <summary>
        /// Constant AWS_CONFIG_CONFIGURATION_ITEM_LOGS for LogType
        /// </summary>
        public static readonly LogType AWS_CONFIG_CONFIGURATION_ITEM_LOGS = new LogType("AWS_CONFIG_CONFIGURATION_ITEM_LOGS");

        /// <summary>
        /// Constant CONNECTION_LOGS for LogType
        /// </summary>
        public static readonly LogType CONNECTION_LOGS = new LogType("CONNECTION_LOGS");

        /// <summary>
        /// Constant FLOW_LOGS for LogType
        /// </summary>
        public static readonly LogType FLOW_LOGS = new LogType("FLOW_LOGS");

        /// <summary>
        /// Constant S3_SERVER_ACCESS_LOGS for LogType
        /// </summary>
        public static readonly LogType S3_SERVER_ACCESS_LOGS = new LogType("S3_SERVER_ACCESS_LOGS");

        /// <summary>
        /// Constant SECURITY_FINDING_LOGS for LogType
        /// </summary>
        public static readonly LogType SECURITY_FINDING_LOGS = new LogType("SECURITY_FINDING_LOGS");

        /// <summary>
        /// Constant TLS_LOGS for LogType
        /// </summary>
        public static readonly LogType TLS_LOGS = new LogType("TLS_LOGS");

        /// <summary>
        /// Constant USAGE_LOGS for LogType
        /// </summary>
        public static readonly LogType USAGE_LOGS = new LogType("USAGE_LOGS");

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
    /// Constants used for properties of type MskEnhancedMonitoringLevel.
    /// </summary>
    public class MskEnhancedMonitoringLevel : ConstantClass
    {
        /// <summary>
        /// Constant DEFAULT for MskEnhancedMonitoringLevel
        /// </summary>
        public static readonly MskEnhancedMonitoringLevel DEFAULT = new MskEnhancedMonitoringLevel("DEFAULT");

        /// <summary>
        /// Constant PER_BROKER for MskEnhancedMonitoringLevel
        /// </summary>
        public static readonly MskEnhancedMonitoringLevel PER_BROKER = new MskEnhancedMonitoringLevel("PER_BROKER");

        /// <summary>
        /// Constant PER_TOPIC_PER_BROKER for MskEnhancedMonitoringLevel
        /// </summary>
        public static readonly MskEnhancedMonitoringLevel PER_TOPIC_PER_BROKER = new MskEnhancedMonitoringLevel("PER_TOPIC_PER_BROKER");

        /// <summary>
        /// Constant PER_TOPIC_PER_PARTITION for MskEnhancedMonitoringLevel
        /// </summary>
        public static readonly MskEnhancedMonitoringLevel PER_TOPIC_PER_PARTITION = new MskEnhancedMonitoringLevel("PER_TOPIC_PER_PARTITION");

        /// <summary>
        /// Constructs a custom MskEnhancedMonitoringLevel for a value not among the defined constants.
        /// </summary>
        public MskEnhancedMonitoringLevel(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static MskEnhancedMonitoringLevel FindValue(string value)
        {
            return FindValue<MskEnhancedMonitoringLevel>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator MskEnhancedMonitoringLevel(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type OutputFormat.
    /// </summary>
    public class OutputFormat : ConstantClass
    {
        /// <summary>
        /// Constant Json for OutputFormat
        /// </summary>
        public static readonly OutputFormat Json = new OutputFormat("json");

        /// <summary>
        /// Constant Plain for OutputFormat
        /// </summary>
        public static readonly OutputFormat Plain = new OutputFormat("plain");

        /// <summary>
        /// Constructs a custom OutputFormat for a value not among the defined constants.
        /// </summary>
        public OutputFormat(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static OutputFormat FindValue(string value)
        {
            return FindValue<OutputFormat>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator OutputFormat(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type RecordFormat.
    /// </summary>
    public class RecordFormat : ConstantClass
    {
        /// <summary>
        /// Constant JSON for RecordFormat
        /// </summary>
        public static readonly RecordFormat JSON = new RecordFormat("JSON");

        /// <summary>
        /// Constant STRING for RecordFormat
        /// </summary>
        public static readonly RecordFormat STRING = new RecordFormat("STRING");

        /// <summary>
        /// Constructs a custom RecordFormat for a value not among the defined constants.
        /// </summary>
        public RecordFormat(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RecordFormat FindValue(string value)
        {
            return FindValue<RecordFormat>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RecordFormat(string value)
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
        /// Constant AWSBedrockAgentCoreBrowser for ResourceType
        /// </summary>
        public static readonly ResourceType AWSBedrockAgentCoreBrowser = new ResourceType("AWS::BedrockAgentCore::Browser");

        /// <summary>
        /// Constant AWSBedrockAgentCoreCodeInterpreter for ResourceType
        /// </summary>
        public static readonly ResourceType AWSBedrockAgentCoreCodeInterpreter = new ResourceType("AWS::BedrockAgentCore::CodeInterpreter");

        /// <summary>
        /// Constant AWSBedrockAgentCoreGateway for ResourceType
        /// </summary>
        public static readonly ResourceType AWSBedrockAgentCoreGateway = new ResourceType("AWS::BedrockAgentCore::Gateway");

        /// <summary>
        /// Constant AWSBedrockAgentCoreMemory for ResourceType
        /// </summary>
        public static readonly ResourceType AWSBedrockAgentCoreMemory = new ResourceType("AWS::BedrockAgentCore::Memory");

        /// <summary>
        /// Constant AWSBedrockAgentCorePaymentManager for ResourceType
        /// </summary>
        public static readonly ResourceType AWSBedrockAgentCorePaymentManager = new ResourceType("AWS::BedrockAgentCore::PaymentManager");

        /// <summary>
        /// Constant AWSBedrockAgentCoreRuntime for ResourceType
        /// </summary>
        public static readonly ResourceType AWSBedrockAgentCoreRuntime = new ResourceType("AWS::BedrockAgentCore::Runtime");

        /// <summary>
        /// Constant AWSBedrockAgentCoreWorkloadIdentity for ResourceType
        /// </summary>
        public static readonly ResourceType AWSBedrockAgentCoreWorkloadIdentity = new ResourceType("AWS::BedrockAgentCore::WorkloadIdentity");

        /// <summary>
        /// Constant AWSBedrockKnowledgeBase for ResourceType
        /// </summary>
        public static readonly ResourceType AWSBedrockKnowledgeBase = new ResourceType("AWS::Bedrock::KnowledgeBase");

        /// <summary>
        /// Constant AWSCloudFrontDistribution for ResourceType
        /// </summary>
        public static readonly ResourceType AWSCloudFrontDistribution = new ResourceType("AWS::CloudFront::Distribution");

        /// <summary>
        /// Constant AWSCloudTrail for ResourceType
        /// </summary>
        public static readonly ResourceType AWSCloudTrail = new ResourceType("AWS::CloudTrail");

        /// <summary>
        /// Constant AWSCloudWatchOTelEnrichment for ResourceType
        /// </summary>
        public static readonly ResourceType AWSCloudWatchOTelEnrichment = new ResourceType("AWS::CloudWatch::OTelEnrichment");

        /// <summary>
        /// Constant AWSCloudWatchOmni for ResourceType
        /// </summary>
        public static readonly ResourceType AWSCloudWatchOmni = new ResourceType("AWS::CloudWatchOmni");

        /// <summary>
        /// Constant AWSConfigConfigurationRecorder for ResourceType
        /// </summary>
        public static readonly ResourceType AWSConfigConfigurationRecorder = new ResourceType("AWS::Config::ConfigurationRecorder");

        /// <summary>
        /// Constant AWSEC2Instance for ResourceType
        /// </summary>
        public static readonly ResourceType AWSEC2Instance = new ResourceType("AWS::EC2::Instance");

        /// <summary>
        /// Constant AWSEC2VPC for ResourceType
        /// </summary>
        public static readonly ResourceType AWSEC2VPC = new ResourceType("AWS::EC2::VPC");

        /// <summary>
        /// Constant AWSEKSCluster for ResourceType
        /// </summary>
        public static readonly ResourceType AWSEKSCluster = new ResourceType("AWS::EKS::Cluster");

        /// <summary>
        /// Constant AWSElasticLoadBalancingV2LoadBalancer for ResourceType
        /// </summary>
        public static readonly ResourceType AWSElasticLoadBalancingV2LoadBalancer = new ResourceType("AWS::ElasticLoadBalancingV2::LoadBalancer");

        /// <summary>
        /// Constant AWSLambdaFunction for ResourceType
        /// </summary>
        public static readonly ResourceType AWSLambdaFunction = new ResourceType("AWS::Lambda::Function");

        /// <summary>
        /// Constant AWSMSKCluster for ResourceType
        /// </summary>
        public static readonly ResourceType AWSMSKCluster = new ResourceType("AWS::MSK::Cluster");

        /// <summary>
        /// Constant AWSNetworkFirewallFirewall for ResourceType
        /// </summary>
        public static readonly ResourceType AWSNetworkFirewallFirewall = new ResourceType("AWS::NetworkFirewall::Firewall");

        /// <summary>
        /// Constant AWSRoute53ResolverResolverEndpoint for ResourceType
        /// </summary>
        public static readonly ResourceType AWSRoute53ResolverResolverEndpoint = new ResourceType("AWS::Route53Resolver::ResolverEndpoint");

        /// <summary>
        /// Constant AWSS3Bucket for ResourceType
        /// </summary>
        public static readonly ResourceType AWSS3Bucket = new ResourceType("AWS::S3::Bucket");

        /// <summary>
        /// Constant AWSSecurityHubHub for ResourceType
        /// </summary>
        public static readonly ResourceType AWSSecurityHubHub = new ResourceType("AWS::SecurityHub::Hub");

        /// <summary>
        /// Constant AWSSecurityHubHubV2 for ResourceType
        /// </summary>
        public static readonly ResourceType AWSSecurityHubHubV2 = new ResourceType("AWS::SecurityHub::HubV2");

        /// <summary>
        /// Constant AWSWAFv2WebACL for ResourceType
        /// </summary>
        public static readonly ResourceType AWSWAFv2WebACL = new ResourceType("AWS::WAFv2::WebACL");

        /// <summary>
        /// Constant AWSXRayTransactionSearchConfig for ResourceType
        /// </summary>
        public static readonly ResourceType AWSXRayTransactionSearchConfig = new ResourceType("AWS::XRay::TransactionSearchConfig");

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
    /// Constants used for properties of type RuleHealth.
    /// </summary>
    public class RuleHealth : ConstantClass
    {
        /// <summary>
        /// Constant Healthy for RuleHealth
        /// </summary>
        public static readonly RuleHealth Healthy = new RuleHealth("Healthy");

        /// <summary>
        /// Constant Provisioning for RuleHealth
        /// </summary>
        public static readonly RuleHealth Provisioning = new RuleHealth("Provisioning");

        /// <summary>
        /// Constant Unhealthy for RuleHealth
        /// </summary>
        public static readonly RuleHealth Unhealthy = new RuleHealth("Unhealthy");

        /// <summary>
        /// Constructs a custom RuleHealth for a value not among the defined constants.
        /// </summary>
        public RuleHealth(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RuleHealth FindValue(string value)
        {
            return FindValue<RuleHealth>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RuleHealth(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SSEAlgorithm.
    /// </summary>
    public class SSEAlgorithm : ConstantClass
    {
        /// <summary>
        /// Constant AES256 for SSEAlgorithm
        /// </summary>
        public static readonly SSEAlgorithm AES256 = new SSEAlgorithm("AES256");

        /// <summary>
        /// Constant AwsKms for SSEAlgorithm
        /// </summary>
        public static readonly SSEAlgorithm AwsKms = new SSEAlgorithm("aws:kms");

        /// <summary>
        /// Constructs a custom SSEAlgorithm for a value not among the defined constants.
        /// </summary>
        public SSEAlgorithm(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SSEAlgorithm FindValue(string value)
        {
            return FindValue<SSEAlgorithm>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SSEAlgorithm(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SetupFormat.
    /// </summary>
    public class SetupFormat : ConstantClass
    {
        /// <summary>
        /// Constant BICEP for SetupFormat
        /// </summary>
        public static readonly SetupFormat BICEP = new SetupFormat("BICEP");

        /// <summary>
        /// Constructs a custom SetupFormat for a value not among the defined constants.
        /// </summary>
        public SetupFormat(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SetupFormat FindValue(string value)
        {
            return FindValue<SetupFormat>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SetupFormat(string value)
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
        /// Constant LOG for SignalType
        /// </summary>
        public static readonly SignalType LOG = new SignalType("LOG");

        /// <summary>
        /// Constant METRIC for SignalType
        /// </summary>
        public static readonly SignalType METRIC = new SignalType("METRIC");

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
    /// Constants used for properties of type Status.
    /// </summary>
    public class Status : ConstantClass
    {
        /// <summary>
        /// Constant FAILED_START for Status
        /// </summary>
        public static readonly Status FAILED_START = new Status("FAILED_START");

        /// <summary>
        /// Constant FAILED_STOP for Status
        /// </summary>
        public static readonly Status FAILED_STOP = new Status("FAILED_STOP");

        /// <summary>
        /// Constant NOT_STARTED for Status
        /// </summary>
        public static readonly Status NOT_STARTED = new Status("NOT_STARTED");

        /// <summary>
        /// Constant RUNNING for Status
        /// </summary>
        public static readonly Status RUNNING = new Status("RUNNING");

        /// <summary>
        /// Constant STARTING for Status
        /// </summary>
        public static readonly Status STARTING = new Status("STARTING");

        /// <summary>
        /// Constant STOPPED for Status
        /// </summary>
        public static readonly Status STOPPED = new Status("STOPPED");

        /// <summary>
        /// Constant STOPPING for Status
        /// </summary>
        public static readonly Status STOPPING = new Status("STOPPING");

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
    /// Constants used for properties of type TagConflictResolutionStrategy.
    /// </summary>
    public class TagConflictResolutionStrategy : ConstantClass
    {
        /// <summary>
        /// Constant ADD_ONLY for TagConflictResolutionStrategy
        /// </summary>
        public static readonly TagConflictResolutionStrategy ADD_ONLY = new TagConflictResolutionStrategy("ADD_ONLY");

        /// <summary>
        /// Constant IN_SYNC for TagConflictResolutionStrategy
        /// </summary>
        public static readonly TagConflictResolutionStrategy IN_SYNC = new TagConflictResolutionStrategy("IN_SYNC");

        /// <summary>
        /// Constant UPDATE_SYNC for TagConflictResolutionStrategy
        /// </summary>
        public static readonly TagConflictResolutionStrategy UPDATE_SYNC = new TagConflictResolutionStrategy("UPDATE_SYNC");

        /// <summary>
        /// Constructs a custom TagConflictResolutionStrategy for a value not among the defined constants.
        /// </summary>
        public TagConflictResolutionStrategy(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TagConflictResolutionStrategy FindValue(string value)
        {
            return FindValue<TagConflictResolutionStrategy>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TagConflictResolutionStrategy(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type TagPropagationFailureReason.
    /// </summary>
    public class TagPropagationFailureReason : ConstantClass
    {
        /// <summary>
        /// Constant RoleLacksPermissions for TagPropagationFailureReason
        /// </summary>
        public static readonly TagPropagationFailureReason RoleLacksPermissions = new TagPropagationFailureReason("RoleLacksPermissions");

        /// <summary>
        /// Constant RoleNotAssumable for TagPropagationFailureReason
        /// </summary>
        public static readonly TagPropagationFailureReason RoleNotAssumable = new TagPropagationFailureReason("RoleNotAssumable");

        /// <summary>
        /// Constructs a custom TagPropagationFailureReason for a value not among the defined constants.
        /// </summary>
        public TagPropagationFailureReason(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TagPropagationFailureReason FindValue(string value)
        {
            return FindValue<TagPropagationFailureReason>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TagPropagationFailureReason(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type TagPropagationStatus.
    /// </summary>
    public class TagPropagationStatus : ConstantClass
    {
        /// <summary>
        /// Constant Healthy for TagPropagationStatus
        /// </summary>
        public static readonly TagPropagationStatus Healthy = new TagPropagationStatus("Healthy");

        /// <summary>
        /// Constant Unhealthy for TagPropagationStatus
        /// </summary>
        public static readonly TagPropagationStatus Unhealthy = new TagPropagationStatus("Unhealthy");

        /// <summary>
        /// Constructs a custom TagPropagationStatus for a value not among the defined constants.
        /// </summary>
        public TagPropagationStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TagPropagationStatus FindValue(string value)
        {
            return FindValue<TagPropagationStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TagPropagationStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type TelemetryEnrichmentStatus.
    /// </summary>
    public class TelemetryEnrichmentStatus : ConstantClass
    {
        /// <summary>
        /// Constant Impaired for TelemetryEnrichmentStatus
        /// </summary>
        public static readonly TelemetryEnrichmentStatus Impaired = new TelemetryEnrichmentStatus("Impaired");

        /// <summary>
        /// Constant Running for TelemetryEnrichmentStatus
        /// </summary>
        public static readonly TelemetryEnrichmentStatus Running = new TelemetryEnrichmentStatus("Running");

        /// <summary>
        /// Constant Stopped for TelemetryEnrichmentStatus
        /// </summary>
        public static readonly TelemetryEnrichmentStatus Stopped = new TelemetryEnrichmentStatus("Stopped");

        /// <summary>
        /// Constructs a custom TelemetryEnrichmentStatus for a value not among the defined constants.
        /// </summary>
        public TelemetryEnrichmentStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TelemetryEnrichmentStatus FindValue(string value)
        {
            return FindValue<TelemetryEnrichmentStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TelemetryEnrichmentStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type TelemetryPipelineStatus.
    /// </summary>
    public class TelemetryPipelineStatus : ConstantClass
    {
        /// <summary>
        /// Constant ACTIVE for TelemetryPipelineStatus
        /// </summary>
        public static readonly TelemetryPipelineStatus ACTIVE = new TelemetryPipelineStatus("ACTIVE");

        /// <summary>
        /// Constant CREATE_FAILED for TelemetryPipelineStatus
        /// </summary>
        public static readonly TelemetryPipelineStatus CREATE_FAILED = new TelemetryPipelineStatus("CREATE_FAILED");

        /// <summary>
        /// Constant CREATING for TelemetryPipelineStatus
        /// </summary>
        public static readonly TelemetryPipelineStatus CREATING = new TelemetryPipelineStatus("CREATING");

        /// <summary>
        /// Constant DELETING for TelemetryPipelineStatus
        /// </summary>
        public static readonly TelemetryPipelineStatus DELETING = new TelemetryPipelineStatus("DELETING");

        /// <summary>
        /// Constant UPDATE_FAILED for TelemetryPipelineStatus
        /// </summary>
        public static readonly TelemetryPipelineStatus UPDATE_FAILED = new TelemetryPipelineStatus("UPDATE_FAILED");

        /// <summary>
        /// Constant UPDATING for TelemetryPipelineStatus
        /// </summary>
        public static readonly TelemetryPipelineStatus UPDATING = new TelemetryPipelineStatus("UPDATING");

        /// <summary>
        /// Constructs a custom TelemetryPipelineStatus for a value not among the defined constants.
        /// </summary>
        public TelemetryPipelineStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TelemetryPipelineStatus FindValue(string value)
        {
            return FindValue<TelemetryPipelineStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TelemetryPipelineStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type TelemetrySourceType.
    /// </summary>
    public class TelemetrySourceType : ConstantClass
    {
        /// <summary>
        /// Constant EKS_API_LOGS for TelemetrySourceType
        /// </summary>
        public static readonly TelemetrySourceType EKS_API_LOGS = new TelemetrySourceType("EKS_API_LOGS");

        /// <summary>
        /// Constant EKS_AUDIT_LOGS for TelemetrySourceType
        /// </summary>
        public static readonly TelemetrySourceType EKS_AUDIT_LOGS = new TelemetrySourceType("EKS_AUDIT_LOGS");

        /// <summary>
        /// Constant EKS_AUTHENTICATOR_LOGS for TelemetrySourceType
        /// </summary>
        public static readonly TelemetrySourceType EKS_AUTHENTICATOR_LOGS = new TelemetrySourceType("EKS_AUTHENTICATOR_LOGS");

        /// <summary>
        /// Constant EKS_CONTROLLER_MANAGER_LOGS for TelemetrySourceType
        /// </summary>
        public static readonly TelemetrySourceType EKS_CONTROLLER_MANAGER_LOGS = new TelemetrySourceType("EKS_CONTROLLER_MANAGER_LOGS");

        /// <summary>
        /// Constant EKS_SCHEDULER_LOGS for TelemetrySourceType
        /// </summary>
        public static readonly TelemetrySourceType EKS_SCHEDULER_LOGS = new TelemetrySourceType("EKS_SCHEDULER_LOGS");

        /// <summary>
        /// Constant ROUTE53_RESOLVER_QUERY_LOGS for TelemetrySourceType
        /// </summary>
        public static readonly TelemetrySourceType ROUTE53_RESOLVER_QUERY_LOGS = new TelemetrySourceType("ROUTE53_RESOLVER_QUERY_LOGS");

        /// <summary>
        /// Constant VPC_FLOW_LOGS for TelemetrySourceType
        /// </summary>
        public static readonly TelemetrySourceType VPC_FLOW_LOGS = new TelemetrySourceType("VPC_FLOW_LOGS");

        /// <summary>
        /// Constructs a custom TelemetrySourceType for a value not among the defined constants.
        /// </summary>
        public TelemetrySourceType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TelemetrySourceType FindValue(string value)
        {
            return FindValue<TelemetrySourceType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TelemetrySourceType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type TelemetryState.
    /// </summary>
    public class TelemetryState : ConstantClass
    {
        /// <summary>
        /// Constant Disabled for TelemetryState
        /// </summary>
        public static readonly TelemetryState Disabled = new TelemetryState("Disabled");

        /// <summary>
        /// Constant Enabled for TelemetryState
        /// </summary>
        public static readonly TelemetryState Enabled = new TelemetryState("Enabled");

        /// <summary>
        /// Constant NotApplicable for TelemetryState
        /// </summary>
        public static readonly TelemetryState NotApplicable = new TelemetryState("NotApplicable");

        /// <summary>
        /// Constructs a custom TelemetryState for a value not among the defined constants.
        /// </summary>
        public TelemetryState(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TelemetryState FindValue(string value)
        {
            return FindValue<TelemetryState>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TelemetryState(string value)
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
        /// Constant Insights for TelemetryType
        /// </summary>
        public static readonly TelemetryType Insights = new TelemetryType("Insights");

        /// <summary>
        /// Constant Logs for TelemetryType
        /// </summary>
        public static readonly TelemetryType Logs = new TelemetryType("Logs");

        /// <summary>
        /// Constant Metrics for TelemetryType
        /// </summary>
        public static readonly TelemetryType Metrics = new TelemetryType("Metrics");

        /// <summary>
        /// Constant Traces for TelemetryType
        /// </summary>
        public static readonly TelemetryType Traces = new TelemetryType("Traces");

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
    /// Constants used for properties of type ThirdPartyTelemetryEnrichmentStatus.
    /// </summary>
    public class ThirdPartyTelemetryEnrichmentStatus : ConstantClass
    {
        /// <summary>
        /// Constant Impaired for ThirdPartyTelemetryEnrichmentStatus
        /// </summary>
        public static readonly ThirdPartyTelemetryEnrichmentStatus Impaired = new ThirdPartyTelemetryEnrichmentStatus("Impaired");

        /// <summary>
        /// Constant Initializing for ThirdPartyTelemetryEnrichmentStatus
        /// </summary>
        public static readonly ThirdPartyTelemetryEnrichmentStatus Initializing = new ThirdPartyTelemetryEnrichmentStatus("Initializing");

        /// <summary>
        /// Constant Running for ThirdPartyTelemetryEnrichmentStatus
        /// </summary>
        public static readonly ThirdPartyTelemetryEnrichmentStatus Running = new ThirdPartyTelemetryEnrichmentStatus("Running");

        /// <summary>
        /// Constant Stopped for ThirdPartyTelemetryEnrichmentStatus
        /// </summary>
        public static readonly ThirdPartyTelemetryEnrichmentStatus Stopped = new ThirdPartyTelemetryEnrichmentStatus("Stopped");

        /// <summary>
        /// Constructs a custom ThirdPartyTelemetryEnrichmentStatus for a value not among the defined constants.
        /// </summary>
        public ThirdPartyTelemetryEnrichmentStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ThirdPartyTelemetryEnrichmentStatus FindValue(string value)
        {
            return FindValue<ThirdPartyTelemetryEnrichmentStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ThirdPartyTelemetryEnrichmentStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ThirdPartyTelemetrySource.
    /// </summary>
    public class ThirdPartyTelemetrySource : ConstantClass
    {
        /// <summary>
        /// Constant Azure for ThirdPartyTelemetrySource
        /// </summary>
        public static readonly ThirdPartyTelemetrySource Azure = new ThirdPartyTelemetrySource("Azure");

        /// <summary>
        /// Constructs a custom ThirdPartyTelemetrySource for a value not among the defined constants.
        /// </summary>
        public ThirdPartyTelemetrySource(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ThirdPartyTelemetrySource FindValue(string value)
        {
            return FindValue<ThirdPartyTelemetrySource>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ThirdPartyTelemetrySource(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type VPCFlowLogTagFieldResourceType.
    /// </summary>
    public class VPCFlowLogTagFieldResourceType : ConstantClass
    {
        /// <summary>
        /// Constant AutoScalingGroup for VPCFlowLogTagFieldResourceType
        /// </summary>
        public static readonly VPCFlowLogTagFieldResourceType AutoScalingGroup = new VPCFlowLogTagFieldResourceType("auto-scaling-group");

        /// <summary>
        /// Constant Instance for VPCFlowLogTagFieldResourceType
        /// </summary>
        public static readonly VPCFlowLogTagFieldResourceType Instance = new VPCFlowLogTagFieldResourceType("instance");

        /// <summary>
        /// Constant NetworkInterface for VPCFlowLogTagFieldResourceType
        /// </summary>
        public static readonly VPCFlowLogTagFieldResourceType NetworkInterface = new VPCFlowLogTagFieldResourceType("network-interface");

        /// <summary>
        /// Constructs a custom VPCFlowLogTagFieldResourceType for a value not among the defined constants.
        /// </summary>
        public VPCFlowLogTagFieldResourceType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static VPCFlowLogTagFieldResourceType FindValue(string value)
        {
            return FindValue<VPCFlowLogTagFieldResourceType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator VPCFlowLogTagFieldResourceType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type WAFLogType.
    /// </summary>
    public class WAFLogType : ConstantClass
    {
        /// <summary>
        /// Constant WAF_LOGS for WAFLogType
        /// </summary>
        public static readonly WAFLogType WAF_LOGS = new WAFLogType("WAF_LOGS");

        /// <summary>
        /// Constructs a custom WAFLogType for a value not among the defined constants.
        /// </summary>
        public WAFLogType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static WAFLogType FindValue(string value)
        {
            return FindValue<WAFLogType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator WAFLogType(string value)
        {
            return FindValue(value);
        }
    }
}
