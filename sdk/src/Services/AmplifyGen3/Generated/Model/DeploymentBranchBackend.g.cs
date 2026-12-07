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
    /// The backend settings of a branch when a deployment ran.
    /// </summary>
    public partial class DeploymentBranchBackend
    {
        /// <summary>
        /// Gets and sets the property PublishableKeyId. 
        /// <para>
        /// The ID of the publishable key that the deployment was built with. Use this ID with
        /// GetApiKey or RevokeApiKey.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string PublishableKeyId { get; set; }

        /// <summary>
        /// Checks to see if the PublishableKeyId property is set.
        /// </summary>
        internal bool IsSetPublishableKeyId() => this.PublishableKeyId != null;

        /// <summary>
        /// Gets and sets the property Url. 
        /// <para>
        /// The URL of the branch's backend when the deployment ran.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 2048)]
        public string Url { get; set; }

        /// <summary>
        /// Checks to see if the Url property is set.
        /// </summary>
        internal bool IsSetUrl() => this.Url != null;
    }
}
