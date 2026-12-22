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
    /// Container for the parameters to the JsonTimestamps operation. This tests how timestamps
    /// are serialized, including using the default format of date-time and various @timestampFormat
    /// trait values.
    /// </summary>
    public partial class JsonTimestampsRequest : AmazonRestJsonProtocolRequest, Amazon.Runtime.Serde.ISerializableStruct
    {
        /// <summary>
        /// Gets and sets the property DateTime.
        /// </summary>
        public DateTime? DateTime { get; set; }

        /// <summary>
        /// Checks to see if the DateTime property is set.
        /// </summary>
        internal bool IsSetDateTime() => this.DateTime.HasValue;

        /// <summary>
        /// Gets and sets the property DateTimeOnTarget.
        /// </summary>
        public DateTime? DateTimeOnTarget { get; set; }

        /// <summary>
        /// Checks to see if the DateTimeOnTarget property is set.
        /// </summary>
        internal bool IsSetDateTimeOnTarget() => this.DateTimeOnTarget.HasValue;

        /// <summary>
        /// Gets and sets the property EpochSeconds.
        /// </summary>
        public DateTime? EpochSeconds { get; set; }

        /// <summary>
        /// Checks to see if the EpochSeconds property is set.
        /// </summary>
        internal bool IsSetEpochSeconds() => this.EpochSeconds.HasValue;

        /// <summary>
        /// Gets and sets the property EpochSecondsOnTarget.
        /// </summary>
        public DateTime? EpochSecondsOnTarget { get; set; }

        /// <summary>
        /// Checks to see if the EpochSecondsOnTarget property is set.
        /// </summary>
        internal bool IsSetEpochSecondsOnTarget() => this.EpochSecondsOnTarget.HasValue;

        /// <summary>
        /// Gets and sets the property HttpDate.
        /// </summary>
        public DateTime? HttpDate { get; set; }

        /// <summary>
        /// Checks to see if the HttpDate property is set.
        /// </summary>
        internal bool IsSetHttpDate() => this.HttpDate.HasValue;

        /// <summary>
        /// Gets and sets the property HttpDateOnTarget.
        /// </summary>
        public DateTime? HttpDateOnTarget { get; set; }

        /// <summary>
        /// Checks to see if the HttpDateOnTarget property is set.
        /// </summary>
        internal bool IsSetHttpDateOnTarget() => this.HttpDateOnTarget.HasValue;

        /// <summary>
        /// Gets and sets the property Normal.
        /// </summary>
        public DateTime? Normal { get; set; }

        /// <summary>
        /// Checks to see if the Normal property is set.
        /// </summary>
        internal bool IsSetNormal() => this.Normal.HasValue;

        internal static readonly Amazon.Runtime.Serde.Internal.StructureSchema ShapeSchema = new Amazon.Runtime.Serde.Internal.StructureSchema("JsonTimestampsInputOutput")
        {
            Create = static () => new JsonTimestampsRequest(),
            Members =
            [
                new("dateTime", Amazon.Runtime.Serde.Internal.Prelude.Timestamp) { TimestampFormat = Amazon.Runtime.Serde.TimestampFormat.DateTime },
                new("dateTimeOnTarget", Amazon.Runtime.Serde.Internal.Prelude.Timestamp) { TimestampFormat = Amazon.Runtime.Serde.TimestampFormat.DateTime },
                new("epochSeconds", Amazon.Runtime.Serde.Internal.Prelude.Timestamp) { TimestampFormat = Amazon.Runtime.Serde.TimestampFormat.EpochSeconds },
                new("epochSecondsOnTarget", Amazon.Runtime.Serde.Internal.Prelude.Timestamp) { TimestampFormat = Amazon.Runtime.Serde.TimestampFormat.EpochSeconds },
                new("httpDate", Amazon.Runtime.Serde.Internal.Prelude.Timestamp) { TimestampFormat = Amazon.Runtime.Serde.TimestampFormat.HttpDate },
                new("httpDateOnTarget", Amazon.Runtime.Serde.Internal.Prelude.Timestamp) { TimestampFormat = Amazon.Runtime.Serde.TimestampFormat.HttpDate },
                new("normal", Amazon.Runtime.Serde.Internal.Prelude.Timestamp),
            ],
        };

        Amazon.Runtime.Serde.Internal.StructureSchema Amazon.Runtime.Serde.ISerializableStruct.Schema => ShapeSchema;

        void Amazon.Runtime.Serde.ISerializableStruct.Write(Amazon.Runtime.Serde.ShapeWriter writer)
        {
            if (IsSetDateTime())
            {
                writer.WriteTimestamp(ShapeSchema.Member(0), DateTime.Value);
            }
            if (IsSetDateTimeOnTarget())
            {
                writer.WriteTimestamp(ShapeSchema.Member(1), DateTimeOnTarget.Value);
            }
            if (IsSetEpochSeconds())
            {
                writer.WriteTimestamp(ShapeSchema.Member(2), EpochSeconds.Value);
            }
            if (IsSetEpochSecondsOnTarget())
            {
                writer.WriteTimestamp(ShapeSchema.Member(3), EpochSecondsOnTarget.Value);
            }
            if (IsSetHttpDate())
            {
                writer.WriteTimestamp(ShapeSchema.Member(4), HttpDate.Value);
            }
            if (IsSetHttpDateOnTarget())
            {
                writer.WriteTimestamp(ShapeSchema.Member(5), HttpDateOnTarget.Value);
            }
            if (IsSetNormal())
            {
                writer.WriteTimestamp(ShapeSchema.Member(6), Normal.Value);
            }
        }

        void Amazon.Runtime.Serde.ISerializableStruct.ReadMember(int index, Amazon.Runtime.Serde.ShapeReader reader)
        {
            switch (index)
            {
                case 0: DateTime = reader.ReadTimestamp(ShapeSchema.Member(0)); break;
                case 1: DateTimeOnTarget = reader.ReadTimestamp(ShapeSchema.Member(1)); break;
                case 2: EpochSeconds = reader.ReadTimestamp(ShapeSchema.Member(2)); break;
                case 3: EpochSecondsOnTarget = reader.ReadTimestamp(ShapeSchema.Member(3)); break;
                case 4: HttpDate = reader.ReadTimestamp(ShapeSchema.Member(4)); break;
                case 5: HttpDateOnTarget = reader.ReadTimestamp(ShapeSchema.Member(5)); break;
                case 6: Normal = reader.ReadTimestamp(ShapeSchema.Member(6)); break;
            }
        }

        internal static readonly Amazon.Runtime.Serde.Internal.OperationSchema OperationSchema = new("JsonTimestamps")
        {
            Service = Amazon.RestJsonProtocol.Internal.AmazonRestJsonProtocolServiceSchema.Service,
            Input = ShapeSchema,
            Output = Amazon.RestJsonProtocol.Model.JsonTimestampsResponse.ShapeSchema,
            Http = new("POST", "/JsonTimestamps"),
        };
    }
}
