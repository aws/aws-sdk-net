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
    /// Container for the parameters to the UpdateExpressConfiguration operation. Updates
    /// the configuration of Amazon Redshift Serverless with express configuration. Each request
    /// can update only one of <c>configParameters</c>, <c>maxCapacity</c>, or <c>loggingConfiguration</c>.
    /// </summary>
    public partial class UpdateExpressConfigurationRequest : AmazonRedshiftServerlessRequest
    {
        /// <summary>
        /// Gets and sets the property ConfigParameters. 
        /// <para>
        /// An array of parameters to set for advanced control over a database. The update merges
        /// with the current parameters: a parameter that you leave out of the request keeps its
        /// current value. You can set the following parameters:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>datestyle</c>, <c>enable_case_sensitive_identifier</c>, <c>enable_large_strings_opt_in</c>,
        /// <c>enable_user_activity_logging</c>, <c>query_group</c>, <c>search_path</c>, and <c>use_fips_ssl</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Query monitoring rules. To remove a rule, set its value to <c>-1</c>. Setting <c>max_query_execution_time</c>
        /// to <c>-1</c> also removes its default limit. The rules and their valid ranges are
        /// as follows:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>max_io_skew</c> – 0–99
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>max_join_row_count</c> – 0–999,999,999,999,999
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>max_nested_loop_join_row_count</c> – 0–999,999,999,999,999
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>max_query_blocks_read</c> – 0–1,048,575 (1 MB blocks)
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>max_query_execution_time</c> – 0–86,399 seconds (default <c>14400</c>)
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>max_query_queue_time</c> – 0–86,399 seconds
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>max_query_temp_blocks_to_disk</c> – 0–319,815,679 (1 MB blocks)
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>max_return_row_count</c> – 0–999,999,999,999,999
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>max_scan_row_count</c> – 0–999,999,999,999,999
        /// </para>
        ///  </li> </ul> </li> </ul> 
        /// <para>
        /// The following parameters, which Amazon Redshift Serverless supports, aren't supported
        /// on the express configuration: <c>wlm_json_configuration</c>, <c>require_ssl</c>, <c>max_query_cpu_time</c>,
        /// <c>max_query_cpu_usage_percent</c>, and <c>max_cpu_skew</c>. TLS is always required.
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
        /// Gets and sets the property LoggingConfiguration. 
        /// <para>
        /// The logging configuration to update: either the audit logs exported to Amazon CloudWatch,
        /// or publishing system tables to Amazon S3 Tables. You can change only one of the two
        /// in a single request.
        /// </para>
        /// </summary>
        public LoggingConfiguration LoggingConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the LoggingConfiguration property is set.
        /// </summary>
        internal bool IsSetLoggingConfiguration() => this.LoggingConfiguration != null;

        /// <summary>
        /// Gets and sets the property MaxCapacity. 
        /// <para>
        /// The maximum capacity that Amazon Redshift Serverless with express configuration uses
        /// to serve queries, in Redshift Processing Units (RPUs). Valid values are 64–1024, in
        /// multiples of 8. To remove a previously set maximum capacity, specify <c>-1</c>. Without
        /// a maximum capacity, capacity scales up to 512 RPUs.
        /// </para>
        /// </summary>
        public int? MaxCapacity { get; set; }

        /// <summary>
        /// Checks to see if the MaxCapacity property is set.
        /// </summary>
        internal bool IsSetMaxCapacity() => this.MaxCapacity.HasValue;
    }
}
