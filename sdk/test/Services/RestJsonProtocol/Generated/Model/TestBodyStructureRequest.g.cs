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
    /// Container for the parameters to the TestBodyStructure operation. This example operation
    /// serializes a structure in the HTTP body. It should ensure Content-Type: application/json
    /// is used in all requests and that an "empty" body is an empty JSON document ({}).
    /// </summary>
    public partial class TestBodyStructureRequest : AmazonRestJsonProtocolRequest, Amazon.Runtime.Serde.ISerializableStruct
    {
        /// <summary>
        /// Gets and sets the property TestConfig.
        /// </summary>
        public TestConfig TestConfig { get; set; }

        /// <summary>
        /// Checks to see if the TestConfig property is set.
        /// </summary>
        internal bool IsSetTestConfig() => this.TestConfig != null;

        /// <summary>
        /// Gets and sets the property TestId.
        /// </summary>
        public string TestId { get; set; }

        /// <summary>
        /// Checks to see if the TestId property is set.
        /// </summary>
        internal bool IsSetTestId() => this.TestId != null;

        internal static readonly Amazon.Runtime.Serde.Internal.StructureSchema ShapeSchema = new Amazon.Runtime.Serde.Internal.StructureSchema("TestBodyStructureInputOutput")
        {
            Create = static () => new TestBodyStructureRequest(),
            Members =
            [
                new("testConfig", Amazon.RestJsonProtocol.Model.TestConfig.ShapeSchema),
                new("testId", Amazon.Runtime.Serde.Internal.Prelude.String) { Http = new() { Header = "x-amz-test-id" } },
            ],
        };

        Amazon.Runtime.Serde.Internal.StructureSchema Amazon.Runtime.Serde.ISerializableStruct.Schema => ShapeSchema;

        void Amazon.Runtime.Serde.ISerializableStruct.Write(Amazon.Runtime.Serde.ShapeWriter writer)
        {
            if (IsSetTestConfig())
            {
                writer.WriteStruct(ShapeSchema.Member(0), TestConfig);
            }
            if (IsSetTestId())
            {
                writer.WriteString(ShapeSchema.Member(1), TestId);
            }
        }

        void Amazon.Runtime.Serde.ISerializableStruct.ReadMember(int index, Amazon.Runtime.Serde.ShapeReader reader)
        {
            switch (index)
            {
                case 0: TestConfig = reader.ReadStruct<TestConfig>(ShapeSchema.Member(0)); break;
                case 1: TestId = reader.ReadString(ShapeSchema.Member(1)); break;
            }
        }

        internal static readonly Amazon.Runtime.Serde.Internal.OperationSchema OperationSchema = new("TestBodyStructure")
        {
            Service = Amazon.RestJsonProtocol.Internal.AmazonRestJsonProtocolServiceSchema.Service,
            Input = ShapeSchema,
            Output = Amazon.RestJsonProtocol.Model.TestBodyStructureResponse.ShapeSchema,
            Http = new("POST", "/body"),
        };
    }
}
