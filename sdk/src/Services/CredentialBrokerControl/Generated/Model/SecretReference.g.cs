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

namespace Amazon.CredentialBrokerControl.Model
{
    /// <summary>
    /// A reference to a credential held in a Secrets Manager secret that you own and manage.
    /// Use this instead of supplying the credential directly, so the value stays in your
    /// own secret.
    /// </summary>
    public partial class SecretReference
    {
        /// <summary>
        /// Gets and sets the property JsonKey. 
        /// <para>
        /// Key to read from the secret's JSON payload. The secret value must be a JSON object,
        /// and this key must be present in it; the value stored under the key is used as the
        /// credential.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 128)]
        public string JsonKey { get; set; }

        /// <summary>
        /// Checks to see if the JsonKey property is set.
        /// </summary>
        internal bool IsSetJsonKey() => this.JsonKey != null;

        /// <summary>
        /// Gets and sets the property SecretId. 
        /// <para>
        /// Name or Amazon Resource Name of a secret in AWS Secrets Manager that you own. The
        /// secret must be in the same Region as the resource that references it, and its resource
        /// policy must allow this service to read it.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 2048)]
        public string SecretId { get; set; }

        /// <summary>
        /// Checks to see if the SecretId property is set.
        /// </summary>
        internal bool IsSetSecretId() => this.SecretId != null;
    }
}
