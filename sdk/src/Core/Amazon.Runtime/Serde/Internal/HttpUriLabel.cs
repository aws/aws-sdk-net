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
    /// A label in an <see cref="HttpTrait"/> path.
    /// </summary>
    public sealed class HttpUriLabel
    {
        internal HttpUriLabel(string name, bool greedy)
        {
            Name = name;
            Greedy = greedy;
            PathResourceKey = greedy ? "{" + name + "+}" : "{" + name + "}";
        }

        /// <summary>The member name the label is filled from.</summary>
        public string Name { get; }

        /// <summary>A greedy label (<c>{Key+}</c>) spans several segments; its value keeps its slashes.</summary>
        public bool Greedy { get; }

        /// <summary>The label as it appears in <see cref="HttpTrait.PathPattern"/>, the key the request's path resources are substituted by.</summary>
        public string PathResourceKey { get; }
    }
}
