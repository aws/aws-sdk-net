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

namespace Amazon.RDS.Model
{
    /// <summary>
    /// Container for the parameters to the DeleteDBClusterGroupSnapshot operation. Deletes
    /// a DB cluster group snapshot.
    /// </summary>
    public partial class DeleteDBClusterGroupSnapshotRequest : AmazonRDSRequest
    {
        /// <summary>
        /// Gets and sets the property DBClusterGroupSnapshotIdentifier. 
        /// <para>
        /// The identifier of the DB cluster group snapshot to delete.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 255)]
        public string DBClusterGroupSnapshotIdentifier { get; set; }

        /// <summary>
        /// Checks to see if the DBClusterGroupSnapshotIdentifier property is set.
        /// </summary>
        internal bool IsSetDBClusterGroupSnapshotIdentifier() => this.DBClusterGroupSnapshotIdentifier != null;
    }
}
