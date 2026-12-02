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

namespace Amazon.Runtime.Serde.Internal
{
    /// <summary>
    /// A Smithy shape as the codecs and protocols see it: a short name, a type, and the shape-level traits.
    /// Aggregate shapes add their members. Schemas are immutable once built and shared across threads; the
    /// constructor is not public because the codecs switch on <see cref="Type"/> and cast to the Core subclasses.
    /// </summary>
    public abstract class Schema
    {
        private protected Schema(string name, ShapeType type)
        {
            Name = name ?? throw new ArgumentNullException(nameof(name));
            Type = type;
        }

        /// <summary>The shape name without its namespace, for example <c>AttributeValue</c>.</summary>
        public string Name { get; }

        public ShapeType Type { get; }

        /// <summary>
        /// The shape's namespace when it differs from the service's, else null. A protocol that needs a full shape
        /// id (an awsJson error <c>__type</c>) joins this, or the service namespace, to <see cref="Name"/>.
        /// </summary>
        public string Namespace { get; init; }

        /// <summary>
        /// The <c>xmlNamespace</c> trait declared on the shape. Kept apart from <see cref="XmlMemberTraits.Namespace"/>
        /// because the XML rules treat the two differently.
        /// </summary>
        public XmlNamespaceTrait XmlNamespace { get; init; }
    }
}
