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
    /// A simple shape: anything but a list, map, structure or union. Modeled scalars collapse to the
    /// <see cref="Prelude"/> instances, since their wire-format traits live on the member that targets them. A shape
    /// needs its own instance only for a shape-level trait no member can carry (<see cref="Schema.XmlNamespace"/>).
    /// </summary>
    public sealed class ScalarSchema : Schema
    {
        public ScalarSchema(string name, ShapeType type) : base(name, type)
        {
            switch (type)
            {
                case ShapeType.List:
                case ShapeType.Map:
                case ShapeType.Structure:
                case ShapeType.Union:
                    throw new ArgumentException($"{type} is not a simple shape type.", nameof(type));
            }
        }
    }
}
