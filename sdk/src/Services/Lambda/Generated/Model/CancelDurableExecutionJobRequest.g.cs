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
    /// Container for the parameters to the CancelDurableExecutionJob operation. Cancels a
    /// job. The job status changes to <c>CANCELLING</c>, and then to <c>CANCELLED</c>. If
    /// the job finishes before Lambda processes the cancellation, its status changes to <c>COMPLETED</c>,
    /// <c>FAILED</c>, or <c>TIMED_OUT</c> instead. Executions that the job already stopped
    /// stay stopped. <para> If the job status is already <c>CANCELLING</c> or <c>CANCELLED</c>,
    /// this operation returns a successful response with the current status. If the job already
    /// finished with the status <c>COMPLETED</c>, <c>FAILED</c>, or <c>TIMED_OUT</c>, this
    /// operation returns a <c>ResourceConflictException</c>. </para> <para> For more information,
    /// see <a href="https://docs.aws.amazon.com/lambda/latest/dg/durable-execution-jobs.html#durable-execution-jobs-cancel">Cancelling
    /// a job</a>. </para>
    /// </summary>
    public partial class CancelDurableExecutionJobRequest : AmazonLambdaRequest
    {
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
        ///  
        /// <para>
        /// You don't need to specify a version. If you do, and the job wasn't started for that
        /// version or covers all versions, this operation returns a <c>ResourceNotFoundException</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 256)]
        public string FunctionName { get; set; }

        /// <summary>
        /// Checks to see if the FunctionName property is set.
        /// </summary>
        internal bool IsSetFunctionName() => this.FunctionName != null;

        /// <summary>
        /// Gets and sets the property JobId. 
        /// <para>
        /// The ID of the job. <c>StopDurableExecutionsByFunction</c> returns this ID when it
        /// starts the job.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string JobId { get; set; }

        /// <summary>
        /// Checks to see if the JobId property is set.
        /// </summary>
        internal bool IsSetJobId() => this.JobId != null;
    }
}
