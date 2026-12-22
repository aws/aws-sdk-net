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
    /// Container for the parameters to the HttpEmptyPrefixHeaders operation. Clients that
    /// perform this test extract all headers from the response.
    /// </summary>
    public partial class HttpEmptyPrefixHeadersRequest : AmazonRestJsonProtocolRequest, Amazon.Runtime.Serde.ISerializableStruct
    {
        /// <summary>
        /// Gets and sets the property PrefixHeaders.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public Dictionary<string, string> PrefixHeaders { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, string>() : null;

        /// <summary>
        /// Checks to see if the PrefixHeaders property is set.
        /// </summary>
        internal bool IsSetPrefixHeaders() => this.PrefixHeaders != null && (this.PrefixHeaders.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property SpecificHeader.
        /// </summary>
        public string SpecificHeader { get; set; }

        /// <summary>
        /// Checks to see if the SpecificHeader property is set.
        /// </summary>
        internal bool IsSetSpecificHeader() => this.SpecificHeader != null;

        internal static readonly Amazon.Runtime.Serde.Internal.StructureSchema ShapeSchema = new Amazon.Runtime.Serde.Internal.StructureSchema("HttpEmptyPrefixHeadersInput")
        {
            Create = static () => new HttpEmptyPrefixHeadersRequest(),
            Members =
            [
                new("prefixHeaders", new Amazon.Runtime.Serde.Internal.MapSchema<string>("StringMap", Amazon.Runtime.Serde.Internal.Prelude.String)) { Http = new() { PrefixHeaders = "" } },
                new("specificHeader", Amazon.Runtime.Serde.Internal.Prelude.String) { Http = new() { Header = "hello" } },
            ],
        };

        Amazon.Runtime.Serde.Internal.StructureSchema Amazon.Runtime.Serde.ISerializableStruct.Schema => ShapeSchema;

        void Amazon.Runtime.Serde.ISerializableStruct.Write(Amazon.Runtime.Serde.ShapeWriter writer)
        {
            if (IsSetPrefixHeaders())
            {
                writer.WriteStringMap(ShapeSchema.Member(0), PrefixHeaders);
            }
            if (IsSetSpecificHeader())
            {
                writer.WriteString(ShapeSchema.Member(1), SpecificHeader);
            }
        }

        void Amazon.Runtime.Serde.ISerializableStruct.ReadMember(int index, Amazon.Runtime.Serde.ShapeReader reader)
        {
            switch (index)
            {
                case 0: PrefixHeaders = reader.ReadMap<string>(ShapeSchema.Member(0)); break;
                case 1: SpecificHeader = reader.ReadString(ShapeSchema.Member(1)); break;
            }
        }

        internal static readonly Amazon.Runtime.Serde.Internal.OperationSchema OperationSchema = new("HttpEmptyPrefixHeaders")
        {
            Service = Amazon.RestJsonProtocol.Internal.AmazonRestJsonProtocolServiceSchema.Service,
            Input = ShapeSchema,
            Output = Amazon.RestJsonProtocol.Model.HttpEmptyPrefixHeadersResponse.ShapeSchema,
            Http = new("GET", "/HttpEmptyPrefixHeaders"),
        };
    }
}
