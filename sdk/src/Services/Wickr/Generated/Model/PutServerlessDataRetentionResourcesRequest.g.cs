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

namespace Amazon.Wickr.Model
{
    /// <summary>
    /// Container for the parameters to the PutServerlessDataRetentionResources operation.
    /// Configures the serverless data retention resources for a Wickr network, including
    /// the Amazon S3 bucket and Amazon Web Services KMS key used to store retained data.
    /// </summary>
    public partial class PutServerlessDataRetentionResourcesRequest : AmazonWickrRequest
    {
        /// <summary>
        /// Gets and sets the property KmsKeyArn. 
        /// <para>
        /// The ARN of the Amazon Web Services KMS key used to encrypt retained data.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string KmsKeyArn { get; set; }

        /// <summary>
        /// Checks to see if the KmsKeyArn property is set.
        /// </summary>
        internal bool IsSetKmsKeyArn() => this.KmsKeyArn != null;

        /// <summary>
        /// Gets and sets the property NetworkId. 
        /// <para>
        /// The ID of the Wickr network for which to configure serverless data retention resources.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 8, Max = 8)]
        public string NetworkId { get; set; }

        /// <summary>
        /// Checks to see if the NetworkId property is set.
        /// </summary>
        internal bool IsSetNetworkId() => this.NetworkId != null;

        /// <summary>
        /// Gets and sets the property PasswordRecoveryKmsKeyArn. 
        /// <para>
        /// The optional ARN of the Amazon Web Services KMS key used for password recovery of
        /// serverless data retention resources.
        /// </para>
        /// </summary>
        public string PasswordRecoveryKmsKeyArn { get; set; }

        /// <summary>
        /// Checks to see if the PasswordRecoveryKmsKeyArn property is set.
        /// </summary>
        internal bool IsSetPasswordRecoveryKmsKeyArn() => this.PasswordRecoveryKmsKeyArn != null;

        /// <summary>
        /// Gets and sets the property S3BucketName. 
        /// <para>
        /// The name of the Amazon S3 bucket where retained data is stored.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string S3BucketName { get; set; }

        /// <summary>
        /// Checks to see if the S3BucketName property is set.
        /// </summary>
        internal bool IsSetS3BucketName() => this.S3BucketName != null;
    }
}
