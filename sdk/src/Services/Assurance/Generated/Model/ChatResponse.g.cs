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
    /// This is the response object from the Chat operation.
    /// </summary>
    public partial class ChatResponse : AmazonWebServiceResponse, IDisposable
    {
        /// <summary>
        /// Gets and sets the property EventStream. 
        /// <para>
        /// The stream of chat events returned by the agent.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public ChatEventStream EventStream { get; set; }

        /// <summary>
        /// Checks to see if the EventStream property is set.
        /// </summary>
        internal bool IsSetEventStream() => this.EventStream != null;

        /// <summary>
        /// Gets and sets the property SequenceNumber. 
        /// <para>
        /// The updated sequence number for this session. Pass this value as <c>expectedSequenceNumber</c>
        /// on your next call.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 0)]
        public long? SequenceNumber { get; set; }

        /// <summary>
        /// Checks to see if the SequenceNumber property is set.
        /// </summary>
        internal bool IsSetSequenceNumber() => this.SequenceNumber.HasValue;

        /// <summary>
        /// Gets and sets the property SessionId. 
        /// <para>
        /// The ID of the session. If you omitted <c>sessionId</c> in the request, use this value
        /// to continue the session in subsequent calls.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 36)]
        public string SessionId { get; set; }

        /// <summary>
        /// Checks to see if the SessionId property is set.
        /// </summary>
        internal bool IsSetSessionId() => this.SessionId != null;

        #region Dispose Pattern

        private bool _disposed;

        /// <summary>
        /// Disposes of all managed and unmanaged resources.
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Disposes of all managed and unmanaged resources.
        /// </summary>
        protected virtual void Dispose(bool disposing)
        {
            if (_disposed)
            {
                return;
            }

            if (disposing)
            {
                this.EventStream?.Dispose();
                this.EventStream = null;
            }

            this._disposed = true;
        }

        #endregion
    }
}
