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

namespace Amazon.SageMaker.Model
{
    /// <summary>
    /// Container for the parameters to the ListModelMonitorExecutions operation. Lists the
    /// executions of a model monitor configuration, newest first. Results are paginated.
    /// To get the next page, use <c>NextToken</c>. <note> <para> This operation is in public
    /// preview release for Amazon SageMaker AI and is subject to change. This feature is
    /// not recommended for production environments. </para> </note>
    /// </summary>
    public partial class ListModelMonitorExecutionsRequest : AmazonSageMakerRequest
    {
        /// <summary>
        /// Gets and sets the property MaxResults. 
        /// <para>
        /// The maximum number of results to return in the response.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 100)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// Checks to see if the MaxResults property is set.
        /// </summary>
        internal bool IsSetMaxResults() => this.MaxResults.HasValue;

        /// <summary>
        /// Gets and sets the property ModelMonitorConfigNameOrArn. 
        /// <para>
        /// The name or Amazon Resource Name (ARN) of the model monitor configuration. Specify
        /// one of the following:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// The name of the model monitor configuration.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The Amazon Resource Name (ARN) of the model monitor configuration.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 2048)]
        public string ModelMonitorConfigNameOrArn { get; set; }

        /// <summary>
        /// Checks to see if the ModelMonitorConfigNameOrArn property is set.
        /// </summary>
        internal bool IsSetModelMonitorConfigNameOrArn() => this.ModelMonitorConfigNameOrArn != null;

        /// <summary>
        /// Gets and sets the property NextToken. 
        /// <para>
        /// If the previous response was truncated, you receive this token. To get the next set
        /// of results, use it in your next request.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 8192)]
        public string NextToken { get; set; }

        /// <summary>
        /// Checks to see if the NextToken property is set.
        /// </summary>
        internal bool IsSetNextToken() => this.NextToken != null;

        /// <summary>
        /// Gets and sets the property ScheduledAfter. 
        /// <para>
        /// A filter that returns only executions that were scheduled to run after the specified
        /// time.
        /// </para>
        /// </summary>
        public DateTime? ScheduledAfter { get; set; }

        /// <summary>
        /// Checks to see if the ScheduledAfter property is set.
        /// </summary>
        internal bool IsSetScheduledAfter() => this.ScheduledAfter.HasValue;

        /// <summary>
        /// Gets and sets the property ScheduledBefore. 
        /// <para>
        /// A filter that returns only executions that were scheduled to run before the specified
        /// time.
        /// </para>
        /// </summary>
        public DateTime? ScheduledBefore { get; set; }

        /// <summary>
        /// Checks to see if the ScheduledBefore property is set.
        /// </summary>
        internal bool IsSetScheduledBefore() => this.ScheduledBefore.HasValue;

        /// <summary>
        /// Gets and sets the property StatusEquals. 
        /// <para>
        /// A filter that returns only executions with the specified status.
        /// </para>
        /// </summary>
        public ModelMonitorExecutionStatus StatusEquals { get; set; }

        /// <summary>
        /// Checks to see if the StatusEquals property is set.
        /// </summary>
        internal bool IsSetStatusEquals() => this.StatusEquals != null;
    }
}
