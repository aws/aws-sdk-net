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

namespace Amazon.Startups
{
    /// <summary>
    /// Constants used for properties of type CurrencyUnit.
    /// </summary>
    public class CurrencyUnit : ConstantClass
    {
        /// <summary>
        /// Constant USD for CurrencyUnit
        /// </summary>
        public static readonly CurrencyUnit USD = new CurrencyUnit("USD");

        /// <summary>
        /// Constructs a custom CurrencyUnit for a value not among the defined constants.
        /// </summary>
        public CurrencyUnit(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static CurrencyUnit FindValue(string value)
        {
            return FindValue<CurrencyUnit>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator CurrencyUnit(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SpendSummaryErrorCode.
    /// </summary>
    public class SpendSummaryErrorCode : ConstantClass
    {
        /// <summary>
        /// Constant ACCESS_DENIED for SpendSummaryErrorCode
        /// </summary>
        public static readonly SpendSummaryErrorCode ACCESS_DENIED = new SpendSummaryErrorCode("ACCESS_DENIED");

        /// <summary>
        /// Constant DATA_UNAVAILABLE for SpendSummaryErrorCode
        /// </summary>
        public static readonly SpendSummaryErrorCode DATA_UNAVAILABLE = new SpendSummaryErrorCode("DATA_UNAVAILABLE");

        /// <summary>
        /// Constant INTERNAL_ERROR for SpendSummaryErrorCode
        /// </summary>
        public static readonly SpendSummaryErrorCode INTERNAL_ERROR = new SpendSummaryErrorCode("INTERNAL_ERROR");

        /// <summary>
        /// Constant THROTTLED for SpendSummaryErrorCode
        /// </summary>
        public static readonly SpendSummaryErrorCode THROTTLED = new SpendSummaryErrorCode("THROTTLED");

        /// <summary>
        /// Constructs a custom SpendSummaryErrorCode for a value not among the defined constants.
        /// </summary>
        public SpendSummaryErrorCode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SpendSummaryErrorCode FindValue(string value)
        {
            return FindValue<SpendSummaryErrorCode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SpendSummaryErrorCode(string value)
        {
            return FindValue(value);
        }
    }
}
