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
    /// <summary>The streaming and event stream traits of a member. Most members have none.</summary>
    public sealed class StreamingTraits
    {
        internal static readonly StreamingTraits None = new StreamingTraits();

        /// <summary>The <c>streaming</c> trait of the target: a streaming blob payload, or an event stream union.</summary>
        public bool IsStreaming { get; init; }

        /// <summary>The <c>requiresLength</c> trait of the target: the streaming payload must have a known length.</summary>
        public bool RequiresLength { get; init; }

        /// <summary>The <c>eventHeader</c> trait: the member is an event message header.</summary>
        public bool EventHeader { get; init; }

        /// <summary>The <c>eventPayload</c> trait: the member is the whole event message payload.</summary>
        public bool EventPayload { get; init; }
    }
}
