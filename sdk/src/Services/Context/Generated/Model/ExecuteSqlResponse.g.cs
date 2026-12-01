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
    /// This is the response object from the ExecuteSql operation.
    /// </summary>
    public partial class ExecuteSqlResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property ColumnMetadata. 
        /// <para>
        /// One entry per result column, in result order. <c>rows[i].values[j]</c> is the value
        /// of <c>columnMetadata[j]</c>.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true)]
        public List<SqlColumnMetadata> ColumnMetadata { get; set; } = AWSConfigs.InitializeCollections ? new List<SqlColumnMetadata>() : null;

        /// <summary>
        /// Checks to see if the ColumnMetadata property is set.
        /// </summary>
        internal bool IsSetColumnMetadata() => this.ColumnMetadata != null && (this.ColumnMetadata.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Rows. 
        /// <para>
        /// The result rows, in result order. Each row holds a positional list of typed values,
        /// one per column.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true)]
        public List<SqlRow> Rows { get; set; } = AWSConfigs.InitializeCollections ? new List<SqlRow>() : null;

        /// <summary>
        /// Checks to see if the Rows property is set.
        /// </summary>
        internal bool IsSetRows() => this.Rows != null && (this.Rows.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
