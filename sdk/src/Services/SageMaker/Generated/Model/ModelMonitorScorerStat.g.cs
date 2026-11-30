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
    /// The invocation counts for one scorer in an execution.
    /// </summary>
    public partial class ModelMonitorScorerStat
    {
        /// <summary>
        /// Gets and sets the property EvaluatorArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the evaluator.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 20, Max = 1011)]
        public string EvaluatorArn { get; set; }

        /// <summary>
        /// Checks to see if the EvaluatorArn property is set.
        /// </summary>
        internal bool IsSetEvaluatorArn() => this.EvaluatorArn != null;

        /// <summary>
        /// Gets and sets the property FailureKind. 
        /// <para>
        /// The kind of failure, if the scorer's invocations failed.
        /// </para>
        /// </summary>
        public string FailureKind { get; set; }

        /// <summary>
        /// Checks to see if the FailureKind property is set.
        /// </summary>
        internal bool IsSetFailureKind() => this.FailureKind != null;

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
    }
}
