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

namespace Amazon.CloudWatchOmni.Model
{
    /// <summary>
    /// Progress of the AgentCore batch evaluation for a hosted run.
    /// </summary>
    public partial class BatchEvaluationProgress
    {
        /// <summary>
        /// Gets and sets the property BatchEvaluationArn. The ARN of the AgentCore batch evaluation
        /// that runs the hosted run. Absent until AgentCore accepts the start of the hosted run.
        /// </summary>
        [AWSProperty(Min = 1, Max = 2048)]
        public string BatchEvaluationArn { get; set; }

        /// <summary>
        /// Checks to see if the BatchEvaluationArn property is set.
        /// </summary>
        internal bool IsSetBatchEvaluationArn() => this.BatchEvaluationArn != null;

        /// <summary>
        /// Gets and sets the property SessionsCompleted. The number of sessions that have completed.
        /// </summary>
        public int? SessionsCompleted { get; set; }

        /// <summary>
        /// Checks to see if the SessionsCompleted property is set.
        /// </summary>
        internal bool IsSetSessionsCompleted() => this.SessionsCompleted.HasValue;

        /// <summary>
        /// Gets and sets the property SessionsFailed. The number of sessions that failed.
        /// </summary>
        public int? SessionsFailed { get; set; }

        /// <summary>
        /// Checks to see if the SessionsFailed property is set.
        /// </summary>
        internal bool IsSetSessionsFailed() => this.SessionsFailed.HasValue;

        /// <summary>
        /// Gets and sets the property SessionsIgnored. The number of sessions the batch evaluation
        /// ignored.
        /// </summary>
        public int? SessionsIgnored { get; set; }

        /// <summary>
        /// Checks to see if the SessionsIgnored property is set.
        /// </summary>
        internal bool IsSetSessionsIgnored() => this.SessionsIgnored.HasValue;

        /// <summary>
        /// Gets and sets the property SessionsInProgress. The number of sessions in progress.
        /// </summary>
        public int? SessionsInProgress { get; set; }

        /// <summary>
        /// Checks to see if the SessionsInProgress property is set.
        /// </summary>
        internal bool IsSetSessionsInProgress() => this.SessionsInProgress.HasValue;

        /// <summary>
        /// Gets and sets the property TotalSessions. The total number of sessions in the batch
        /// evaluation.
        /// </summary>
        public int? TotalSessions { get; set; }

        /// <summary>
        /// Checks to see if the TotalSessions property is set.
        /// </summary>
        internal bool IsSetTotalSessions() => this.TotalSessions.HasValue;
    }
}
