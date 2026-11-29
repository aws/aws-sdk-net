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

namespace Amazon.CredentialBroker.Model
{
    /// <summary>
    /// Container for the parameters to the CompleteOAuthSessionBinding operation. Completes
    /// a consent session. Call this from the handler at your session-binding URL, over a
    /// session carrying the same end-user identity that started the flow. On a match the
    /// broker obtains the token and holds it for later retrieval. On a mismatch it fails
    /// with AccessDeniedException and reason SESSION_BINDING_IDENTITY_MISMATCH, and no token
    /// is kept.
    /// </summary>
    public partial class CompleteOAuthSessionBindingRequest : AmazonCredentialBrokerRequest
    {
        /// <summary>
        /// Gets and sets the property SessionUri. 
        /// <para>
        /// The session handle from StartOAuthSession.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 1024)]
        public string SessionUri { get; set; }

        /// <summary>
        /// Checks to see if the SessionUri property is set.
        /// </summary>
        internal bool IsSetSessionUri() => this.SessionUri != null;
    }
}
