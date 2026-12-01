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

namespace Amazon.AmplifyGen3.Model
{
    /// <summary>
    /// Container for the parameters to the RevokeApiKey operation. Revokes an API key for
    /// a branch. A revoked key has a status of INACTIVE and is rejected. You can't reactivate
    /// a revoked key, and Amplify doesn't create a replacement key. Revoking a key that is
    /// already revoked succeeds and leaves the key INACTIVE.
    /// </summary>
    public partial class RevokeApiKeyRequest : AmazonAmplifyGen3Request
    {
        /// <summary>
        /// Gets and sets the property ApiKeyId. 
        /// <para>
        /// The ID of the API key to revoke.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string ApiKeyId { get; set; }

        /// <summary>
        /// Checks to see if the ApiKeyId property is set.
        /// </summary>
        internal bool IsSetApiKeyId() => this.ApiKeyId != null;

        /// <summary>
        /// Gets and sets the property BranchArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the branch that the API key belongs to.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 512)]
        public string BranchArn { get; set; }

        /// <summary>
        /// Checks to see if the BranchArn property is set.
        /// </summary>
        internal bool IsSetBranchArn() => this.BranchArn != null;
    }
}
