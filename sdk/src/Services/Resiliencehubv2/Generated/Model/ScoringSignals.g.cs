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

namespace Amazon.Resiliencehubv2.Model
{
    /// <summary>
    /// Contains the settings of the signals that contribute to the resilience score.
    /// </summary>
    public partial class ScoringSignals
    {
        /// <summary>
        /// Gets and sets the property FailureModeAssessment. 
        /// <para>
        /// The settings of the signals that use failure mode assessment results.
        /// </para>
        /// </summary>
        public FailureModeAssessmentSignals FailureModeAssessment { get; set; }

        /// <summary>
        /// Checks to see if the FailureModeAssessment property is set.
        /// </summary>
        internal bool IsSetFailureModeAssessment() => this.FailureModeAssessment != null;

        /// <summary>
        /// Gets and sets the property ResilienceTesting. 
        /// <para>
        /// The settings of the signals that use resilience test results.
        /// </para>
        /// </summary>
        public ResilienceTestingSignals ResilienceTesting { get; set; }

        /// <summary>
        /// Checks to see if the ResilienceTesting property is set.
        /// </summary>
        internal bool IsSetResilienceTesting() => this.ResilienceTesting != null;
    }
}
