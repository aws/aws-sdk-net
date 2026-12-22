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
    /// </summary>
    public partial class HeadersEvent : Amazon.Runtime.EventStreams.IEventStreamEvent, Amazon.Runtime.Serde.ISerializableStruct
    {
        /// <summary>
        /// Gets and sets the property BlobHeader.
        /// </summary>
        public MemoryStream BlobHeader { get; set; }

        /// <summary>
        /// Checks to see if the BlobHeader property is set.
        /// </summary>
        internal bool IsSetBlobHeader() => this.BlobHeader != null;

        /// <summary>
        /// Gets and sets the property BooleanHeader.
        /// </summary>
        public bool? BooleanHeader { get; set; }

        /// <summary>
        /// Checks to see if the BooleanHeader property is set.
        /// </summary>
        internal bool IsSetBooleanHeader() => this.BooleanHeader.HasValue;

        /// <summary>
        /// Gets and sets the property ByteHeader.
        /// </summary>
        public sbyte? ByteHeader { get; set; }

        /// <summary>
        /// Checks to see if the ByteHeader property is set.
        /// </summary>
        internal bool IsSetByteHeader() => this.ByteHeader.HasValue;

        /// <summary>
        /// Gets and sets the property IntHeader.
        /// </summary>
        public int? IntHeader { get; set; }

        /// <summary>
        /// Checks to see if the IntHeader property is set.
        /// </summary>
        internal bool IsSetIntHeader() => this.IntHeader.HasValue;

        /// <summary>
        /// Gets and sets the property LongHeader.
        /// </summary>
        public long? LongHeader { get; set; }

        /// <summary>
        /// Checks to see if the LongHeader property is set.
        /// </summary>
        internal bool IsSetLongHeader() => this.LongHeader.HasValue;

        /// <summary>
        /// Gets and sets the property ShortHeader.
        /// </summary>
        public short? ShortHeader { get; set; }

        /// <summary>
        /// Checks to see if the ShortHeader property is set.
        /// </summary>
        internal bool IsSetShortHeader() => this.ShortHeader.HasValue;

        /// <summary>
        /// Gets and sets the property StringHeader.
        /// </summary>
        public string StringHeader { get; set; }

        /// <summary>
        /// Checks to see if the StringHeader property is set.
        /// </summary>
        internal bool IsSetStringHeader() => this.StringHeader != null;

        /// <summary>
        /// Gets and sets the property TimestampHeader.
        /// </summary>
        public DateTime? TimestampHeader { get; set; }

        /// <summary>
        /// Checks to see if the TimestampHeader property is set.
        /// </summary>
        internal bool IsSetTimestampHeader() => this.TimestampHeader.HasValue;

        internal static readonly Amazon.Runtime.Serde.Internal.StructureSchema ShapeSchema = new Amazon.Runtime.Serde.Internal.StructureSchema("HeadersEvent")
        {
            Create = static () => new HeadersEvent(),
            Members =
            [
                new("blobHeader", Amazon.Runtime.Serde.Internal.Prelude.Blob),
                new("booleanHeader", Amazon.Runtime.Serde.Internal.Prelude.Boolean),
                new("byteHeader", Amazon.Runtime.Serde.Internal.Prelude.Byte),
                new("intHeader", Amazon.Runtime.Serde.Internal.Prelude.Integer),
                new("longHeader", Amazon.Runtime.Serde.Internal.Prelude.Long),
                new("shortHeader", Amazon.Runtime.Serde.Internal.Prelude.Short),
                new("stringHeader", Amazon.Runtime.Serde.Internal.Prelude.String),
                new("timestampHeader", Amazon.Runtime.Serde.Internal.Prelude.Timestamp) { TimestampFormat = Amazon.Runtime.Serde.TimestampFormat.DateTime },
            ],
        };

        Amazon.Runtime.Serde.Internal.StructureSchema Amazon.Runtime.Serde.ISerializableStruct.Schema => ShapeSchema;

        void Amazon.Runtime.Serde.ISerializableStruct.Write(Amazon.Runtime.Serde.ShapeWriter writer)
        {
            if (IsSetBlobHeader())
            {
                writer.WriteBlob(ShapeSchema.Member(0), BlobHeader);
            }
            if (IsSetBooleanHeader())
            {
                writer.WriteBoolean(ShapeSchema.Member(1), BooleanHeader.Value);
            }
            if (IsSetByteHeader())
            {
                writer.WriteByte(ShapeSchema.Member(2), ByteHeader.Value);
            }
            if (IsSetIntHeader())
            {
                writer.WriteInteger(ShapeSchema.Member(3), IntHeader.Value);
            }
            if (IsSetLongHeader())
            {
                writer.WriteLong(ShapeSchema.Member(4), LongHeader.Value);
            }
            if (IsSetShortHeader())
            {
                writer.WriteShort(ShapeSchema.Member(5), ShortHeader.Value);
            }
            if (IsSetStringHeader())
            {
                writer.WriteString(ShapeSchema.Member(6), StringHeader);
            }
            if (IsSetTimestampHeader())
            {
                writer.WriteTimestamp(ShapeSchema.Member(7), TimestampHeader.Value);
            }
        }

        void Amazon.Runtime.Serde.ISerializableStruct.ReadMember(int index, Amazon.Runtime.Serde.ShapeReader reader)
        {
            switch (index)
            {
                case 0: BlobHeader = reader.ReadBlob(ShapeSchema.Member(0)); break;
                case 1: BooleanHeader = reader.ReadBoolean(ShapeSchema.Member(1)); break;
                case 2: ByteHeader = reader.ReadByte(ShapeSchema.Member(2)); break;
                case 3: IntHeader = reader.ReadInteger(ShapeSchema.Member(3)); break;
                case 4: LongHeader = reader.ReadLong(ShapeSchema.Member(4)); break;
                case 5: ShortHeader = reader.ReadShort(ShapeSchema.Member(5)); break;
                case 6: StringHeader = reader.ReadString(ShapeSchema.Member(6)); break;
                case 7: TimestampHeader = reader.ReadTimestamp(ShapeSchema.Member(7)); break;
            }
        }
    }
}
