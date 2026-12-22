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
    /// Container for the parameters to the EndpointWithHostLabelOperation operation.
    /// </summary>
    public partial class EndpointWithHostLabelOperationRequest : AmazonRestJsonProtocolRequest, Amazon.Runtime.Serde.ISerializableStruct, Amazon.Runtime.Serde.Internal.ITraitMemberValues
    {
        /// <summary>
        /// Gets and sets the property Label.
        /// </summary>
        [AWSProperty(Required = true)]
        public string Label { get; set; }

        /// <summary>
        /// Checks to see if the Label property is set.
        /// </summary>
        internal bool IsSetLabel() => this.Label != null;

        internal static readonly Amazon.Runtime.Serde.Internal.StructureSchema ShapeSchema = new Amazon.Runtime.Serde.Internal.StructureSchema("HostLabelInput")
        {
            Create = static () => new EndpointWithHostLabelOperationRequest(),
            Members =
            [
                new("label", Amazon.Runtime.Serde.Internal.Prelude.String) { Required = true, Http = new() { HostLabel = true } },
            ],
        };

        Amazon.Runtime.Serde.Internal.StructureSchema Amazon.Runtime.Serde.ISerializableStruct.Schema => ShapeSchema;

        void Amazon.Runtime.Serde.ISerializableStruct.Write(Amazon.Runtime.Serde.ShapeWriter writer)
        {
            if (IsSetLabel())
            {
                writer.WriteString(ShapeSchema.Member(0), Label);
            }
        }

        void Amazon.Runtime.Serde.ISerializableStruct.ReadMember(int index, Amazon.Runtime.Serde.ShapeReader reader)
        {
            switch (index)
            {
                case 0: Label = reader.ReadString(ShapeSchema.Member(0)); break;
            }
        }

        internal static readonly Amazon.Runtime.Serde.Internal.OperationSchema OperationSchema = new("EndpointWithHostLabelOperation")
        {
            Service = Amazon.RestJsonProtocol.Internal.AmazonRestJsonProtocolServiceSchema.Service,
            Input = ShapeSchema,
            Output = Amazon.RestJsonProtocol.Model.EndpointWithHostLabelOperationResponse.ShapeSchema,
            Http = new("POST", "/EndpointWithHostLabelOperation"),
            HostPrefix = new Amazon.Runtime.Serde.Internal.HostPrefixTrait(literals: ["foo.", "."], labels: [0]),
        };

        string Amazon.Runtime.Serde.Internal.ITraitMemberValues.GetTraitMemberValue(int index)
        {
            switch (index)
            {
                case 0: return Label;
                default: return null;
            }
        }
    }
}
