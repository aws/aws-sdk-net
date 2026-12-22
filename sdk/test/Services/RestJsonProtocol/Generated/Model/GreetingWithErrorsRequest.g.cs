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
    /// Container for the parameters to the GreetingWithErrors operation. This operation has
    /// four possible return values: 1. A successful response in the form of GreetingWithErrorsOutput
    /// 2. An InvalidGreeting error. 3. A BadRequest error. 4. A FooError. Implementations
    /// must be able to successfully take a response and properly (de)serialize successful
    /// and error responses based on the the presence of the
    /// </summary>
    public partial class GreetingWithErrorsRequest : AmazonRestJsonProtocolRequest, Amazon.Runtime.Serde.ISerializableStruct
    {

        internal static readonly Amazon.Runtime.Serde.Internal.StructureSchema ShapeSchema = new Amazon.Runtime.Serde.Internal.StructureSchema("Unit")
        {
            Create = static () => new GreetingWithErrorsRequest(),
            Namespace = "smithy.api",
        };

        Amazon.Runtime.Serde.Internal.StructureSchema Amazon.Runtime.Serde.ISerializableStruct.Schema => ShapeSchema;

        void Amazon.Runtime.Serde.ISerializableStruct.Write(Amazon.Runtime.Serde.ShapeWriter writer)
        {
        }

        void Amazon.Runtime.Serde.ISerializableStruct.ReadMember(int index, Amazon.Runtime.Serde.ShapeReader reader)
        {
        }

        internal static readonly Amazon.Runtime.Serde.Internal.OperationSchema OperationSchema = new("GreetingWithErrors")
        {
            Service = Amazon.RestJsonProtocol.Internal.AmazonRestJsonProtocolServiceSchema.Service,
            Input = ShapeSchema,
            Output = Amazon.RestJsonProtocol.Model.GreetingWithErrorsResponse.ShapeSchema,
            Errors = [Amazon.RestJsonProtocol.Model.ComplexErrorException.ShapeSchema, Amazon.RestJsonProtocol.Model.FooErrorException.ShapeSchema, Amazon.RestJsonProtocol.Model.InvalidGreetingException.ShapeSchema],
            Http = new("PUT", "/GreetingWithErrors"),
        };
    }
}
