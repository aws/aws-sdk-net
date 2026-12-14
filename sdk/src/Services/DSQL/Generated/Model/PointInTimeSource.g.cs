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

namespace Amazon.DSQL.Model
{
    /// <summary>
    /// Specifies the source cluster and the point in its history to create a new cluster
    /// from. The point in time must be within the source cluster's recovery window. Creating
    /// a cluster from a source doesn't change the source cluster.
    /// </summary>
    public partial class PointInTimeSource
    {
        /// <summary>
        /// Gets and sets the property SourceClusterIdentifier. 
        /// <para>
        /// The source cluster's ID or ARN. You can specify the source cluster as either of the
        /// following:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// The source cluster ID.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The source cluster ARN.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// The source cluster must be in the same partition, Amazon Web Services Region, and
        /// account as the new cluster. You can specify a deleted cluster until its <c>recoverableUntil</c>
        /// time.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 2048)]
        public string SourceClusterIdentifier { get; set; }

        /// <summary>
        /// Checks to see if the SourceClusterIdentifier property is set.
        /// </summary>
        internal bool IsSetSourceClusterIdentifier() => this.SourceClusterIdentifier != null;

        /// <summary>
        /// Gets and sets the property Target. 
        /// <para>
        /// The point in the source cluster's history to create the cluster from.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public PointInTimeTarget Target { get; set; }

        /// <summary>
        /// Checks to see if the Target property is set.
        /// </summary>
        internal bool IsSetTarget() => this.Target != null;
    }
}
