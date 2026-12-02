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
    /// Container for the parameters to the RemoveDBClusterFromDBClusterGroup operation. Removes
    /// a DB cluster from a DB cluster group. The DB cluster continues to run as a standalone
    /// DB cluster.
    /// </summary>
    public partial class RemoveDBClusterFromDBClusterGroupRequest : AmazonRDSRequest
    {
        /// <summary>
        /// Gets and sets the property DBClusterGroupIdentifier. 
        /// <para>
        /// The identifier of the DB cluster group to remove the DB cluster from.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 63)]
        public string DBClusterGroupIdentifier { get; set; }

        /// <summary>
        /// Checks to see if the DBClusterGroupIdentifier property is set.
        /// </summary>
        internal bool IsSetDBClusterGroupIdentifier() => this.DBClusterGroupIdentifier != null;

        /// <summary>
        /// Gets and sets the property DBClusterIdentifier. 
        /// <para>
        /// The identifier of the DB cluster to remove from the DB cluster group.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string DBClusterIdentifier { get; set; }

        /// <summary>
        /// Checks to see if the DBClusterIdentifier property is set.
        /// </summary>
        internal bool IsSetDBClusterIdentifier() => this.DBClusterIdentifier != null;
    }
}
