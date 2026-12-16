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
    /// Defines the settings of the failure mode assessment recency signal.
    /// </summary>
    public partial class FailureModeAssessmentRecencySignal
    {
        /// <summary>
        /// Gets and sets the property StalenessThresholdDays. 
        /// <para>
        /// The number of days after which the latest assessment counts as stale, from 1 to 90.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 90)]
        public int? StalenessThresholdDays { get; set; }

        /// <summary>
        /// Checks to see if the StalenessThresholdDays property is set.
        /// </summary>
        internal bool IsSetStalenessThresholdDays() => this.StalenessThresholdDays.HasValue;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The enablement status of the signal.
        /// </para>
        /// </summary>
        public EnablementStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property Weight. 
        /// <para>
        /// The weight of the signal in the resilience score.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 100)]
        public int? Weight { get; set; }

        /// <summary>
        /// Checks to see if the Weight property is set.
        /// </summary>
        internal bool IsSetWeight() => this.Weight.HasValue;
    }
}
