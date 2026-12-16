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
    /// A validator's assessment of a finding. Present only when validation actually ran —
    /// absent for finding types that are ingested untested, rather than reporting a verdict
    /// Continuum did not reach.
    /// </summary>
    public partial class FindingValidation
    {
        /// <summary>
        /// Gets and sets the property BlockingReason. 
        /// <para>
        /// Why a validator rejected a finding. NONE accompanies a true positive.
        /// </para>
        /// </summary>
        public FindingBlockingReason BlockingReason { get; set; }

        /// <summary>
        /// Checks to see if the BlockingReason property is set.
        /// </summary>
        internal bool IsSetBlockingReason() => this.BlockingReason != null;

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
        /// Gets and sets the property Evidence. 
        /// <para>
        /// The evidence.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 64)]
        public List<FindingEvidence> Evidence { get; set; } = AWSConfigs.InitializeCollections ? new List<FindingEvidence>() : null;

        /// <summary>
        /// Checks to see if the Evidence property is set.
        /// </summary>
        internal bool IsSetEvidence() => this.Evidence != null && (this.Evidence.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property MitigatingControls. 
        /// <para>
        /// The mitigating Controls.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 256)]
        public List<string> MitigatingControls { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the MitigatingControls property is set.
        /// </summary>
        internal bool IsSetMitigatingControls() => this.MitigatingControls != null && (this.MitigatingControls.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Preconditions. 
        /// <para>
        /// The preconditions.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 256)]
        public List<string> Preconditions { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the Preconditions property is set.
        /// </summary>
        internal bool IsSetPreconditions() => this.Preconditions != null && (this.Preconditions.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Rationale. 
        /// <para>
        /// The rationale.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 65536)]
        public string Rationale { get; set; }

        /// <summary>
        /// Checks to see if the Rationale property is set.
        /// </summary>
        internal bool IsSetRationale() => this.Rationale != null;

        /// <summary>
        /// Gets and sets the property SeverityAdjustment. 
        /// <para>
        /// A validator's severity conclusion. UNCHANGED means the producer's reported severity
        /// stands.
        /// </para>
        /// </summary>
        public FindingSeverityAdjustment SeverityAdjustment { get; set; }

        /// <summary>
        /// Checks to see if the SeverityAdjustment property is set.
        /// </summary>
        internal bool IsSetSeverityAdjustment() => this.SeverityAdjustment != null;

        /// <summary>
        /// Gets and sets the property Verdict. 
        /// <para>
        /// A validator's conclusion about whether a finding is real.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public FindingVerdict Verdict { get; set; }

        /// <summary>
        /// Checks to see if the Verdict property is set.
        /// </summary>
        internal bool IsSetVerdict() => this.Verdict != null;
    }
}
