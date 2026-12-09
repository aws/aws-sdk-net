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

namespace Amazon.MailManager.Model
{
    /// <summary>
    /// This is the response object from the GetArchiveMessage operation.
    /// </summary>
    public partial class GetArchiveMessageResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property Envelope. 
        /// <para>
        /// The SMTP envelope information of the email.
        /// </para>
        /// </summary>
        public Envelope Envelope { get; set; }

        /// <summary>
        /// Checks to see if the Envelope property is set.
        /// </summary>
        internal bool IsSetEnvelope() => this.Envelope != null;

        /// <summary>
        /// Gets and sets the property MessageDownloadLink. 
        /// <para>
        /// A pre-signed URL to temporarily download the full message content.
        /// </para>
        /// </summary>
        public string MessageDownloadLink { get; set; }

        /// <summary>
        /// Checks to see if the MessageDownloadLink property is set.
        /// </summary>
        internal bool IsSetMessageDownloadLink() => this.MessageDownloadLink != null;

        /// <summary>
        /// Gets and sets the property Metadata. 
        /// <para>
        /// The metadata about the email.
        /// </para>
        /// </summary>
        public Metadata Metadata { get; set; }

        /// <summary>
        /// Checks to see if the Metadata property is set.
        /// </summary>
        internal bool IsSetMetadata() => this.Metadata != null;

        /// <summary>
        /// Gets and sets the property Thread. 
        /// <para>
        /// The conversation of the message in this archive. This member is absent when the message
        /// has no conversation.
        /// </para>
        /// </summary>
        public ArchiveMessageThread Thread { get; set; }

        /// <summary>
        /// Checks to see if the Thread property is set.
        /// </summary>
        internal bool IsSetThread() => this.Thread != null;
    }
}
