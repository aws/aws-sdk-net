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

namespace Amazon.S3Vectors.Model
{
    /// <summary>
    /// Container for the parameters to the GetVectorBucketLogging operation. Gets the server
    /// access logging configuration for a vector bucket. To specify the bucket, use either
    /// the vector bucket name or the vector bucket Amazon Resource Name (ARN). For more information,
    /// see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-vectors-server-logs.html">Server
    /// access logging for vector buckets</a> in the <i>Amazon Simple Storage Service User
    /// Guide</i>. <dl> <dt>Permissions</dt> <dd> <para> You must have the <c>s3vectors:GetVectorBucketLogging</c>
    /// permission to use this operation. </para> </dd> </dl>
    /// </summary>
    public partial class GetVectorBucketLoggingRequest : AmazonS3VectorsRequest
    {
        /// <summary>
        /// Gets and sets the property VectorBucketArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the vector bucket. Specify either <c>vectorBucketName</c>
        /// or <c>vectorBucketArn</c>.
        /// </para>
        /// </summary>
        public string VectorBucketArn { get; set; }

        /// <summary>
        /// Checks to see if the VectorBucketArn property is set.
        /// </summary>
        internal bool IsSetVectorBucketArn() => this.VectorBucketArn != null;

        /// <summary>
        /// Gets and sets the property VectorBucketName. 
        /// <para>
        /// The name of the vector bucket. Specify either <c>vectorBucketName</c> or <c>vectorBucketArn</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 3, Max = 63)]
        public string VectorBucketName { get; set; }

        /// <summary>
        /// Checks to see if the VectorBucketName property is set.
        /// </summary>
        internal bool IsSetVectorBucketName() => this.VectorBucketName != null;
    }
}
