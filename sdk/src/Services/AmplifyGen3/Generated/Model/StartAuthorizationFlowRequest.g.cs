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
    /// Container for the parameters to the StartAuthorizationFlow operation. Starts connecting
    /// a GitHub or GitLab account to your AWS account. The returned URL opens the Git provider
    /// page where you sign in and grant access. The AWS Management Console uses this operation
    /// when you connect a Git provider account.
    /// </summary>
    public partial class StartAuthorizationFlowRequest : AmazonAmplifyGen3Request
    {
        /// <summary>
        /// Gets and sets the property Provider. 
        /// <para>
        /// The Git provider.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public GitProvider Provider { get; set; }

        /// <summary>
        /// Checks to see if the Provider property is set.
        /// </summary>
        internal bool IsSetProvider() => this.Provider != null;

        /// <summary>
        /// Gets and sets the property RedirectUrl. 
        /// <para>
        /// The AWS Management Console page to return to after authorization completes.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string RedirectUrl { get; set; }

        /// <summary>
        /// Checks to see if the RedirectUrl property is set.
        /// </summary>
        internal bool IsSetRedirectUrl() => this.RedirectUrl != null;
    }
}
