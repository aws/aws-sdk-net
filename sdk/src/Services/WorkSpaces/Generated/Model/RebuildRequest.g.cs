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

namespace Amazon.WorkSpaces.Model
{
    /// <summary>
    /// Describes the information used to rebuild a WorkSpace.
    /// </summary>
    public partial class RebuildRequest
    {
        /// <summary>
        /// Gets and sets the property SelectedSnapshotTimestamp. 
        /// <para>
        /// The time of the snapshot to rebuild the WorkSpace from. Use a <c>SnapshotTime</c>
        /// value from <c>RebuildSnapshots</c> in the <c>DescribeWorkspaceSnapshots</c> response.
        /// If you don't specify a time, WorkSpaces rebuilds the WorkSpace from its most recent
        /// snapshot.
        /// </para>
        /// </summary>
        public DateTime? SelectedSnapshotTimestamp { get; set; }

        /// <summary>
        /// Checks to see if the SelectedSnapshotTimestamp property is set.
        /// </summary>
        internal bool IsSetSelectedSnapshotTimestamp() => this.SelectedSnapshotTimestamp.HasValue;

        /// <summary>
        /// Gets and sets the property WorkspaceId. 
        /// <para>
        /// The identifier of the WorkSpace.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string WorkspaceId { get; set; }

        /// <summary>
        /// Checks to see if the WorkspaceId property is set.
        /// </summary>
        internal bool IsSetWorkspaceId() => this.WorkspaceId != null;
    }
}
