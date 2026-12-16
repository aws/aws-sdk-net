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

namespace Amazon.Lambda.Model
{
    /// <summary>
    /// Container for the parameters to the ListDurableExecutionJobs operation. Returns the
    /// jobs for a Lambda durable function, newest first. You can filter the results by job
    /// status, job type, and whether the job is a dry run. <para> If you specify a version
    /// in <c>FunctionName</c> or <c>Qualifier</c>, this operation returns only the jobs that
    /// you started for that version, not jobs that cover all versions. If you don't specify
    /// a version, this operation returns every job for the function. A job that you just
    /// started might not appear right away. To get a job by ID, call <c>GetDurableExecutionJob</c>.
    /// </para> <para> For more information, see <a href="https://docs.aws.amazon.com/lambda/latest/dg/durable-execution-jobs.html#durable-execution-jobs-track">Tracking
    /// jobs</a>. </para>
    /// </summary>
    public partial class ListDurableExecutionJobsRequest : AmazonLambdaRequest
    {
        /// <summary>
        /// Gets and sets the property DryRun. 
        /// <para>
        /// Specifies whether to return only dry-run jobs (<c>true</c>) or only jobs that stop
        /// executions (<c>false</c>). If you don't specify this parameter, the response includes
        /// both.
        /// </para>
        /// </summary>
        public bool? DryRun { get; set; }

        /// <summary>
        /// Checks to see if the DryRun property is set.
        /// </summary>
        internal bool IsSetDryRun() => this.DryRun.HasValue;

        /// <summary>
        /// Gets and sets the property FunctionName. 
        /// <para>
        /// The name or ARN of the Lambda durable function. You can specify the function in one
        /// of the following formats:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// Function name, such as <c>my-function</c> or <c>my-function:1</c> with a version.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Function ARN, such as <c>arn:aws:lambda:us-west-2:123456789012:function:my-function</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Partial ARN, such as <c>123456789012:function:my-function</c>.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// You can append a version number or <c>$LATEST</c> to any of the formats. For a function
        /// that uses Lambda Managed Instances, you can also append <c>$LATEST.PUBLISHED</c>.
        /// You can't specify an alias. The length constraint applies only to the full ARN. If
        /// you specify only the function name, it is limited to 64 characters in length.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 256)]
        public string FunctionName { get; set; }

        /// <summary>
        /// Checks to see if the FunctionName property is set.
        /// </summary>
        internal bool IsSetFunctionName() => this.FunctionName != null;

        /// <summary>
        /// Gets and sets the property JobStatuses. 
        /// <para>
        /// Return only the jobs that have one of these statuses. Each status can appear only
        /// once. Specify any of the following values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>IN_PROGRESS</c> – The job is running. A job is active while its status is <c>IN_PROGRESS</c>
        /// or <c>CANCELLING</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>CANCELLING</c> – A <c>CancelDurableExecutionJob</c> request is cancelling the
        /// job. The job then changes to <c>CANCELLED</c>, or to <c>COMPLETED</c>, <c>FAILED</c>,
        /// or <c>TIMED_OUT</c> if it finishes before Lambda processes the cancellation.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>CANCELLED</c> – A <c>CancelDurableExecutionJob</c> request cancelled the job.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>COMPLETED</c> – The job processed every matching execution that it found.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>FAILED</c> – The job failed. For details, see <c>FailureReason</c> in the <c>GetDurableExecutionJob</c>
        /// response.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>TIMED_OUT</c> – The job didn't finish within 12 hours.
        /// </para>
        ///  </li> </ul>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 6)]
        public List<string> JobStatuses { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the JobStatuses property is set.
        /// </summary>
        internal bool IsSetJobStatuses() => this.JobStatuses != null && (this.JobStatuses.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property JobType. 
        /// <para>
        /// Return only the jobs of this type.
        /// </para>
        /// </summary>
        public DurableExecutionJobType JobType { get; set; }

        /// <summary>
        /// Checks to see if the JobType property is set.
        /// </summary>
        internal bool IsSetJobType() => this.JobType != null;

        /// <summary>
        /// Gets and sets the property Marker. 
        /// <para>
        /// Specify the pagination token that's returned by a previous request to retrieve the
        /// next page of results. Use the same <c>FunctionName</c>, <c>Qualifier</c>, and filters
        /// as the previous request. A pagination token expires after 24 hours.
        /// </para>
        /// </summary>
        public string Marker { get; set; }

        /// <summary>
        /// Checks to see if the Marker property is set.
        /// </summary>
        internal bool IsSetMarker() => this.Marker != null;

        /// <summary>
        /// Gets and sets the property MaxItems. 
        /// <para>
        /// The maximum number of jobs to return (1-1000). The default is 100.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 1000)]
        public int? MaxItems { get; set; }

        /// <summary>
        /// Checks to see if the MaxItems property is set.
        /// </summary>
        internal bool IsSetMaxItems() => this.MaxItems.HasValue;

        /// <summary>
        /// Gets and sets the property Qualifier. 
        /// <para>
        /// Return only the jobs that you started for this function version. Specify a version
        /// number or <c>$LATEST</c>. For a function that uses Lambda Managed Instances, you can
        /// also specify <c>$LATEST.PUBLISHED</c>. You can't specify an alias. If you also specify
        /// a version in <c>FunctionName</c>, the two values must match.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 128)]
        public string Qualifier { get; set; }

        /// <summary>
        /// Checks to see if the Qualifier property is set.
        /// </summary>
        internal bool IsSetQualifier() => this.Qualifier != null;
    }
}
