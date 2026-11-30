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

namespace Amazon.SageMaker.Model
{
    /// <summary>
    /// The configuration for a <c>STANDARD</c> project.
    /// 
    ///  
    /// <para>
    ///  <c>STANDARD</c> projects are available only in the US East (N. Virginia) and US West
    /// (Oregon) Regions.
    /// </para>
    /// </summary>
    public partial class ProjectConfig
    {
        /// <summary>
        /// Gets and sets the property LeaderboardArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of an existing leaderboard to use for the project.
        /// If you don't specify a leaderboard, SageMaker creates one.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 20, Max = 2048)]
        public string LeaderboardArn { get; set; }

        /// <summary>
        /// Checks to see if the LeaderboardArn property is set.
        /// </summary>
        internal bool IsSetLeaderboardArn() => this.LeaderboardArn != null;

        /// <summary>
        /// Gets and sets the property RepositoryConfig. 
        /// <para>
        /// The source code repository for the project. If you don't specify a repository, SageMaker
        /// creates an Amazon Web Services CodeCommit repository named <c>sagemaker-</c> followed
        /// by the project ID.
        /// </para>
        /// </summary>
        public RepositoryConfig RepositoryConfig { get; set; }

        /// <summary>
        /// Checks to see if the RepositoryConfig property is set.
        /// </summary>
        internal bool IsSetRepositoryConfig() => this.RepositoryConfig != null;
    }
}
