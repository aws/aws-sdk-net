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
    /// This is the response object from the GetDurableExecutionJob operation.
    /// </summary>
    public partial class GetDurableExecutionJobResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property EndTimestamp. 
        /// <para>
        /// The date and time when the job finished, in Unix timestamp format. This field isn't
        /// present until the job reaches a final status.
        /// </para>
        /// </summary>
        public DateTime? EndTimestamp { get; set; }

        /// <summary>
        /// Checks to see if the EndTimestamp property is set.
        /// </summary>
        internal bool IsSetEndTimestamp() => this.EndTimestamp.HasValue;

        /// <summary>
        /// Gets and sets the property FailureReason. 
        /// <para>
        /// The reason that the job failed or timed out. This field is only present when the job
        /// status is <c>FAILED</c> or <c>TIMED_OUT</c>. For more information, see <a href="https://docs.aws.amazon.com/lambda/latest/dg/durable-execution-jobs-stop.html#durable-execution-jobs-stop-why-failed">Find
        /// out why a job failed</a>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 1024)]
        public string FailureReason { get; set; }

        /// <summary>
        /// Checks to see if the FailureReason property is set.
        /// </summary>
        internal bool IsSetFailureReason() => this.FailureReason != null;

        /// <summary>
        /// Gets and sets the property JobId. 
        /// <para>
        /// The ID of the job.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string JobId { get; set; }

        /// <summary>
        /// Checks to see if the JobId property is set.
        /// </summary>
        internal bool IsSetJobId() => this.JobId != null;

        /// <summary>
        /// Gets and sets the property JobStatus. 
        /// <para>
        /// The job has one of the following statuses:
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
        /// </summary>
        [AWSProperty(Required = true)]
        public DurableExecutionJobStatus JobStatus { get; set; }

        /// <summary>
        /// Checks to see if the JobStatus property is set.
        /// </summary>
        internal bool IsSetJobStatus() => this.JobStatus != null;

        /// <summary>
        /// Gets and sets the property JobType. 
        /// <para>
        /// The type of job.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DurableExecutionJobType JobType { get; set; }

        /// <summary>
        /// Checks to see if the JobType property is set.
        /// </summary>
        internal bool IsSetJobType() => this.JobType != null;

        /// <summary>
        /// Gets and sets the property StartTimestamp. 
        /// <para>
        /// The date and time when the job started, in Unix timestamp format.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? StartTimestamp { get; set; }

        /// <summary>
        /// Checks to see if the StartTimestamp property is set.
        /// </summary>
        internal bool IsSetStartTimestamp() => this.StartTimestamp.HasValue;

        /// <summary>
        /// Gets and sets the property StopDurableExecutionsByFunctionDetails. 
        /// <para>
        /// The filters and progress of a <c>StopDurableExecutionsByFunction</c> job.
        /// </para>
        /// </summary>
        public StopDurableExecutionsByFunctionDetails StopDurableExecutionsByFunctionDetails { get; set; }

        /// <summary>
        /// Checks to see if the StopDurableExecutionsByFunctionDetails property is set.
        /// </summary>
        internal bool IsSetStopDurableExecutionsByFunctionDetails() => this.StopDurableExecutionsByFunctionDetails != null;
    }
}
