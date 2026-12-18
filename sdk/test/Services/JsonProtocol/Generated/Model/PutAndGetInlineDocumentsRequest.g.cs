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

namespace Amazon.JsonProtocol.Model
{
    /// <summary>
    /// Container for the parameters to the PutAndGetInlineDocuments operation. This example
    /// serializes an inline document as part of the payload.
    /// </summary>
    public partial class PutAndGetInlineDocumentsRequest : AmazonJsonProtocolRequest, Amazon.Runtime.Serde.ISerializableStruct
    {
        /// <summary>
        /// Gets and sets the property InlineDocument.
        /// </summary>
        public Amazon.Runtime.Documents.Document InlineDocument { get; set; }

        /// <summary>
        /// Checks to see if the InlineDocument property is set.
        /// </summary>
        internal bool IsSetInlineDocument() => !this.InlineDocument.IsNull();

        internal static readonly Amazon.Runtime.Serde.Internal.StructureSchema ShapeSchema = new Amazon.Runtime.Serde.Internal.StructureSchema("PutAndGetInlineDocumentsInputOutput")
        {
            Create = static () => new PutAndGetInlineDocumentsRequest(),
            Members =
            [
                new("inlineDocument", Amazon.Runtime.Serde.Internal.Prelude.Document),
            ],
        };

        Amazon.Runtime.Serde.Internal.StructureSchema Amazon.Runtime.Serde.ISerializableStruct.Schema => ShapeSchema;

        void Amazon.Runtime.Serde.ISerializableStruct.Write(Amazon.Runtime.Serde.ShapeWriter writer)
        {
            if (IsSetInlineDocument())
            {
                writer.WriteDocument(ShapeSchema.Member(0), InlineDocument);
            }
        }

        void Amazon.Runtime.Serde.ISerializableStruct.ReadMember(int index, Amazon.Runtime.Serde.ShapeReader reader)
        {
            switch (index)
            {
                case 0: InlineDocument = reader.ReadDocument(ShapeSchema.Member(0)); break;
            }
        }

        internal static readonly Amazon.Runtime.Serde.Internal.OperationSchema OperationSchema = new("PutAndGetInlineDocuments")
        {
            Service = Amazon.JsonProtocol.Internal.AmazonJsonProtocolServiceSchema.Service,
            Input = ShapeSchema,
            Output = Amazon.JsonProtocol.Model.PutAndGetInlineDocumentsResponse.ShapeSchema,
        };
    }
}
