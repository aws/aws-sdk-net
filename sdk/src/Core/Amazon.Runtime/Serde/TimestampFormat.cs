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

using System.ComponentModel;

namespace Amazon.Runtime.Serde
{
    /// <summary>
    /// How a timestamp is written: the Smithy <c>timestampFormat</c> values, plus two values the SDK uses for its own
    /// customizations: epoch milliseconds (CloudWatch Logs) and ISO 8601 without milliseconds (EC2 spot fleet).
    /// </summary>
    public enum TimestampFormat
    {
        EpochSeconds,
        DateTime,
        HttpDate,

        // TODO: the two values below carry dataTypeSwap customizations, not Smithy formats. Remove them with the generated
        // marshallers, after marking them [Obsolete] for a release.
        [EditorBrowsable(EditorBrowsableState.Never)]
        EpochMilliseconds,

        [EditorBrowsable(EditorBrowsableState.Never)]
        DateTimeNoMilliseconds,
    }
}
