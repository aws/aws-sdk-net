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
    /// Container for the parameters to the HttpRequestWithLabelsAndTimestampFormat operation.
    /// The example tests how requests serialize different timestamp formats in the URI path.
    /// </summary>
    public partial class HttpRequestWithLabelsAndTimestampFormatRequest : AmazonRestJsonProtocolRequest, Amazon.Runtime.Serde.ISerializableStruct
    {
        /// <summary>
        /// Gets and sets the property DefaultFormat.
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? DefaultFormat { get; set; }

        /// <summary>
        /// Checks to see if the DefaultFormat property is set.
        /// </summary>
        internal bool IsSetDefaultFormat() => this.DefaultFormat.HasValue;

        /// <summary>
        /// Gets and sets the property MemberDateTime.
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? MemberDateTime { get; set; }

        /// <summary>
        /// Checks to see if the MemberDateTime property is set.
        /// </summary>
        internal bool IsSetMemberDateTime() => this.MemberDateTime.HasValue;

        /// <summary>
        /// Gets and sets the property MemberEpochSeconds.
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? MemberEpochSeconds { get; set; }

        /// <summary>
        /// Checks to see if the MemberEpochSeconds property is set.
        /// </summary>
        internal bool IsSetMemberEpochSeconds() => this.MemberEpochSeconds.HasValue;

        /// <summary>
        /// Gets and sets the property MemberHttpDate.
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? MemberHttpDate { get; set; }

        /// <summary>
        /// Checks to see if the MemberHttpDate property is set.
        /// </summary>
        internal bool IsSetMemberHttpDate() => this.MemberHttpDate.HasValue;

        /// <summary>
        /// Gets and sets the property TargetDateTime.
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? TargetDateTime { get; set; }

        /// <summary>
        /// Checks to see if the TargetDateTime property is set.
        /// </summary>
        internal bool IsSetTargetDateTime() => this.TargetDateTime.HasValue;

        /// <summary>
        /// Gets and sets the property TargetEpochSeconds.
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? TargetEpochSeconds { get; set; }

        /// <summary>
        /// Checks to see if the TargetEpochSeconds property is set.
        /// </summary>
        internal bool IsSetTargetEpochSeconds() => this.TargetEpochSeconds.HasValue;

        /// <summary>
        /// Gets and sets the property TargetHttpDate.
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? TargetHttpDate { get; set; }

        /// <summary>
        /// Checks to see if the TargetHttpDate property is set.
        /// </summary>
        internal bool IsSetTargetHttpDate() => this.TargetHttpDate.HasValue;

        internal static readonly Amazon.Runtime.Serde.Internal.StructureSchema ShapeSchema = new Amazon.Runtime.Serde.Internal.StructureSchema("HttpRequestWithLabelsAndTimestampFormatInput")
        {
            Create = static () => new HttpRequestWithLabelsAndTimestampFormatRequest(),
            Members =
            [
                new("defaultFormat", Amazon.Runtime.Serde.Internal.Prelude.Timestamp) { Required = true, PropertyName = "DefaultFormat", Http = new() { Label = true } },
                new("memberDateTime", Amazon.Runtime.Serde.Internal.Prelude.Timestamp) { Required = true, PropertyName = "MemberDateTime", TimestampFormat = Amazon.Runtime.Serde.TimestampFormat.DateTime, Http = new() { Label = true } },
                new("memberEpochSeconds", Amazon.Runtime.Serde.Internal.Prelude.Timestamp) { Required = true, PropertyName = "MemberEpochSeconds", TimestampFormat = Amazon.Runtime.Serde.TimestampFormat.EpochSeconds, Http = new() { Label = true } },
                new("memberHttpDate", Amazon.Runtime.Serde.Internal.Prelude.Timestamp) { Required = true, PropertyName = "MemberHttpDate", TimestampFormat = Amazon.Runtime.Serde.TimestampFormat.HttpDate, Http = new() { Label = true } },
                new("targetDateTime", Amazon.Runtime.Serde.Internal.Prelude.Timestamp) { Required = true, PropertyName = "TargetDateTime", TimestampFormat = Amazon.Runtime.Serde.TimestampFormat.DateTime, Http = new() { Label = true } },
                new("targetEpochSeconds", Amazon.Runtime.Serde.Internal.Prelude.Timestamp) { Required = true, PropertyName = "TargetEpochSeconds", TimestampFormat = Amazon.Runtime.Serde.TimestampFormat.EpochSeconds, Http = new() { Label = true } },
                new("targetHttpDate", Amazon.Runtime.Serde.Internal.Prelude.Timestamp) { Required = true, PropertyName = "TargetHttpDate", TimestampFormat = Amazon.Runtime.Serde.TimestampFormat.HttpDate, Http = new() { Label = true } },
            ],
        };

        Amazon.Runtime.Serde.Internal.StructureSchema Amazon.Runtime.Serde.ISerializableStruct.Schema => ShapeSchema;

        void Amazon.Runtime.Serde.ISerializableStruct.Write(Amazon.Runtime.Serde.ShapeWriter writer)
        {
            if (IsSetDefaultFormat())
            {
                writer.WriteTimestamp(ShapeSchema.Member(0), DefaultFormat.Value);
            }
            if (IsSetMemberDateTime())
            {
                writer.WriteTimestamp(ShapeSchema.Member(1), MemberDateTime.Value);
            }
            if (IsSetMemberEpochSeconds())
            {
                writer.WriteTimestamp(ShapeSchema.Member(2), MemberEpochSeconds.Value);
            }
            if (IsSetMemberHttpDate())
            {
                writer.WriteTimestamp(ShapeSchema.Member(3), MemberHttpDate.Value);
            }
            if (IsSetTargetDateTime())
            {
                writer.WriteTimestamp(ShapeSchema.Member(4), TargetDateTime.Value);
            }
            if (IsSetTargetEpochSeconds())
            {
                writer.WriteTimestamp(ShapeSchema.Member(5), TargetEpochSeconds.Value);
            }
            if (IsSetTargetHttpDate())
            {
                writer.WriteTimestamp(ShapeSchema.Member(6), TargetHttpDate.Value);
            }
        }

        void Amazon.Runtime.Serde.ISerializableStruct.ReadMember(int index, Amazon.Runtime.Serde.ShapeReader reader)
        {
            switch (index)
            {
                case 0: DefaultFormat = reader.ReadTimestamp(ShapeSchema.Member(0)); break;
                case 1: MemberDateTime = reader.ReadTimestamp(ShapeSchema.Member(1)); break;
                case 2: MemberEpochSeconds = reader.ReadTimestamp(ShapeSchema.Member(2)); break;
                case 3: MemberHttpDate = reader.ReadTimestamp(ShapeSchema.Member(3)); break;
                case 4: TargetDateTime = reader.ReadTimestamp(ShapeSchema.Member(4)); break;
                case 5: TargetEpochSeconds = reader.ReadTimestamp(ShapeSchema.Member(5)); break;
                case 6: TargetHttpDate = reader.ReadTimestamp(ShapeSchema.Member(6)); break;
            }
        }

        internal static readonly Amazon.Runtime.Serde.Internal.OperationSchema OperationSchema = new("HttpRequestWithLabelsAndTimestampFormat")
        {
            Service = Amazon.RestJsonProtocol.Internal.AmazonRestJsonProtocolServiceSchema.Service,
            Input = ShapeSchema,
            Output = Amazon.RestJsonProtocol.Model.HttpRequestWithLabelsAndTimestampFormatResponse.ShapeSchema,
            Http = new("GET", "/HttpRequestWithLabelsAndTimestampFormat/{memberEpochSeconds}/{memberHttpDate}/{memberDateTime}/{defaultFormat}/{targetEpochSeconds}/{targetHttpDate}/{targetDateTime}"),
        };
    }
}
