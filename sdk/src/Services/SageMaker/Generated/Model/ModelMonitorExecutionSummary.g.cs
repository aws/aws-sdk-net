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
    /// Summary information about an execution of a model monitor configuration.
    /// </summary>
    public partial class ModelMonitorExecutionSummary
    {
        /// <summary>
        /// Gets and sets the property EndedAt. 
        /// <para>
        /// The date and time that the execution ended.
        /// </para>
        /// </summary>
        public DateTime? EndedAt { get; set; }

        /// <summary>
        /// Checks to see if the EndedAt property is set.
        /// </summary>
        internal bool IsSetEndedAt() => this.EndedAt.HasValue;

        /// <summary>
        /// Gets and sets the property ReasonCode. 
        /// <para>
        /// The reason that the execution produced no scored result. This field is absent when
        /// the execution produced a scored result.
        /// </para>
        /// </summary>
        public ModelMonitorExecutionReasonCode ReasonCode { get; set; }

        /// <summary>
        /// Checks to see if the ReasonCode property is set.
        /// </summary>
        internal bool IsSetReasonCode() => this.ReasonCode != null;

        /// <summary>
        /// Gets and sets the property ScheduledAt. 
        /// <para>
        /// The date and time that the execution was scheduled to run.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? ScheduledAt { get; set; }

        /// <summary>
        /// Checks to see if the ScheduledAt property is set.
        /// </summary>
        internal bool IsSetScheduledAt() => this.ScheduledAt.HasValue;

        /// <summary>
        /// Gets and sets the property StartedAt. 
        /// <para>
        /// The date and time that the execution started.
        /// </para>
        /// </summary>
        public DateTime? StartedAt { get; set; }

        /// <summary>
        /// Checks to see if the StartedAt property is set.
        /// </summary>
        internal bool IsSetStartedAt() => this.StartedAt.HasValue;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The status of the execution.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public ModelMonitorExecutionStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property TracesSampled. 
        /// <para>
        /// The number of traces that the execution sampled.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0)]
        public long? TracesSampled { get; set; }

        /// <summary>
        /// Checks to see if the TracesSampled property is set.
        /// </summary>
        internal bool IsSetTracesSampled() => this.TracesSampled.HasValue;
    }
}
