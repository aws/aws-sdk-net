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
    /// </summary>
    public partial class RecursiveShapesInputOutputNested1 : Amazon.Runtime.Serde.ISerializableStruct
    {
        /// <summary>
        /// Gets and sets the property Foo.
        /// </summary>
        public string Foo { get; set; }

        /// <summary>
        /// Checks to see if the Foo property is set.
        /// </summary>
        internal bool IsSetFoo() => this.Foo != null;

        /// <summary>
        /// Gets and sets the property Nested.
        /// </summary>
        public RecursiveShapesInputOutputNested2 Nested { get; set; }

        /// <summary>
        /// Checks to see if the Nested property is set.
        /// </summary>
        internal bool IsSetNested() => this.Nested != null;

        internal static readonly Amazon.Runtime.Serde.Internal.StructureSchema ShapeSchema = new Amazon.Runtime.Serde.Internal.StructureSchema("RecursiveShapesInputOutputNested1")
        {
            Create = static () => new RecursiveShapesInputOutputNested1(),
            Members =
            [
                new("foo", Amazon.Runtime.Serde.Internal.Prelude.String),
                new("nested", () => Amazon.RestJsonProtocol.Model.RecursiveShapesInputOutputNested2.ShapeSchema),
            ],
        };

        Amazon.Runtime.Serde.Internal.StructureSchema Amazon.Runtime.Serde.ISerializableStruct.Schema => ShapeSchema;

        void Amazon.Runtime.Serde.ISerializableStruct.Write(Amazon.Runtime.Serde.ShapeWriter writer)
        {
            if (IsSetFoo())
            {
                writer.WriteString(ShapeSchema.Member(0), Foo);
            }
            if (IsSetNested())
            {
                writer.WriteStruct(ShapeSchema.Member(1), Nested);
            }
        }

        void Amazon.Runtime.Serde.ISerializableStruct.ReadMember(int index, Amazon.Runtime.Serde.ShapeReader reader)
        {
            switch (index)
            {
                case 0: Foo = reader.ReadString(ShapeSchema.Member(0)); break;
                case 1: Nested = reader.ReadStruct<RecursiveShapesInputOutputNested2>(ShapeSchema.Member(1)); break;
            }
        }
    }
}
