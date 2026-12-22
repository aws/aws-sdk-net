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
    /// Container for the parameters to the HttpRequestWithGreedyLabelInPath operation.
    /// </summary>
    public partial class HttpRequestWithGreedyLabelInPathRequest : AmazonRestJsonProtocolRequest, Amazon.Runtime.Serde.ISerializableStruct
    {
        /// <summary>
        /// Gets and sets the property Baz.
        /// </summary>
        [AWSProperty(Required = true)]
        public string Baz { get; set; }

        /// <summary>
        /// Checks to see if the Baz property is set.
        /// </summary>
        internal bool IsSetBaz() => this.Baz != null;

        /// <summary>
        /// Gets and sets the property Foo.
        /// </summary>
        [AWSProperty(Required = true)]
        public string Foo { get; set; }

        /// <summary>
        /// Checks to see if the Foo property is set.
        /// </summary>
        internal bool IsSetFoo() => this.Foo != null;

        internal static readonly Amazon.Runtime.Serde.Internal.StructureSchema ShapeSchema = new Amazon.Runtime.Serde.Internal.StructureSchema("HttpRequestWithGreedyLabelInPathInput")
        {
            Create = static () => new HttpRequestWithGreedyLabelInPathRequest(),
            Members =
            [
                new("baz", Amazon.Runtime.Serde.Internal.Prelude.String) { Required = true, PropertyName = "Baz", Http = new() { Label = true } },
                new("foo", Amazon.Runtime.Serde.Internal.Prelude.String) { Required = true, PropertyName = "Foo", Http = new() { Label = true } },
            ],
        };

        Amazon.Runtime.Serde.Internal.StructureSchema Amazon.Runtime.Serde.ISerializableStruct.Schema => ShapeSchema;

        void Amazon.Runtime.Serde.ISerializableStruct.Write(Amazon.Runtime.Serde.ShapeWriter writer)
        {
            if (IsSetBaz())
            {
                writer.WriteString(ShapeSchema.Member(0), Baz);
            }
            if (IsSetFoo())
            {
                writer.WriteString(ShapeSchema.Member(1), Foo);
            }
        }

        void Amazon.Runtime.Serde.ISerializableStruct.ReadMember(int index, Amazon.Runtime.Serde.ShapeReader reader)
        {
            switch (index)
            {
                case 0: Baz = reader.ReadString(ShapeSchema.Member(0)); break;
                case 1: Foo = reader.ReadString(ShapeSchema.Member(1)); break;
            }
        }

        internal static readonly Amazon.Runtime.Serde.Internal.OperationSchema OperationSchema = new("HttpRequestWithGreedyLabelInPath")
        {
            Service = Amazon.RestJsonProtocol.Internal.AmazonRestJsonProtocolServiceSchema.Service,
            Input = ShapeSchema,
            Output = Amazon.RestJsonProtocol.Model.HttpRequestWithGreedyLabelInPathResponse.ShapeSchema,
            Http = new("GET", "/HttpRequestWithGreedyLabelInPath/foo/{foo}/baz/{baz+}"),
        };
    }
}
