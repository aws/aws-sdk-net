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
    /// The filters and progress of a job that <c>StopDurableExecutionsByFunction</c> started.
    /// For more information, see <a href="https://docs.aws.amazon.com/lambda/latest/dg/durable-execution-jobs-stop.html#durable-execution-jobs-stop-progress">Stop
    /// job progress</a>.
    /// </summary>
    public partial class StopDurableExecutionsByFunctionDetails
    {
        /// <summary>
        /// Gets and sets the property ApproximateExecutionsToStopCount. 
        /// <para>
        /// The approximate number of executions that matched the filters when the job counted
        /// them, before it started stopping executions. While the job is counting, this value
        /// increases. Because executions can start, finish, or change status while the job runs,
        /// the number of executions that the job stops can differ from this count.
        /// </para>
        /// </summary>
        public long? ApproximateExecutionsToStopCount { get; set; }

        /// <summary>
        /// Checks to see if the ApproximateExecutionsToStopCount property is set.
        /// </summary>
        internal bool IsSetApproximateExecutionsToStopCount() => this.ApproximateExecutionsToStopCount.HasValue;

        /// <summary>
        /// Gets and sets the property DryRun. 
        /// <para>
        /// Specifies whether the job is a dry run, which counts the matching executions without
        /// stopping them.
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
        /// The statuses of the executions that the job stops.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 2)]
        public List<string> ExecutionStatuses { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the ExecutionStatuses property is set.
        /// </summary>
        internal bool IsSetExecutionStatuses() => this.ExecutionStatuses != null && (this.ExecutionStatuses.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Qualifier. 
        /// <para>
        /// The function version whose executions the job stops. This field isn't present for
        /// a job that covers all versions.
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
        /// The job stops only executions that started before this time. If you didn't specify
        /// <c>StartedBefore</c> in the request, this is the time when Lambda received the request.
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
        /// The reason that you specified when you started the job.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 1024)]
        public string StopReason { get; set; }

        /// <summary>
        /// Checks to see if the StopReason property is set.
        /// </summary>
        internal bool IsSetStopReason() => this.StopReason != null;

        /// <summary>
        /// Gets and sets the property StoppedExecutionCount. 
        /// <para>
        /// The number of executions that the job has stopped. This count also includes executions
        /// that had already finished when the job reached them, so it can be higher than the
        /// number of executions that the job changed to <c>STOPPED</c>. For a dry run, this value
        /// is 0.
        /// </para>
        /// </summary>
        public long? StoppedExecutionCount { get; set; }

        /// <summary>
        /// Checks to see if the StoppedExecutionCount property is set.
        /// </summary>
        internal bool IsSetStoppedExecutionCount() => this.StoppedExecutionCount.HasValue;
    }
}
