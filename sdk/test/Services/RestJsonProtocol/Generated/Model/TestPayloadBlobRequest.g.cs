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
    /// Container for the parameters to the TestPayloadBlob operation. This example operation
    /// serializes a payload targeting a blob. The Blob shape is not structured content and
    /// we cannot make assumptions about what data will be sent. This test ensures only a
    /// generic "Content-Type: application/octet-stream" header is used, and that we are not
    /// treating an empty body as an empty JSON document.
    /// </summary>
    public partial class TestPayloadBlobRequest : AmazonRestJsonProtocolRequest, Amazon.Runtime.Serde.ISerializableStruct
    {
        /// <summary>
        /// Gets and sets the property ContentType.
        /// </summary>
        public string ContentType { get; set; }

        /// <summary>
        /// Checks to see if the ContentType property is set.
        /// </summary>
        internal bool IsSetContentType() => this.ContentType != null;

        /// <summary>
        /// Gets and sets the property Data.
        /// </summary>
        public MemoryStream Data { get; set; }

        /// <summary>
        /// Checks to see if the Data property is set.
        /// </summary>
        internal bool IsSetData() => this.Data != null;

        internal static readonly Amazon.Runtime.Serde.Internal.StructureSchema ShapeSchema = new Amazon.Runtime.Serde.Internal.StructureSchema("TestPayloadBlobInputOutput")
        {
            Create = static () => new TestPayloadBlobRequest(),
            Members =
            [
                new("contentType", Amazon.Runtime.Serde.Internal.Prelude.String) { Http = new() { Header = "Content-Type" } },
                new("data", Amazon.Runtime.Serde.Internal.Prelude.Blob) { Http = new() { Payload = true } },
            ],
        };

        Amazon.Runtime.Serde.Internal.StructureSchema Amazon.Runtime.Serde.ISerializableStruct.Schema => ShapeSchema;

        void Amazon.Runtime.Serde.ISerializableStruct.Write(Amazon.Runtime.Serde.ShapeWriter writer)
        {
            if (IsSetContentType())
            {
                writer.WriteString(ShapeSchema.Member(0), ContentType);
            }
            if (IsSetData())
            {
                writer.WriteBlob(ShapeSchema.Member(1), Data);
            }
        }

        void Amazon.Runtime.Serde.ISerializableStruct.ReadMember(int index, Amazon.Runtime.Serde.ShapeReader reader)
        {
            switch (index)
            {
                case 0: ContentType = reader.ReadString(ShapeSchema.Member(0)); break;
                case 1: Data = reader.ReadBlob(ShapeSchema.Member(1)); break;
            }
        }

        internal static readonly Amazon.Runtime.Serde.Internal.OperationSchema OperationSchema = new("TestPayloadBlob")
        {
            Service = Amazon.RestJsonProtocol.Internal.AmazonRestJsonProtocolServiceSchema.Service,
            Input = ShapeSchema,
            Output = Amazon.RestJsonProtocol.Model.TestPayloadBlobResponse.ShapeSchema,
            Http = new("POST", "/blob_payload"),
        };
    }
}
