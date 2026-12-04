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

namespace Amazon.S3.Model
{
    /// <summary>
    /// The established temporary security credentials of the session.
    /// 
    ///  <note> 
    /// <para>
    ///  <b>Directory buckets</b> - These session credentials are only supported for the authentication
    /// and authorization of Zonal endpoint API operations on directory buckets.
    /// </para>
    ///  </note>
    /// </summary>
    public partial class SessionCredentials
    {
        /// <summary>
        /// Gets and sets the property AccessKeyId. 
        /// <para>
        /// A unique identifier that's associated with a secret access key. The access key ID
        /// and the secret access key are used together to sign programmatic Amazon Web Services
        /// requests cryptographically. 
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string AccessKeyId { get; set; }

        /// <summary>
        /// Checks to see if the AccessKeyId property is set.
        /// </summary>
        internal bool IsSetAccessKeyId() => this.AccessKeyId != null;

        /// <summary>
        /// Gets and sets the property Expiration. 
        /// <para>
        /// Temporary security credentials expire after a specified interval. After temporary
        /// credentials expire, any calls that you make with those credentials will fail. So you
        /// must generate a new set of temporary credentials. Temporary credentials cannot be
        /// extended or refreshed beyond the original specified interval.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? Expiration { get; set; }

        /// <summary>
        /// Checks to see if the Expiration property is set.
        /// </summary>
        internal bool IsSetExpiration() => this.Expiration.HasValue;

        /// <summary>
        /// Gets and sets the property SecretAccessKey. 
        /// <para>
        /// A key that's used with the access key ID to cryptographically sign programmatic Amazon
        /// Web Services requests. Signing a request identifies the sender and prevents the request
        /// from being altered. 
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true)]
        public string SecretAccessKey { get; set; }

        /// <summary>
        /// Checks to see if the SecretAccessKey property is set.
        /// </summary>
        internal bool IsSetSecretAccessKey() => this.SecretAccessKey != null;

        /// <summary>
        /// Gets and sets the property SessionToken. 
        /// <para>
        /// A part of the temporary security credentials. The session token is used to validate
        /// the temporary security credentials. 
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true)]
        public string SessionToken { get; set; }

        /// <summary>
        /// Checks to see if the SessionToken property is set.
        /// </summary>
        internal bool IsSetSessionToken() => this.SessionToken != null;
    }
}
