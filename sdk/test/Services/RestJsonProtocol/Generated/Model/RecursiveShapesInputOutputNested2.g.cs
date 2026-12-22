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
    public partial class RecursiveShapesInputOutputNested2 : Amazon.Runtime.Serde.ISerializableStruct
    {
        /// <summary>
        /// Gets and sets the property Bar.
        /// </summary>
        public string Bar { get; set; }

        /// <summary>
        /// Checks to see if the Bar property is set.
        /// </summary>
        internal bool IsSetBar() => this.Bar != null;

        /// <summary>
        /// Gets and sets the property RecursiveMember.
        /// </summary>
        public RecursiveShapesInputOutputNested1 RecursiveMember { get; set; }

        /// <summary>
        /// Checks to see if the RecursiveMember property is set.
        /// </summary>
        internal bool IsSetRecursiveMember() => this.RecursiveMember != null;

        internal static readonly Amazon.Runtime.Serde.Internal.StructureSchema ShapeSchema = new Amazon.Runtime.Serde.Internal.StructureSchema("RecursiveShapesInputOutputNested2")
        {
            Create = static () => new RecursiveShapesInputOutputNested2(),
            Members =
            [
                new("bar", Amazon.Runtime.Serde.Internal.Prelude.String),
                new("recursiveMember", () => Amazon.RestJsonProtocol.Model.RecursiveShapesInputOutputNested1.ShapeSchema),
            ],
        };

        Amazon.Runtime.Serde.Internal.StructureSchema Amazon.Runtime.Serde.ISerializableStruct.Schema => ShapeSchema;

        void Amazon.Runtime.Serde.ISerializableStruct.Write(Amazon.Runtime.Serde.ShapeWriter writer)
        {
            if (IsSetBar())
            {
                writer.WriteString(ShapeSchema.Member(0), Bar);
            }
            if (IsSetRecursiveMember())
            {
                writer.WriteStruct(ShapeSchema.Member(1), RecursiveMember);
            }
        }

        void Amazon.Runtime.Serde.ISerializableStruct.ReadMember(int index, Amazon.Runtime.Serde.ShapeReader reader)
        {
            switch (index)
            {
                case 0: Bar = reader.ReadString(ShapeSchema.Member(0)); break;
                case 1: RecursiveMember = reader.ReadStruct<RecursiveShapesInputOutputNested1>(ShapeSchema.Member(1)); break;
            }
        }
    }
}
