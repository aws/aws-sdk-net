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
    /// The source repository configuration to apply to a Gen 3 app.
    /// </summary>
    public partial class AppSourceConfigRequest
    {
        /// <summary>
        /// Gets and sets the property GitHubSource. 
        /// <para>
        /// The GitHub source repository settings.
        /// </para>
        /// </summary>
        public AppGitHubSourceRequest GitHubSource { get; set; }

        /// <summary>
        /// Checks to see if the GitHubSource property is set.
        /// </summary>
        internal bool IsSetGitHubSource() => this.GitHubSource != null;

        /// <summary>
        /// Gets and sets the property GitLabSource. 
        /// <para>
        /// The GitLab source repository settings.
        /// </para>
        /// </summary>
        public AppGitLabSourceRequest GitLabSource { get; set; }

        /// <summary>
        /// Checks to see if the GitLabSource property is set.
        /// </summary>
        internal bool IsSetGitLabSource() => this.GitLabSource != null;
    }
}
