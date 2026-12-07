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

namespace Amazon.Assurance.Model
{
    /// <summary>
    /// Container for the parameters to the Chat operation. Starts a streaming chat turn with
    /// the AWS Assurance agent. Returns an event stream of chat events, including chunks,
    /// tool calls, and errors.
    /// </summary>
    public partial class ChatRequest : AmazonAssuranceRequest
    {
        /// <summary>
        /// Gets and sets the property EnvironmentArn. 
        /// <para>
        /// The ARN of this governance environment.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 3, Max = 2048)]
        public string EnvironmentArn { get; set; }

        /// <summary>
        /// Checks to see if the EnvironmentArn property is set.
        /// </summary>
        internal bool IsSetEnvironmentArn() => this.EnvironmentArn != null;

        /// <summary>
        /// Gets and sets the property ExpectedSequenceNumber. 
        /// <para>
        /// The sequence number of the last message you received. If the service detects a more
        /// recent sequence number, the request fails with <c>ConflictException</c>, indicating
        /// a concurrent update.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0)]
        public long? ExpectedSequenceNumber { get; set; }

        /// <summary>
        /// Checks to see if the ExpectedSequenceNumber property is set.
        /// </summary>
        internal bool IsSetExpectedSequenceNumber() => this.ExpectedSequenceNumber.HasValue;

        /// <summary>
        /// Gets and sets the property Message. 
        /// <para>
        /// The chat message to send to the AWS Assurance agent.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true, Min = 1, Max = 10000)]
        public string Message { get; set; }

        /// <summary>
        /// Checks to see if the Message property is set.
        /// </summary>
        internal bool IsSetMessage() => this.Message != null;

        /// <summary>
        /// Gets and sets the property SessionId. 
        /// <para>
        /// The session to continue. Pass the <c>sessionId</c> returned by a previous <c>Chat</c>
        /// call to continue that session. If you omit it, AWS Assurance starts a new session.
        /// If the session doesn't exist or has expired, the operation returns <c>ResourceNotFoundException</c>.
        /// If the format isn't valid, the operation returns <c>ValidationException</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 36)]
        public string SessionId { get; set; }

        /// <summary>
        /// Checks to see if the SessionId property is set.
        /// </summary>
        internal bool IsSetSessionId() => this.SessionId != null;
    }
}
