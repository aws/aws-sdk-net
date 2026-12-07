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

namespace Amazon.CloudExtensions.Model
{
    /// <summary>
    /// Controls how clients identify themselves when interacting with an extension.
    /// </summary>
    public partial class Authentication
    {
        /// <summary>
        /// Gets and sets the property ExtensionKey. Clients sign requests with SigV4 using a
        /// key the service issues.
        /// </summary>
        public ExtensionKey ExtensionKey { get; set; }

        /// <summary>
        /// Checks to see if the ExtensionKey property is set.
        /// </summary>
        internal bool IsSetExtensionKey() => this.ExtensionKey != null;

        /// <summary>
        /// Gets and sets the property None. Whether clients may interact with the extension interface
        /// without authenticating.
        /// </summary>
        public bool? None { get; set; }

        /// <summary>
        /// Checks to see if the None property is set.
        /// </summary>
        internal bool IsSetNone() => this.None.HasValue;

        /// <summary>
        /// Gets and sets the property RuntimeCredentials. Clients sign requests with SigV4 using
        /// the AWS credentials the Cloud Extensions Runtime gets from its environment.
        /// </summary>
        public RuntimeCredentials RuntimeCredentials { get; set; }

        /// <summary>
        /// Checks to see if the RuntimeCredentials property is set.
        /// </summary>
        internal bool IsSetRuntimeCredentials() => this.RuntimeCredentials != null;
    }
}
