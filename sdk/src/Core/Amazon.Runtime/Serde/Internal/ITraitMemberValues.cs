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
    /// Implemented by the request of an operation whose traits read the string value of an input member: the host prefix
    /// labels and the checksum algorithm. The generator implements it only for those requests, for only those members.
    /// </summary>
    public interface ITraitMemberValues
    {
        /// <summary>The value of the input member at <paramref name="index"/> in the input's schema, or null when it is unset or not one the traits read.</summary>
        string GetTraitMemberValue(int index);
    }
}
