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

namespace Amazon.PartnerCentralAnalytics
{
    /// <summary>
    /// Constants used for properties of type DeliveryMethod.
    /// </summary>
    public class DeliveryMethod : ConstantClass
    {
        /// <summary>
        /// Constant S3 for DeliveryMethod
        /// </summary>
        public static readonly DeliveryMethod S3 = new DeliveryMethod("S3");

        /// <summary>
        /// Constructs a custom DeliveryMethod for a value not among the defined constants.
        /// </summary>
        public DeliveryMethod(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DeliveryMethod FindValue(string value)
        {
            return FindValue<DeliveryMethod>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DeliveryMethod(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DeliveryState.
    /// </summary>
    public class DeliveryState : ConstantClass
    {
        /// <summary>
        /// Constant ACTION_NEEDED for DeliveryState
        /// </summary>
        public static readonly DeliveryState ACTION_NEEDED = new DeliveryState("ACTION_NEEDED");

        /// <summary>
        /// Constant ACTIVE for DeliveryState
        /// </summary>
        public static readonly DeliveryState ACTIVE = new DeliveryState("ACTIVE");

        /// <summary>
        /// Constant CANCELLED for DeliveryState
        /// </summary>
        public static readonly DeliveryState CANCELLED = new DeliveryState("CANCELLED");

        /// <summary>
        /// Constant DELAYED for DeliveryState
        /// </summary>
        public static readonly DeliveryState DELAYED = new DeliveryState("DELAYED");

        /// <summary>
        /// Constant INITIAL_DELIVERY for DeliveryState
        /// </summary>
        public static readonly DeliveryState INITIAL_DELIVERY = new DeliveryState("INITIAL_DELIVERY");

        /// <summary>
        /// Constructs a custom DeliveryState for a value not among the defined constants.
        /// </summary>
        public DeliveryState(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DeliveryState FindValue(string value)
        {
            return FindValue<DeliveryState>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DeliveryState(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DeliveryStatus.
    /// </summary>
    public class DeliveryStatus : ConstantClass
    {
        /// <summary>
        /// Constant Create_Failed for DeliveryStatus
        /// </summary>
        public static readonly DeliveryStatus Create_Failed = new DeliveryStatus("Create_Failed");

        /// <summary>
        /// Constant Created for DeliveryStatus
        /// </summary>
        public static readonly DeliveryStatus Created = new DeliveryStatus("Created");

        /// <summary>
        /// Constant Delete_Failed for DeliveryStatus
        /// </summary>
        public static readonly DeliveryStatus Delete_Failed = new DeliveryStatus("Delete_Failed");

        /// <summary>
        /// Constant Deleted for DeliveryStatus
        /// </summary>
        public static readonly DeliveryStatus Deleted = new DeliveryStatus("Deleted");

        /// <summary>
        /// Constant Initiated for DeliveryStatus
        /// </summary>
        public static readonly DeliveryStatus Initiated = new DeliveryStatus("Initiated");

        /// <summary>
        /// Constant Pending for DeliveryStatus
        /// </summary>
        public static readonly DeliveryStatus Pending = new DeliveryStatus("Pending");

        /// <summary>
        /// Constructs a custom DeliveryStatus for a value not among the defined constants.
        /// </summary>
        public DeliveryStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DeliveryStatus FindValue(string value)
        {
            return FindValue<DeliveryStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DeliveryStatus(string value)
        {
            return FindValue(value);
        }
    }
}
