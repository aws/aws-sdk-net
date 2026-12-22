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
    /// Container for the parameters to the HttpPrefixHeaders operation. This examples adds
    /// headers to the input of a request and response by prefix.
    /// </summary>
    public partial class HttpPrefixHeadersRequest : AmazonRestJsonProtocolRequest, Amazon.Runtime.Serde.ISerializableStruct
    {
        /// <summary>
        /// Gets and sets the property Foo.
        /// </summary>
        public string Foo { get; set; }

        /// <summary>
        /// Checks to see if the Foo property is set.
        /// </summary>
        internal bool IsSetFoo() => this.Foo != null;

        /// <summary>
        /// Gets and sets the property FooMap.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public Dictionary<string, string> FooMap { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, string>() : null;

        /// <summary>
        /// Checks to see if the FooMap property is set.
        /// </summary>
        internal bool IsSetFooMap() => this.FooMap != null && (this.FooMap.Count > 0 || !AWSConfigs.InitializeCollections);

        internal static readonly Amazon.Runtime.Serde.Internal.StructureSchema ShapeSchema = new Amazon.Runtime.Serde.Internal.StructureSchema("HttpPrefixHeadersInput")
        {
            Create = static () => new HttpPrefixHeadersRequest(),
            Members =
            [
                new("foo", Amazon.Runtime.Serde.Internal.Prelude.String) { Http = new() { Header = "x-foo" } },
                new("fooMap", new Amazon.Runtime.Serde.Internal.MapSchema<string>("StringMap", Amazon.Runtime.Serde.Internal.Prelude.String)) { Http = new() { PrefixHeaders = "x-foo-" } },
            ],
        };

        Amazon.Runtime.Serde.Internal.StructureSchema Amazon.Runtime.Serde.ISerializableStruct.Schema => ShapeSchema;

        void Amazon.Runtime.Serde.ISerializableStruct.Write(Amazon.Runtime.Serde.ShapeWriter writer)
        {
            if (IsSetFoo())
            {
                writer.WriteString(ShapeSchema.Member(0), Foo);
            }
            if (IsSetFooMap())
            {
                writer.WriteStringMap(ShapeSchema.Member(1), FooMap);
            }
        }

        void Amazon.Runtime.Serde.ISerializableStruct.ReadMember(int index, Amazon.Runtime.Serde.ShapeReader reader)
        {
            switch (index)
            {
                case 0: Foo = reader.ReadString(ShapeSchema.Member(0)); break;
                case 1: FooMap = reader.ReadMap<string>(ShapeSchema.Member(1)); break;
            }
        }

        internal static readonly Amazon.Runtime.Serde.Internal.OperationSchema OperationSchema = new("HttpPrefixHeaders")
        {
            Service = Amazon.RestJsonProtocol.Internal.AmazonRestJsonProtocolServiceSchema.Service,
            Input = ShapeSchema,
            Output = Amazon.RestJsonProtocol.Model.HttpPrefixHeadersResponse.ShapeSchema,
            Http = new("GET", "/HttpPrefixHeaders"),
        };
    }
}
