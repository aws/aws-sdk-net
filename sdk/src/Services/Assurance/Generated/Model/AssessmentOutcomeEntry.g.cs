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

namespace Amazon.Assurance.Model
{
    /// <summary>
    /// A compliance score in a time bucket.
    /// </summary>
    public partial class AssessmentOutcomeEntry
    {
        /// <summary>
        /// Gets and sets the property ControlId. 
        /// <para>
        /// The control this score is for. Absent at FRAMEWORK level, where the score spans the
        /// framework rather than any one control.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 256)]
        public string ControlId { get; set; }

        /// <summary>
        /// Checks to see if the ControlId property is set.
        /// </summary>
        internal bool IsSetControlId() => this.ControlId != null;

        /// <summary>
        /// Gets and sets the property OutcomePercentage. 
        /// <para>
        /// The compliance score, from 0 to 100.
        /// </para>
        /// </summary>
        public float? OutcomePercentage { get; set; }

        /// <summary>
        /// Checks to see if the OutcomePercentage property is set.
        /// </summary>
        internal bool IsSetOutcomePercentage() => this.OutcomePercentage.HasValue;
    }
}
