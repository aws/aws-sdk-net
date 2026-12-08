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

using System;
using System.Globalization;
using System.Numerics;
using Amazon.Runtime.Internal;

namespace Amazon.Runtime.Internal.Util
{
    /// <summary>
    /// Enforces the conversion digit limit that the Full Numeric Type Support specification requires for
    /// <c>bigInteger</c> and <c>bigDecimal</c> values.
    /// <para />
    /// Converting between decimal text and a binary integer costs more than linear time per digit, so a few
    /// bytes on the wire can describe a number that is expensive to materialize. For example the six-byte JSON
    /// number <c>1E5000</c> is a 5,001 digit integer. The limit is checked before any conversion or allocation,
    /// so an oversized value is rejected rather than expanded.
    /// </summary>
    internal static class NumericConversionLimits
    {
        /// <summary>
        /// The default conversion digit limit, and the minimum number of digits the specification requires every
        /// SDK to support. Matches CPython's integer string conversion limit.
        /// </summary>
        internal const int DefaultMaxNumericConversionDigits = 4300;

        /// <summary>
        /// The conversion digit limit that applies while marshalling <paramref name="request"/>: the client's
        /// configured value when the request went through the pipeline, otherwise the default.
        /// </summary>
        internal static int For(IRequest request)
        {
            return request?.OriginalRequest?.MaxNumericConversionDigits ?? DefaultMaxNumericConversionDigits;
        }

        // 10^limit is the smallest magnitude with more than "limit" digits, so a magnitude below it fits.
        // Building it costs a fraction of a millisecond, so the most recent one is cached: callers pass the
        // same per-client limit for every value in a response.
        private static readonly object _boundLock = new object();
        private static int _boundDigits = -1;
        private static BigInteger _bound;

        private static BigInteger GetExclusiveBound(int maxDigits)
        {
            lock (_boundLock)
            {
                if (_boundDigits != maxDigits)
                {
                    _bound = BigInteger.Pow(10, maxDigits);
                    _boundDigits = maxDigits;
                }

                return _bound;
            }
        }

        /// <summary>
        /// Throws when <paramref name="value"/> has more than <paramref name="maxDigits"/> decimal digits.
        /// Compares the magnitude against 10^maxDigits rather than formatting it, so the check itself does not
        /// pay the conversion cost it is guarding against.
        /// </summary>
        internal static void EnsureMagnitudeWithinLimit(BigInteger value, int maxDigits)
        {
            if (BigInteger.Abs(value) >= GetExclusiveBound(maxDigits))
            {
                throw BuildLimitException(maxDigits);
            }
        }

        /// <summary>
        /// Throws when a value with <paramref name="digitCount"/> decimal digits exceeds
        /// <paramref name="maxDigits"/>. Used on the response path, where the digits are counted in the token
        /// text before anything is parsed.
        /// </summary>
        internal static void EnsureDigitCountWithinLimit(long digitCount, int maxDigits)
        {
            if (digitCount > maxDigits)
            {
                throw BuildLimitException(maxDigits);
            }
        }

        private static OverflowException BuildLimitException(int maxDigits)
        {
            return new OverflowException(
                "The numeric value requires more than " + maxDigits.ToString(CultureInfo.InvariantCulture) +
                " decimal digits to convert, which exceeds the configured limit. Raise " +
                nameof(IClientConfig.MaxNumericConversionDigits) + " on the client configuration to read or send larger values.");
        }

        /// <summary>
        /// Scans decimal text without converting it, reporting the coefficient's significant digit count and the
        /// scale, where the value is <c>coefficient * 10^-scale</c>. Returns false for text this scanner does not
        /// recognize, in which case the caller lets the underlying parse report the format error.
        /// </summary>
        /// <remarks>
        /// The coefficient digit count starts at the first nonzero digit and keeps all trailing zeros, as the
        /// specification defines it. A zero coefficient counts as one digit.
        /// </remarks>
        internal static bool TryScanDecimalText(string text, out int coefficientDigits, out long scale, out bool isZero)
        {
            coefficientDigits = 0;
            scale = 0;
            isZero = true;

            if (string.IsNullOrEmpty(text))
            {
                return false;
            }

            int index = 0;
            int end = text.Length;

            // The parse methods this guards accept surrounding white space, so skip it the same way.
            while (index < end && char.IsWhiteSpace(text[index])) index++;
            while (end > index && char.IsWhiteSpace(text[end - 1])) end--;

            if (index < end && (text[index] == '+' || text[index] == '-')) index++;

            int firstSignificant = -1;
            int lastDigit = -1;
            int fractionDigits = 0;
            bool sawDigit = false;
            bool sawPoint = false;

            for (; index < end; index++)
            {
                char c = text[index];

                if (c >= '0' && c <= '9')
                {
                    sawDigit = true;
                    lastDigit = index;

                    if (firstSignificant < 0 && c != '0')
                    {
                        firstSignificant = index;
                    }

                    if (sawPoint)
                    {
                        fractionDigits++;
                    }

                    continue;
                }

                if (c == '.' && !sawPoint)
                {
                    sawPoint = true;
                    continue;
                }

                if (c == 'e' || c == 'E')
                {
                    break;
                }

                // Group separators and anything else this scanner does not model.
                return false;
            }

            if (!sawDigit)
            {
                return false;
            }

            long textExponent = 0;
            if (index < end && (text[index] == 'e' || text[index] == 'E'))
            {
                index++;
                bool negativeExponent = false;
                if (index < end && (text[index] == '+' || text[index] == '-'))
                {
                    negativeExponent = text[index] == '-';
                    index++;
                }

                if (index >= end)
                {
                    return false;
                }

                long magnitude = 0;
                for (; index < end; index++)
                {
                    char c = text[index];
                    if (c < '0' || c > '9')
                    {
                        return false;
                    }

                    // An exponent larger than this cannot describe a value any SDK accepts, and clamping keeps
                    // the arithmetic below from overflowing.
                    if (magnitude <= MaxScanExponent)
                    {
                        magnitude = (magnitude * 10) + (c - '0');
                    }
                }

                if (magnitude > MaxScanExponent)
                {
                    magnitude = MaxScanExponent;
                }

                textExponent = negativeExponent ? -magnitude : magnitude;
            }

            isZero = firstSignificant < 0;
            coefficientDigits = isZero ? 1 : (lastDigit - firstSignificant + 1) - (CountPointsBetween(text, firstSignificant, lastDigit) ? 1 : 0);
            scale = (long)fractionDigits - textExponent;
            return true;
        }

        // The coefficient's digits may straddle the decimal point, which is not a digit.
        private static bool CountPointsBetween(string text, int firstIndex, int lastIndex)
        {
            for (int i = firstIndex; i <= lastIndex; i++)
            {
                if (text[i] == '.')
                {
                    return true;
                }
            }

            return false;
        }

        // Keeps the digit arithmetic inside long, while staying far above any limit an SDK would configure.
        private const long MaxScanExponent = 1L << 40;
    }
}
