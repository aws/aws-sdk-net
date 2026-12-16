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
    /// The GitLab project a patch is delivered to, and the merge request that carries it
    /// once opened.
    /// </summary>
    public partial class GitLabTarget
    {
        /// <summary>
        /// Gets and sets the property HeadSha. 
        /// <para>
        /// The head commit SHA of the merge request. Absent until the merge request is opened.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 40, Max = 40)]
        public string HeadSha { get; set; }

        /// <summary>
        /// Checks to see if the HeadSha property is set.
        /// </summary>
        internal bool IsSetHeadSha() => this.HeadSha != null;

        /// <summary>
        /// Gets and sets the property MergeRequestNumber. 
        /// <para>
        /// Project-scoped merge request number assigned by GitLab (the <c>!N</c> it shows; its
        /// API calls it the IID).
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1)]
        public long? MergeRequestNumber { get; set; }

        /// <summary>
        /// Checks to see if the MergeRequestNumber property is set.
        /// </summary>
        internal bool IsSetMergeRequestNumber() => this.MergeRequestNumber.HasValue;

        /// <summary>
        /// Gets and sets the property MergeRequestUri. 
        /// <para>
        /// Canonical HTTPS URL returned by GitLab for the opened merge request. Absent until
        /// publication has returned a merge request.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 8192)]
        public string MergeRequestUri { get; set; }

        /// <summary>
        /// Checks to see if the MergeRequestUri property is set.
        /// </summary>
        internal bool IsSetMergeRequestUri() => this.MergeRequestUri != null;

        /// <summary>
        /// Gets and sets the property ProjectPath. 
        /// <para>
        /// The project's full path (for example <c>group/subgroup/project</c>) as the Build recorded
        /// it.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 1024)]
        public string ProjectPath { get; set; }

        /// <summary>
        /// Checks to see if the ProjectPath property is set.
        /// </summary>
        internal bool IsSetProjectPath() => this.ProjectPath != null;
    }
}
