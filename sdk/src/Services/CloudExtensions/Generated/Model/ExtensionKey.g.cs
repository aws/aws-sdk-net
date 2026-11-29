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
    /// A SigV4 key clients use to interact with an extension interface.
    /// </summary>
    public partial class ExtensionKey
    {
        /// <summary>
        /// Gets and sets the property AccessKeyId. The service-generated SigV4 access key id.
        /// Set by the service; a value supplied in a request is ignored.
        /// </summary>
        public string AccessKeyId { get; set; }

        /// <summary>
        /// Checks to see if the AccessKeyId property is set.
        /// </summary>
        internal bool IsSetAccessKeyId() => this.AccessKeyId != null;

        /// <summary>
        /// Gets and sets the property SecretKey. The SigV4 secret key, supplied inline or by
        /// reference to a Secrets Manager secret. If omitted, the service generates a literal;
        /// an update that supplies no secret key rotates it.
        /// </summary>
        public SecretKey SecretKey { get; set; }

        /// <summary>
        /// Checks to see if the SecretKey property is set.
        /// </summary>
        internal bool IsSetSecretKey() => this.SecretKey != null;
    }
}
