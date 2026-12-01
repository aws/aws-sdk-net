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

namespace Amazon.Athena.Model
{
    /// <summary>
    /// The result of translating a named query to DuckDB.
    /// </summary>
    public partial class NamedQueryCompatibilityResult
    {
        /// <summary>
        /// Gets and sets the property Confidence. 
        /// <para>
        /// The confidence that the translated query is equivalent to the original query. Valid
        /// values are <c>NO_TRANSLATION_NEEDED</c>, <c>TRANSLATED_TO_TARGET_DIALECT</c>, and
        /// <c>TRANSLATION_NEEDS_HUMAN_REVIEW</c>.
        /// </para>
        /// </summary>
        public CompatibilityConfidence Confidence { get; set; }

        /// <summary>
        /// Checks to see if the Confidence property is set.
        /// </summary>
        internal bool IsSetConfidence() => this.Confidence != null;

        /// <summary>
        /// Gets and sets the property Id. 
        /// <para>
        /// The unique ID of the translation.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 38, Max = 38)]
        public string Id { get; set; }

        /// <summary>
        /// Checks to see if the Id property is set.
        /// </summary>
        internal bool IsSetId() => this.Id != null;

        /// <summary>
        /// Gets and sets the property ResultSummary. 
        /// <para>
        /// A JSON-formatted summary of the translation, including any validation checks that
        /// were run and their results.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 8192)]
        public string ResultSummary { get; set; }

        /// <summary>
        /// Checks to see if the ResultSummary property is set.
        /// </summary>
        internal bool IsSetResultSummary() => this.ResultSummary != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The status of the translation. Valid values are <c>SUCCEEDED</c> and <c>FAILED</c>.
        /// </para>
        /// </summary>
        public CompatibilityStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property TargetQuery. 
        /// <para>
        /// The translated query string for DuckDB.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 262144)]
        public string TargetQuery { get; set; }

        /// <summary>
        /// Checks to see if the TargetQuery property is set.
        /// </summary>
        internal bool IsSetTargetQuery() => this.TargetQuery != null;
    }
}
