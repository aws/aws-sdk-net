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
    /// The encryption settings for an S3 Metadata journal table or inventory table configuration.
    /// </summary>
    public partial class MetadataTableEncryptionConfiguration
    {
        private string _kmsKeyArn;

        /// <summary>
        /// Gets and sets the property KmsKeyArn. 
        /// <para>
        ///  If server-side encryption with Key Management Service (KMS) keys (SSE-KMS) is specified,
        /// you must also specify the KMS key Amazon Resource Name (ARN). You must specify a customer-managed
        /// KMS key that's located in the same Region as the general purpose bucket that corresponds
        /// to the metadata table configuration. 
        /// </para>
        /// </summary>
        public string KmsKeyArn { get => this._kmsKeyArn; set => this._kmsKeyArn = value; }

        /// <summary>
        /// Checks to see if the KmsKeyArn property is set.
        /// </summary>
        internal bool IsSetKmsKeyArn()
        {
            return !String.IsNullOrEmpty(this._kmsKeyArn);
        }

        /// <summary>
        /// Gets and sets the property SseAlgorithm. 
        /// <para>
        ///  The encryption type specified for a metadata table. To specify server-side encryption
        /// with Key Management Service (KMS) keys (SSE-KMS), use the <c>aws:kms</c> value. To
        /// specify server-side encryption with Amazon S3 managed keys (SSE-S3), use the <c>AES256</c>
        /// value. 
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public TableSseAlgorithm SseAlgorithm { get; set; }

        /// <summary>
        /// Checks to see if the SseAlgorithm property is set.
        /// </summary>
        internal bool IsSetSseAlgorithm() => this.SseAlgorithm != null;
    }
}
