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
    /// One segment of a resource hierarchy path: the hierarchy <c>level</c>, such as <c>database</c>
    /// or <c>table</c>, and the <c>id</c> of the resource at that level. Both are required.
    /// 
    ///  
    /// <para>
    /// In a <c>GLUE_DATA_CATALOG</c> connection's scope, the level <c>glueService</c> names
    /// a service instead of a resource. Its <c>id</c> is one of the following:
    /// </para>
    ///  <ul> <li> 
    /// <para>
    ///  <c>GLUE</c> - AWS Glue databases and tables.
    /// </para>
    ///  </li> <li> 
    /// <para>
    ///  <c>SAGEMAKER_AI</c> - Amazon SageMaker AI resources.
    /// </para>
    ///  </li> <li> 
    /// <para>
    ///  <c>REDSHIFT</c> - Amazon Redshift resources.
    /// </para>
    ///  </li> <li> 
    /// <para>
    ///  <c>RDS</c> - Amazon RDS resources.
    /// </para>
    ///  </li> <li> 
    /// <para>
    ///  <c>MSK</c> - Amazon Managed Streaming for Apache Kafka (Amazon MSK) resources.
    /// </para>
    ///  </li> <li> 
    /// <para>
    ///  <c>KINESIS</c> - Amazon Kinesis Data Streams resources.
    /// </para>
    ///  </li> <li> 
    /// <para>
    ///  <c>FIREHOSE</c> - Amazon Data Firehose resources.
    /// </para>
    ///  </li> <li> 
    /// <para>
    ///  <c>DYNAMODB</c> - Amazon DynamoDB resources.
    /// </para>
    ///  </li> <li> 
    /// <para>
    ///  <c>KEYSPACES</c> - Amazon Keyspaces (for Apache Cassandra) resources.
    /// </para>
    ///  </li> <li> 
    /// <para>
    ///  <c>ELASTICACHE</c> - Amazon ElastiCache resources.
    /// </para>
    ///  </li> <li> 
    /// <para>
    ///  <c>OPENSEARCH</c> - Amazon OpenSearch Service resources.
    /// </para>
    ///  </li> <li> 
    /// <para>
    ///  <c>NEPTUNE</c> - Amazon Neptune resources.
    /// </para>
    ///  </li> <li> 
    /// <para>
    ///  <c>TIMESTREAM</c> - Amazon Timestream resources.
    /// </para>
    ///  </li> <li> 
    /// <para>
    ///  <c>ATHENA</c> - Amazon Athena resources.
    /// </para>
    ///  </li> <li> 
    /// <para>
    ///  <c>GLUE_SCHEMA_REGISTRY</c> - AWS Glue Schema Registry resources.
    /// </para>
    ///  </li> <li> 
    /// <para>
    ///  <c>S3</c> - Amazon S3 resources.
    /// </para>
    ///  </li> <li> 
    /// <para>
    ///  <c>S3_VECTORS</c> - Amazon S3 Vectors resources.
    /// </para>
    ///  </li> </ul> 
    /// <para>
    /// Every later segment of the selector must name a level of that service. Any other value,
    /// a second <c>glueService</c> segment, or a <c>glueService</c> segment in any other
    /// position returns <c>ValidationException</c>. A resource path never contains <c>glueService</c>.
    /// </para>
    /// </summary>
    public partial class PathSegment
    {
        /// <summary>
        /// Gets and sets the property Id. 
        /// <para>
        /// The ID of the resource at this level. Non-blank. Can contain spaces, backticks, and
        /// <c>%</c> (it is a resource name), but no control characters. AWS Context matches it
        /// exactly.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 1024)]
        public string Id { get; set; }

        /// <summary>
        /// Checks to see if the Id property is set.
        /// </summary>
        internal bool IsSetId() => this.Id != null;

        /// <summary>
        /// Gets and sets the property Level. 
        /// <para>
        /// The hierarchy level name for this segment (for example, "database", "table"). Non-blank,
        /// no whitespace.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 1024)]
        public string Level { get; set; }

        /// <summary>
        /// Checks to see if the Level property is set.
        /// </summary>
        internal bool IsSetLevel() => this.Level != null;
    }
}
