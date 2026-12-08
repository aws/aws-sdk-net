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
    /// Contains one signal that contributes to the resilience score.
    /// </summary>
    public partial class ScoreSignal
    {
        /// <summary>
        /// Gets and sets the property Details. 
        /// <para>
        /// The data behind the sub-score of the signal.
        /// </para>
        /// </summary>
        public ScoreSignalDetails Details { get; set; }

        /// <summary>
        /// Checks to see if the Details property is set.
        /// </summary>
        internal bool IsSetDetails() => this.Details != null;

        /// <summary>
        /// Gets and sets the property Name. 
        /// <para>
        /// The name of the signal.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public ScoreSignalName Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The status of the signal.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public ScoreSignalStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property SubScore. 
        /// <para>
        /// The sub-score of the signal, from 0 to 100.
        /// </para>
        /// </summary>
        public double? SubScore { get; set; }

        /// <summary>
        /// Checks to see if the SubScore property is set.
        /// </summary>
        internal bool IsSetSubScore() => this.SubScore.HasValue;

        /// <summary>
        /// Gets and sets the property Weight. 
        /// <para>
        /// The weight of the signal in the resilience score.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public int? Weight { get; set; }

        /// <summary>
        /// Checks to see if the Weight property is set.
        /// </summary>
        internal bool IsSetWeight() => this.Weight.HasValue;
    }
}
