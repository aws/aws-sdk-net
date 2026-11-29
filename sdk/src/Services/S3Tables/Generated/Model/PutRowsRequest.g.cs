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

namespace Amazon.S3Tables.Model
{
    /// <summary>
    /// Container for the parameters to the PutRows operation. The <c>PutRows</c> operation
    /// writes rows to a channel of a table in Amazon S3 Tables, so that you can stream data
    /// into the table. <para> The following limits apply to each request: </para> <ul> <li>
    /// <para> The maximum payload size is 50 MiB (52,428,800 bytes). If the payload is larger,
    /// the request fails with a <c>BadRequestException</c> error. </para> </li> <li> <para>
    /// The maximum number of rows in a payload is 500,000. If the payload contains more rows,
    /// the request fails with a <c>BadRequestException</c> error. </para> </li> <li> <para>
    /// Only the <c>default</c> channel is supported. If you specify any other <c>channelId</c>,
    /// the request fails with a <c>BadRequestException</c> error. </para> </li> </ul> <para>
    /// You can gzip-compress the request body and set <c>Content-Encoding: gzip</c>. The
    /// 50 MiB limit applies to the request body and, if the body is compressed, also to the
    /// decompressed body. The data decoded from the payload is also limited to 50 MiB. </para>
    /// <para> To send Avro, set <c>payloadFormat</c> to <c>AVRO</c>. The payload of each
    /// request must be a single Apache Avro Object Container File (OCF) with at least one
    /// row. To write more files, send a separate request for each one. Each field of the
    /// writer schema must match a column of the table. The row limit counts the rows in the
    /// file. </para> <dl> <dt>Permissions</dt> <dd> <para> To use this operation, you must
    /// have all of the following permissions on the table. Amazon S3 Tables doesn't have
    /// a separate <c>s3tables:PutRows</c> permission. </para> <ul> <li> <para> <c>s3tables:GetTableData</c>
    /// </para> </li> <li> <para> <c>s3tables:PutTableData</c> </para> </li> <li> <para> <c>s3tables:GetTableMetadataLocation</c>
    /// </para> </li> <li> <para> <c>s3tables:UpdateTableMetadataLocation</c> </para> </li>
    /// </ul> </dd> </dl>
    /// </summary>
    public partial class PutRowsRequest : AmazonS3TablesRequest
    {
        /// <summary>
        /// Gets and sets the property ChannelId. 
        /// <para>
        /// The identifier of the channel to write rows to. If you don't specify a channel, the
        /// operation uses <c>default</c>. Only <c>default</c> is supported.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string ChannelId { get; set; }

        /// <summary>
        /// Checks to see if the ChannelId property is set.
        /// </summary>
        internal bool IsSetChannelId() => this.ChannelId != null;

        /// <summary>
        /// Gets and sets the property ChecksumAlgorithm. 
        /// <para>
        /// (Optional) The algorithm to use to calculate the checksum of the payload. Each <c>PutRows</c>
        /// request must include a payload checksum. If you use an AWS SDK, the SDK calculates
        /// the checksum for you. If the checksum doesn't match the payload, the request fails
        /// with a <c>BadRequestException</c> error.
        /// </para>
        /// </summary>
        public ChecksumAlgorithm ChecksumAlgorithm { get; set; }

        /// <summary>
        /// Checks to see if the ChecksumAlgorithm property is set.
        /// </summary>
        internal bool IsSetChecksumAlgorithm() => this.ChecksumAlgorithm != null;

        /// <summary>
        /// Gets and sets the property Payload. 
        /// <para>
        /// The rows to write, encoded in the format that you specify in <c>payloadFormat</c>.
        /// The maximum payload size is 50 MiB (52,428,800 bytes), and the maximum number of rows
        /// is 500,000.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public MemoryStream Payload { get; set; }

        /// <summary>
        /// Checks to see if the Payload property is set.
        /// </summary>
        internal bool IsSetPayload() => this.Payload != null;

        /// <summary>
        /// Gets and sets the property PayloadFormat. 
        /// <para>
        /// Specifies the format of the rows in <c>payload</c>. The following values are valid:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>JSON</c> – Newline-delimited JSON: each row is one JSON object on its own line.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>AVRO</c> – Apache Avro data in the Object Container File (OCF) format. Other Avro
        /// encodings, such as single-object encoding or Avro data without the container, aren't
        /// accepted. Each field of the writer schema must match a column of the table.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true)]
        public PayloadFormat PayloadFormat { get; set; }

        /// <summary>
        /// Checks to see if the PayloadFormat property is set.
        /// </summary>
        internal bool IsSetPayloadFormat() => this.PayloadFormat != null;

        /// <summary>
        /// Gets and sets the property TableARN. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the table to write rows to.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 2048)]
        public string TableARN { get; set; }

        /// <summary>
        /// Checks to see if the TableARN property is set.
        /// </summary>
        internal bool IsSetTableARN() => this.TableARN != null;
    }
}
