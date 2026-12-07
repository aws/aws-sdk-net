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

namespace Amazon.Context.Model
{
    /// <summary>
    /// Container for the parameters to the DeleteConnection operation. Deletes a connection.
    /// While any agent context still uses the connection, the request fails with <c>ConflictException</c>.
    /// Remove the connection from each agent context with UpdateAgentContext, and wait until
    /// AWS Context has removed the connection's data from the agent context, before you retry.
    /// For a <c>DATABRICKS</c> or <c>SNOWFLAKE</c> connection, <c>deletionMode</c> specifies
    /// whether AWS Context also deletes the AWS Glue connection. If the connection stays
    /// <c>DELETING</c>, call DeleteConnection again to finish the cleanup. Deleting a connection
    /// that doesn't exist or is already being deleted succeeds, so you can safely retry.
    /// </summary>
    public partial class DeleteConnectionRequest : AmazonContextRequest
    {
        /// <summary>
        /// Gets and sets the property ConnectionId. 
        /// <para>
        /// The connection to delete, by its ID (which starts with <c>conn-</c>) or its ARN.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 180)]
        public string ConnectionId { get; set; }

        /// <summary>
        /// Checks to see if the ConnectionId property is set.
        /// </summary>
        internal bool IsSetConnectionId() => this.ConnectionId != null;

        /// <summary>
        /// Gets and sets the property DeletionMode. 
        /// <para>
        /// Specifies what happens to the connectivity resources behind the connection: the AWS
        /// Glue connection, whether AWS Context created it or you specified an existing one.
        /// AWS Context keeps the AWS Glue connections named in <c>glueConnectionMappings</c>.
        /// This member doesn't affect agent context content. To remove the connection's content
        /// from an agent context, remove the connection from the agent context with UpdateAgentContext.
        /// AWS Context never changes your source data. If you omit it, the default is <c>RETAIN</c>.
        /// It has no effect on <c>GLUE_DATA_CATALOG</c> and <c>BEDROCK_KNOWLEDGE_BASE</c> connections.
        /// </para>
        /// </summary>
        public DeletionMode DeletionMode { get; set; }

        /// <summary>
        /// Checks to see if the DeletionMode property is set.
        /// </summary>
        internal bool IsSetDeletionMode() => this.DeletionMode != null;
    }
}
