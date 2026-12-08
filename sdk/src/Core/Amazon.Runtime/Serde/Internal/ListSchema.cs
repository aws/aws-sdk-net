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
    /// A list shape. <see cref="Member"/> is the element member, named <c>member</c> as in the model, and carries the
    /// element traits (<c>timestampFormat</c>, <c>xmlName</c>, ...).
    /// </summary>
    public abstract class ListSchema : Schema
    {
        internal const string MemberName = "member";

        private protected ListSchema(string name, MemberSchema member) : base(name, ShapeType.List)
        {
            Member = member ?? throw new ArgumentNullException(nameof(member));
            if (member.Name != MemberName)
            {
                throw new ArgumentException($"A list element member is named '{MemberName}', not '{member.Name}'.", nameof(member));
            }
        }

        public MemberSchema Member { get; }

        /// <summary>The <c>sparse</c> trait: elements may be null. A sparse list of a value type holds nullables.</summary>
        public bool Sparse { get; init; }

        /// <summary>The empty list the reader fills.</summary>
        public abstract IList Create();

        /// <summary>
        /// A plain list, not the always-send one: what the reader returns for a null or empty-wrapper list under
        /// <c>InitializeCollections</c>.
        /// </summary>
        public abstract IList CreatePlain();

        internal abstract TResult Accept<TResult>(IListSchemaVisitor<TResult> visitor);
    }

    /// <summary>
    /// A list whose .NET element type is <typeparamref name="T"/>. <see cref="Create"/> returns the
    /// <see cref="AlwaysSendList{T}"/>, so an empty list read from a response
    /// counts as set under <see cref="AWSConfigs.InitializeCollections"/>.
    /// </summary>
    public sealed class ListSchema<T> : ListSchema
    {
        public ListSchema(string name, Schema member) : base(name, new MemberSchema(MemberName, member)) { }

        /// <summary>For a recursive element (DynamoDB <c>AttributeValue</c>): the target is resolved on first use.</summary>
        public ListSchema(string name, Func<Schema> member) : base(name, new MemberSchema(MemberName, member)) { }

        /// <summary>For an element member with traits of its own.</summary>
        public ListSchema(string name, MemberSchema member) : base(name, member) { }

        public override IList Create() => new AlwaysSendList<T>();

        public override IList CreatePlain() => new List<T>();

        internal override TResult Accept<TResult>(IListSchemaVisitor<TResult> visitor) => visitor.Visit(this);
    }
}
