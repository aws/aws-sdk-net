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
    /// The shared schemas for the Smithy prelude simple shapes (<c>smithy.api#String</c>, ...). Every modeled
    /// simple shape, enums included, targets one of these.
    /// </summary>
    public static class Prelude
    {
        public static readonly ScalarSchema Blob = new ScalarSchema("Blob", ShapeType.Blob);
        public static readonly ScalarSchema Boolean = new ScalarSchema("Boolean", ShapeType.Boolean);
        public static readonly ScalarSchema String = new ScalarSchema("String", ShapeType.String);
        public static readonly ScalarSchema Timestamp = new ScalarSchema("Timestamp", ShapeType.Timestamp);
        public static readonly ScalarSchema Byte = new ScalarSchema("Byte", ShapeType.Byte);
        public static readonly ScalarSchema Short = new ScalarSchema("Short", ShapeType.Short);
        public static readonly ScalarSchema Integer = new ScalarSchema("Integer", ShapeType.Integer);
        public static readonly ScalarSchema Long = new ScalarSchema("Long", ShapeType.Long);
        public static readonly ScalarSchema Float = new ScalarSchema("Float", ShapeType.Float);
        public static readonly ScalarSchema Double = new ScalarSchema("Double", ShapeType.Double);
        public static readonly ScalarSchema BigInteger = new ScalarSchema("BigInteger", ShapeType.BigInteger);
        public static readonly ScalarSchema BigDecimal = new ScalarSchema("BigDecimal", ShapeType.BigDecimal);
        public static readonly ScalarSchema Document = new ScalarSchema("Document", ShapeType.Document);
    }
}
