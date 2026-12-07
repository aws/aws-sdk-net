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
    /// This is the response object from the GetModelMonitorExecution operation.
    /// </summary>
    public partial class GetModelMonitorExecutionResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property ConfigVersion. 
        /// <para>
        /// The version of the model monitor configuration that the execution used.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1)]
        public long? ConfigVersion { get; set; }

        /// <summary>
        /// Checks to see if the ConfigVersion property is set.
        /// </summary>
        internal bool IsSetConfigVersion() => this.ConfigVersion.HasValue;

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
        /// Gets and sets the property EvalCriteriaVersion. 
        /// <para>
        /// The version of the Eval Criteria that the execution used.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string EvalCriteriaVersion { get; set; }

        /// <summary>
        /// Checks to see if the EvalCriteriaVersion property is set.
        /// </summary>
        internal bool IsSetEvalCriteriaVersion() => this.EvalCriteriaVersion != null;

        /// <summary>
        /// Gets and sets the property FailureReason. 
        /// <para>
        /// The reason that the execution failed, if it failed.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 1024)]
        public string FailureReason { get; set; }

        /// <summary>
        /// Checks to see if the FailureReason property is set.
        /// </summary>
        internal bool IsSetFailureReason() => this.FailureReason != null;

        /// <summary>
        /// Gets and sets the property ModelMonitorConfigArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the model monitor configuration.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 20, Max = 2048)]
        public string ModelMonitorConfigArn { get; set; }

        /// <summary>
        /// Checks to see if the ModelMonitorConfigArn property is set.
        /// </summary>
        internal bool IsSetModelMonitorConfigArn() => this.ModelMonitorConfigArn != null;

        /// <summary>
        /// Gets and sets the property ModelMonitorConfigName. 
        /// <para>
        /// The name of the model monitor configuration.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 128)]
        public string ModelMonitorConfigName { get; set; }

        /// <summary>
        /// Checks to see if the ModelMonitorConfigName property is set.
        /// </summary>
        internal bool IsSetModelMonitorConfigName() => this.ModelMonitorConfigName != null;

        /// <summary>
        /// Gets and sets the property PerScorer. 
        /// <para>
        /// The invocation counts for each scorer in the execution.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 100)]
        public List<ModelMonitorScorerStat> PerScorer { get; set; } = AWSConfigs.InitializeCollections ? new List<ModelMonitorScorerStat>() : null;

        /// <summary>
        /// Checks to see if the PerScorer property is set.
        /// </summary>
        internal bool IsSetPerScorer() => this.PerScorer != null && (this.PerScorer.Count > 0 || !AWSConfigs.InitializeCollections);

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
        /// Gets and sets the property ScorerCount. 
        /// <para>
        /// The number of scorers that the execution used.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0)]
        public int? ScorerCount { get; set; }

        /// <summary>
        /// Checks to see if the ScorerCount property is set.
        /// </summary>
        internal bool IsSetScorerCount() => this.ScorerCount.HasValue;

        /// <summary>
        /// Gets and sets the property ScorerInvocationsFailed. 
        /// <para>
        /// The number of scorer invocations that failed.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0)]
        public long? ScorerInvocationsFailed { get; set; }

        /// <summary>
        /// Checks to see if the ScorerInvocationsFailed property is set.
        /// </summary>
        internal bool IsSetScorerInvocationsFailed() => this.ScorerInvocationsFailed.HasValue;

        /// <summary>
        /// Gets and sets the property ScorerInvocationsRun. 
        /// <para>
        /// The number of scorer invocations that ran.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0)]
        public long? ScorerInvocationsRun { get; set; }

        /// <summary>
        /// Checks to see if the ScorerInvocationsRun property is set.
        /// </summary>
        internal bool IsSetScorerInvocationsRun() => this.ScorerInvocationsRun.HasValue;

        /// <summary>
        /// Gets and sets the property ScorerInvocationsSucceeded. 
        /// <para>
        /// The number of scorer invocations that succeeded.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0)]
        public long? ScorerInvocationsSucceeded { get; set; }

        /// <summary>
        /// Checks to see if the ScorerInvocationsSucceeded property is set.
        /// </summary>
        internal bool IsSetScorerInvocationsSucceeded() => this.ScorerInvocationsSucceeded.HasValue;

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
        /// Gets and sets the property TracesRead. 
        /// <para>
        /// The number of traces that the execution read.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0)]
        public long? TracesRead { get; set; }

        /// <summary>
        /// Checks to see if the TracesRead property is set.
        /// </summary>
        internal bool IsSetTracesRead() => this.TracesRead.HasValue;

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
