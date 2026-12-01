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

namespace Amazon.RedshiftServerless.Model
{
    /// <summary>
    /// The configuration of Amazon Redshift Serverless with express configuration.
    /// </summary>
    public partial class ExpressConfiguration
    {
        /// <summary>
        /// Gets and sets the property ConfigParameters. 
        /// <para>
        /// An array of parameters that are set for Amazon Redshift Serverless with express configuration.
        /// The response includes default values for parameters that you haven't set. Query monitoring
        /// rule parameters such as <c>max_join_row_count</c> are not returned when they are not
        /// set or are set to <c>-1</c>. The exception is <c>max_query_execution_time</c>, which
        /// defaults to <c>14400</c>.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<ConfigParameter> ConfigParameters { get; set; } = AWSConfigs.InitializeCollections ? new List<ConfigParameter>() : null;

        /// <summary>
        /// Checks to see if the ConfigParameters property is set.
        /// </summary>
        internal bool IsSetConfigParameters() => this.ConfigParameters != null && (this.ConfigParameters.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property DbName. 
        /// <para>
        /// The name of the database. The value is always <c>dev</c>.
        /// </para>
        /// </summary>
        public string DbName { get; set; }

        /// <summary>
        /// Checks to see if the DbName property is set.
        /// </summary>
        internal bool IsSetDbName() => this.DbName != null;

        /// <summary>
        /// Gets and sets the property Endpoint. 
        /// <para>
        /// The service-managed regional endpoint that you run queries against, in the form <c>express-default.express.region.redshift-serverless.amazonaws.com</c>.
        /// The port is always <c>5439</c>.
        /// </para>
        /// </summary>
        public Endpoint Endpoint { get; set; }

        /// <summary>
        /// Checks to see if the Endpoint property is set.
        /// </summary>
        internal bool IsSetEndpoint() => this.Endpoint != null;

        /// <summary>
        /// Gets and sets the property LoggingConfiguration. 
        /// <para>
        /// The logging configuration of Amazon Redshift Serverless with express configuration:
        /// the audit logs exported to Amazon CloudWatch and the status of publishing system tables
        /// to Amazon S3 Tables.
        /// </para>
        /// </summary>
        public LoggingConfigurationStatus LoggingConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the LoggingConfiguration property is set.
        /// </summary>
        internal bool IsSetLoggingConfiguration() => this.LoggingConfiguration != null;

        /// <summary>
        /// Gets and sets the property MaxCapacity. 
        /// <para>
        /// The maximum capacity that Amazon Redshift Serverless with express configuration uses
        /// to serve queries, in Redshift Processing Units (RPUs). The response omits this field
        /// when no maximum capacity is set. In that case, capacity scales up to 512 RPUs.
        /// </para>
        /// </summary>
        public int? MaxCapacity { get; set; }

        /// <summary>
        /// Checks to see if the MaxCapacity property is set.
        /// </summary>
        internal bool IsSetMaxCapacity() => this.MaxCapacity.HasValue;

        /// <summary>
        /// Gets and sets the property WorkgroupArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the default endpoint, in the form <c>arn:aws-partition:redshift-serverless:region:account-id:workgroup/express/express-default</c>.
        /// </para>
        /// </summary>
        public string WorkgroupArn { get; set; }

        /// <summary>
        /// Checks to see if the WorkgroupArn property is set.
        /// </summary>
        internal bool IsSetWorkgroupArn() => this.WorkgroupArn != null;

        /// <summary>
        /// Gets and sets the property WorkgroupName. 
        /// <para>
        /// The name of the default endpoint. The value is always <c>express-default</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 3, Max = 63)]
        public string WorkgroupName { get; set; }

        /// <summary>
        /// Checks to see if the WorkgroupName property is set.
        /// </summary>
        internal bool IsSetWorkgroupName() => this.WorkgroupName != null;
    }
}
