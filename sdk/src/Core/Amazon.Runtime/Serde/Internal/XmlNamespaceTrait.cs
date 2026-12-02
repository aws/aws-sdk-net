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
    /// The <c>xmlNamespace</c> trait: the namespace URI and the optional prefix it is bound to.
    /// </summary>
    public sealed class XmlNamespaceTrait
    {
        public XmlNamespaceTrait(string uri, string prefix = null)
        {
            Uri = uri ?? throw new ArgumentNullException(nameof(uri));
            Prefix = prefix;
        }

        public string Uri { get; }

        /// <summary>The prefix, or null for the default namespace (<c>xmlns="..."</c>).</summary>
        public string Prefix { get; }
    }
}
