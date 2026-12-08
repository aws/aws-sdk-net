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
    /// Container for the parameters to the GetResilienceScore operation. Retrieves the resilience
    /// score of a service, or previews it under a proposed scoring configuration.
    /// </summary>
    public partial class GetResilienceScoreRequest : AmazonResiliencehubv2Request
    {
        /// <summary>
        /// Gets and sets the property ScoreThresholds. 
        /// <para>
        /// The score thresholds of a proposed scoring configuration to preview.
        /// </para>
        /// </summary>
        public ScoreThresholds ScoreThresholds { get; set; }

        /// <summary>
        /// Checks to see if the ScoreThresholds property is set.
        /// </summary>
        internal bool IsSetScoreThresholds() => this.ScoreThresholds != null;

        /// <summary>
        /// Gets and sets the property ServiceArn. 
        /// <para>
        /// The ARN of the service to retrieve the score for.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 31)]
        public string ServiceArn { get; set; }

        /// <summary>
        /// Checks to see if the ServiceArn property is set.
        /// </summary>
        internal bool IsSetServiceArn() => this.ServiceArn != null;

        /// <summary>
        /// Gets and sets the property Signals. 
        /// <para>
        /// The signal settings of a proposed scoring configuration to preview.
        /// </para>
        /// </summary>
        public ScoringSignals Signals { get; set; }

        /// <summary>
        /// Checks to see if the Signals property is set.
        /// </summary>
        internal bool IsSetSignals() => this.Signals != null;
    }
}
