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
    /// The Git source information for a deployment.
    /// </summary>
    public partial class DeploymentGitSource
    {
        /// <summary>
        /// Gets and sets the property Author. 
        /// <para>
        /// The author of the commit.
        /// </para>
        /// </summary>
        public string Author { get; set; }

        /// <summary>
        /// Checks to see if the Author property is set.
        /// </summary>
        internal bool IsSetAuthor() => this.Author != null;

        /// <summary>
        /// Gets and sets the property CommitId. 
        /// <para>
        /// The commit ID of the source.
        /// </para>
        /// </summary>
        public string CommitId { get; set; }

        /// <summary>
        /// Checks to see if the CommitId property is set.
        /// </summary>
        internal bool IsSetCommitId() => this.CommitId != null;

        /// <summary>
        /// Gets and sets the property CommitMessage. 
        /// <para>
        /// The commit message of the source.
        /// </para>
        /// </summary>
        public string CommitMessage { get; set; }

        /// <summary>
        /// Checks to see if the CommitMessage property is set.
        /// </summary>
        internal bool IsSetCommitMessage() => this.CommitMessage != null;

        /// <summary>
        /// Gets and sets the property GitRef. 
        /// <para>
        /// The Git reference to deploy, such as a branch or tag.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string GitRef { get; set; }

        /// <summary>
        /// Checks to see if the GitRef property is set.
        /// </summary>
        internal bool IsSetGitRef() => this.GitRef != null;

        /// <summary>
        /// Gets and sets the property RepositoryUrl. 
        /// <para>
        /// The URL of the source repository.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string RepositoryUrl { get; set; }

        /// <summary>
        /// Checks to see if the RepositoryUrl property is set.
        /// </summary>
        internal bool IsSetRepositoryUrl() => this.RepositoryUrl != null;
    }
}
