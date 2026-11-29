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
    /// Container for the parameters to the GetChannel operation. Gets the current state of
    /// a table's channel in Amazon S3 Tables. <para> The operation returns the following
    /// information about the channel: </para> <ul> <li> <para> The state of the channel </para>
    /// </li> <li> <para> The approximate number of rows that the channel has buffered and
    /// not yet committed to the table </para> </li> <li> <para> An error code and a message
    /// that describe the error, if an error blocks commits </para> </li> </ul> <para> The
    /// default channel is created the first time that <c>PutRows</c> writes to the table.
    /// Until then, <c>GetChannel</c> fails with a <c>NotFoundException</c> error. </para>
    /// <dl> <dt>Permissions</dt> <dd> <para> To use this operation, you must have the <c>s3tables:GetChannel</c>
    /// permission on the table. </para> </dd> </dl>
    /// </summary>
    public partial class GetChannelRequest : AmazonS3TablesRequest
    {
        /// <summary>
        /// Gets and sets the property ChannelId. 
        /// <para>
        /// The identifier of the channel whose state you want to get. If you don't specify a
        /// channel, the operation uses <c>default</c>. Only <c>default</c> is supported.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string ChannelId { get; set; }

        /// <summary>
        /// Checks to see if the ChannelId property is set.
        /// </summary>
        internal bool IsSetChannelId() => this.ChannelId != null;

        /// <summary>
        /// Gets and sets the property TableARN. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the table that the channel belongs to.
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
