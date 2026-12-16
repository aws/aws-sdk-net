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
    /// Contains the resilience scoring configuration of an account.
    /// </summary>
    public partial class ScoringConfiguration
    {
        /// <summary>
        /// Gets and sets the property Scope. 
        /// <para>
        /// The scope of the scoring configuration.
        /// </para>
        /// </summary>
        public ScoringConfigurationScope Scope { get; set; }

        /// <summary>
        /// Checks to see if the Scope property is set.
        /// </summary>
        internal bool IsSetScope() => this.Scope != null;

        /// <summary>
        /// Gets and sets the property ScoreThresholds. 
        /// <para>
        /// The score thresholds that define the score bands.
        /// </para>
        /// </summary>
        public ScoreThresholds ScoreThresholds { get; set; }

        /// <summary>
        /// Checks to see if the ScoreThresholds property is set.
        /// </summary>
        internal bool IsSetScoreThresholds() => this.ScoreThresholds != null;

        /// <summary>
        /// Gets and sets the property Signals. 
        /// <para>
        /// The settings of the signals that contribute to the resilience score.
        /// </para>
        /// </summary>
        public ScoringSignals Signals { get; set; }

        /// <summary>
        /// Checks to see if the Signals property is set.
        /// </summary>
        internal bool IsSetSignals() => this.Signals != null;

        /// <summary>
        /// Gets and sets the property Source. 
        /// <para>
        /// The source of the active scoring configuration.
        /// </para>
        /// </summary>
        public ScoringConfigurationSource Source { get; set; }

        /// <summary>
        /// Checks to see if the Source property is set.
        /// </summary>
        internal bool IsSetSource() => this.Source != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The enablement status of scoring for the account.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public EnablementStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property UpdatedAt. 
        /// <para>
        /// The timestamp when the configuration was last updated.
        /// </para>
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Checks to see if the UpdatedAt property is set.
        /// </summary>
        internal bool IsSetUpdatedAt() => this.UpdatedAt.HasValue;
    }
}
