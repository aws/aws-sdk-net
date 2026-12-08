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
    /// Contains the data behind the sub-score of a signal.
    /// </summary>
    public partial class ScoreSignalDetails
    {
        /// <summary>
        /// Gets and sets the property FailureModeFindingResolutionRate. 
        /// <para>
        /// The data behind the failure mode finding resolution rate signal.
        /// </para>
        /// </summary>
        public FailureModeFindingResolutionRateDetails FailureModeFindingResolutionRate { get; set; }

        /// <summary>
        /// Checks to see if the FailureModeFindingResolutionRate property is set.
        /// </summary>
        internal bool IsSetFailureModeFindingResolutionRate() => this.FailureModeFindingResolutionRate != null;

        /// <summary>
        /// Gets and sets the property FailureModeFindingSeverity. 
        /// <para>
        /// The data behind the failure mode finding severity signal.
        /// </para>
        /// </summary>
        public FailureModeFindingSeverityDetails FailureModeFindingSeverity { get; set; }

        /// <summary>
        /// Checks to see if the FailureModeFindingSeverity property is set.
        /// </summary>
        internal bool IsSetFailureModeFindingSeverity() => this.FailureModeFindingSeverity != null;

        /// <summary>
        /// Gets and sets the property TestRunSuccessRate. 
        /// <para>
        /// The data behind the test run success rate signal.
        /// </para>
        /// </summary>
        public TestRunSuccessRateDetails TestRunSuccessRate { get; set; }

        /// <summary>
        /// Checks to see if the TestRunSuccessRate property is set.
        /// </summary>
        internal bool IsSetTestRunSuccessRate() => this.TestRunSuccessRate != null;
    }
}
