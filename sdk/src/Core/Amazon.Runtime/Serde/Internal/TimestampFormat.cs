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

namespace Amazon.Runtime.Serde.Internal
{
    /// <summary>
    /// The Smithy <c>timestampFormat</c> values, plus two SDK-only values: epoch milliseconds (CloudWatch Logs)
    /// and ISO 8601 without milliseconds (EC2 spot fleet).
    /// </summary>
    public enum TimestampFormat
    {
        EpochSeconds,
        DateTime,
        HttpDate,
        // TODO: a legacy generator customization, not a Smithy trait. Remove it with the legacy marshallers; the member is public, so mark it [Obsolete] for a release first.
        EpochMilliseconds,

        // TODO: a legacy generator customization, not a Smithy trait. Remove it with the legacy marshallers; the member is public, so mark it [Obsolete] for a release first.
        /// <summary>
        /// ISO 8601 without milliseconds, whatever the value holds. An SDK-only value: no Smithy format says it. EC2's
        /// spot fleet times are sent this way (a <c>dataTypeSwap</c>).
        /// </summary>
        DateTimeNoMilliseconds,
    }
}
