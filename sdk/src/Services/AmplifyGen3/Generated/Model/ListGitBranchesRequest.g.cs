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
    /// Container for the parameters to the ListGitBranches operation. Lists the branches
    /// of a repository. The AWS Management Console uses this operation to show the branches
    /// that you can choose from when you create an app.
    /// </summary>
    public partial class ListGitBranchesRequest : AmazonAmplifyGen3Request
    {
        /// <summary>
        /// Gets and sets the property MaxResults. 
        /// <para>
        /// The maximum number of results to return in a single response.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 50)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// Checks to see if the MaxResults property is set.
        /// </summary>
        internal bool IsSetMaxResults() => this.MaxResults.HasValue;

        /// <summary>
        /// Gets and sets the property NextToken. 
        /// <para>
        /// The pagination token returned in a previous response, used to retrieve the next page
        /// of results.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 2000)]
        public string NextToken { get; set; }

        /// <summary>
        /// Checks to see if the NextToken property is set.
        /// </summary>
        internal bool IsSetNextToken() => this.NextToken != null;

        /// <summary>
        /// Gets and sets the property Owner. 
        /// <para>
        /// The account that the Git connection is for. The value depends on the provider:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// For GitHub, specify the user or organization name.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// For GitLab, specify the user name.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// To get this value, call ListGitConnections.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 255)]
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
        /// Gets and sets the property RepositoryName. 
        /// <para>
        /// The name of the repository, which is the last segment of RepositoryPath.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 255)]
        public string RepositoryName { get; set; }

        /// <summary>
        /// Checks to see if the RepositoryName property is set.
        /// </summary>
        internal bool IsSetRepositoryName() => this.RepositoryName != null;

        /// <summary>
        /// Gets and sets the property RepositoryPath. 
        /// <para>
        /// The full path of the repository in the Git provider, for example my-org/my-app. GitLab
        /// paths can include subgroups, for example my-group/subgroup/my-app. To get this value,
        /// call ListRepositories.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 1024)]
        public string RepositoryPath { get; set; }

        /// <summary>
        /// Checks to see if the RepositoryPath property is set.
        /// </summary>
        internal bool IsSetRepositoryPath() => this.RepositoryPath != null;
    }
}
