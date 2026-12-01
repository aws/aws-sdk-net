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

namespace Amazon.Assurance.Model
{
    /// <summary>
    /// Container for the parameters to the StartResourceActivitiesQuery operation. Starts
    /// a query of the AWS API calls that an artificial intelligence (AI) agent on Amazon
    /// Bedrock AgentCore Runtime made. Use the results to audit which resources the agent
    /// touched in your account. Returns a query ID. To check the status of the query and
    /// get its results, call <c>GetResourceActivitiesQueryResults</c>. <para> The agent runtime
    /// that you query must be in your AWS account. </para>
    /// </summary>
    public partial class StartResourceActivitiesQueryRequest : AmazonAssuranceRequest
    {
        /// <summary>
        /// Gets and sets the property ActorArn. 
        /// <para>
        /// The ARN of the agent runtime whose activity to query. The agent runtime must be in
        /// your AWS account.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Max = 512)]
        public string ActorArn { get; set; }

        /// <summary>
        /// Checks to see if the ActorArn property is set.
        /// </summary>
        internal bool IsSetActorArn() => this.ActorArn != null;

        /// <summary>
        /// Gets and sets the property AggregationLevels. 
        /// <para>
        /// The ways to group the results. By default, the results include every grouping. Valid
        /// values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>ACTION</c> – Call counts for each AWS service and API action.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>RESOURCE</c> – Call counts for each resource.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>SESSION</c> – The agent sessions in the time range.
        /// </para>
        ///  </li> </ul>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 3)]
        public List<string> AggregationLevels { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the AggregationLevels property is set.
        /// </summary>
        internal bool IsSetAggregationLevels() => this.AggregationLevels != null && (this.AggregationLevels.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property EndTime. 
        /// <para>
        /// The end of the time range to query, exclusive. The default is the time of the request.
        /// </para>
        /// </summary>
        public DateTime? EndTime { get; set; }

        /// <summary>
        /// Checks to see if the EndTime property is set.
        /// </summary>
        internal bool IsSetEndTime() => this.EndTime.HasValue;

        /// <summary>
        /// Gets and sets the property EnvironmentArn. 
        /// <para>
        /// The ARN of the environment to query in.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 3, Max = 2048)]
        public string EnvironmentArn { get; set; }

        /// <summary>
        /// Checks to see if the EnvironmentArn property is set.
        /// </summary>
        internal bool IsSetEnvironmentArn() => this.EnvironmentArn != null;

        /// <summary>
        /// Gets and sets the property Filters. 
        /// <para>
        /// The filters to apply to the results. A result must match every filter. Within one
        /// filter, a result must match at least one of the values. If you don't specify any filters,
        /// the query returns all activity in the time range.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 5)]
        public List<ResourceActivitiesFilter> Filters { get; set; } = AWSConfigs.InitializeCollections ? new List<ResourceActivitiesFilter>() : null;

        /// <summary>
        /// Checks to see if the Filters property is set.
        /// </summary>
        internal bool IsSetFilters() => this.Filters != null && (this.Filters.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Project. 
        /// <para>
        /// The project to query in.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 256)]
        public string Project { get; set; }

        /// <summary>
        /// Checks to see if the Project property is set.
        /// </summary>
        internal bool IsSetProject() => this.Project != null;

        /// <summary>
        /// Gets and sets the property StartTime. 
        /// <para>
        /// The start of the time range to query, inclusive. The default is 24 hours before the
        /// request.
        /// </para>
        /// </summary>
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// Checks to see if the StartTime property is set.
        /// </summary>
        internal bool IsSetStartTime() => this.StartTime.HasValue;
    }
}
