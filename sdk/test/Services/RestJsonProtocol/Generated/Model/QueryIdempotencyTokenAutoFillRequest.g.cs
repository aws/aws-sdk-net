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
    /// Container for the parameters to the QueryIdempotencyTokenAutoFill operation. Automatically
    /// adds idempotency tokens.
    /// </summary>
    public partial class QueryIdempotencyTokenAutoFillRequest : AmazonRestJsonProtocolRequest, Amazon.Runtime.Serde.ISerializableStruct
    {
        /// <summary>
        /// Gets and sets the property Token.
        /// </summary>
        public string Token { get; set; }

        /// <summary>
        /// Checks to see if the Token property is set.
        /// </summary>
        internal bool IsSetToken() => this.Token != null;

        internal static readonly Amazon.Runtime.Serde.Internal.StructureSchema ShapeSchema = new Amazon.Runtime.Serde.Internal.StructureSchema("QueryIdempotencyTokenAutoFillInput")
        {
            Create = static () => new QueryIdempotencyTokenAutoFillRequest(),
            Members =
            [
                new("token", Amazon.Runtime.Serde.Internal.Prelude.String) { IdempotencyToken = true, Http = new() { Query = "token" } },
            ],
        };

        Amazon.Runtime.Serde.Internal.StructureSchema Amazon.Runtime.Serde.ISerializableStruct.Schema => ShapeSchema;

        void Amazon.Runtime.Serde.ISerializableStruct.Write(Amazon.Runtime.Serde.ShapeWriter writer)
        {
            writer.WriteString(ShapeSchema.Member(0), Token);
        }

        void Amazon.Runtime.Serde.ISerializableStruct.ReadMember(int index, Amazon.Runtime.Serde.ShapeReader reader)
        {
            switch (index)
            {
                case 0: Token = reader.ReadString(ShapeSchema.Member(0)); break;
            }
        }

        internal static readonly Amazon.Runtime.Serde.Internal.OperationSchema OperationSchema = new("QueryIdempotencyTokenAutoFill")
        {
            Service = Amazon.RestJsonProtocol.Internal.AmazonRestJsonProtocolServiceSchema.Service,
            Input = ShapeSchema,
            Output = Amazon.RestJsonProtocol.Model.QueryIdempotencyTokenAutoFillResponse.ShapeSchema,
            Http = new("POST", "/QueryIdempotencyTokenAutoFill"),
        };
    }
}
