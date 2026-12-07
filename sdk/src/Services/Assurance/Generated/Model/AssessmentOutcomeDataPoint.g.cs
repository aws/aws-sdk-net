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
    /// The compliance scores for one time bucket.
    /// </summary>
    public partial class AssessmentOutcomeDataPoint
    {
        /// <summary>
        /// Gets and sets the property Outcomes. 
        /// <para>
        /// The scores in the bucket. At <c>FRAMEWORK</c> aggregation, this list contains one
        /// entry with no <c>controlId</c>. At <c>CONTROL</c> aggregation, it contains one entry
        /// for each control that has a score in the bucket, in ascending order of control ID.
        /// The list is never empty.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Max = 1000)]
        public List<AssessmentOutcomeEntry> Outcomes { get; set; } = AWSConfigs.InitializeCollections ? new List<AssessmentOutcomeEntry>() : null;

        /// <summary>
        /// Checks to see if the Outcomes property is set.
        /// </summary>
        internal bool IsSetOutcomes() => this.Outcomes != null && (this.Outcomes.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Timestamp. 
        /// <para>
        /// The start of the bucket that the point covers. When the response is the most recent
        /// score, this is the time of the assessment that produced the score.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? Timestamp { get; set; }

        /// <summary>
        /// Checks to see if the Timestamp property is set.
        /// </summary>
        internal bool IsSetTimestamp() => this.Timestamp.HasValue;
    }
}
