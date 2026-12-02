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

using Amazon.Runtime.Serde.Internal;

namespace Amazon.Runtime.Serde
{
    /// <summary>
    /// A model type that writes and reads its own members against its schema. Generated model types implement it
    /// explicitly, so none of this shows on their public surface.
    /// </summary>
    public interface ISerializableStruct
    {
        StructureSchema Schema { get; }

        /// <summary>Writes every set member, one call per member, in schema order.</summary>
        void Write(ShapeWriter writer);

        /// <summary>Stores the value of member <paramref name="index"/>, read with the matching Read method of <paramref name="reader"/>.</summary>
        void ReadMember(int index, ShapeReader reader);
    }
}
