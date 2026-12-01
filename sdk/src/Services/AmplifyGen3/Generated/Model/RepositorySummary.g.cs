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
    /// A repository that a Git connection can access.
    /// </summary>
    public partial class RepositorySummary
    {
        /// <summary>
        /// Gets and sets the property CloneUrl. 
        /// <para>
        /// The HTTPS URL for cloning the repository with Git.
        /// </para>
        /// </summary>
        public string CloneUrl { get; set; }

        /// <summary>
        /// Checks to see if the CloneUrl property is set.
        /// </summary>
        internal bool IsSetCloneUrl() => this.CloneUrl != null;

        /// <summary>
        /// Gets and sets the property DefaultBranch. 
        /// <para>
        /// The repository's default branch, such as main.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string DefaultBranch { get; set; }

        /// <summary>
        /// Checks to see if the DefaultBranch property is set.
        /// </summary>
        internal bool IsSetDefaultBranch() => this.DefaultBranch != null;

        /// <summary>
        /// Gets and sets the property Name. 
        /// <para>
        /// The name of the repository.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property Owner. 
        /// <para>
        /// The account that the Git connection is for. The value depends on the provider:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// For GitHub, this is the user or organization name.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// For GitLab, this is the user name.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true)]
        public string Owner { get; set; }

        /// <summary>
        /// Checks to see if the Owner property is set.
        /// </summary>
        internal bool IsSetOwner() => this.Owner != null;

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
        /// Gets and sets the property RepositoryPath. 
        /// <para>
        /// The full path of the repository in the Git provider, for example my-org/my-app. GitLab
        /// paths can include subgroups, for example my-group/subgroup/my-app.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string RepositoryPath { get; set; }

        /// <summary>
        /// Checks to see if the RepositoryPath property is set.
        /// </summary>
        internal bool IsSetRepositoryPath() => this.RepositoryPath != null;

        /// <summary>
        /// Gets and sets the property UpdatedAt. 
        /// <para>
        /// The time when the repository last changed in the Git provider.
        /// </para>
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Checks to see if the UpdatedAt property is set.
        /// </summary>
        internal bool IsSetUpdatedAt() => this.UpdatedAt.HasValue;
    }
}
