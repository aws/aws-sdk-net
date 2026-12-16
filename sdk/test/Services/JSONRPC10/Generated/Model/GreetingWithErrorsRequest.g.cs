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

namespace Amazon.JSONRPC10.Model
{
    /// <summary>
    /// Container for the parameters to the GreetingWithErrors operation. This operation has
    /// three possible return values: 1. A successful response in the form of GreetingWithErrorsOutput
    /// 2. An InvalidGreeting error. 3. A ComplexError error. Implementations must be able
    /// to successfully take a response and properly deserialize successful and error responses.
    /// </summary>
    public partial class GreetingWithErrorsRequest : AmazonJSONRPC10Request, Amazon.Runtime.Serde.ISerializableStruct
    {
        /// <summary>
        /// Gets and sets the property Greeting.
        /// </summary>
        public string Greeting { get; set; }

        /// <summary>
        /// Checks to see if the Greeting property is set.
        /// </summary>
        internal bool IsSetGreeting() => this.Greeting != null;

        internal static readonly Amazon.Runtime.Serde.Internal.StructureSchema ShapeSchema = new Amazon.Runtime.Serde.Internal.StructureSchema("GreetingWithErrorsInput")
        {
            Create = static () => new GreetingWithErrorsRequest(),
            Members =
            [
                new("greeting", Amazon.Runtime.Serde.Internal.Prelude.String),
            ],
        };

        Amazon.Runtime.Serde.Internal.StructureSchema Amazon.Runtime.Serde.ISerializableStruct.Schema => ShapeSchema;

        void Amazon.Runtime.Serde.ISerializableStruct.Write(Amazon.Runtime.Serde.ShapeWriter writer)
        {
            if (IsSetGreeting())
            {
                writer.WriteString(ShapeSchema.Member(0), Greeting);
            }
        }

        void Amazon.Runtime.Serde.ISerializableStruct.ReadMember(int index, Amazon.Runtime.Serde.ShapeReader reader)
        {
            switch (index)
            {
                case 0: Greeting = reader.ReadString(ShapeSchema.Member(0)); break;
            }
        }

        internal static readonly Amazon.Runtime.Serde.Internal.OperationSchema OperationSchema = new("GreetingWithErrors")
        {
            Service = Amazon.JSONRPC10.Internal.AmazonJSONRPC10ServiceSchema.Service,
            Input = ShapeSchema,
            Output = Amazon.JSONRPC10.Model.GreetingWithErrorsResponse.ShapeSchema,
            Errors = [Amazon.JSONRPC10.Model.ComplexErrorException.ShapeSchema, Amazon.JSONRPC10.Model.FooErrorException.ShapeSchema, Amazon.JSONRPC10.Model.InvalidGreetingException.ShapeSchema],
        };
    }
}
