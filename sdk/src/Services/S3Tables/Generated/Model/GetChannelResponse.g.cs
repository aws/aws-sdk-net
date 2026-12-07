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
    /// This is the response object from the GetChannel operation.
    /// </summary>
    public partial class GetChannelResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property ApproximateNumberOfBufferedRows. 
        /// <para>
        /// The approximate number of rows that the channel has buffered and not yet committed
        /// to the table.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public long? ApproximateNumberOfBufferedRows { get; set; }

        /// <summary>
        /// Checks to see if the ApproximateNumberOfBufferedRows property is set.
        /// </summary>
        internal bool IsSetApproximateNumberOfBufferedRows() => this.ApproximateNumberOfBufferedRows.HasValue;

        /// <summary>
        /// Gets and sets the property ErrorCode. 
        /// <para>
        /// The code of the error that's blocking the channel from committing buffered rows to
        /// the table. For how to fix each error, see <c>ChannelErrorCode</c>. <c>GetChannel</c>
        /// returns this value only when <c>state</c> is <c>failing</c>.
        /// </para>
        /// </summary>
        public ChannelErrorCode ErrorCode { get; set; }

        /// <summary>
        /// Checks to see if the ErrorCode property is set.
        /// </summary>
        internal bool IsSetErrorCode() => this.ErrorCode != null;

        /// <summary>
        /// Gets and sets the property ErrorMessage. 
        /// <para>
        /// A message that describes the error in <c>errorCode</c>. <c>GetChannel</c> returns
        /// this value only together with <c>errorCode</c>.
        /// </para>
        /// </summary>
        public string ErrorMessage { get; set; }

        /// <summary>
        /// Checks to see if the ErrorMessage property is set.
        /// </summary>
        internal bool IsSetErrorMessage() => this.ErrorMessage != null;

        /// <summary>
        /// Gets and sets the property State. 
        /// <para>
        /// The current state of the channel. The state is one of the following values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>active</c> – The channel is operating normally.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>failing</c> – The channel can't commit rows to the table because of an error that
        /// requires your action. For details, see <c>errorCode</c> and <c>errorMessage</c>.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true)]
        public ChannelState State { get; set; }

        /// <summary>
        /// Checks to see if the State property is set.
        /// </summary>
        internal bool IsSetState() => this.State != null;
    }
}
