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

namespace Amazon.AppConfigCloudExtension
{
    /// <summary>
    /// Constants used for properties of type AccessDeniedReason.
    /// </summary>
    public class AccessDeniedReason : ConstantClass
    {
        /// <summary>
        /// Constant ACCESS_DENIED_BY_REMOTE for AccessDeniedReason
        /// </summary>
        public static readonly AccessDeniedReason ACCESS_DENIED_BY_REMOTE = new AccessDeniedReason("ACCESS_DENIED_BY_REMOTE");

        /// <summary>
        /// Constant IAM_CREDENTIAL_USED for AccessDeniedReason
        /// </summary>
        public static readonly AccessDeniedReason IAM_CREDENTIAL_USED = new AccessDeniedReason("IAM_CREDENTIAL_USED");

        /// <summary>
        /// Constant MISSING_AUTHENTICATION for AccessDeniedReason
        /// </summary>
        public static readonly AccessDeniedReason MISSING_AUTHENTICATION = new AccessDeniedReason("MISSING_AUTHENTICATION");

        /// <summary>
        /// Constant SIGNATURE_EXPIRED for AccessDeniedReason
        /// </summary>
        public static readonly AccessDeniedReason SIGNATURE_EXPIRED = new AccessDeniedReason("SIGNATURE_EXPIRED");

        /// <summary>
        /// Constant SIGNATURE_MISMATCH for AccessDeniedReason
        /// </summary>
        public static readonly AccessDeniedReason SIGNATURE_MISMATCH = new AccessDeniedReason("SIGNATURE_MISMATCH");

        /// <summary>
        /// Constant UNKNOWN_ACCESS_KEY for AccessDeniedReason
        /// </summary>
        public static readonly AccessDeniedReason UNKNOWN_ACCESS_KEY = new AccessDeniedReason("UNKNOWN_ACCESS_KEY");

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
    /// Constants used for properties of type BadGatewayReason.
    /// </summary>
    public class BadGatewayReason : ConstantClass
    {
        /// <summary>
        /// Constant EXTENSION_CRASHED for BadGatewayReason
        /// </summary>
        public static readonly BadGatewayReason EXTENSION_CRASHED = new BadGatewayReason("EXTENSION_CRASHED");

        /// <summary>
        /// Constant EXTENSION_INITIALIZE_FAILED for BadGatewayReason
        /// </summary>
        public static readonly BadGatewayReason EXTENSION_INITIALIZE_FAILED = new BadGatewayReason("EXTENSION_INITIALIZE_FAILED");

        /// <summary>
        /// Constant EXTENSION_INVALID_RESPONSE for BadGatewayReason
        /// </summary>
        public static readonly BadGatewayReason EXTENSION_INVALID_RESPONSE = new BadGatewayReason("EXTENSION_INVALID_RESPONSE");

        /// <summary>
        /// Constant EXTENSION_LOAD_FAILED for BadGatewayReason
        /// </summary>
        public static readonly BadGatewayReason EXTENSION_LOAD_FAILED = new BadGatewayReason("EXTENSION_LOAD_FAILED");

        /// <summary>
        /// Constant EXTENSION_UNREADABLE for BadGatewayReason
        /// </summary>
        public static readonly BadGatewayReason EXTENSION_UNREADABLE = new BadGatewayReason("EXTENSION_UNREADABLE");

        /// <summary>
        /// Constant PROFILE_ACCESS_DENIED for BadGatewayReason
        /// </summary>
        public static readonly BadGatewayReason PROFILE_ACCESS_DENIED = new BadGatewayReason("PROFILE_ACCESS_DENIED");

        /// <summary>
        /// Constant PROFILE_NOT_FOUND for BadGatewayReason
        /// </summary>
        public static readonly BadGatewayReason PROFILE_NOT_FOUND = new BadGatewayReason("PROFILE_NOT_FOUND");

        /// <summary>
        /// Constant PROFILE_RETRIEVAL_FAILED for BadGatewayReason
        /// </summary>
        public static readonly BadGatewayReason PROFILE_RETRIEVAL_FAILED = new BadGatewayReason("PROFILE_RETRIEVAL_FAILED");

        /// <summary>
        /// Constant PROFILE_RETRIEVAL_THROTTLED for BadGatewayReason
        /// </summary>
        public static readonly BadGatewayReason PROFILE_RETRIEVAL_THROTTLED = new BadGatewayReason("PROFILE_RETRIEVAL_THROTTLED");

        /// <summary>
        /// Constant PROFILE_UNREADABLE for BadGatewayReason
        /// </summary>
        public static readonly BadGatewayReason PROFILE_UNREADABLE = new BadGatewayReason("PROFILE_UNREADABLE");

        /// <summary>
        /// Constant REMOTE_UNREACHABLE for BadGatewayReason
        /// </summary>
        public static readonly BadGatewayReason REMOTE_UNREACHABLE = new BadGatewayReason("REMOTE_UNREACHABLE");

        /// <summary>
        /// Constructs a custom BadGatewayReason for a value not among the defined constants.
        /// </summary>
        public BadGatewayReason(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static BadGatewayReason FindValue(string value)
        {
            return FindValue<BadGatewayReason>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator BadGatewayReason(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ServiceUnavailableReason.
    /// </summary>
    public class ServiceUnavailableReason : ConstantClass
    {
        /// <summary>
        /// Constant EXTENSION_EXITED for ServiceUnavailableReason
        /// </summary>
        public static readonly ServiceUnavailableReason EXTENSION_EXITED = new ServiceUnavailableReason("EXTENSION_EXITED");

        /// <summary>
        /// Constant EXTENSION_LOADING for ServiceUnavailableReason
        /// </summary>
        public static readonly ServiceUnavailableReason EXTENSION_LOADING = new ServiceUnavailableReason("EXTENSION_LOADING");

        /// <summary>
        /// Constant EXTENSION_RELOADED for ServiceUnavailableReason
        /// </summary>
        public static readonly ServiceUnavailableReason EXTENSION_RELOADED = new ServiceUnavailableReason("EXTENSION_RELOADED");

        /// <summary>
        /// Constant EXTENSION_REMOVED for ServiceUnavailableReason
        /// </summary>
        public static readonly ServiceUnavailableReason EXTENSION_REMOVED = new ServiceUnavailableReason("EXTENSION_REMOVED");

        /// <summary>
        /// Constant PROFILE_LOADING for ServiceUnavailableReason
        /// </summary>
        public static readonly ServiceUnavailableReason PROFILE_LOADING = new ServiceUnavailableReason("PROFILE_LOADING");

        /// <summary>
        /// Constant RUNTIME_SHUTTING_DOWN for ServiceUnavailableReason
        /// </summary>
        public static readonly ServiceUnavailableReason RUNTIME_SHUTTING_DOWN = new ServiceUnavailableReason("RUNTIME_SHUTTING_DOWN");

        /// <summary>
        /// Constant SECRET_KEY_UNAVAILABLE for ServiceUnavailableReason
        /// </summary>
        public static readonly ServiceUnavailableReason SECRET_KEY_UNAVAILABLE = new ServiceUnavailableReason("SECRET_KEY_UNAVAILABLE");

        /// <summary>
        /// Constructs a custom ServiceUnavailableReason for a value not among the defined constants.
        /// </summary>
        public ServiceUnavailableReason(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ServiceUnavailableReason FindValue(string value)
        {
            return FindValue<ServiceUnavailableReason>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ServiceUnavailableReason(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ThrottlingReason.
    /// </summary>
    public class ThrottlingReason : ConstantClass
    {
        /// <summary>
        /// Constant THROTTLED_BY_REMOTE for ThrottlingReason
        /// </summary>
        public static readonly ThrottlingReason THROTTLED_BY_REMOTE = new ThrottlingReason("THROTTLED_BY_REMOTE");

        /// <summary>
        /// Constant THROTTLED_BY_RUNTIME for ThrottlingReason
        /// </summary>
        public static readonly ThrottlingReason THROTTLED_BY_RUNTIME = new ThrottlingReason("THROTTLED_BY_RUNTIME");

        /// <summary>
        /// Constructs a custom ThrottlingReason for a value not among the defined constants.
        /// </summary>
        public ThrottlingReason(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ThrottlingReason FindValue(string value)
        {
            return FindValue<ThrottlingReason>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ThrottlingReason(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type UpgradeRequiredReason.
    /// </summary>
    public class UpgradeRequiredReason : ConstantClass
    {
        /// <summary>
        /// Constant AUTHENTICATION_REQUIRES_RUNTIME_UPGRADE for UpgradeRequiredReason
        /// </summary>
        public static readonly UpgradeRequiredReason AUTHENTICATION_REQUIRES_RUNTIME_UPGRADE = new UpgradeRequiredReason("AUTHENTICATION_REQUIRES_RUNTIME_UPGRADE");

        /// <summary>
        /// Constant EXTENSION_REQUIRES_RUNTIME_UPGRADE for UpgradeRequiredReason
        /// </summary>
        public static readonly UpgradeRequiredReason EXTENSION_REQUIRES_RUNTIME_UPGRADE = new UpgradeRequiredReason("EXTENSION_REQUIRES_RUNTIME_UPGRADE");

        /// <summary>
        /// Constructs a custom UpgradeRequiredReason for a value not among the defined constants.
        /// </summary>
        public UpgradeRequiredReason(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static UpgradeRequiredReason FindValue(string value)
        {
            return FindValue<UpgradeRequiredReason>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator UpgradeRequiredReason(string value)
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
        /// Constant CANNOT_PARSE for ValidationExceptionReason
        /// </summary>
        public static readonly ValidationExceptionReason CANNOT_PARSE = new ValidationExceptionReason("CANNOT_PARSE");

        /// <summary>
        /// Constant FIELD_VALIDATION_FAILED for ValidationExceptionReason
        /// </summary>
        public static readonly ValidationExceptionReason FIELD_VALIDATION_FAILED = new ValidationExceptionReason("FIELD_VALIDATION_FAILED");

        /// <summary>
        /// Constant UNKNOWN_OPERATION for ValidationExceptionReason
        /// </summary>
        public static readonly ValidationExceptionReason UNKNOWN_OPERATION = new ValidationExceptionReason("UNKNOWN_OPERATION");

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
