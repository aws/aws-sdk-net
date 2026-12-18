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
    /// Container for the parameters to the SimpleScalarProperties operation.
    /// </summary>
    public partial class SimpleScalarPropertiesRequest : AmazonJsonProtocolRequest, Amazon.Runtime.Serde.ISerializableStruct
    {
        /// <summary>
        /// Gets and sets the property DoubleValue.
        /// </summary>
        public double? DoubleValue { get; set; }

        /// <summary>
        /// Checks to see if the DoubleValue property is set.
        /// </summary>
        internal bool IsSetDoubleValue() => this.DoubleValue.HasValue;

        /// <summary>
        /// Gets and sets the property FloatValue.
        /// </summary>
        public float? FloatValue { get; set; }

        /// <summary>
        /// Checks to see if the FloatValue property is set.
        /// </summary>
        internal bool IsSetFloatValue() => this.FloatValue.HasValue;

        internal static readonly Amazon.Runtime.Serde.Internal.StructureSchema ShapeSchema = new Amazon.Runtime.Serde.Internal.StructureSchema("SimpleScalarPropertiesInputOutput")
        {
            Create = static () => new SimpleScalarPropertiesRequest(),
            Members =
            [
                new("doubleValue", Amazon.Runtime.Serde.Internal.Prelude.Double),
                new("floatValue", Amazon.Runtime.Serde.Internal.Prelude.Float),
            ],
        };

        Amazon.Runtime.Serde.Internal.StructureSchema Amazon.Runtime.Serde.ISerializableStruct.Schema => ShapeSchema;

        void Amazon.Runtime.Serde.ISerializableStruct.Write(Amazon.Runtime.Serde.ShapeWriter writer)
        {
            if (IsSetDoubleValue())
            {
                writer.WriteDouble(ShapeSchema.Member(0), DoubleValue.Value);
            }
            if (IsSetFloatValue())
            {
                writer.WriteFloat(ShapeSchema.Member(1), FloatValue.Value);
            }
        }

        void Amazon.Runtime.Serde.ISerializableStruct.ReadMember(int index, Amazon.Runtime.Serde.ShapeReader reader)
        {
            switch (index)
            {
                case 0: DoubleValue = reader.ReadDouble(ShapeSchema.Member(0)); break;
                case 1: FloatValue = reader.ReadFloat(ShapeSchema.Member(1)); break;
            }
        }

        internal static readonly Amazon.Runtime.Serde.Internal.OperationSchema OperationSchema = new("SimpleScalarProperties")
        {
            Service = Amazon.JsonProtocol.Internal.AmazonJsonProtocolServiceSchema.Service,
            Input = ShapeSchema,
            Output = Amazon.JsonProtocol.Model.SimpleScalarPropertiesResponse.ShapeSchema,
        };
    }
}
