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
    /// Container for the parameters to the ListAssessmentOutcomes operation. Returns the
    /// compliance score of a framework in a project over a time range. You can narrow the
    /// score to one control, one resource, or one control on one resource. You can also get
    /// one score per control for a resource. <para> The operation returns either the current
    /// score or a history of scores, depending on whether you specify a time range. </para>
    /// <ul> <li> <para> Current score. If you don't specify <c>startTime</c> or <c>endTime</c>,
    /// and you use the default <c>LAST</c> statistic, the operation returns the most recent
    /// score as a single data point. Its <c>timestamp</c> is the time of the assessment that
    /// produced the score. This option isn't available when you get one score per control.
    /// </para> </li> <li> <para> History. If you specify <c>startTime</c>, <c>endTime</c>,
    /// or both, or you specify the <c>MAX</c>, <c>MIN</c>, or <c>AVG</c> statistic, the operation
    /// divides the time range into buckets of one hour or one day (set by <c>period</c>).
    /// It returns one data point for each bucket that has a score, newest first. Buckets
    /// with no score are left out, so match each data point to its bucket by <c>timestamp</c>.
    /// </para> </li> </ul> <para> Specify times in UTC. The time range includes <c>startTime</c>
    /// and excludes <c>endTime</c>. </para>
    /// </summary>
    public partial class ListAssessmentOutcomesRequest : AmazonAssuranceRequest
    {
        /// <summary>
        /// Gets and sets the property AggregationLevel. 
        /// <para>
        /// The level of the scores in each point. Specify one of the following values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>FRAMEWORK</c> – One score for the framework. This is the default.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>CONTROL</c> – One score for each control that has a score in the bucket. The controls
        /// can differ from one point to the next. Specify a window with <c>startTime</c> and
        /// <c>endTime</c>, or use the <c>MAX</c>, <c>MIN</c>, or <c>AVG</c> statistic.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// You can specify this parameter only together with <c>resourceIdentifier</c>, and not
        /// together with <c>controlId</c>.
        /// </para>
        /// </summary>
        public AggregationLevel AggregationLevel { get; set; }

        /// <summary>
        /// Checks to see if the AggregationLevel property is set.
        /// </summary>
        internal bool IsSetAggregationLevel() => this.AggregationLevel != null;

        /// <summary>
        /// Gets and sets the property ControlId. 
        /// <para>
        /// Narrows the series to one control's score over time. Omit for the whole framework's
        /// score over time.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 256)]
        public string ControlId { get; set; }

        /// <summary>
        /// Checks to see if the ControlId property is set.
        /// </summary>
        internal bool IsSetControlId() => this.ControlId != null;

        /// <summary>
        /// Gets and sets the property EndTime. 
        /// <para>
        /// The end of the window, exclusive, in UTC. The default is the time of the request.
        /// <c>endTime</c> must be later than <c>startTime</c>. To get the most recent score instead
        /// of a series, omit both <c>startTime</c> and <c>endTime</c>.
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
        /// The ARN of the environment.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 3, Max = 2048)]
        public string EnvironmentArn { get; set; }

        /// <summary>
        /// Checks to see if the EnvironmentArn property is set.
        /// </summary>
        internal bool IsSetEnvironmentArn() => this.EnvironmentArn != null;

        /// <summary>
        /// Gets and sets the property Framework. 
        /// <para>
        /// The name of the framework.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 256)]
        public string Framework { get; set; }

        /// <summary>
        /// Checks to see if the Framework property is set.
        /// </summary>
        internal bool IsSetFramework() => this.Framework != null;

        /// <summary>
        /// Gets and sets the property FrameworkVersion. 
        /// <para>
        /// The version of the framework.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string FrameworkVersion { get; set; }

        /// <summary>
        /// Checks to see if the FrameworkVersion property is set.
        /// </summary>
        internal bool IsSetFrameworkVersion() => this.FrameworkVersion != null;

        /// <summary>
        /// Gets and sets the property MaxResults. 
        /// <para>
        /// The maximum number of points to return on one page. If you omit it, the operation
        /// uses its default page size.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 1000)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// Checks to see if the MaxResults property is set.
        /// </summary>
        internal bool IsSetMaxResults() => this.MaxResults.HasValue;

        /// <summary>
        /// Gets and sets the property NextToken. 
        /// <para>
        /// The token for the next page of results, from a previous response.
        /// </para>
        /// </summary>
        [AWSProperty(Max = 2048)]
        public string NextToken { get; set; }

        /// <summary>
        /// Checks to see if the NextToken property is set.
        /// </summary>
        internal bool IsSetNextToken() => this.NextToken != null;

        /// <summary>
        /// Gets and sets the property Period. 
        /// <para>
        /// The width of each time bucket. Valid values are <c>ONE_HOUR</c> and <c>ONE_DAY</c>.
        /// The default is <c>ONE_DAY</c>. This parameter has no effect when the response is the
        /// most recent score.
        /// </para>
        /// </summary>
        public AssessmentOutcomePeriod Period { get; set; }

        /// <summary>
        /// Checks to see if the Period property is set.
        /// </summary>
        internal bool IsSetPeriod() => this.Period != null;

        /// <summary>
        /// Gets and sets the property Project. 
        /// <para>
        /// The project the request is scoped to.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 256)]
        public string Project { get; set; }

        /// <summary>
        /// Checks to see if the Project property is set.
        /// </summary>
        internal bool IsSetProject() => this.Project != null;

        /// <summary>
        /// Gets and sets the property ResourceIdentifier. 
        /// <para>
        /// Use this parameter to narrow the series to one resource. Specify the resource identifier
        /// that <c>ListDiscoveredResources</c> returns, which is its ARN if one exists, or its
        /// AWS Config resource type and resource ID (separated by a slash) otherwise. If you
        /// omit this parameter, the series reports the score for the whole project.
        /// </para>
        /// </summary>
        [AWSProperty(Max = 512)]
        public string ResourceIdentifier { get; set; }

        /// <summary>
        /// Checks to see if the ResourceIdentifier property is set.
        /// </summary>
        internal bool IsSetResourceIdentifier() => this.ResourceIdentifier != null;

        /// <summary>
        /// Gets and sets the property StartTime. 
        /// <para>
        /// The start of the window, inclusive, in UTC. The default is 7 days before <c>endTime</c>.
        /// To get the most recent score instead of a series, omit both <c>startTime</c> and <c>endTime</c>.
        /// </para>
        /// </summary>
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// Checks to see if the StartTime property is set.
        /// </summary>
        internal bool IsSetStartTime() => this.StartTime.HasValue;

        /// <summary>
        /// Gets and sets the property Statistic. 
        /// <para>
        /// How AWS Assurance combines the scores of the assessments in a bucket. Specify one
        /// of the following values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>LAST</c> – The score of the most recent assessment in the bucket. If that assessment
        /// has no score, the bucket is left out. This is the default.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>MAX</c> – The highest score in the bucket.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>MIN</c> – The lowest score in the bucket.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>AVG</c> – The average score in the bucket. Each assessment counts once, so assessments
        /// that run more often carry more weight.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// At <c>CONTROL</c> aggregation, the statistic is applied to each control separately.
        /// </para>
        /// </summary>
        public AssessmentOutcomeStat Statistic { get; set; }

        /// <summary>
        /// Checks to see if the Statistic property is set.
        /// </summary>
        internal bool IsSetStatistic() => this.Statistic != null;
    }
}
