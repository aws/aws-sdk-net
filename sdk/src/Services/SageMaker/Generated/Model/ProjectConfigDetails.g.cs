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
    /// The configuration of a <c>STANDARD</c> project.
    /// </summary>
    public partial class ProjectConfigDetails
    {
        /// <summary>
        /// Gets and sets the property LeaderboardArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the project's leaderboard.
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
        /// The source code repository for the project.
        /// </para>
        /// </summary>
        public RepositoryConfig RepositoryConfig { get; set; }

        /// <summary>
        /// Checks to see if the RepositoryConfig property is set.
        /// </summary>
        internal bool IsSetRepositoryConfig() => this.RepositoryConfig != null;

        /// <summary>
        /// Gets and sets the property RepositoryUrl. 
        /// <para>
        /// The HTTPS clone URL of the project's source code repository.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 2048)]
        public string RepositoryUrl { get; set; }

        /// <summary>
        /// Checks to see if the RepositoryUrl property is set.
        /// </summary>
        internal bool IsSetRepositoryUrl() => this.RepositoryUrl != null;

        /// <summary>
        /// Gets and sets the property StatusMessage. 
        /// <para>
        /// The reason that the project failed to be created. SageMaker returns this only when
        /// project creation fails.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 1024)]
        public string StatusMessage { get; set; }

        /// <summary>
        /// Checks to see if the StatusMessage property is set.
        /// </summary>
        internal bool IsSetStatusMessage() => this.StatusMessage != null;
    }
}
