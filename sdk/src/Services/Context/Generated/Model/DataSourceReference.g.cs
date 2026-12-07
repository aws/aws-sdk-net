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
    /// Typed reference to the external data source a connection binds to: its <c>type</c>
    /// and its <c>location</c>.
    /// </summary>
    public partial class DataSourceReference
    {
        /// <summary>
        /// Gets and sets the property Location. 
        /// <para>
        /// Where the data source lives. For this scope, an AWS ARN only.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DataSourceLocation Location { get; set; }

        /// <summary>
        /// Checks to see if the Location property is set.
        /// </summary>
        internal bool IsSetLocation() => this.Location != null;

        /// <summary>
        /// Gets and sets the property Type. 
        /// <para>
        /// The kind of data source.
        /// </para>
        ///  
        /// <para>
        /// Valid values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>GLUE_DATA_CATALOG</c> - An AWS Glue Data Catalog, or an AWS Glue connection that
        /// fronts a federated AWS data source.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>BEDROCK_KNOWLEDGE_BASE</c> - An Amazon Bedrock knowledge base.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>DATABRICKS</c> - A Databricks third-party catalog.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>SNOWFLAKE</c> - A Snowflake third-party catalog.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true)]
        public ConnectionType Type { get; set; }

        /// <summary>
        /// Checks to see if the Type property is set.
        /// </summary>
        internal bool IsSetType() => this.Type != null;
    }
}
