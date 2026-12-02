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
using System.Text;
using System.Text.Json;

namespace Amazon.Runtime.Serde.Internal
{
    /// <summary>
    /// The JSON traits of a member. Most members have none, so a member holds one reference to this and no fields of its own.
    /// </summary>
    public sealed class JsonMemberTraits
    {
        internal static readonly JsonMemberTraits None = new JsonMemberTraits();

        private string _name;
        private byte[] _utf8Name;
        private JsonEncodedName _encodedName;

        /// <summary>
        /// The <c>jsonName</c> trait. restJson1 reads and writes it; awsJson ignores it. The UTF-8 and encoded forms are built on first use.
        /// </summary>
        public string Name
        {
            get => _name;
            init => _name = value;
        }

        /// <summary>The <c>jsonName</c> as UTF-8, matched against property names without decoding them. Empty when there is none.</summary>
        public ReadOnlySpan<byte> Utf8Name => _name == null ? default : _utf8Name ?? (_utf8Name = Encoding.UTF8.GetBytes(_name));

        /// <summary>The <c>jsonName</c> encoded for the JSON writer.</summary>
        public JsonEncodedText EncodedName => _name == null ? default : (_encodedName ?? (_encodedName = new JsonEncodedName(JsonEncodedText.Encode(_name)))).Value;
    }
}
