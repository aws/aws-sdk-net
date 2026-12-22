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

/*
 * Do not modify this file. This file is generated from the smithy.json service model.
 */
using System;
using System.Collections.Generic;
using System.Xml.Serialization;
using System.Text;
using System.IO;
using System.Net;
using Amazon.Runtime;
using Amazon.Runtime.Internal;

#pragma warning disable CS0612,CS0618,CS1570

namespace Amazon.RestJsonProtocol.Model
{
    /// <summary>
    /// Container for the parameters to the PostUnionWithJsonName operation. This operation
    /// defines a union that uses jsonName on some members.
    /// </summary>
    public partial class PostUnionWithJsonNameRequest : AmazonRestJsonProtocolRequest, Amazon.Runtime.Serde.ISerializableStruct
    {
        /// <summary>
        /// Gets and sets the property Value.
        /// </summary>
        public UnionWithJsonName Value { get; set; }

        /// <summary>
        /// Checks to see if the Value property is set.
        /// </summary>
        internal bool IsSetValue() => this.Value != null;

        internal static readonly Amazon.Runtime.Serde.Internal.StructureSchema ShapeSchema = new Amazon.Runtime.Serde.Internal.StructureSchema("PostUnionWithJsonNameInput")
        {
            Create = static () => new PostUnionWithJsonNameRequest(),
            Members =
            [
                new("value", Amazon.RestJsonProtocol.Model.UnionWithJsonName.ShapeSchema),
            ],
        };

        Amazon.Runtime.Serde.Internal.StructureSchema Amazon.Runtime.Serde.ISerializableStruct.Schema => ShapeSchema;

        void Amazon.Runtime.Serde.ISerializableStruct.Write(Amazon.Runtime.Serde.ShapeWriter writer)
        {
            if (IsSetValue())
            {
                writer.WriteStruct(ShapeSchema.Member(0), Value);
            }
        }

        void Amazon.Runtime.Serde.ISerializableStruct.ReadMember(int index, Amazon.Runtime.Serde.ShapeReader reader)
        {
            switch (index)
            {
                case 0: Value = reader.ReadStruct<UnionWithJsonName>(ShapeSchema.Member(0)); break;
            }
        }

        internal static readonly Amazon.Runtime.Serde.Internal.OperationSchema OperationSchema = new("PostUnionWithJsonName")
        {
            Service = Amazon.RestJsonProtocol.Internal.AmazonRestJsonProtocolServiceSchema.Service,
            Input = ShapeSchema,
            Output = Amazon.RestJsonProtocol.Model.PostUnionWithJsonNameResponse.ShapeSchema,
            Http = new("POST", "/PostUnionWithJsonName"),
        };
    }
}
