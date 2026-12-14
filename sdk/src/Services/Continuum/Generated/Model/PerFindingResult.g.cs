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

namespace Amazon.Continuum.Model
{
    /// <summary>
    /// Validation's result for one finding within a multi-finding bundle.
    /// </summary>
    public partial class PerFindingResult
    {
        /// <summary>
        /// Gets and sets the property Confidence. 
        /// <para>
        /// The confidence.
        /// </para>
        /// </summary>
        public double? Confidence { get; set; }

        /// <summary>
        /// Checks to see if the Confidence property is set.
        /// </summary>
        internal bool IsSetConfidence() => this.Confidence.HasValue;

        /// <summary>
        /// Gets and sets the property ExploitArtifact. 
        /// <para>
        /// A concrete exploit payload and the effect validation observed from it.
        /// </para>
        /// </summary>
        public ValidationExploitArtifact ExploitArtifact { get; set; }

        /// <summary>
        /// Checks to see if the ExploitArtifact property is set.
        /// </summary>
        internal bool IsSetExploitArtifact() => this.ExploitArtifact != null;

        /// <summary>
        /// Gets and sets the property Exploitable. 
        /// <para>
        /// The exploitable.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public ExploitabilityVerdict Exploitable { get; set; }

        /// <summary>
        /// Checks to see if the Exploitable property is set.
        /// </summary>
        internal bool IsSetExploitable() => this.Exploitable != null;

        /// <summary>
        /// Gets and sets the property FindingId. 
        /// <para>
        /// The identifier of the finding.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string FindingId { get; set; }

        /// <summary>
        /// Checks to see if the FindingId property is set.
        /// </summary>
        internal bool IsSetFindingId() => this.FindingId != null;

        /// <summary>
        /// Gets and sets the property FlowVerdicts. 
        /// <para>
        /// The flow Verdicts.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 50)]
        public List<FlowVerdict> FlowVerdicts { get; set; } = AWSConfigs.InitializeCollections ? new List<FlowVerdict>() : null;

        /// <summary>
        /// Checks to see if the FlowVerdicts property is set.
        /// </summary>
        internal bool IsSetFlowVerdicts() => this.FlowVerdicts != null && (this.FlowVerdicts.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property ReasoningChain. 
        /// <para>
        /// The reasoning Chain.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 50)]
        public List<ReasoningStep> ReasoningChain { get; set; } = AWSConfigs.InitializeCollections ? new List<ReasoningStep>() : null;

        /// <summary>
        /// Checks to see if the ReasoningChain property is set.
        /// </summary>
        internal bool IsSetReasoningChain() => this.ReasoningChain != null && (this.ReasoningChain.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
