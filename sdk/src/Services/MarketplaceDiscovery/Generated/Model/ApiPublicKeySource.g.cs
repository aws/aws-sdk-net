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

namespace Amazon.MarketplaceDiscovery.Model
{
    /// <summary>
    /// Identifies the seller's public key that verifies the seller's signed payment quotes.
    /// </summary>
    public partial class ApiPublicKeySource
    {
        /// <summary>
        /// Gets and sets the property JwksKeySource. 
        /// <para>
        /// The public key is published in a JSON Web Key Set (JWKS) that the seller hosts.
        /// </para>
        /// </summary>
        public ApiJwksKeySource JwksKeySource { get; set; }

        /// <summary>
        /// Checks to see if the JwksKeySource property is set.
        /// </summary>
        internal bool IsSetJwksKeySource() => this.JwksKeySource != null;

        /// <summary>
        /// Gets and sets the property KmsKeySource. 
        /// <para>
        /// The key pair is held in AWS Key Management Service (AWS KMS) in the seller's AWS account.
        /// </para>
        /// </summary>
        public ApiKmsKeySource KmsKeySource { get; set; }

        /// <summary>
        /// Checks to see if the KmsKeySource property is set.
        /// </summary>
        internal bool IsSetKmsKeySource() => this.KmsKeySource != null;
    }
}
