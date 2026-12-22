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
    /// Container for the parameters to the HttpRequestWithFloatLabels operation.
    /// </summary>
    public partial class HttpRequestWithFloatLabelsRequest : AmazonRestJsonProtocolRequest, Amazon.Runtime.Serde.ISerializableStruct
    {
        /// <summary>
        /// Gets and sets the property Double.
        /// </summary>
        [AWSProperty(Required = true)]
        public double? Double { get; set; }

        /// <summary>
        /// Checks to see if the Double property is set.
        /// </summary>
        internal bool IsSetDouble() => this.Double.HasValue;

        /// <summary>
        /// Gets and sets the property Float.
        /// </summary>
        [AWSProperty(Required = true)]
        public float? Float { get; set; }

        /// <summary>
        /// Checks to see if the Float property is set.
        /// </summary>
        internal bool IsSetFloat() => this.Float.HasValue;

        internal static readonly Amazon.Runtime.Serde.Internal.StructureSchema ShapeSchema = new Amazon.Runtime.Serde.Internal.StructureSchema("HttpRequestWithFloatLabelsInput")
        {
            Create = static () => new HttpRequestWithFloatLabelsRequest(),
            Members =
            [
                new("double", Amazon.Runtime.Serde.Internal.Prelude.Double) { Required = true, PropertyName = "Double", Http = new() { Label = true } },
                new("float", Amazon.Runtime.Serde.Internal.Prelude.Float) { Required = true, PropertyName = "Float", Http = new() { Label = true } },
            ],
        };

        Amazon.Runtime.Serde.Internal.StructureSchema Amazon.Runtime.Serde.ISerializableStruct.Schema => ShapeSchema;

        void Amazon.Runtime.Serde.ISerializableStruct.Write(Amazon.Runtime.Serde.ShapeWriter writer)
        {
            if (IsSetDouble())
            {
                writer.WriteDouble(ShapeSchema.Member(0), Double.Value);
            }
            if (IsSetFloat())
            {
                writer.WriteFloat(ShapeSchema.Member(1), Float.Value);
            }
        }

        void Amazon.Runtime.Serde.ISerializableStruct.ReadMember(int index, Amazon.Runtime.Serde.ShapeReader reader)
        {
            switch (index)
            {
                case 0: Double = reader.ReadDouble(ShapeSchema.Member(0)); break;
                case 1: Float = reader.ReadFloat(ShapeSchema.Member(1)); break;
            }
        }

        internal static readonly Amazon.Runtime.Serde.Internal.OperationSchema OperationSchema = new("HttpRequestWithFloatLabels")
        {
            Service = Amazon.RestJsonProtocol.Internal.AmazonRestJsonProtocolServiceSchema.Service,
            Input = ShapeSchema,
            Output = Amazon.RestJsonProtocol.Model.HttpRequestWithFloatLabelsResponse.ShapeSchema,
            Http = new("GET", "/FloatHttpLabels/{float}/{double}"),
        };
    }
}
