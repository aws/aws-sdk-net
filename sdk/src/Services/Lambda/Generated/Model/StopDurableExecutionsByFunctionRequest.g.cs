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
    /// Container for the parameters to the StopDurableExecutionsByFunction operation. Starts
    /// a <a href="https://docs.aws.amazon.com/lambda/latest/dg/durable-execution-jobs.html">durable
    /// execution job</a> that stops the durable executions of a Lambda durable function that
    /// match the filters. Stopped executions change to <c>STOPPED</c> and can't be resumed.
    /// You get a job ID back right away. To track the job, call <c>GetDurableExecutionJob</c>,
    /// and to stop it, call <c>CancelDurableExecutionJob</c>. <para> To use this operation,
    /// you must also have permission for <c>lambda:StopDurableExecution</c> on the function's
    /// durable executions, because the job stops each execution by calling <c>StopDurableExecution</c>
    /// as you. If a stop request is denied or fails with an error that can't be retried,
    /// the job fails, and <c>FailureReason</c> says why. Executions that the job already
    /// stopped stay stopped. For more information, see <a href="https://docs.aws.amazon.com/lambda/latest/dg/durable-security.html#durable-bulk-job-permissions">Permissions
    /// for durable execution jobs</a>. </para> <para> The job can miss an execution that
    /// changes status while the job runs, or one that started shortly before the job and
    /// isn't listed yet. If matching executions remain after the job finishes, start another
    /// job. </para> <para> A function version can have one active job (status <c>IN_PROGRESS</c>
    /// or <c>CANCELLING</c>), and a job that covers all versions blocks every other job for
    /// the function. A conflicting request returns a <c>ResourceConflictException</c>. An
    /// account can have up to 5 active jobs in each Amazon Web Services Region. Beyond that,
    /// this operation returns a <c>TooManyRequestsException</c> with the reason <c>ConcurrentJobLimitExceeded</c>.
    /// Wait for a job to finish, or cancel one, before you start another. For more information,
    /// see <a href="https://docs.aws.amazon.com/lambda/latest/dg/durable-execution-jobs-stop.html#durable-execution-jobs-stop-limits">Stop
    /// job limits</a>. </para> <para> For more information, see <a href="https://docs.aws.amazon.com/lambda/latest/dg/durable-execution-jobs-stop.html">Stopping
    /// executions in bulk</a>. </para>
    /// </summary>
    public partial class StopDurableExecutionsByFunctionRequest : AmazonLambdaRequest
    {
        /// <summary>
        /// Gets and sets the property DryRun. 
        /// <para>
        /// Specifies whether to count the executions that match the filters without stopping
        /// them. <c>GetDurableExecutionJob</c> returns the count in <c>ApproximateExecutionsToStopCount</c>.
        /// A dry-run job counts toward the same job limits as a job that stops executions. The
        /// default value is <c>false</c>. For more information, see <a href="https://docs.aws.amazon.com/lambda/latest/dg/durable-execution-jobs-stop.html#durable-execution-jobs-stop-dry-run">Preview
        /// a stop job with a dry run</a>.
        /// </para>
        /// </summary>
        public bool? DryRun { get; set; }

        /// <summary>
        /// Checks to see if the DryRun property is set.
        /// </summary>
        internal bool IsSetDryRun() => this.DryRun.HasValue;

        /// <summary>
        /// Gets and sets the property ExecutionStatuses. 
        /// <para>
        /// The statuses of the executions to stop. Specify <c>RUNNING</c>, <c>PAUSED</c>, or
        /// both. Each status can appear only once. The job doesn't stop executions in other statuses,
        /// including <c>PAUSING</c>.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 2)]
        public List<string> ExecutionStatuses { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the ExecutionStatuses property is set.
        /// </summary>
        internal bool IsSetExecutionStatuses() => this.ExecutionStatuses != null && (this.ExecutionStatuses.Count > 0 || !AWSConfigs.InitializeCollections);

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
        /// Gets and sets the property Qualifier. 
        /// <para>
        /// The function version whose executions to stop. Specify a version number or <c>$LATEST</c>.
        /// For a function that uses Lambda Managed Instances, you can also specify <c>$LATEST.PUBLISHED</c>.
        /// You can't specify an alias. If you also specify a version in <c>FunctionName</c>,
        /// the two values must match. If you don't specify a version, the job stops the executions
        /// of all versions.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 128)]
        public string Qualifier { get; set; }

        /// <summary>
        /// Checks to see if the Qualifier property is set.
        /// </summary>
        internal bool IsSetQualifier() => this.Qualifier != null;

        /// <summary>
        /// Gets and sets the property StartedBefore. 
        /// <para>
        /// Stop only executions that started before this time. The default is the time when Lambda
        /// receives the request, so the job doesn't stop executions that start after you call
        /// this operation. Specify the time in Unix timestamp format. To allow for clock differences,
        /// the value can be up to 15 minutes later than the current time.
        /// </para>
        /// </summary>
        public DateTime? StartedBefore { get; set; }

        /// <summary>
        /// Checks to see if the StartedBefore property is set.
        /// </summary>
        internal bool IsSetStartedBefore() => this.StartedBefore.HasValue;

        /// <summary>
        /// Gets and sets the property StopReason. 
        /// <para>
        /// A description of why you're stopping the executions. <c>GetDurableExecutionJob</c>
        /// returns this value. Lambda doesn't add it to the stopped executions. Don't include
        /// sensitive information.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 1024)]
        public string StopReason { get; set; }

        /// <summary>
        /// Checks to see if the StopReason property is set.
        /// </summary>
        internal bool IsSetStopReason() => this.StopReason != null;
    }
}
