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
using System.Collections.Generic;
using Amazon.Runtime.Serde;
using Amazon.Runtime.Serde.Internal.HttpBindings;

namespace Amazon.Runtime.Serde.Internal
{
    /// <summary>
    /// A structure shape. <see cref="MemberSchema.Index"/> is the member's position in <see cref="Members"/>, which
    /// is what <see cref="ISerializableStruct.ReadMember"/> switches on.
    /// </summary>
    public class StructureSchema : Schema
    {
        private readonly MemberSchema[] _members = Array.Empty<MemberSchema>();
        private ulong[] _nameKeys;
        private ulong[] _jsonNameKeys;
        private HttpBindingInfo _httpRequestBindings;
        private HttpBindingInfo _httpResponseBindings;
        private readonly bool _hasStreamingMember;

        public StructureSchema(string name) : base(name, ShapeType.Structure) { }

        private protected StructureSchema(string name, ShapeType type) : base(name, type) { }

        /// <summary>Creates the empty structure the reader fills: the generated <c>static () => new T()</c>.</summary>
        public Func<ISerializableStruct> Create { get; init; }

        /// <summary>
        /// The members in model order. Each <see cref="MemberSchema"/> belongs to one structure, since its
        /// <see cref="MemberSchema.Index"/> is its position here.
        /// </summary>
        public IReadOnlyList<MemberSchema> Members
        {
            get => _members;
            init
            {
                if (value == null)
                {
                    throw new ArgumentNullException(nameof(value));
                }
                var members = new MemberSchema[value.Count];
                for (int i = 0; i < members.Length; i++)
                {
                    var member = value[i] ?? throw new ArgumentException($"Member {i} of {Name} is null.", nameof(value));
                    if (member.Index != -1)
                    {
                        throw new ArgumentException($"Member '{member.Name}' already belongs to a structure; give {Name} its own instance.", nameof(value));
                    }
                    member.Index = i;
                    members[i] = member;
                    _hasStreamingMember |= member.Streaming.IsStreaming;
                }
                _members = members;
            }
        }

        /// <summary>
        /// Replaces the generated unmarshaller's <c>HasStreamingProperty</c> on the schema path: the caller reads a streaming
        /// output member from the response stream, so the pipeline must leave the stream open.
        /// </summary>
        internal bool HasStreamingMember => _hasStreamingMember;

        /// <summary>The <c>xmlName</c> trait declared on the shape: the element name when the shape is the document root.</summary>
        public string XmlName { get; init; }

        /// <summary>Each member's name packed into a key, for the JSON reader's name match. Built on first use.</summary>
        public ReadOnlySpan<ulong> NameKeys => _nameKeys ?? (_nameKeys = BuildKeys(jsonNames: false));

        /// <summary>Each member's <c>jsonName</c>, or its name when it has none, packed into a key. Built on first use.</summary>
        public ReadOnlySpan<ulong> JsonNameKeys => _jsonNameKeys ?? (_jsonNameKeys = BuildKeys(jsonNames: true));

        /// <summary>How the HTTP binding protocols route this structure's members when it is an operation input; built on first use.</summary>
        internal HttpBindingInfo HttpRequestBindings => _httpRequestBindings ??= HttpBindingInfo.Create(this);

        /// <summary>How the HTTP binding protocols route this structure's members when it is an operation output or an error; built on first use.</summary>
        internal HttpBindingInfo HttpResponseBindings => _httpResponseBindings ??= HttpBindingInfo.CreateForResponse(this);

        private ulong[] BuildKeys(bool jsonNames)
        {
            var keys = new ulong[_members.Length];
            for (var i = 0; i < keys.Length; i++)
            {
                keys[i] = Utf8Key.Of(jsonNames ? _members[i].Utf8JsonName : _members[i].Utf8Name);
            }
            return keys;
        }

        public MemberSchema Member(int index) => _members[index];

        public int MemberCount => _members.Length;
    }
}
