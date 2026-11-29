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
    /// This data type is part of Observations, which is in preview release for Amazon CloudWatch
    /// Omni and is subject to change. One automatic-investigation entry: the integration
    /// that investigates observations, and the lowest severity it investigates. An entry
    /// covers the entire account.
    /// </summary>
    public partial class AutoInvestigationEntry
    {
        /// <summary>
        /// Gets and sets the property IntegrationArn. The ARN of an active AWS DevOps Agent integration
        /// in the account and Region of the configuration. At most 1011 characters, the AWS-wide
        /// ARN limit.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 1011)]
        public string IntegrationArn { get; set; }

        /// <summary>
        /// Checks to see if the IntegrationArn property is set.
        /// </summary>
        internal bool IsSetIntegrationArn() => this.IntegrationArn != null;

        /// <summary>
        /// Gets and sets the property MinimumSeverity. The lowest observation severity that starts
        /// an investigation. An investigation starts only for an observation whose severity,
        /// ranked LOW below MEDIUM below HIGH, is at or above this value. In a PutIntelligenceConfiguration
        /// request, an entry for the stored entry's integration sent without this member keeps
        /// the stored value. A new entry, or an entry for another integration, sent without it
        /// gets HIGH, so only HIGH observations start an investigation. GetIntelligenceConfiguration
        /// and the PutIntelligenceConfiguration output always show the value in effect, HIGH
        /// for an entry stored without one.
        /// </summary>
        public ObservationSeverity MinimumSeverity { get; set; }

        /// <summary>
        /// Checks to see if the MinimumSeverity property is set.
        /// </summary>
        internal bool IsSetMinimumSeverity() => this.MinimumSeverity != null;
    }
}
