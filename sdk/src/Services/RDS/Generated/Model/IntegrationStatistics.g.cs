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
    /// Statistics for an integration with an Amazon S3 Tables target, such as replication
    /// lag and table counts. The service returns them only when you describe a single integration.
    /// </summary>
    public partial class IntegrationStatistics
    {
        /// <summary>
        /// Gets and sets the property ReplicationLagMilliseconds. 
        /// <para>
        /// The replication lag, in milliseconds, between the source and the Amazon S3 Tables
        /// target.
        /// </para>
        /// </summary>
        public long? ReplicationLagMilliseconds { get; set; }

        /// <summary>
        /// Checks to see if the ReplicationLagMilliseconds property is set.
        /// </summary>
        internal bool IsSetReplicationLagMilliseconds() => this.ReplicationLagMilliseconds.HasValue;

        /// <summary>
        /// Gets and sets the property TablesDropped. 
        /// <para>
        /// The number of tables that the integration has dropped from replication.
        /// </para>
        /// </summary>
        public long? TablesDropped { get; set; }

        /// <summary>
        /// Checks to see if the TablesDropped property is set.
        /// </summary>
        internal bool IsSetTablesDropped() => this.TablesDropped.HasValue;

        /// <summary>
        /// Gets and sets the property TablesErrored. 
        /// <para>
        /// The number of tables that are in an error state.
        /// </para>
        /// </summary>
        public long? TablesErrored { get; set; }

        /// <summary>
        /// Checks to see if the TablesErrored property is set.
        /// </summary>
        internal bool IsSetTablesErrored() => this.TablesErrored.HasValue;

        /// <summary>
        /// Gets and sets the property TablesReplicating. 
        /// <para>
        /// The number of tables that the integration is currently replicating.
        /// </para>
        /// </summary>
        public long? TablesReplicating { get; set; }

        /// <summary>
        /// Checks to see if the TablesReplicating property is set.
        /// </summary>
        internal bool IsSetTablesReplicating() => this.TablesReplicating.HasValue;
    }
}
