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
    /// A union shape: a structure with at most one member set. The codecs read and write it as a structure;
    /// <see cref="Schema.Type"/> tells them apart where the protocols differ (an unknown member, <c>__type</c>).
    /// </summary>
    public sealed class UnionSchema : StructureSchema
    {
        public UnionSchema(string name) : base(name, ShapeType.Union) { }
    }
}
