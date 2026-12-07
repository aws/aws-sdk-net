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
    /// The encryption settings for the data that an agent context stores.
    /// </summary>
    public partial class EncryptionConfig
    {
        /// <summary>
        /// Gets and sets the property EncryptionMode. 
        /// <para>
        /// How the agent context's stored data is encrypted. Always present on the resource.
        /// </para>
        ///  
        /// <para>
        /// Valid values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>AWS_OWNED</c> - Encrypted with an AWS owned key.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>CUSTOMER_MANAGED</c> - Encrypted with the AWS KMS customer managed key that <c>keyArn</c>
        /// specifies.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true)]
        public EncryptionMode EncryptionMode { get; set; }

        /// <summary>
        /// Checks to see if the EncryptionMode property is set.
        /// </summary>
        internal bool IsSetEncryptionMode() => this.EncryptionMode != null;

        /// <summary>
        /// Gets and sets the property KeyArn. 
        /// <para>
        /// The ARN of the AWS KMS customer managed key that encrypts the agent context when <c>encryptionMode</c>
        /// is <c>CUSTOMER_MANAGED</c>. Absent for <c>AWS_OWNED</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 2048)]
        public string KeyArn { get; set; }

        /// <summary>
        /// Checks to see if the KeyArn property is set.
        /// </summary>
        internal bool IsSetKeyArn() => this.KeyArn != null;
    }
}
