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
    /// Container for the parameters to the QueryParamsAsStringListMap operation.
    /// </summary>
    public partial class QueryParamsAsStringListMapRequest : AmazonRestJsonProtocolRequest, Amazon.Runtime.Serde.ISerializableStruct
    {
        /// <summary>
        /// Gets and sets the property Foo.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public Dictionary<string, List<string>> Foo { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, List<string>>() : null;

        /// <summary>
        /// Checks to see if the Foo property is set.
        /// </summary>
        internal bool IsSetFoo() => this.Foo != null && (this.Foo.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Qux.
        /// </summary>
        public string Qux { get; set; }

        /// <summary>
        /// Checks to see if the Qux property is set.
        /// </summary>
        internal bool IsSetQux() => this.Qux != null;

        internal static readonly Amazon.Runtime.Serde.Internal.StructureSchema ShapeSchema = new Amazon.Runtime.Serde.Internal.StructureSchema("QueryParamsAsStringListMapInput")
        {
            Create = static () => new QueryParamsAsStringListMapRequest(),
            Members =
            [
                new("foo", new Amazon.Runtime.Serde.Internal.MapSchema<List<string>>("StringListMap", new Amazon.Runtime.Serde.Internal.ListSchema<string>("StringList", Amazon.Runtime.Serde.Internal.Prelude.String))) { Http = new() { QueryParams = true } },
                new("qux", Amazon.Runtime.Serde.Internal.Prelude.String) { Http = new() { Query = "corge" } },
            ],
        };

        Amazon.Runtime.Serde.Internal.StructureSchema Amazon.Runtime.Serde.ISerializableStruct.Schema => ShapeSchema;

        void Amazon.Runtime.Serde.ISerializableStruct.Write(Amazon.Runtime.Serde.ShapeWriter writer)
        {
            if (IsSetFoo())
            {
                var value0 = ShapeSchema.Member(0).MapValue;
                writer.WriteStartMap(ShapeSchema.Member(0), Foo.Count);
                foreach (var entry0 in Foo)
                {
                    writer.WriteKey(entry0.Key);
                    writer.WriteStringList(value0, entry0.Value);
                }
                writer.WriteEndMap();
            }
            if (IsSetQux())
            {
                writer.WriteString(ShapeSchema.Member(1), Qux);
            }
        }

        void Amazon.Runtime.Serde.ISerializableStruct.ReadMember(int index, Amazon.Runtime.Serde.ShapeReader reader)
        {
            switch (index)
            {
                case 0: Foo = reader.ReadMap<List<string>>(ShapeSchema.Member(0)); break;
                case 1: Qux = reader.ReadString(ShapeSchema.Member(1)); break;
            }
        }

        internal static readonly Amazon.Runtime.Serde.Internal.OperationSchema OperationSchema = new("QueryParamsAsStringListMap")
        {
            Service = Amazon.RestJsonProtocol.Internal.AmazonRestJsonProtocolServiceSchema.Service,
            Input = ShapeSchema,
            Output = Amazon.RestJsonProtocol.Model.QueryParamsAsStringListMapResponse.ShapeSchema,
            Http = new("POST", "/StringListMap"),
        };
    }
}
