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
    /// <summary>The XML traits of a member. Most members have none.</summary>
    public sealed class XmlMemberTraits
    {
        internal static readonly XmlMemberTraits None = new XmlMemberTraits();

        /// <summary>The <c>xmlName</c> trait declared on the member.</summary>
        public string Name { get; init; }

        /// <summary>The <c>xmlAttribute</c> trait: the member is an attribute of its parent element.</summary>
        public bool Attribute { get; init; }

        /// <summary>The <c>xmlFlattened</c> trait: a list or map member's entries are not wrapped in an element.</summary>
        public bool Flattened { get; init; }

        /// <summary>The <c>xmlNamespace</c> trait declared on the member.</summary>
        public XmlNamespaceTrait Namespace { get; init; }
    }
}
