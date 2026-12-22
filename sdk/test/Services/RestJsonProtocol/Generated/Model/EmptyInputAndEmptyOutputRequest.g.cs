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
    /// Container for the parameters to the EmptyInputAndEmptyOutput operation. The example
    /// tests how requests and responses are serialized when there's no request or response
    /// payload because the operation has an empty input and empty output structure that reuses
    /// the same shape. While this should be rare, code generators must support this.
    /// </summary>
    public partial class EmptyInputAndEmptyOutputRequest : AmazonRestJsonProtocolRequest, Amazon.Runtime.Serde.ISerializableStruct
    {

        internal static readonly Amazon.Runtime.Serde.Internal.StructureSchema ShapeSchema = new Amazon.Runtime.Serde.Internal.StructureSchema("EmptyInputAndEmptyOutputInput")
        {
            Create = static () => new EmptyInputAndEmptyOutputRequest(),
        };

        Amazon.Runtime.Serde.Internal.StructureSchema Amazon.Runtime.Serde.ISerializableStruct.Schema => ShapeSchema;

        void Amazon.Runtime.Serde.ISerializableStruct.Write(Amazon.Runtime.Serde.ShapeWriter writer)
        {
        }

        void Amazon.Runtime.Serde.ISerializableStruct.ReadMember(int index, Amazon.Runtime.Serde.ShapeReader reader)
        {
        }

        internal static readonly Amazon.Runtime.Serde.Internal.OperationSchema OperationSchema = new("EmptyInputAndEmptyOutput")
        {
            Service = Amazon.RestJsonProtocol.Internal.AmazonRestJsonProtocolServiceSchema.Service,
            Input = ShapeSchema,
            Output = Amazon.RestJsonProtocol.Model.EmptyInputAndEmptyOutputResponse.ShapeSchema,
            Http = new("POST", "/EmptyInputAndEmptyOutput"),
        };
    }
}
