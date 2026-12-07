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

namespace Amazon.Context.Model
{
    /// <summary>
    /// Details of why a connection is <c>FAILED</c>. Use <c>code</c> to decide how to respond.
    /// <c>message</c> is a human-readable description that you shouldn't parse. Both members
    /// are always present together.
    /// </summary>
    public partial class ConnectionFailure
    {
        /// <summary>
        /// Gets and sets the property Code. 
        /// <para>
        /// A code that identifies why the connection failed. Codes include the following:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>GLUE_CONNECTION_UNAVAILABLE</c> - The AWS Glue connection failed AWS Glue validation
        /// or no longer exists, or AWS Context couldn't provision catalog synchronization. Check
        /// the AWS Glue connection in the AWS Glue console, and then create the connection again.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// New codes can be added, so handle a code that you don't recognize. Use <c>code</c>,
        /// not <c>message</c>, to decide how to respond.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public ConnectionFailureCode Code { get; set; }

        /// <summary>
        /// Checks to see if the Code property is set.
        /// </summary>
        internal bool IsSetCode() => this.Code != null;

        /// <summary>
        /// Gets and sets the property Message. 
        /// <para>
        /// The failure message. For an AWS Glue connection that failed validation, this is the
        /// StatusReason from AWS Glue. Otherwise, it is a message from AWS Context.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 1024)]
        public string Message { get; set; }

        /// <summary>
        /// Checks to see if the Message property is set.
        /// </summary>
        internal bool IsSetMessage() => this.Message != null;
    }
}
