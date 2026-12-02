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
    /// <summary>The ec2Query traits of a member. Most members have none.</summary>
    public sealed class QueryMemberTraits
    {
        internal static readonly QueryMemberTraits None = new QueryMemberTraits();

        /// <summary>The <c>aws.protocols#ec2QueryName</c> trait.</summary>
        public string Ec2Name { get; init; }

        // TODO: a legacy generator customization, not a Smithy trait. Remove it with the legacy marshallers; the member is public, so mark it [Obsolete] for a release first.
        /// <summary>
        /// ec2Query's unwrapped values: the member (or list element) holds a scalar the model wraps in a structure of one member,
        /// and the wire keeps the wrapper. This is the wrapped member's element name in a response (<c>instanceType/value</c>).
        /// </summary>
        public string UnwrappedElement { get; init; }

        // TODO: a legacy generator customization, not a Smithy trait. Remove it with the legacy marshallers; the member is public, so mark it [Obsolete] for a release first.
        /// <summary>The wrapped member's name in a request (<c>InstanceType.Value</c>); null for a list element the operation sends without it.</summary>
        public string UnwrappedQueryName { get; init; }
    }
}
