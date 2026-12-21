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

namespace Amazon.Continuum.Model
{
    /// <summary>
    /// The historical code source selected for a finding or issue. This is provenance, not
    /// the environment's current configuration. The referenced integration may have been
    /// removed.
    /// </summary>
    public partial class CodeSourceRepository
    {
        /// <summary>
        /// Gets and sets the property Branch. Optional pinned GitHub or GitLab branch captured
        /// with the finding's source. Absent for S3 and for older or backfilled records whose
        /// manifest has expired or did not record a branch. Read operations never fetch the manifest.
        /// </summary>
        [AWSProperty(Min = 1, Max = 255)]
        public string Branch { get; set; }

        /// <summary>
        /// Checks to see if the Branch property is set.
        /// </summary>
        internal bool IsSetBranch() => this.Branch != null;

        /// <summary>
        /// Gets and sets the property CommitSha. Optional pinned GitHub or GitLab commit captured
        /// from the verified manifest when the finding is pinned or released, then inherited
        /// by its issue. Absent for S3 and for older or backfilled records whose manifest has
        /// expired or did not record a commit. Read operations never fetch the manifest. The
        /// repository can be known even when this member is absent.
        /// </summary>
        [AWSProperty(Min = 40, Max = 40)]
        public string CommitSha { get; set; }

        /// <summary>
        /// Checks to see if the CommitSha property is set.
        /// </summary>
        internal bool IsSetCommitSha() => this.CommitSha != null;

        /// <summary>
        /// Gets and sets the property IntegrationId. The integration that supplied this repository
        /// when its source was pinned.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string IntegrationId { get; set; }

        /// <summary>
        /// Checks to see if the IntegrationId property is set.
        /// </summary>
        internal bool IsSetIntegrationId() => this.IntegrationId != null;

        /// <summary>
        /// Gets and sets the property Provider. The provider that supplied this repository.
        /// </summary>
        [AWSProperty(Required = true)]
        public CodeSourceRepositoryProvider Provider { get; set; }

        /// <summary>
        /// Checks to see if the Provider property is set.
        /// </summary>
        internal bool IsSetProvider() => this.Provider != null;

        /// <summary>
        /// Gets and sets the property Repository. GitHub owner/repo, GitLab full project path,
        /// or S3 logical archive name.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 1024)]
        public string Repository { get; set; }

        /// <summary>
        /// Checks to see if the Repository property is set.
        /// </summary>
        internal bool IsSetRepository() => this.Repository != null;

        /// <summary>
        /// Gets and sets the property WorkspaceName. The Build workspace directory used in workspace-qualified
        /// code paths.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 128)]
        public string WorkspaceName { get; set; }

        /// <summary>
        /// Checks to see if the WorkspaceName property is set.
        /// </summary>
        internal bool IsSetWorkspaceName() => this.WorkspaceName != null;
    }
}
