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
    /// Container for the parameters to the ExecuteSql operation. Runs one read-only SQL query
    /// over the tables of a connection in an agent context, and returns the result as typed
    /// columns and rows. Use this to read structured data directly when you can write the
    /// query yourself. If the result's rows are larger than 5 MiB, the call fails with <c>ValidationException</c>.
    /// Add a <c>LIMIT</c> clause or select fewer columns.
    /// </summary>
    public partial class ExecuteSqlRequest : AmazonContextRequest
    {
        /// <summary>
        /// Gets and sets the property AgentContextId. 
        /// <para>
        /// The agent context that owns the connection, by ID or full ARN.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 180)]
        public string AgentContextId { get; set; }

        /// <summary>
        /// Checks to see if the AgentContextId property is set.
        /// </summary>
        internal bool IsSetAgentContextId() => this.AgentContextId != null;

        /// <summary>
        /// Gets and sets the property ConnectionId. 
        /// <para>
        /// The connection to run against. Must be a GLUE_DATA_CATALOG connection linked to the
        /// agent context. Its access configuration (<c>accessConfig</c>) determines how AWS Context
        /// reads the tables.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 180)]
        public string ConnectionId { get; set; }

        /// <summary>
        /// Checks to see if the ConnectionId property is set.
        /// </summary>
        internal bool IsSetConnectionId() => this.ConnectionId != null;

        /// <summary>
        /// Gets and sets the property Query. 
        /// <para>
        /// The query to run: a SQL statement and the AWS Glue tables that it reads. For the SQL
        /// rules and limits, see <c>SqlQuery</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public SqlDataQuery Query { get; set; }

        /// <summary>
        /// Checks to see if the Query property is set.
        /// </summary>
        internal bool IsSetQuery() => this.Query != null;
    }
}
