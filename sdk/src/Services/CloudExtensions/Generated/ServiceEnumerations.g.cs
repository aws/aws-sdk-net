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

namespace Amazon.CloudExtensions
{
    /// <summary>
    /// Constants used for properties of type AccessModeType.
    /// </summary>
    public class AccessModeType : ConstantClass
    {
        /// <summary>
        /// Constant READ_ONLY for AccessModeType
        /// </summary>
        public static readonly AccessModeType READ_ONLY = new AccessModeType("READ_ONLY");

        /// <summary>
        /// Constant READ_WRITE for AccessModeType
        /// </summary>
        public static readonly AccessModeType READ_WRITE = new AccessModeType("READ_WRITE");

        /// <summary>
        /// Constructs a custom AccessModeType for a value not among the defined constants.
        /// </summary>
        public AccessModeType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AccessModeType FindValue(string value)
        {
            return FindValue<AccessModeType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AccessModeType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type CreateModeType.
    /// </summary>
    public class CreateModeType : ConstantClass
    {
        /// <summary>
        /// Constant PRIVATE for CreateModeType
        /// </summary>
        public static readonly CreateModeType PRIVATE = new CreateModeType("PRIVATE");

        /// <summary>
        /// Constant PUBLIC for CreateModeType
        /// </summary>
        public static readonly CreateModeType PUBLIC = new CreateModeType("PUBLIC");

        /// <summary>
        /// Constructs a custom CreateModeType for a value not among the defined constants.
        /// </summary>
        public CreateModeType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static CreateModeType FindValue(string value)
        {
            return FindValue<CreateModeType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator CreateModeType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type FormatType.
    /// </summary>
    public class FormatType : ConstantClass
    {
        /// <summary>
        /// Constant Arn for FormatType
        /// </summary>
        public static readonly FormatType Arn = new FormatType("arn");

        /// <summary>
        /// Constant Filepath for FormatType
        /// </summary>
        public static readonly FormatType Filepath = new FormatType("filepath");

        /// <summary>
        /// Constructs a custom FormatType for a value not among the defined constants.
        /// </summary>
        public FormatType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static FormatType FindValue(string value)
        {
            return FindValue<FormatType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator FormatType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type UpdateStrategy.
    /// </summary>
    public class UpdateStrategy : ConstantClass
    {
        /// <summary>
        /// Constant AUTOMATIC for UpdateStrategy
        /// </summary>
        public static readonly UpdateStrategy AUTOMATIC = new UpdateStrategy("AUTOMATIC");

        /// <summary>
        /// Constant MANUAL for UpdateStrategy
        /// </summary>
        public static readonly UpdateStrategy MANUAL = new UpdateStrategy("MANUAL");

        /// <summary>
        /// Constructs a custom UpdateStrategy for a value not among the defined constants.
        /// </summary>
        public UpdateStrategy(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static UpdateStrategy FindValue(string value)
        {
            return FindValue<UpdateStrategy>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator UpdateStrategy(string value)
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
