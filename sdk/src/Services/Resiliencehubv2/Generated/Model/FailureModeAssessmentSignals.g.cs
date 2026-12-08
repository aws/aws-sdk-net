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
    /// Contains the settings of the signals that use failure mode assessment results.
    /// </summary>
    public partial class FailureModeAssessmentSignals
    {
        /// <summary>
        /// Gets and sets the property FailureModeAssessmentRecency. 
        /// <para>
        /// The settings of the failure mode assessment recency signal.
        /// </para>
        /// </summary>
        public FailureModeAssessmentRecencySignal FailureModeAssessmentRecency { get; set; }

        /// <summary>
        /// Checks to see if the FailureModeAssessmentRecency property is set.
        /// </summary>
        internal bool IsSetFailureModeAssessmentRecency() => this.FailureModeAssessmentRecency != null;

        /// <summary>
        /// Gets and sets the property FailureModeFindingResolutionRate. 
        /// <para>
        /// The settings of the failure mode finding resolution rate signal.
        /// </para>
        /// </summary>
        public FailureModeFindingResolutionRateSignal FailureModeFindingResolutionRate { get; set; }

        /// <summary>
        /// Checks to see if the FailureModeFindingResolutionRate property is set.
        /// </summary>
        internal bool IsSetFailureModeFindingResolutionRate() => this.FailureModeFindingResolutionRate != null;

        /// <summary>
        /// Gets and sets the property FailureModeFindingSeverity. 
        /// <para>
        /// The settings of the failure mode finding severity signal.
        /// </para>
        /// </summary>
        public FailureModeFindingSeveritySignal FailureModeFindingSeverity { get; set; }

        /// <summary>
        /// Checks to see if the FailureModeFindingSeverity property is set.
        /// </summary>
        internal bool IsSetFailureModeFindingSeverity() => this.FailureModeFindingSeverity != null;

        /// <summary>
        /// Gets and sets the property PolicyAchievability. 
        /// <para>
        /// The settings of the policy achievability signal.
        /// </para>
        /// </summary>
        public PolicyAchievabilitySignal PolicyAchievability { get; set; }

        /// <summary>
        /// Checks to see if the PolicyAchievability property is set.
        /// </summary>
        internal bool IsSetPolicyAchievability() => this.PolicyAchievability != null;
    }
}
