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
    /// The <c>endpoint</c> trait's host prefix, split by the generator: the text around the labels and the input member
    /// each label takes its value from. <c>{AccountId}-{Region}.</c> is the literals <c>"", "-", "."</c> and the two
    /// members' indexes, so a request neither parses the template nor looks members up by name.
    /// </summary>
    public sealed class HostPrefixTrait
    {
        /// <param name="literals">The text before the first label, between labels and after the last: one more than there are labels.</param>
        /// <param name="labels">The input member index of each label, in template order.</param>
        public HostPrefixTrait(string[] literals, int[] labels)
        {
            if (literals == null) throw new ArgumentNullException(nameof(literals));
            if (labels == null) throw new ArgumentNullException(nameof(labels));
            if (literals.Length != labels.Length + 1)
                throw new ArgumentException("A host prefix has one more literal than it has labels.", nameof(literals));

            Literals = literals;
            Labels = labels;
            LabelsInMemberOrder = (int[])labels.Clone();
            Array.Sort(LabelsInMemberOrder);
        }

        internal string[] Literals { get; }

        internal int[] Labels { get; }

        /// <summary>The same members in input order, the order the values are validated in.</summary>
        internal int[] LabelsInMemberOrder { get; }
    }
}
