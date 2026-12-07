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

namespace Amazon.CredentialBrokerControl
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
    /// Constants used for properties of type ActorTokenContent.
    /// </summary>
    public class ActorTokenContent : ConstantClass
    {
        /// <summary>
        /// Constant M2M for ActorTokenContent
        /// </summary>
        public static readonly ActorTokenContent M2M = new ActorTokenContent("M2M");

        /// <summary>
        /// Constant NONE for ActorTokenContent
        /// </summary>
        public static readonly ActorTokenContent NONE = new ActorTokenContent("NONE");

        /// <summary>
        /// Constructs a custom ActorTokenContent for a value not among the defined constants.
        /// </summary>
        public ActorTokenContent(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ActorTokenContent FindValue(string value)
        {
            return FindValue<ActorTokenContent>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ActorTokenContent(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ClientAuthenticationMethod.
    /// </summary>
    public class ClientAuthenticationMethod : ConstantClass
    {
        /// <summary>
        /// Constant CLIENT_SECRET_BASIC for ClientAuthenticationMethod
        /// </summary>
        public static readonly ClientAuthenticationMethod CLIENT_SECRET_BASIC = new ClientAuthenticationMethod("CLIENT_SECRET_BASIC");

        /// <summary>
        /// Constant CLIENT_SECRET_POST for ClientAuthenticationMethod
        /// </summary>
        public static readonly ClientAuthenticationMethod CLIENT_SECRET_POST = new ClientAuthenticationMethod("CLIENT_SECRET_POST");

        /// <summary>
        /// Constant NONE for ClientAuthenticationMethod
        /// </summary>
        public static readonly ClientAuthenticationMethod NONE = new ClientAuthenticationMethod("NONE");

        /// <summary>
        /// Constructs a custom ClientAuthenticationMethod for a value not among the defined constants.
        /// </summary>
        public ClientAuthenticationMethod(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ClientAuthenticationMethod FindValue(string value)
        {
            return FindValue<ClientAuthenticationMethod>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ClientAuthenticationMethod(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ClientSecretSource.
    /// </summary>
    public class ClientSecretSource : ConstantClass
    {
        /// <summary>
        /// Constant EXTERNAL for ClientSecretSource
        /// </summary>
        public static readonly ClientSecretSource EXTERNAL = new ClientSecretSource("EXTERNAL");

        /// <summary>
        /// Constant MANAGED for ClientSecretSource
        /// </summary>
        public static readonly ClientSecretSource MANAGED = new ClientSecretSource("MANAGED");

        /// <summary>
        /// Constructs a custom ClientSecretSource for a value not among the defined constants.
        /// </summary>
        public ClientSecretSource(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ClientSecretSource FindValue(string value)
        {
            return FindValue<ClientSecretSource>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ClientSecretSource(string value)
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
    /// Constants used for properties of type EncryptionSource.
    /// </summary>
    public class EncryptionSource : ConstantClass
    {
        /// <summary>
        /// Constant INHERITED for EncryptionSource
        /// </summary>
        public static readonly EncryptionSource INHERITED = new EncryptionSource("INHERITED");

        /// <summary>
        /// Constant PROVIDER_OVERRIDE for EncryptionSource
        /// </summary>
        public static readonly EncryptionSource PROVIDER_OVERRIDE = new EncryptionSource("PROVIDER_OVERRIDE");

        /// <summary>
        /// Constructs a custom EncryptionSource for a value not among the defined constants.
        /// </summary>
        public EncryptionSource(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static EncryptionSource FindValue(string value)
        {
            return FindValue<EncryptionSource>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator EncryptionSource(string value)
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
    /// Constants used for properties of type ProviderStatus.
    /// </summary>
    public class ProviderStatus : ConstantClass
    {
        /// <summary>
        /// Constant CREATING for ProviderStatus
        /// </summary>
        public static readonly ProviderStatus CREATING = new ProviderStatus("CREATING");

        /// <summary>
        /// Constant DELETING for ProviderStatus
        /// </summary>
        public static readonly ProviderStatus DELETING = new ProviderStatus("DELETING");

        /// <summary>
        /// Constant FAILED for ProviderStatus
        /// </summary>
        public static readonly ProviderStatus FAILED = new ProviderStatus("FAILED");

        /// <summary>
        /// Constant READY for ProviderStatus
        /// </summary>
        public static readonly ProviderStatus READY = new ProviderStatus("READY");

        /// <summary>
        /// Constant UPDATING for ProviderStatus
        /// </summary>
        public static readonly ProviderStatus UPDATING = new ProviderStatus("UPDATING");

        /// <summary>
        /// Constructs a custom ProviderStatus for a value not among the defined constants.
        /// </summary>
        public ProviderStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ProviderStatus FindValue(string value)
        {
            return FindValue<ProviderStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ProviderStatus(string value)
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
        /// Constant API_KEY for ProviderType
        /// </summary>
        public static readonly ProviderType API_KEY = new ProviderType("API_KEY");

        /// <summary>
        /// Constant OAUTH for ProviderType
        /// </summary>
        public static readonly ProviderType OAUTH = new ProviderType("OAUTH");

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
    /// Constants used for properties of type SecretSource.
    /// </summary>
    public class SecretSource : ConstantClass
    {
        /// <summary>
        /// Constant EXTERNAL for SecretSource
        /// </summary>
        public static readonly SecretSource EXTERNAL = new SecretSource("EXTERNAL");

        /// <summary>
        /// Constant MANAGED for SecretSource
        /// </summary>
        public static readonly SecretSource MANAGED = new SecretSource("MANAGED");

        /// <summary>
        /// Constructs a custom SecretSource for a value not among the defined constants.
        /// </summary>
        public SecretSource(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SecretSource FindValue(string value)
        {
            return FindValue<SecretSource>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SecretSource(string value)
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
        /// Constant CREATING for Status
        /// </summary>
        public static readonly Status CREATING = new Status("CREATING");

        /// <summary>
        /// Constant DELETING for Status
        /// </summary>
        public static readonly Status DELETING = new Status("DELETING");

        /// <summary>
        /// Constant FAILED for Status
        /// </summary>
        public static readonly Status FAILED = new Status("FAILED");

        /// <summary>
        /// Constant READY for Status
        /// </summary>
        public static readonly Status READY = new Status("READY");

        /// <summary>
        /// Constant UPDATING for Status
        /// </summary>
        public static readonly Status UPDATING = new Status("UPDATING");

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
