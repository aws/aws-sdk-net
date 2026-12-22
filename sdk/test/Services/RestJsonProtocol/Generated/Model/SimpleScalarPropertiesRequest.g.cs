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
    /// Container for the parameters to the SimpleScalarProperties operation.
    /// </summary>
    public partial class SimpleScalarPropertiesRequest : AmazonRestJsonProtocolRequest, Amazon.Runtime.Serde.ISerializableStruct
    {
        /// <summary>
        /// Gets and sets the property ByteValue.
        /// </summary>
        public sbyte? ByteValue { get; set; }

        /// <summary>
        /// Checks to see if the ByteValue property is set.
        /// </summary>
        internal bool IsSetByteValue() => this.ByteValue.HasValue;

        /// <summary>
        /// Gets and sets the property DoubleValue.
        /// </summary>
        public double? DoubleValue { get; set; }

        /// <summary>
        /// Checks to see if the DoubleValue property is set.
        /// </summary>
        internal bool IsSetDoubleValue() => this.DoubleValue.HasValue;

        /// <summary>
        /// Gets and sets the property FalseBooleanValue.
        /// </summary>
        public bool? FalseBooleanValue { get; set; }

        /// <summary>
        /// Checks to see if the FalseBooleanValue property is set.
        /// </summary>
        internal bool IsSetFalseBooleanValue() => this.FalseBooleanValue.HasValue;

        /// <summary>
        /// Gets and sets the property FloatValue.
        /// </summary>
        public float? FloatValue { get; set; }

        /// <summary>
        /// Checks to see if the FloatValue property is set.
        /// </summary>
        internal bool IsSetFloatValue() => this.FloatValue.HasValue;

        /// <summary>
        /// Gets and sets the property Foo.
        /// </summary>
        public string Foo { get; set; }

        /// <summary>
        /// Checks to see if the Foo property is set.
        /// </summary>
        internal bool IsSetFoo() => this.Foo != null;

        /// <summary>
        /// Gets and sets the property IntegerValue.
        /// </summary>
        public int? IntegerValue { get; set; }

        /// <summary>
        /// Checks to see if the IntegerValue property is set.
        /// </summary>
        internal bool IsSetIntegerValue() => this.IntegerValue.HasValue;

        /// <summary>
        /// Gets and sets the property LongValue.
        /// </summary>
        public long? LongValue { get; set; }

        /// <summary>
        /// Checks to see if the LongValue property is set.
        /// </summary>
        internal bool IsSetLongValue() => this.LongValue.HasValue;

        /// <summary>
        /// Gets and sets the property ShortValue.
        /// </summary>
        public short? ShortValue { get; set; }

        /// <summary>
        /// Checks to see if the ShortValue property is set.
        /// </summary>
        internal bool IsSetShortValue() => this.ShortValue.HasValue;

        /// <summary>
        /// Gets and sets the property StringValue.
        /// </summary>
        public string StringValue { get; set; }

        /// <summary>
        /// Checks to see if the StringValue property is set.
        /// </summary>
        internal bool IsSetStringValue() => this.StringValue != null;

        /// <summary>
        /// Gets and sets the property TrueBooleanValue.
        /// </summary>
        public bool? TrueBooleanValue { get; set; }

        /// <summary>
        /// Checks to see if the TrueBooleanValue property is set.
        /// </summary>
        internal bool IsSetTrueBooleanValue() => this.TrueBooleanValue.HasValue;

        internal static readonly Amazon.Runtime.Serde.Internal.StructureSchema ShapeSchema = new Amazon.Runtime.Serde.Internal.StructureSchema("SimpleScalarPropertiesInputOutput")
        {
            Create = static () => new SimpleScalarPropertiesRequest(),
            Members =
            [
                new("byteValue", Amazon.Runtime.Serde.Internal.Prelude.Byte),
                new("doubleValue", Amazon.Runtime.Serde.Internal.Prelude.Double) { Json = new() { Name = "DoubleDribble" } },
                new("falseBooleanValue", Amazon.Runtime.Serde.Internal.Prelude.Boolean),
                new("floatValue", Amazon.Runtime.Serde.Internal.Prelude.Float),
                new("foo", Amazon.Runtime.Serde.Internal.Prelude.String) { Http = new() { Header = "X-Foo" } },
                new("integerValue", Amazon.Runtime.Serde.Internal.Prelude.Integer),
                new("longValue", Amazon.Runtime.Serde.Internal.Prelude.Long),
                new("shortValue", Amazon.Runtime.Serde.Internal.Prelude.Short),
                new("stringValue", Amazon.Runtime.Serde.Internal.Prelude.String),
                new("trueBooleanValue", Amazon.Runtime.Serde.Internal.Prelude.Boolean),
            ],
        };

        Amazon.Runtime.Serde.Internal.StructureSchema Amazon.Runtime.Serde.ISerializableStruct.Schema => ShapeSchema;

        void Amazon.Runtime.Serde.ISerializableStruct.Write(Amazon.Runtime.Serde.ShapeWriter writer)
        {
            if (IsSetByteValue())
            {
                writer.WriteByte(ShapeSchema.Member(0), ByteValue.Value);
            }
            if (IsSetDoubleValue())
            {
                writer.WriteDouble(ShapeSchema.Member(1), DoubleValue.Value);
            }
            if (IsSetFalseBooleanValue())
            {
                writer.WriteBoolean(ShapeSchema.Member(2), FalseBooleanValue.Value);
            }
            if (IsSetFloatValue())
            {
                writer.WriteFloat(ShapeSchema.Member(3), FloatValue.Value);
            }
            if (IsSetFoo())
            {
                writer.WriteString(ShapeSchema.Member(4), Foo);
            }
            if (IsSetIntegerValue())
            {
                writer.WriteInteger(ShapeSchema.Member(5), IntegerValue.Value);
            }
            if (IsSetLongValue())
            {
                writer.WriteLong(ShapeSchema.Member(6), LongValue.Value);
            }
            if (IsSetShortValue())
            {
                writer.WriteShort(ShapeSchema.Member(7), ShortValue.Value);
            }
            if (IsSetStringValue())
            {
                writer.WriteString(ShapeSchema.Member(8), StringValue);
            }
            if (IsSetTrueBooleanValue())
            {
                writer.WriteBoolean(ShapeSchema.Member(9), TrueBooleanValue.Value);
            }
        }

        void Amazon.Runtime.Serde.ISerializableStruct.ReadMember(int index, Amazon.Runtime.Serde.ShapeReader reader)
        {
            switch (index)
            {
                case 0: ByteValue = reader.ReadByte(ShapeSchema.Member(0)); break;
                case 1: DoubleValue = reader.ReadDouble(ShapeSchema.Member(1)); break;
                case 2: FalseBooleanValue = reader.ReadBoolean(ShapeSchema.Member(2)); break;
                case 3: FloatValue = reader.ReadFloat(ShapeSchema.Member(3)); break;
                case 4: Foo = reader.ReadString(ShapeSchema.Member(4)); break;
                case 5: IntegerValue = reader.ReadInteger(ShapeSchema.Member(5)); break;
                case 6: LongValue = reader.ReadLong(ShapeSchema.Member(6)); break;
                case 7: ShortValue = reader.ReadShort(ShapeSchema.Member(7)); break;
                case 8: StringValue = reader.ReadString(ShapeSchema.Member(8)); break;
                case 9: TrueBooleanValue = reader.ReadBoolean(ShapeSchema.Member(9)); break;
            }
        }

        internal static readonly Amazon.Runtime.Serde.Internal.OperationSchema OperationSchema = new("SimpleScalarProperties")
        {
            Service = Amazon.RestJsonProtocol.Internal.AmazonRestJsonProtocolServiceSchema.Service,
            Input = ShapeSchema,
            Output = Amazon.RestJsonProtocol.Model.SimpleScalarPropertiesResponse.ShapeSchema,
            Http = new("PUT", "/SimpleScalarProperties"),
        };
    }
}
