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

namespace Amazon.Athena.Model
{
    /// <summary>
    /// Container for the parameters to the GetQueryResultStream operation. Returns query
    /// results as a raw binary stream for a single query execution specified by <c>QueryExecutionId</c>.
    /// Streams the raw result data in Apache Arrow Inter-Process Communication (IPC) Stream
    /// format without transformation. Use <a>StartQueryExecution</a> to run a query.
    /// </summary>
    public partial class GetQueryResultStreamRequest : AmazonAthenaRequest
    {
        /// <summary>
        /// Gets and sets the property QueryExecutionId. 
        /// <para>
        /// The unique ID of the query execution.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 128)]
        public string QueryExecutionId { get; set; }

        /// <summary>
        /// Checks to see if the QueryExecutionId property is set.
        /// </summary>
        internal bool IsSetQueryExecutionId() => this.QueryExecutionId != null;

        /// <summary>
        /// Gets and sets the property Range. 
        /// <para>
        /// An optional byte range header. Format: <c>bytes=N-M</c>. When specified, returns HTTP
        /// 206 with the requested byte slice.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 256)]
        public string Range { get; set; }

        /// <summary>
        /// Checks to see if the Range property is set.
        /// </summary>
        internal bool IsSetRange() => this.Range != null;
    }
}
