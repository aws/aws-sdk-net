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

using System.Text.Json;

namespace Amazon.Runtime.Serde.Internal
{
    /// <summary>
    /// A <see cref="JsonEncodedText"/> that is built on first use and published to other threads with one reference write.
    /// <see cref="JsonEncodedText"/> is a struct of two references, which two threads writing it could tear.
    /// </summary>
    internal sealed class JsonEncodedName
    {
        internal JsonEncodedName(JsonEncodedText value)
        {
            Value = value;
        }

        internal JsonEncodedText Value { get; }
    }
}
