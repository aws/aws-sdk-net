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
    /// Describes a snapshot.
    /// </summary>
    public partial class Snapshot
    {
        /// <summary>
        /// Gets and sets the property ExpirationTime. 
        /// <para>
        /// The time when the snapshot expires. After this time, you can't use the snapshot to
        /// restore or rebuild the WorkSpace.
        /// </para>
        /// </summary>
        public DateTime? ExpirationTime { get; set; }

        /// <summary>
        /// Checks to see if the ExpirationTime property is set.
        /// </summary>
        internal bool IsSetExpirationTime() => this.ExpirationTime.HasValue;

        /// <summary>
        /// Gets and sets the property SnapshotProperties. 
        /// <para>
        /// The properties of the snapshot, including how it differs from the WorkSpace as it
        /// is now.
        /// </para>
        /// </summary>
        public SnapshotProperties SnapshotProperties { get; set; }

        /// <summary>
        /// Checks to see if the SnapshotProperties property is set.
        /// </summary>
        internal bool IsSetSnapshotProperties() => this.SnapshotProperties != null;

        /// <summary>
        /// Gets and sets the property SnapshotTime. 
        /// <para>
        /// The time when the snapshot was created.
        /// </para>
        /// </summary>
        public DateTime? SnapshotTime { get; set; }

        /// <summary>
        /// Checks to see if the SnapshotTime property is set.
        /// </summary>
        internal bool IsSetSnapshotTime() => this.SnapshotTime.HasValue;
    }
}
