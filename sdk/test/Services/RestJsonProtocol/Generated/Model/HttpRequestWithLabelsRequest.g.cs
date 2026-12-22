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
    /// Container for the parameters to the HttpRequestWithLabels operation. The example tests
    /// how requests are serialized when there's no input payload but there are HTTP labels.
    /// </summary>
    public partial class HttpRequestWithLabelsRequest : AmazonRestJsonProtocolRequest, Amazon.Runtime.Serde.ISerializableStruct
    {
        /// <summary>
        /// Gets and sets the property Boolean. Serialized in the path as true or false.
        /// </summary>
        [AWSProperty(Required = true)]
        public bool? Boolean { get; set; }

        /// <summary>
        /// Checks to see if the Boolean property is set.
        /// </summary>
        internal bool IsSetBoolean() => this.Boolean.HasValue;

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

        /// <summary>
        /// Gets and sets the property Integer.
        /// </summary>
        [AWSProperty(Required = true)]
        public int? Integer { get; set; }

        /// <summary>
        /// Checks to see if the Integer property is set.
        /// </summary>
        internal bool IsSetInteger() => this.Integer.HasValue;

        /// <summary>
        /// Gets and sets the property Long.
        /// </summary>
        [AWSProperty(Required = true)]
        public long? Long { get; set; }

        /// <summary>
        /// Checks to see if the Long property is set.
        /// </summary>
        internal bool IsSetLong() => this.Long.HasValue;

        /// <summary>
        /// Gets and sets the property Short.
        /// </summary>
        [AWSProperty(Required = true)]
        public short? Short { get; set; }

        /// <summary>
        /// Checks to see if the Short property is set.
        /// </summary>
        internal bool IsSetShort() => this.Short.HasValue;

        /// <summary>
        /// Gets and sets the property String.
        /// </summary>
        [AWSProperty(Required = true)]
        public string String { get; set; }

        /// <summary>
        /// Checks to see if the String property is set.
        /// </summary>
        internal bool IsSetString() => this.String != null;

        /// <summary>
        /// Gets and sets the property Timestamp. Note that this member has no format, so it's
        /// serialized as an RFC 3399 date-time.
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? Timestamp { get; set; }

        /// <summary>
        /// Checks to see if the Timestamp property is set.
        /// </summary>
        internal bool IsSetTimestamp() => this.Timestamp.HasValue;

        internal static readonly Amazon.Runtime.Serde.Internal.StructureSchema ShapeSchema = new Amazon.Runtime.Serde.Internal.StructureSchema("HttpRequestWithLabelsInput")
        {
            Create = static () => new HttpRequestWithLabelsRequest(),
            Members =
            [
                new("boolean", Amazon.Runtime.Serde.Internal.Prelude.Boolean) { Required = true, PropertyName = "Boolean", Http = new() { Label = true } },
                new("double", Amazon.Runtime.Serde.Internal.Prelude.Double) { Required = true, PropertyName = "Double", Http = new() { Label = true } },
                new("float", Amazon.Runtime.Serde.Internal.Prelude.Float) { Required = true, PropertyName = "Float", Http = new() { Label = true } },
                new("integer", Amazon.Runtime.Serde.Internal.Prelude.Integer) { Required = true, PropertyName = "Integer", Http = new() { Label = true } },
                new("long", Amazon.Runtime.Serde.Internal.Prelude.Long) { Required = true, PropertyName = "Long", Http = new() { Label = true } },
                new("short", Amazon.Runtime.Serde.Internal.Prelude.Short) { Required = true, PropertyName = "Short", Http = new() { Label = true } },
                new("string", Amazon.Runtime.Serde.Internal.Prelude.String) { Required = true, PropertyName = "String", Http = new() { Label = true } },
                new("timestamp", Amazon.Runtime.Serde.Internal.Prelude.Timestamp) { Required = true, PropertyName = "Timestamp", Http = new() { Label = true } },
            ],
        };

        Amazon.Runtime.Serde.Internal.StructureSchema Amazon.Runtime.Serde.ISerializableStruct.Schema => ShapeSchema;

        void Amazon.Runtime.Serde.ISerializableStruct.Write(Amazon.Runtime.Serde.ShapeWriter writer)
        {
            if (IsSetBoolean())
            {
                writer.WriteBoolean(ShapeSchema.Member(0), Boolean.Value);
            }
            if (IsSetDouble())
            {
                writer.WriteDouble(ShapeSchema.Member(1), Double.Value);
            }
            if (IsSetFloat())
            {
                writer.WriteFloat(ShapeSchema.Member(2), Float.Value);
            }
            if (IsSetInteger())
            {
                writer.WriteInteger(ShapeSchema.Member(3), Integer.Value);
            }
            if (IsSetLong())
            {
                writer.WriteLong(ShapeSchema.Member(4), Long.Value);
            }
            if (IsSetShort())
            {
                writer.WriteShort(ShapeSchema.Member(5), Short.Value);
            }
            if (IsSetString())
            {
                writer.WriteString(ShapeSchema.Member(6), String);
            }
            if (IsSetTimestamp())
            {
                writer.WriteTimestamp(ShapeSchema.Member(7), Timestamp.Value);
            }
        }

        void Amazon.Runtime.Serde.ISerializableStruct.ReadMember(int index, Amazon.Runtime.Serde.ShapeReader reader)
        {
            switch (index)
            {
                case 0: Boolean = reader.ReadBoolean(ShapeSchema.Member(0)); break;
                case 1: Double = reader.ReadDouble(ShapeSchema.Member(1)); break;
                case 2: Float = reader.ReadFloat(ShapeSchema.Member(2)); break;
                case 3: Integer = reader.ReadInteger(ShapeSchema.Member(3)); break;
                case 4: Long = reader.ReadLong(ShapeSchema.Member(4)); break;
                case 5: Short = reader.ReadShort(ShapeSchema.Member(5)); break;
                case 6: String = reader.ReadString(ShapeSchema.Member(6)); break;
                case 7: Timestamp = reader.ReadTimestamp(ShapeSchema.Member(7)); break;
            }
        }

        internal static readonly Amazon.Runtime.Serde.Internal.OperationSchema OperationSchema = new("HttpRequestWithLabels")
        {
            Service = Amazon.RestJsonProtocol.Internal.AmazonRestJsonProtocolServiceSchema.Service,
            Input = ShapeSchema,
            Output = Amazon.RestJsonProtocol.Model.HttpRequestWithLabelsResponse.ShapeSchema,
            Http = new("GET", "/HttpRequestWithLabels/{string}/{short}/{integer}/{long}/{float}/{double}/{boolean}/{timestamp}"),
        };
    }
}
