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

namespace Amazon.CredentialBroker
{
    /// <summary>
    /// Constants used for properties of type AccessDeniedReason.
    /// </summary>
    public class AccessDeniedReason : ConstantClass
    {
        /// <summary>
        /// Constant EXTERNAL_IDP_INVALID_CLIENT for AccessDeniedReason
        /// </summary>
        public static readonly AccessDeniedReason EXTERNAL_IDP_INVALID_CLIENT = new AccessDeniedReason("EXTERNAL_IDP_INVALID_CLIENT");

        /// <summary>
        /// Constant EXTERNAL_IDP_INVALID_GRANT for AccessDeniedReason
        /// </summary>
        public static readonly AccessDeniedReason EXTERNAL_IDP_INVALID_GRANT = new AccessDeniedReason("EXTERNAL_IDP_INVALID_GRANT");

        /// <summary>
        /// Constant EXTERNAL_IDP_INVALID_REQUEST for AccessDeniedReason
        /// </summary>
        public static readonly AccessDeniedReason EXTERNAL_IDP_INVALID_REQUEST = new AccessDeniedReason("EXTERNAL_IDP_INVALID_REQUEST");

        /// <summary>
        /// Constant EXTERNAL_IDP_INVALID_SCOPE for AccessDeniedReason
        /// </summary>
        public static readonly AccessDeniedReason EXTERNAL_IDP_INVALID_SCOPE = new AccessDeniedReason("EXTERNAL_IDP_INVALID_SCOPE");

        /// <summary>
        /// Constant EXTERNAL_IDP_INVALID_TARGET for AccessDeniedReason
        /// </summary>
        public static readonly AccessDeniedReason EXTERNAL_IDP_INVALID_TARGET = new AccessDeniedReason("EXTERNAL_IDP_INVALID_TARGET");

        /// <summary>
        /// Constant EXTERNAL_IDP_REQUEST_DENIED for AccessDeniedReason
        /// </summary>
        public static readonly AccessDeniedReason EXTERNAL_IDP_REQUEST_DENIED = new AccessDeniedReason("EXTERNAL_IDP_REQUEST_DENIED");

        /// <summary>
        /// Constant EXTERNAL_IDP_UNAUTHORIZED_CLIENT for AccessDeniedReason
        /// </summary>
        public static readonly AccessDeniedReason EXTERNAL_IDP_UNAUTHORIZED_CLIENT = new AccessDeniedReason("EXTERNAL_IDP_UNAUTHORIZED_CLIENT");

        /// <summary>
        /// Constant EXTERNAL_IDP_UNSUPPORTED_GRANT_TYPE for AccessDeniedReason
        /// </summary>
        public static readonly AccessDeniedReason EXTERNAL_IDP_UNSUPPORTED_GRANT_TYPE = new AccessDeniedReason("EXTERNAL_IDP_UNSUPPORTED_GRANT_TYPE");

        /// <summary>
        /// Constant IDENTITY_CENTER_ACCESS_DENIED for AccessDeniedReason
        /// </summary>
        public static readonly AccessDeniedReason IDENTITY_CENTER_ACCESS_DENIED = new AccessDeniedReason("IDENTITY_CENTER_ACCESS_DENIED");

        /// <summary>
        /// Constant IDENTITY_CENTER_GRANT_MISSING for AccessDeniedReason
        /// </summary>
        public static readonly AccessDeniedReason IDENTITY_CENTER_GRANT_MISSING = new AccessDeniedReason("IDENTITY_CENTER_GRANT_MISSING");

        /// <summary>
        /// Constant IDENTITY_CENTER_SESSION_ACCESS_DENIED for AccessDeniedReason
        /// </summary>
        public static readonly AccessDeniedReason IDENTITY_CENTER_SESSION_ACCESS_DENIED = new AccessDeniedReason("IDENTITY_CENTER_SESSION_ACCESS_DENIED");

        /// <summary>
        /// Constant IDENTITY_CENTER_SESSION_EXPIRED for AccessDeniedReason
        /// </summary>
        public static readonly AccessDeniedReason IDENTITY_CENTER_SESSION_EXPIRED = new AccessDeniedReason("IDENTITY_CENTER_SESSION_EXPIRED");

        /// <summary>
        /// Constant KMS_KEY_ACCESS_DENIED for AccessDeniedReason
        /// </summary>
        public static readonly AccessDeniedReason KMS_KEY_ACCESS_DENIED = new AccessDeniedReason("KMS_KEY_ACCESS_DENIED");

        /// <summary>
        /// Constant SECRET_ACCESS_DENIED for AccessDeniedReason
        /// </summary>
        public static readonly AccessDeniedReason SECRET_ACCESS_DENIED = new AccessDeniedReason("SECRET_ACCESS_DENIED");

        /// <summary>
        /// Constant SESSION_BINDING_IDENTITY_MISMATCH for AccessDeniedReason
        /// </summary>
        public static readonly AccessDeniedReason SESSION_BINDING_IDENTITY_MISMATCH = new AccessDeniedReason("SESSION_BINDING_IDENTITY_MISMATCH");

        /// <summary>
        /// Constant SUBJECT_TOKEN_MISSING for AccessDeniedReason
        /// </summary>
        public static readonly AccessDeniedReason SUBJECT_TOKEN_MISSING = new AccessDeniedReason("SUBJECT_TOKEN_MISSING");

        /// <summary>
        /// Constructs a custom AccessDeniedReason for a value not among the defined constants.
        /// </summary>
        public AccessDeniedReason(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AccessDeniedReason FindValue(string value)
        {
            return FindValue<AccessDeniedReason>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AccessDeniedReason(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ConflictExceptionReason.
    /// </summary>
    public class ConflictExceptionReason : ConstantClass
    {
        /// <summary>
        /// Constant CONCURRENT_MODIFICATION for ConflictExceptionReason
        /// </summary>
        public static readonly ConflictExceptionReason CONCURRENT_MODIFICATION = new ConflictExceptionReason("CONCURRENT_MODIFICATION");

        /// <summary>
        /// Constant KEY_TRANSITION_IN_PROGRESS for ConflictExceptionReason
        /// </summary>
        public static readonly ConflictExceptionReason KEY_TRANSITION_IN_PROGRESS = new ConflictExceptionReason("KEY_TRANSITION_IN_PROGRESS");

        /// <summary>
        /// Constant RESOURCE_ALREADY_EXISTS for ConflictExceptionReason
        /// </summary>
        public static readonly ConflictExceptionReason RESOURCE_ALREADY_EXISTS = new ConflictExceptionReason("RESOURCE_ALREADY_EXISTS");

        /// <summary>
        /// Constant RESOURCE_STATE_CONFLICT for ConflictExceptionReason
        /// </summary>
        public static readonly ConflictExceptionReason RESOURCE_STATE_CONFLICT = new ConflictExceptionReason("RESOURCE_STATE_CONFLICT");

        /// <summary>
        /// Constant SESSION_STATE_CONFLICT for ConflictExceptionReason
        /// </summary>
        public static readonly ConflictExceptionReason SESSION_STATE_CONFLICT = new ConflictExceptionReason("SESSION_STATE_CONFLICT");

        /// <summary>
        /// Constructs a custom ConflictExceptionReason for a value not among the defined constants.
        /// </summary>
        public ConflictExceptionReason(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ConflictExceptionReason FindValue(string value)
        {
            return FindValue<ConflictExceptionReason>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ConflictExceptionReason(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type GrantType.
    /// </summary>
    public class GrantType : ConstantClass
    {
        /// <summary>
        /// Constant AUTHORIZATION_CODE for GrantType
        /// </summary>
        public static readonly GrantType AUTHORIZATION_CODE = new GrantType("AUTHORIZATION_CODE");

        /// <summary>
        /// Constant CLIENT_CREDENTIALS for GrantType
        /// </summary>
        public static readonly GrantType CLIENT_CREDENTIALS = new GrantType("CLIENT_CREDENTIALS");

        /// <summary>
        /// Constant JWT_AUTHORIZATION_GRANT for GrantType
        /// </summary>
        public static readonly GrantType JWT_AUTHORIZATION_GRANT = new GrantType("JWT_AUTHORIZATION_GRANT");

        /// <summary>
        /// Constant TOKEN_EXCHANGE for GrantType
        /// </summary>
        public static readonly GrantType TOKEN_EXCHANGE = new GrantType("TOKEN_EXCHANGE");

        /// <summary>
        /// Constructs a custom GrantType for a value not among the defined constants.
        /// </summary>
        public GrantType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static GrantType FindValue(string value)
        {
            return FindValue<GrantType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator GrantType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SessionStatus.
    /// </summary>
    public class SessionStatus : ConstantClass
    {
        /// <summary>
        /// Constant COMPLETED for SessionStatus
        /// </summary>
        public static readonly SessionStatus COMPLETED = new SessionStatus("COMPLETED");

        /// <summary>
        /// Constant FAILED for SessionStatus
        /// </summary>
        public static readonly SessionStatus FAILED = new SessionStatus("FAILED");

        /// <summary>
        /// Constant IN_PROGRESS for SessionStatus
        /// </summary>
        public static readonly SessionStatus IN_PROGRESS = new SessionStatus("IN_PROGRESS");

        /// <summary>
        /// Constructs a custom SessionStatus for a value not among the defined constants.
        /// </summary>
        public SessionStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SessionStatus FindValue(string value)
        {
            return FindValue<SessionStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SessionStatus(string value)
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
        /// Constant EXTERNAL_IDP_UNAVAILABLE for ValidationExceptionReason
        /// </summary>
        public static readonly ValidationExceptionReason EXTERNAL_IDP_UNAVAILABLE = new ValidationExceptionReason("EXTERNAL_IDP_UNAVAILABLE");

        /// <summary>
        /// Constant FIELD_COMBINATION_INVALID for ValidationExceptionReason
        /// </summary>
        public static readonly ValidationExceptionReason FIELD_COMBINATION_INVALID = new ValidationExceptionReason("FIELD_COMBINATION_INVALID");

        /// <summary>
        /// Constant GRANT_TYPE_NOT_ALLOWED for ValidationExceptionReason
        /// </summary>
        public static readonly ValidationExceptionReason GRANT_TYPE_NOT_ALLOWED = new ValidationExceptionReason("GRANT_TYPE_NOT_ALLOWED");

        /// <summary>
        /// Constant IDEMPOTENT_PARAMETER_MISMATCH for ValidationExceptionReason
        /// </summary>
        public static readonly ValidationExceptionReason IDEMPOTENT_PARAMETER_MISMATCH = new ValidationExceptionReason("IDEMPOTENT_PARAMETER_MISMATCH");

        /// <summary>
        /// Constant IMMUTABLE_FIELD_CHANGE for ValidationExceptionReason
        /// </summary>
        public static readonly ValidationExceptionReason IMMUTABLE_FIELD_CHANGE = new ValidationExceptionReason("IMMUTABLE_FIELD_CHANGE");

        /// <summary>
        /// Constant INVALID_DISCOVERY_METADATA for ValidationExceptionReason
        /// </summary>
        public static readonly ValidationExceptionReason INVALID_DISCOVERY_METADATA = new ValidationExceptionReason("INVALID_DISCOVERY_METADATA");

        /// <summary>
        /// Constant INVALID_FIELD_VALUE for ValidationExceptionReason
        /// </summary>
        public static readonly ValidationExceptionReason INVALID_FIELD_VALUE = new ValidationExceptionReason("INVALID_FIELD_VALUE");

        /// <summary>
        /// Constant INVALID_IDENTITY_CENTER_INSTANCE_REFERENCE for ValidationExceptionReason
        /// </summary>
        public static readonly ValidationExceptionReason INVALID_IDENTITY_CENTER_INSTANCE_REFERENCE = new ValidationExceptionReason("INVALID_IDENTITY_CENTER_INSTANCE_REFERENCE");

        /// <summary>
        /// Constant INVALID_IDP_RESPONSE for ValidationExceptionReason
        /// </summary>
        public static readonly ValidationExceptionReason INVALID_IDP_RESPONSE = new ValidationExceptionReason("INVALID_IDP_RESPONSE");

        /// <summary>
        /// Constant INVALID_SECRET_REFERENCE for ValidationExceptionReason
        /// </summary>
        public static readonly ValidationExceptionReason INVALID_SECRET_REFERENCE = new ValidationExceptionReason("INVALID_SECRET_REFERENCE");

        /// <summary>
        /// Constant KMS_KEY_DISABLED for ValidationExceptionReason
        /// </summary>
        public static readonly ValidationExceptionReason KMS_KEY_DISABLED = new ValidationExceptionReason("KMS_KEY_DISABLED");

        /// <summary>
        /// Constant KMS_KEY_INVALID_STATE for ValidationExceptionReason
        /// </summary>
        public static readonly ValidationExceptionReason KMS_KEY_INVALID_STATE = new ValidationExceptionReason("KMS_KEY_INVALID_STATE");

        /// <summary>
        /// Constant KMS_KEY_INVALID_USAGE for ValidationExceptionReason
        /// </summary>
        public static readonly ValidationExceptionReason KMS_KEY_INVALID_USAGE = new ValidationExceptionReason("KMS_KEY_INVALID_USAGE");

        /// <summary>
        /// Constant KMS_KEY_NOT_FOUND for ValidationExceptionReason
        /// </summary>
        public static readonly ValidationExceptionReason KMS_KEY_NOT_FOUND = new ValidationExceptionReason("KMS_KEY_NOT_FOUND");

        /// <summary>
        /// Constant MISSING_REQUIRED_FIELD for ValidationExceptionReason
        /// </summary>
        public static readonly ValidationExceptionReason MISSING_REQUIRED_FIELD = new ValidationExceptionReason("MISSING_REQUIRED_FIELD");

        /// <summary>
        /// Constant SESSION_BINDING_URL_NOT_ALLOWED for ValidationExceptionReason
        /// </summary>
        public static readonly ValidationExceptionReason SESSION_BINDING_URL_NOT_ALLOWED = new ValidationExceptionReason("SESSION_BINDING_URL_NOT_ALLOWED");

        /// <summary>
        /// Constant UNSUPPORTED_CONFIGURATION for ValidationExceptionReason
        /// </summary>
        public static readonly ValidationExceptionReason UNSUPPORTED_CONFIGURATION = new ValidationExceptionReason("UNSUPPORTED_CONFIGURATION");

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
}
