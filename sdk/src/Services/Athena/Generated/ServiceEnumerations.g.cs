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

namespace Amazon.Athena
{
    /// <summary>
    /// Constants used for properties of type AuthenticationType.
    /// </summary>
    public class AuthenticationType : ConstantClass
    {
        /// <summary>
        /// Constant DIRECTORY_IDENTITY for AuthenticationType
        /// </summary>
        public static readonly AuthenticationType DIRECTORY_IDENTITY = new AuthenticationType("DIRECTORY_IDENTITY");

        /// <summary>
        /// Constructs a custom AuthenticationType for a value not among the defined constants.
        /// </summary>
        public AuthenticationType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AuthenticationType FindValue(string value)
        {
            return FindValue<AuthenticationType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AuthenticationType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type CalculationExecutionState.
    /// </summary>
    public class CalculationExecutionState : ConstantClass
    {
        /// <summary>
        /// Constant CANCELED for CalculationExecutionState
        /// </summary>
        public static readonly CalculationExecutionState CANCELED = new CalculationExecutionState("CANCELED");

        /// <summary>
        /// Constant CANCELING for CalculationExecutionState
        /// </summary>
        public static readonly CalculationExecutionState CANCELING = new CalculationExecutionState("CANCELING");

        /// <summary>
        /// Constant COMPLETED for CalculationExecutionState
        /// </summary>
        public static readonly CalculationExecutionState COMPLETED = new CalculationExecutionState("COMPLETED");

        /// <summary>
        /// Constant CREATED for CalculationExecutionState
        /// </summary>
        public static readonly CalculationExecutionState CREATED = new CalculationExecutionState("CREATED");

        /// <summary>
        /// Constant CREATING for CalculationExecutionState
        /// </summary>
        public static readonly CalculationExecutionState CREATING = new CalculationExecutionState("CREATING");

        /// <summary>
        /// Constant FAILED for CalculationExecutionState
        /// </summary>
        public static readonly CalculationExecutionState FAILED = new CalculationExecutionState("FAILED");

        /// <summary>
        /// Constant QUEUED for CalculationExecutionState
        /// </summary>
        public static readonly CalculationExecutionState QUEUED = new CalculationExecutionState("QUEUED");

        /// <summary>
        /// Constant RUNNING for CalculationExecutionState
        /// </summary>
        public static readonly CalculationExecutionState RUNNING = new CalculationExecutionState("RUNNING");

        /// <summary>
        /// Constructs a custom CalculationExecutionState for a value not among the defined constants.
        /// </summary>
        public CalculationExecutionState(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static CalculationExecutionState FindValue(string value)
        {
            return FindValue<CalculationExecutionState>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator CalculationExecutionState(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type CapacityAllocationStatus.
    /// </summary>
    public class CapacityAllocationStatus : ConstantClass
    {
        /// <summary>
        /// Constant FAILED for CapacityAllocationStatus
        /// </summary>
        public static readonly CapacityAllocationStatus FAILED = new CapacityAllocationStatus("FAILED");

        /// <summary>
        /// Constant PENDING for CapacityAllocationStatus
        /// </summary>
        public static readonly CapacityAllocationStatus PENDING = new CapacityAllocationStatus("PENDING");

        /// <summary>
        /// Constant SUCCEEDED for CapacityAllocationStatus
        /// </summary>
        public static readonly CapacityAllocationStatus SUCCEEDED = new CapacityAllocationStatus("SUCCEEDED");

        /// <summary>
        /// Constructs a custom CapacityAllocationStatus for a value not among the defined constants.
        /// </summary>
        public CapacityAllocationStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static CapacityAllocationStatus FindValue(string value)
        {
            return FindValue<CapacityAllocationStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator CapacityAllocationStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type CapacityReservationStatus.
    /// </summary>
    public class CapacityReservationStatus : ConstantClass
    {
        /// <summary>
        /// Constant ACTIVE for CapacityReservationStatus
        /// </summary>
        public static readonly CapacityReservationStatus ACTIVE = new CapacityReservationStatus("ACTIVE");

        /// <summary>
        /// Constant CANCELLED for CapacityReservationStatus
        /// </summary>
        public static readonly CapacityReservationStatus CANCELLED = new CapacityReservationStatus("CANCELLED");

        /// <summary>
        /// Constant CANCELLING for CapacityReservationStatus
        /// </summary>
        public static readonly CapacityReservationStatus CANCELLING = new CapacityReservationStatus("CANCELLING");

        /// <summary>
        /// Constant FAILED for CapacityReservationStatus
        /// </summary>
        public static readonly CapacityReservationStatus FAILED = new CapacityReservationStatus("FAILED");

        /// <summary>
        /// Constant PENDING for CapacityReservationStatus
        /// </summary>
        public static readonly CapacityReservationStatus PENDING = new CapacityReservationStatus("PENDING");

        /// <summary>
        /// Constant UPDATE_PENDING for CapacityReservationStatus
        /// </summary>
        public static readonly CapacityReservationStatus UPDATE_PENDING = new CapacityReservationStatus("UPDATE_PENDING");

        /// <summary>
        /// Constructs a custom CapacityReservationStatus for a value not among the defined constants.
        /// </summary>
        public CapacityReservationStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static CapacityReservationStatus FindValue(string value)
        {
            return FindValue<CapacityReservationStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator CapacityReservationStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ColumnNullable.
    /// </summary>
    public class ColumnNullable : ConstantClass
    {
        /// <summary>
        /// Constant NOT_NULL for ColumnNullable
        /// </summary>
        public static readonly ColumnNullable NOT_NULL = new ColumnNullable("NOT_NULL");

        /// <summary>
        /// Constant NULLABLE for ColumnNullable
        /// </summary>
        public static readonly ColumnNullable NULLABLE = new ColumnNullable("NULLABLE");

        /// <summary>
        /// Constant UNKNOWN for ColumnNullable
        /// </summary>
        public static readonly ColumnNullable UNKNOWN = new ColumnNullable("UNKNOWN");

        /// <summary>
        /// Constructs a custom ColumnNullable for a value not among the defined constants.
        /// </summary>
        public ColumnNullable(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ColumnNullable FindValue(string value)
        {
            return FindValue<ColumnNullable>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ColumnNullable(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type CompatibilityConfidence.
    /// </summary>
    public class CompatibilityConfidence : ConstantClass
    {
        /// <summary>
        /// Constant NO_TRANSLATION_NEEDED for CompatibilityConfidence
        /// </summary>
        public static readonly CompatibilityConfidence NO_TRANSLATION_NEEDED = new CompatibilityConfidence("NO_TRANSLATION_NEEDED");

        /// <summary>
        /// Constant TRANSLATED_TO_TARGET_DIALECT for CompatibilityConfidence
        /// </summary>
        public static readonly CompatibilityConfidence TRANSLATED_TO_TARGET_DIALECT = new CompatibilityConfidence("TRANSLATED_TO_TARGET_DIALECT");

        /// <summary>
        /// Constant TRANSLATION_NEEDS_HUMAN_REVIEW for CompatibilityConfidence
        /// </summary>
        public static readonly CompatibilityConfidence TRANSLATION_NEEDS_HUMAN_REVIEW = new CompatibilityConfidence("TRANSLATION_NEEDS_HUMAN_REVIEW");

        /// <summary>
        /// Constructs a custom CompatibilityConfidence for a value not among the defined constants.
        /// </summary>
        public CompatibilityConfidence(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static CompatibilityConfidence FindValue(string value)
        {
            return FindValue<CompatibilityConfidence>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator CompatibilityConfidence(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type CompatibilityStatus.
    /// </summary>
    public class CompatibilityStatus : ConstantClass
    {
        /// <summary>
        /// Constant FAILED for CompatibilityStatus
        /// </summary>
        public static readonly CompatibilityStatus FAILED = new CompatibilityStatus("FAILED");

        /// <summary>
        /// Constant SUCCEEDED for CompatibilityStatus
        /// </summary>
        public static readonly CompatibilityStatus SUCCEEDED = new CompatibilityStatus("SUCCEEDED");

        /// <summary>
        /// Constructs a custom CompatibilityStatus for a value not among the defined constants.
        /// </summary>
        public CompatibilityStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static CompatibilityStatus FindValue(string value)
        {
            return FindValue<CompatibilityStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator CompatibilityStatus(string value)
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
        /// Constant BIGQUERY for ConnectionType
        /// </summary>
        public static readonly ConnectionType BIGQUERY = new ConnectionType("BIGQUERY");

        /// <summary>
        /// Constant CMDB for ConnectionType
        /// </summary>
        public static readonly ConnectionType CMDB = new ConnectionType("CMDB");

        /// <summary>
        /// Constant DATALAKEGEN2 for ConnectionType
        /// </summary>
        public static readonly ConnectionType DATALAKEGEN2 = new ConnectionType("DATALAKEGEN2");

        /// <summary>
        /// Constant DB2 for ConnectionType
        /// </summary>
        public static readonly ConnectionType DB2 = new ConnectionType("DB2");

        /// <summary>
        /// Constant DB2AS400 for ConnectionType
        /// </summary>
        public static readonly ConnectionType DB2AS400 = new ConnectionType("DB2AS400");

        /// <summary>
        /// Constant DOCUMENTDB for ConnectionType
        /// </summary>
        public static readonly ConnectionType DOCUMENTDB = new ConnectionType("DOCUMENTDB");

        /// <summary>
        /// Constant DYNAMODB for ConnectionType
        /// </summary>
        public static readonly ConnectionType DYNAMODB = new ConnectionType("DYNAMODB");

        /// <summary>
        /// Constant GOOGLECLOUDSTORAGE for ConnectionType
        /// </summary>
        public static readonly ConnectionType GOOGLECLOUDSTORAGE = new ConnectionType("GOOGLECLOUDSTORAGE");

        /// <summary>
        /// Constant HBASE for ConnectionType
        /// </summary>
        public static readonly ConnectionType HBASE = new ConnectionType("HBASE");

        /// <summary>
        /// Constant MYSQL for ConnectionType
        /// </summary>
        public static readonly ConnectionType MYSQL = new ConnectionType("MYSQL");

        /// <summary>
        /// Constant OPENSEARCH for ConnectionType
        /// </summary>
        public static readonly ConnectionType OPENSEARCH = new ConnectionType("OPENSEARCH");

        /// <summary>
        /// Constant ORACLE for ConnectionType
        /// </summary>
        public static readonly ConnectionType ORACLE = new ConnectionType("ORACLE");

        /// <summary>
        /// Constant POSTGRESQL for ConnectionType
        /// </summary>
        public static readonly ConnectionType POSTGRESQL = new ConnectionType("POSTGRESQL");

        /// <summary>
        /// Constant REDSHIFT for ConnectionType
        /// </summary>
        public static readonly ConnectionType REDSHIFT = new ConnectionType("REDSHIFT");

        /// <summary>
        /// Constant SAPHANA for ConnectionType
        /// </summary>
        public static readonly ConnectionType SAPHANA = new ConnectionType("SAPHANA");

        /// <summary>
        /// Constant SNOWFLAKE for ConnectionType
        /// </summary>
        public static readonly ConnectionType SNOWFLAKE = new ConnectionType("SNOWFLAKE");

        /// <summary>
        /// Constant SQLSERVER for ConnectionType
        /// </summary>
        public static readonly ConnectionType SQLSERVER = new ConnectionType("SQLSERVER");

        /// <summary>
        /// Constant SYNAPSE for ConnectionType
        /// </summary>
        public static readonly ConnectionType SYNAPSE = new ConnectionType("SYNAPSE");

        /// <summary>
        /// Constant TIMESTREAM for ConnectionType
        /// </summary>
        public static readonly ConnectionType TIMESTREAM = new ConnectionType("TIMESTREAM");

        /// <summary>
        /// Constant TPCDS for ConnectionType
        /// </summary>
        public static readonly ConnectionType TPCDS = new ConnectionType("TPCDS");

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
    /// Constants used for properties of type DataCatalogStatus.
    /// </summary>
    public class DataCatalogStatus : ConstantClass
    {
        /// <summary>
        /// Constant CREATE_COMPLETE for DataCatalogStatus
        /// </summary>
        public static readonly DataCatalogStatus CREATE_COMPLETE = new DataCatalogStatus("CREATE_COMPLETE");

        /// <summary>
        /// Constant CREATE_FAILED for DataCatalogStatus
        /// </summary>
        public static readonly DataCatalogStatus CREATE_FAILED = new DataCatalogStatus("CREATE_FAILED");

        /// <summary>
        /// Constant CREATE_FAILED_CLEANUP_COMPLETE for DataCatalogStatus
        /// </summary>
        public static readonly DataCatalogStatus CREATE_FAILED_CLEANUP_COMPLETE = new DataCatalogStatus("CREATE_FAILED_CLEANUP_COMPLETE");

        /// <summary>
        /// Constant CREATE_FAILED_CLEANUP_FAILED for DataCatalogStatus
        /// </summary>
        public static readonly DataCatalogStatus CREATE_FAILED_CLEANUP_FAILED = new DataCatalogStatus("CREATE_FAILED_CLEANUP_FAILED");

        /// <summary>
        /// Constant CREATE_FAILED_CLEANUP_IN_PROGRESS for DataCatalogStatus
        /// </summary>
        public static readonly DataCatalogStatus CREATE_FAILED_CLEANUP_IN_PROGRESS = new DataCatalogStatus("CREATE_FAILED_CLEANUP_IN_PROGRESS");

        /// <summary>
        /// Constant CREATE_IN_PROGRESS for DataCatalogStatus
        /// </summary>
        public static readonly DataCatalogStatus CREATE_IN_PROGRESS = new DataCatalogStatus("CREATE_IN_PROGRESS");

        /// <summary>
        /// Constant DELETE_COMPLETE for DataCatalogStatus
        /// </summary>
        public static readonly DataCatalogStatus DELETE_COMPLETE = new DataCatalogStatus("DELETE_COMPLETE");

        /// <summary>
        /// Constant DELETE_FAILED for DataCatalogStatus
        /// </summary>
        public static readonly DataCatalogStatus DELETE_FAILED = new DataCatalogStatus("DELETE_FAILED");

        /// <summary>
        /// Constant DELETE_IN_PROGRESS for DataCatalogStatus
        /// </summary>
        public static readonly DataCatalogStatus DELETE_IN_PROGRESS = new DataCatalogStatus("DELETE_IN_PROGRESS");

        /// <summary>
        /// Constructs a custom DataCatalogStatus for a value not among the defined constants.
        /// </summary>
        public DataCatalogStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DataCatalogStatus FindValue(string value)
        {
            return FindValue<DataCatalogStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DataCatalogStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DataCatalogType.
    /// </summary>
    public class DataCatalogType : ConstantClass
    {
        /// <summary>
        /// Constant FEDERATED for DataCatalogType
        /// </summary>
        public static readonly DataCatalogType FEDERATED = new DataCatalogType("FEDERATED");

        /// <summary>
        /// Constant GLUE for DataCatalogType
        /// </summary>
        public static readonly DataCatalogType GLUE = new DataCatalogType("GLUE");

        /// <summary>
        /// Constant HIVE for DataCatalogType
        /// </summary>
        public static readonly DataCatalogType HIVE = new DataCatalogType("HIVE");

        /// <summary>
        /// Constant LAMBDA for DataCatalogType
        /// </summary>
        public static readonly DataCatalogType LAMBDA = new DataCatalogType("LAMBDA");

        /// <summary>
        /// Constructs a custom DataCatalogType for a value not among the defined constants.
        /// </summary>
        public DataCatalogType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DataCatalogType FindValue(string value)
        {
            return FindValue<DataCatalogType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DataCatalogType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DatabaseAttributes.
    /// </summary>
    public class DatabaseAttributes : ConstantClass
    {
        /// <summary>
        /// Constant NAME for DatabaseAttributes
        /// </summary>
        public static readonly DatabaseAttributes NAME = new DatabaseAttributes("NAME");

        /// <summary>
        /// Constructs a custom DatabaseAttributes for a value not among the defined constants.
        /// </summary>
        public DatabaseAttributes(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DatabaseAttributes FindValue(string value)
        {
            return FindValue<DatabaseAttributes>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DatabaseAttributes(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type EncryptionOption.
    /// </summary>
    public class EncryptionOption : ConstantClass
    {
        /// <summary>
        /// Constant CSE_KMS for EncryptionOption
        /// </summary>
        public static readonly EncryptionOption CSE_KMS = new EncryptionOption("CSE_KMS");

        /// <summary>
        /// Constant SSE_KMS for EncryptionOption
        /// </summary>
        public static readonly EncryptionOption SSE_KMS = new EncryptionOption("SSE_KMS");

        /// <summary>
        /// Constant SSE_S3 for EncryptionOption
        /// </summary>
        public static readonly EncryptionOption SSE_S3 = new EncryptionOption("SSE_S3");

        /// <summary>
        /// Constructs a custom EncryptionOption for a value not among the defined constants.
        /// </summary>
        public EncryptionOption(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static EncryptionOption FindValue(string value)
        {
            return FindValue<EncryptionOption>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator EncryptionOption(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ExecutorState.
    /// </summary>
    public class ExecutorState : ConstantClass
    {
        /// <summary>
        /// Constant CREATED for ExecutorState
        /// </summary>
        public static readonly ExecutorState CREATED = new ExecutorState("CREATED");

        /// <summary>
        /// Constant CREATING for ExecutorState
        /// </summary>
        public static readonly ExecutorState CREATING = new ExecutorState("CREATING");

        /// <summary>
        /// Constant FAILED for ExecutorState
        /// </summary>
        public static readonly ExecutorState FAILED = new ExecutorState("FAILED");

        /// <summary>
        /// Constant REGISTERED for ExecutorState
        /// </summary>
        public static readonly ExecutorState REGISTERED = new ExecutorState("REGISTERED");

        /// <summary>
        /// Constant TERMINATED for ExecutorState
        /// </summary>
        public static readonly ExecutorState TERMINATED = new ExecutorState("TERMINATED");

        /// <summary>
        /// Constant TERMINATING for ExecutorState
        /// </summary>
        public static readonly ExecutorState TERMINATING = new ExecutorState("TERMINATING");

        /// <summary>
        /// Constructs a custom ExecutorState for a value not among the defined constants.
        /// </summary>
        public ExecutorState(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ExecutorState FindValue(string value)
        {
            return FindValue<ExecutorState>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ExecutorState(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ExecutorType.
    /// </summary>
    public class ExecutorType : ConstantClass
    {
        /// <summary>
        /// Constant COORDINATOR for ExecutorType
        /// </summary>
        public static readonly ExecutorType COORDINATOR = new ExecutorType("COORDINATOR");

        /// <summary>
        /// Constant GATEWAY for ExecutorType
        /// </summary>
        public static readonly ExecutorType GATEWAY = new ExecutorType("GATEWAY");

        /// <summary>
        /// Constant WORKER for ExecutorType
        /// </summary>
        public static readonly ExecutorType WORKER = new ExecutorType("WORKER");

        /// <summary>
        /// Constructs a custom ExecutorType for a value not among the defined constants.
        /// </summary>
        public ExecutorType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ExecutorType FindValue(string value)
        {
            return FindValue<ExecutorType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ExecutorType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type NotebookType.
    /// </summary>
    public class NotebookType : ConstantClass
    {
        /// <summary>
        /// Constant IPYNB for NotebookType
        /// </summary>
        public static readonly NotebookType IPYNB = new NotebookType("IPYNB");

        /// <summary>
        /// Constructs a custom NotebookType for a value not among the defined constants.
        /// </summary>
        public NotebookType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static NotebookType FindValue(string value)
        {
            return FindValue<NotebookType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator NotebookType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type QueryExecutionState.
    /// </summary>
    public class QueryExecutionState : ConstantClass
    {
        /// <summary>
        /// Constant CANCELLED for QueryExecutionState
        /// </summary>
        public static readonly QueryExecutionState CANCELLED = new QueryExecutionState("CANCELLED");

        /// <summary>
        /// Constant FAILED for QueryExecutionState
        /// </summary>
        public static readonly QueryExecutionState FAILED = new QueryExecutionState("FAILED");

        /// <summary>
        /// Constant QUEUED for QueryExecutionState
        /// </summary>
        public static readonly QueryExecutionState QUEUED = new QueryExecutionState("QUEUED");

        /// <summary>
        /// Constant RUNNING for QueryExecutionState
        /// </summary>
        public static readonly QueryExecutionState RUNNING = new QueryExecutionState("RUNNING");

        /// <summary>
        /// Constant SUCCEEDED for QueryExecutionState
        /// </summary>
        public static readonly QueryExecutionState SUCCEEDED = new QueryExecutionState("SUCCEEDED");

        /// <summary>
        /// Constructs a custom QueryExecutionState for a value not among the defined constants.
        /// </summary>
        public QueryExecutionState(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static QueryExecutionState FindValue(string value)
        {
            return FindValue<QueryExecutionState>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator QueryExecutionState(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type QueryResultType.
    /// </summary>
    public class QueryResultType : ConstantClass
    {
        /// <summary>
        /// Constant DATA_MANIFEST for QueryResultType
        /// </summary>
        public static readonly QueryResultType DATA_MANIFEST = new QueryResultType("DATA_MANIFEST");

        /// <summary>
        /// Constant DATA_ROWS for QueryResultType
        /// </summary>
        public static readonly QueryResultType DATA_ROWS = new QueryResultType("DATA_ROWS");

        /// <summary>
        /// Constructs a custom QueryResultType for a value not among the defined constants.
        /// </summary>
        public QueryResultType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static QueryResultType FindValue(string value)
        {
            return FindValue<QueryResultType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator QueryResultType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type S3AclOption.
    /// </summary>
    public class S3AclOption : ConstantClass
    {
        /// <summary>
        /// Constant BUCKET_OWNER_FULL_CONTROL for S3AclOption
        /// </summary>
        public static readonly S3AclOption BUCKET_OWNER_FULL_CONTROL = new S3AclOption("BUCKET_OWNER_FULL_CONTROL");

        /// <summary>
        /// Constructs a custom S3AclOption for a value not among the defined constants.
        /// </summary>
        public S3AclOption(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static S3AclOption FindValue(string value)
        {
            return FindValue<S3AclOption>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator S3AclOption(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SessionState.
    /// </summary>
    public class SessionState : ConstantClass
    {
        /// <summary>
        /// Constant BUSY for SessionState
        /// </summary>
        public static readonly SessionState BUSY = new SessionState("BUSY");

        /// <summary>
        /// Constant CREATED for SessionState
        /// </summary>
        public static readonly SessionState CREATED = new SessionState("CREATED");

        /// <summary>
        /// Constant CREATING for SessionState
        /// </summary>
        public static readonly SessionState CREATING = new SessionState("CREATING");

        /// <summary>
        /// Constant DEGRADED for SessionState
        /// </summary>
        public static readonly SessionState DEGRADED = new SessionState("DEGRADED");

        /// <summary>
        /// Constant FAILED for SessionState
        /// </summary>
        public static readonly SessionState FAILED = new SessionState("FAILED");

        /// <summary>
        /// Constant IDLE for SessionState
        /// </summary>
        public static readonly SessionState IDLE = new SessionState("IDLE");

        /// <summary>
        /// Constant TERMINATED for SessionState
        /// </summary>
        public static readonly SessionState TERMINATED = new SessionState("TERMINATED");

        /// <summary>
        /// Constant TERMINATING for SessionState
        /// </summary>
        public static readonly SessionState TERMINATING = new SessionState("TERMINATING");

        /// <summary>
        /// Constructs a custom SessionState for a value not among the defined constants.
        /// </summary>
        public SessionState(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SessionState FindValue(string value)
        {
            return FindValue<SessionState>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SessionState(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type StatementType.
    /// </summary>
    public class StatementType : ConstantClass
    {
        /// <summary>
        /// Constant DDL for StatementType
        /// </summary>
        public static readonly StatementType DDL = new StatementType("DDL");

        /// <summary>
        /// Constant DML for StatementType
        /// </summary>
        public static readonly StatementType DML = new StatementType("DML");

        /// <summary>
        /// Constant UTILITY for StatementType
        /// </summary>
        public static readonly StatementType UTILITY = new StatementType("UTILITY");

        /// <summary>
        /// Constructs a custom StatementType for a value not among the defined constants.
        /// </summary>
        public StatementType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static StatementType FindValue(string value)
        {
            return FindValue<StatementType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator StatementType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SystemTableName.
    /// </summary>
    public class SystemTableName : ConstantClass
    {
        /// <summary>
        /// Constant ALL for SystemTableName
        /// </summary>
        public static readonly SystemTableName ALL = new SystemTableName("ALL");

        /// <summary>
        /// Constructs a custom SystemTableName for a value not among the defined constants.
        /// </summary>
        public SystemTableName(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SystemTableName FindValue(string value)
        {
            return FindValue<SystemTableName>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SystemTableName(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SystemTableType.
    /// </summary>
    public class SystemTableType : ConstantClass
    {
        /// <summary>
        /// Constant QUERY_EXECUTIONS for SystemTableType
        /// </summary>
        public static readonly SystemTableType QUERY_EXECUTIONS = new SystemTableType("QUERY_EXECUTIONS");

        /// <summary>
        /// Constructs a custom SystemTableType for a value not among the defined constants.
        /// </summary>
        public SystemTableType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SystemTableType FindValue(string value)
        {
            return FindValue<SystemTableType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SystemTableType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type TableAttributes.
    /// </summary>
    public class TableAttributes : ConstantClass
    {
        /// <summary>
        /// Constant NAME for TableAttributes
        /// </summary>
        public static readonly TableAttributes NAME = new TableAttributes("NAME");

        /// <summary>
        /// Constant TABLE_TYPE for TableAttributes
        /// </summary>
        public static readonly TableAttributes TABLE_TYPE = new TableAttributes("TABLE_TYPE");

        /// <summary>
        /// Constructs a custom TableAttributes for a value not among the defined constants.
        /// </summary>
        public TableAttributes(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TableAttributes FindValue(string value)
        {
            return FindValue<TableAttributes>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TableAttributes(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ThrottleReason.
    /// </summary>
    public class ThrottleReason : ConstantClass
    {
        /// <summary>
        /// Constant CONCURRENT_QUERY_LIMIT_EXCEEDED for ThrottleReason
        /// </summary>
        public static readonly ThrottleReason CONCURRENT_QUERY_LIMIT_EXCEEDED = new ThrottleReason("CONCURRENT_QUERY_LIMIT_EXCEEDED");

        /// <summary>
        /// Constructs a custom ThrottleReason for a value not among the defined constants.
        /// </summary>
        public ThrottleReason(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ThrottleReason FindValue(string value)
        {
            return FindValue<ThrottleReason>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ThrottleReason(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type WorkGroupState.
    /// </summary>
    public class WorkGroupState : ConstantClass
    {
        /// <summary>
        /// Constant DISABLED for WorkGroupState
        /// </summary>
        public static readonly WorkGroupState DISABLED = new WorkGroupState("DISABLED");

        /// <summary>
        /// Constant ENABLED for WorkGroupState
        /// </summary>
        public static readonly WorkGroupState ENABLED = new WorkGroupState("ENABLED");

        /// <summary>
        /// Constructs a custom WorkGroupState for a value not among the defined constants.
        /// </summary>
        public WorkGroupState(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static WorkGroupState FindValue(string value)
        {
            return FindValue<WorkGroupState>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator WorkGroupState(string value)
        {
            return FindValue(value);
        }
    }
}
