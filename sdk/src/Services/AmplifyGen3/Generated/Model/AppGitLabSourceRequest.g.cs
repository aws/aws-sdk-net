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
    /// The GitLab source repository settings to apply to a Gen 3 app.
    /// </summary>
    public partial class AppGitLabSourceRequest
    {
        /// <summary>
        /// Gets and sets the property Owner. 
        /// <para>
        /// The owner of the repository in the Git provider.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 256)]
        public string Owner { get; set; }

        /// <summary>
        /// Checks to see if the Owner property is set.
        /// </summary>
        internal bool IsSetOwner() => this.Owner != null;

        /// <summary>
        /// Gets and sets the property ProductionBranch. 
        /// <para>
        /// The name of the production branch. CreateApp uses this only to set the branch patterns
        /// of the Production and Preview environments that it creates. The app doesn't store
        /// it. To change the branches that an environment tracks, use UpdateEnvironment.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 256)]
        public string ProductionBranch { get; set; }

        /// <summary>
        /// Checks to see if the ProductionBranch property is set.
        /// </summary>
        internal bool IsSetProductionBranch() => this.ProductionBranch != null;

        /// <summary>
        /// Gets and sets the property RepositoryUrl. 
        /// <para>
        /// The URL of the source repository.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 2048)]
        public string RepositoryUrl { get; set; }

        /// <summary>
        /// Checks to see if the RepositoryUrl property is set.
        /// </summary>
        internal bool IsSetRepositoryUrl() => this.RepositoryUrl != null;
    }
}
