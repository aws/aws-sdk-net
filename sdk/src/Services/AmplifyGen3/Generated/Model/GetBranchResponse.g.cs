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
    /// This is the response object from the GetBranch operation.
    /// </summary>
    public partial class GetBranchResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property AppName. 
        /// <para>
        /// The name of the app.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 40)]
        public string AppName { get; set; }

        /// <summary>
        /// Checks to see if the AppName property is set.
        /// </summary>
        internal bool IsSetAppName() => this.AppName != null;

        /// <summary>
        /// Gets and sets the property Backend. 
        /// <para>
        /// The backend of the branch. If Amplify can't read the state of the backend, the request
        /// fails.
        /// </para>
        /// </summary>
        public BranchBackend Backend { get; set; }

        /// <summary>
        /// Checks to see if the Backend property is set.
        /// </summary>
        internal bool IsSetBackend() => this.Backend != null;

        /// <summary>
        /// Gets and sets the property BranchArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the branch.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 512)]
        public string BranchArn { get; set; }

        /// <summary>
        /// Checks to see if the BranchArn property is set.
        /// </summary>
        internal bool IsSetBranchArn() => this.BranchArn != null;

        /// <summary>
        /// Gets and sets the property BranchName. 
        /// <para>
        /// The name of the branch.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 128)]
        public string BranchName { get; set; }

        /// <summary>
        /// Checks to see if the BranchName property is set.
        /// </summary>
        internal bool IsSetBranchName() => this.BranchName != null;

        /// <summary>
        /// Gets and sets the property CreatedAt. 
        /// <para>
        /// The time at which the branch was created. The value is in ISO-8601 format.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Checks to see if the CreatedAt property is set.
        /// </summary>
        internal bool IsSetCreatedAt() => this.CreatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property EnvironmentName. 
        /// <para>
        /// The name of the environment.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 40)]
        public string EnvironmentName { get; set; }

        /// <summary>
        /// Checks to see if the EnvironmentName property is set.
        /// </summary>
        internal bool IsSetEnvironmentName() => this.EnvironmentName != null;

        /// <summary>
        /// Gets and sets the property GitBranchName. 
        /// <para>
        /// The name of the Git branch that the branch was created for. Present only for a branch
        /// that was created for a Git branch.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 1024)]
        public string GitBranchName { get; set; }

        /// <summary>
        /// Checks to see if the GitBranchName property is set.
        /// </summary>
        internal bool IsSetGitBranchName() => this.GitBranchName != null;

        /// <summary>
        /// Gets and sets the property SourceBranch. 
        /// <para>
        /// The branch that this branch was restored from, and the point in time it was restored
        /// to. Present only for a branch that was created by RestoreBranch.
        /// </para>
        /// </summary>
        public RestoreSourceBranch SourceBranch { get; set; }

        /// <summary>
        /// Checks to see if the SourceBranch property is set.
        /// </summary>
        internal bool IsSetSourceBranch() => this.SourceBranch != null;
    }
}
