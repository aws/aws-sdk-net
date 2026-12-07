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
    /// A SQL statement for ExecuteSql to run, and the AWS Glue tables that the statement
    /// reads.
    /// </summary>
    public partial class SqlQuery
    {
        /// <summary>
        /// Gets and sets the property Statement. 
        /// <para>
        /// One read-only SELECT or WITH statement, without a trailing <c>;</c>, in PostgreSQL-compatible
        /// SQL as the query engine parses it. Double-quote every identifier: unquoted identifiers
        /// are upper-cased and matching is case-sensitive. Reference each table by its quoted,
        /// fully qualified AWS Glue table ARN, for example <c>SELECT "order_id" FROM "arn:aws:glue:us-east-1:111122223333:table/db/orders"
        /// LIMIT 10</c>. At most 50,000 rows are returned whatever the statement's own LIMIT.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true, Min = 1, Max = 35000)]
        public string Statement { get; set; }

        /// <summary>
        /// Checks to see if the Statement property is set.
        /// </summary>
        internal bool IsSetStatement() => this.Statement != null;

        /// <summary>
        /// Gets and sets the property Tables. 
        /// <para>
        /// Every table the statement reads. The service does not parse the SQL to find tables,
        /// and the engine resolves only the tables listed here.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 10)]
        public List<SqlTableReference> Tables { get; set; } = AWSConfigs.InitializeCollections ? new List<SqlTableReference>() : null;

        /// <summary>
        /// Checks to see if the Tables property is set.
        /// </summary>
        internal bool IsSetTables() => this.Tables != null && (this.Tables.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
