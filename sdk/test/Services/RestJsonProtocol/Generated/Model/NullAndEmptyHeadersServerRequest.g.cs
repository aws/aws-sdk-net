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
    /// Container for the parameters to the NullAndEmptyHeadersServer operation. Null headers
    /// are not sent over the wire, empty headers are serialized to ""
    /// </summary>
    public partial class NullAndEmptyHeadersServerRequest : AmazonRestJsonProtocolRequest, Amazon.Runtime.Serde.ISerializableStruct
    {
        /// <summary>
        /// Gets and sets the property A.
        /// </summary>
        public string A { get; set; }

        /// <summary>
        /// Checks to see if the A property is set.
        /// </summary>
        internal bool IsSetA() => this.A != null;

        /// <summary>
        /// Gets and sets the property B.
        /// </summary>
        public string B { get; set; }

        /// <summary>
        /// Checks to see if the B property is set.
        /// </summary>
        internal bool IsSetB() => this.B != null;

        /// <summary>
        /// Gets and sets the property C.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<string> C { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the C property is set.
        /// </summary>
        internal bool IsSetC() => this.C != null && (this.C.Count > 0 || !AWSConfigs.InitializeCollections);

        internal static readonly Amazon.Runtime.Serde.Internal.StructureSchema ShapeSchema = new Amazon.Runtime.Serde.Internal.StructureSchema("NullAndEmptyHeadersIO")
        {
            Create = static () => new NullAndEmptyHeadersServerRequest(),
            Members =
            [
                new("a", Amazon.Runtime.Serde.Internal.Prelude.String) { Http = new() { Header = "X-A" } },
                new("b", Amazon.Runtime.Serde.Internal.Prelude.String) { Http = new() { Header = "X-B" } },
                new("c", new Amazon.Runtime.Serde.Internal.ListSchema<string>("StringList", Amazon.Runtime.Serde.Internal.Prelude.String)) { Http = new() { Header = "X-C" } },
            ],
        };

        Amazon.Runtime.Serde.Internal.StructureSchema Amazon.Runtime.Serde.ISerializableStruct.Schema => ShapeSchema;

        void Amazon.Runtime.Serde.ISerializableStruct.Write(Amazon.Runtime.Serde.ShapeWriter writer)
        {
            if (IsSetA())
            {
                writer.WriteString(ShapeSchema.Member(0), A);
            }
            if (IsSetB())
            {
                writer.WriteString(ShapeSchema.Member(1), B);
            }
            if (IsSetC())
            {
                writer.WriteStringList(ShapeSchema.Member(2), C);
            }
        }

        void Amazon.Runtime.Serde.ISerializableStruct.ReadMember(int index, Amazon.Runtime.Serde.ShapeReader reader)
        {
            switch (index)
            {
                case 0: A = reader.ReadString(ShapeSchema.Member(0)); break;
                case 1: B = reader.ReadString(ShapeSchema.Member(1)); break;
                case 2: C = reader.ReadList<string>(ShapeSchema.Member(2)); break;
            }
        }

        internal static readonly Amazon.Runtime.Serde.Internal.OperationSchema OperationSchema = new("NullAndEmptyHeadersServer")
        {
            Service = Amazon.RestJsonProtocol.Internal.AmazonRestJsonProtocolServiceSchema.Service,
            Input = ShapeSchema,
            Output = Amazon.RestJsonProtocol.Model.NullAndEmptyHeadersServerResponse.ShapeSchema,
            Http = new("GET", "/NullAndEmptyHeadersServer"),
        };
    }
}
