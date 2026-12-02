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
using System.Collections.Generic;

namespace Amazon.Runtime.Serde.Internal
{
    /// <summary>
    /// The <c>aws.protocols#httpChecksum</c> trait. The members are members of the operation input, so the protocol
    /// recognizes them by reference as the input is written.
    /// </summary>
    public sealed class HttpChecksumTrait
    {
        /// <summary>The input member that names the checksum algorithm, or null.</summary>
        public MemberSchema RequestAlgorithmMember { get; init; }

        /// <summary>The request must carry a checksum even when no algorithm is chosen.</summary>
        public bool RequestChecksumRequired { get; init; }

        /// <summary>The input member that turns on response checksum validation, or null.</summary>
        public MemberSchema RequestValidationModeMember { get; init; }

        /// <summary>The algorithms a response checksum may use, as the SDK supports them. The generator leaves out the others.</summary>
        public IReadOnlyList<CoreChecksumAlgorithm> ResponseAlgorithms { get; init; } = Array.Empty<CoreChecksumAlgorithm>();
    }
}
