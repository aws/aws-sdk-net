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

namespace Amazon.Runtime.Serde.Codecs.Json
{
    /// <summary>Settings of a <see cref="JsonCodec"/>. The defaults are those of awsJson1_0 and awsJson1_1.</summary>
    public sealed class JsonCodecOptions
    {
        /// <summary>The format of a timestamp member without a <c>timestampFormat</c> trait. Epoch seconds by default.</summary>
        public TimestampFormat DefaultTimestampFormat { get; init; } = TimestampFormat.EpochSeconds;

        /// <summary>
        /// Name a member by its <c>jsonName</c> trait, when it has one, instead of its member name: what restJson1 does and
        /// awsJson doesn't. Writing and reading use the same name.
        /// </summary>
        public bool UseJsonName { get; init; }
    }
}
