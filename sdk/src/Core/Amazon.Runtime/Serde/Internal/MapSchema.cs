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
using System.Collections;
using System.Collections.Generic;
using Amazon.Runtime.Internal.Util;

namespace Amazon.Runtime.Serde.Internal
{
    /// <summary>
    /// A map shape. <see cref="Key"/> and <see cref="Value"/> are members named <c>key</c> and <c>value</c> as in the
    /// model; each carries its own traits (<c>xmlName</c> on either, <c>timestampFormat</c> on the value). Keys are
    /// strings, as Smithy requires.
    /// </summary>
    public abstract class MapSchema : Schema
    {
        internal const string KeyName = "key";
        internal const string ValueName = "value";

        // Shared: a key without traits of its own, which is every key outside restXml.
        private protected static readonly MemberSchema StringKey = new MemberSchema(KeyName, Prelude.String);

        private protected MapSchema(string name, MemberSchema key, MemberSchema value) : base(name, ShapeType.Map)
        {
            Key = key ?? throw new ArgumentNullException(nameof(key));
            Value = value ?? throw new ArgumentNullException(nameof(value));
            if (key.Name != KeyName)
            {
                throw new ArgumentException($"A map key member is named '{KeyName}', not '{key.Name}'.", nameof(key));
            }
            if (value.Name != ValueName)
            {
                throw new ArgumentException($"A map value member is named '{ValueName}', not '{value.Name}'.", nameof(value));
            }
        }

        public MemberSchema Key { get; }

        public MemberSchema Value { get; }

        /// <summary>The <c>sparse</c> trait: values may be null. A sparse map of a value type holds nullables.</summary>
        public bool Sparse { get; init; }

        /// <summary>The empty map the reader fills.</summary>
        public abstract IDictionary Create();

        /// <summary>
        /// A plain dictionary, not the always-send one: what the reader returns for a null map under
        /// <c>InitializeCollections</c>.
        /// </summary>
        public abstract IDictionary CreatePlain();

        internal abstract TResult Accept<TResult>(IMapSchemaVisitor<TResult> visitor);
    }

    /// <summary>
    /// A map whose .NET value type is <typeparamref name="TValue"/>; see <see cref="ListSchema{T}"/>.
    /// </summary>
    public sealed class MapSchema<TValue> : MapSchema
    {
        public MapSchema(string name, Schema value) : base(name, StringKey, new MemberSchema(ValueName, value)) { }

        /// <summary>See <see cref="ListSchema{T}(string, Func{Schema})"/>.</summary>
        public MapSchema(string name, Func<Schema> value) : base(name, StringKey, new MemberSchema(ValueName, value)) { }

        /// <summary>For key or value members with traits of their own.</summary>
        public MapSchema(string name, MemberSchema key, MemberSchema value) : base(name, key, value) { }

        public override IDictionary Create() => new AlwaysSendDictionary<string, TValue>();

        public override IDictionary CreatePlain() => new Dictionary<string, TValue>();

        internal override TResult Accept<TResult>(IMapSchemaVisitor<TResult> visitor) => visitor.Visit(this);
    }
}
