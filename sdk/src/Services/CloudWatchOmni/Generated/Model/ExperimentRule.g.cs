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
    /// The pass criteria for a run, set on StartExperimentRun or on the PutExperimentRunResults
    /// call that creates the run. A case passes when every case criterion holds; the run
    /// passes when every gate holds.
    /// </summary>
    public partial class ExperimentRule
    {
        /// <summary>
        /// Gets and sets the property CaseCriteria. The conditions each case must meet to pass,
        /// up to 20. May be empty when the rule gates only on run-level metrics.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 20)]
        public List<CaseCriterion> CaseCriteria { get; set; } = AWSConfigs.InitializeCollections ? new List<CaseCriterion>() : null;

        /// <summary>
        /// Checks to see if the CaseCriteria property is set.
        /// </summary>
        internal bool IsSetCaseCriteria() => this.CaseCriteria != null && (this.CaseCriteria.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property ContentHash. A SHA-256 hash of the rule's caseCriteria
        /// and gates, in the form sha256:&lt;64 hex digits>. Output only; ignored on input. Member
        /// order and explicit default values do not affect the hash; list order does.
        /// </summary>
        public string ContentHash { get; set; }

        /// <summary>
        /// Checks to see if the ContentHash property is set.
        /// </summary>
        internal bool IsSetContentHash() => this.ContentHash != null;

        /// <summary>
        /// Gets and sets the property Gates. The run-level checks the run must meet to pass,
        /// from 1 to 20.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 20)]
        public List<RunGate> Gates { get; set; } = AWSConfigs.InitializeCollections ? new List<RunGate>() : null;

        /// <summary>
        /// Checks to see if the Gates property is set.
        /// </summary>
        internal bool IsSetGates() => this.Gates != null && (this.Gates.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Name. The name of the rule, from 1 to 256 characters.
        /// </summary>
        [AWSProperty(Min = 1, Max = 256)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property Source. The origin of the rule. Informational only; it
        /// does not change how the rule is applied.
        /// </summary>
        [AWSProperty(Required = true)]
        public RuleSource Source { get; set; }

        /// <summary>
        /// Checks to see if the Source property is set.
        /// </summary>
        internal bool IsSetSource() => this.Source != null;
    }
}
