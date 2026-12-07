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
    /// A GlueConnectionMapping binds one resource in the connection's <c>scope</c> to an
    /// existing AWS Glue connection that you specify for it. The mapping covers every scope
    /// selector that names that resource. For a <c>redshiftNamespace</c>, AWS Context does
    /// not check which resource your AWS Glue connection targets. AWS Context does not revalidate
    /// an update that resends the stored list unchanged. A response does not return a status
    /// for each mapping.
    /// </summary>
    public partial class GlueConnectionMapping
    {
        /// <summary>
        /// Gets and sets the property GlueConnectionArn. 
        /// <para>
        /// The ARN of your AWS Glue connection for <c>path</c>, in your account and Region. Required.
        /// The connection type must be one that <c>path</c> accepts:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>redshiftNamespace</c> - A <c>REDSHIFT</c> unified connection (ConnectionSchemaVersion
        /// 2).
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>rdsInstance</c> and <c>rdsDatabase</c> - A <c>POSTGRESQL</c> unified connection,
        /// or, for an RDS DB instance, also <c>ORACLE</c>, with its <c>DATABASE</c> property
        /// set to that <c>rdsDatabase</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>snowflakeDatabase</c> - A <c>SNOWFLAKE</c> connection with a <c>ROLE_ARN</c> and
        /// its <c>DATABASE</c> property set to that database. The <c>ROLE_ARN</c> must allow
        /// <c>glue:GetConnection</c> on that connection.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// AWS Context synchronizes the database through this connection. It doesn't change <c>DATABASE</c>
        /// on a connection that it didn't create. If AWS Glue is still validating the connection,
        /// the request fails with <c>ConflictException</c>. If its validation failed, the request
        /// fails with <c>AccessDeniedException</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 2048)]
        public string GlueConnectionArn { get; set; }

        /// <summary>
        /// Checks to see if the GlueConnectionArn property is set.
        /// </summary>
        internal bool IsSetGlueConnectionArn() => this.GlueConnectionArn != null;

        /// <summary>
        /// Gets and sets the property Path. 
        /// <para>
        /// The resource that this mapping binds, root first, in the same form as <c>scope.selectors[].path</c>.
        /// Required. Contains 1–2 segments:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// On a <c>GLUE_DATA_CATALOG</c> connection, either a <c>redshiftNamespace</c> segment
        /// whose ID is an Amazon Redshift namespace ARN (<c>namespace:&lt;id&gt;</c>, or <c>namespace/&lt;id&gt;</c>
        /// for Amazon Redshift Serverless), or an <c>rdsInstance</c> segment whose ID is an Amazon
        /// RDS DB cluster or DB instance ARN (<c>cluster:&lt;id&gt;</c> or <c>db:&lt;id&gt;</c>)
        /// followed by an <c>rdsDatabase</c> segment whose ID is the database name. The ARN must
        /// be in your account and Region.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// On a <c>SNOWFLAKE</c> connection whose <c>dataSource</c> is an AWS Glue connection,
        /// a <c>snowflakeDatabase</c> segment whose ID is the database name, at most 255 characters.
        /// </para>
        ///  </li> </ul>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 2)]
        public List<PathSegment> Path { get; set; } = AWSConfigs.InitializeCollections ? new List<PathSegment>() : null;

        /// <summary>
        /// Checks to see if the Path property is set.
        /// </summary>
        internal bool IsSetPath() => this.Path != null && (this.Path.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
