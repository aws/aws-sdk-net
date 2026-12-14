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
    /// One producer's conclusion about one subject on one scoring dimension.
    /// </summary>
    public partial class PrevalidationSignal
    {
        /// <summary>
        /// Gets and sets the property Computed. 
        /// <para>
        /// Deterministic values the producer computed from its assessment, as distinct from the
        /// assessment itself.
        /// </para>
        /// </summary>
        public SignalComputation Computed { get; set; }

        /// <summary>
        /// Checks to see if the Computed property is set.
        /// </summary>
        internal bool IsSetComputed() => this.Computed != null;

        /// <summary>
        /// Gets and sets the property Conclusion. 
        /// <para>
        /// The conclusion.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 8192)]
        public string Conclusion { get; set; }

        /// <summary>
        /// Checks to see if the Conclusion property is set.
        /// </summary>
        internal bool IsSetConclusion() => this.Conclusion != null;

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
        /// Gets and sets the property ConfidenceReasoning. 
        /// <para>
        /// A producer's structured rationale for a signal's confidence.
        /// </para>
        /// </summary>
        public SignalConfidenceReasoning ConfidenceReasoning { get; set; }

        /// <summary>
        /// Checks to see if the ConfidenceReasoning property is set.
        /// </summary>
        internal bool IsSetConfidenceReasoning() => this.ConfidenceReasoning != null;

        /// <summary>
        /// Gets and sets the property Dimension. 
        /// <para>
        /// The dimension.
        /// </para>
        /// </summary>
        public SignalDimension Dimension { get; set; }

        /// <summary>
        /// Checks to see if the Dimension property is set.
        /// </summary>
        internal bool IsSetDimension() => this.Dimension != null;

        /// <summary>
        /// Gets and sets the property Exploitability. 
        /// <para>
        /// What validation established about exploitability, as summarized onto the scoring signal
        /// derived from it.
        /// </para>
        /// </summary>
        public SignalExploitability Exploitability { get; set; }

        /// <summary>
        /// Checks to see if the Exploitability property is set.
        /// </summary>
        internal bool IsSetExploitability() => this.Exploitability != null;

        /// <summary>
        /// Gets and sets the property ImpactDimensions. 
        /// <para>
        /// The three impact dimensions an impact signal assessed. The computed impact band is
        /// derived from attackerGains and blastRadius, then shifted by targetValue.
        /// </para>
        /// </summary>
        public SignalImpactDimensions ImpactDimensions { get; set; }

        /// <summary>
        /// Checks to see if the ImpactDimensions property is set.
        /// </summary>
        internal bool IsSetImpactDimensions() => this.ImpactDimensions != null;

        /// <summary>
        /// Gets and sets the property Preconditions. 
        /// <para>
        /// The four preconditions a likelihood signal assessed.
        /// </para>
        /// </summary>
        public SignalPreconditions Preconditions { get; set; }

        /// <summary>
        /// Checks to see if the Preconditions property is set.
        /// </summary>
        internal bool IsSetPreconditions() => this.Preconditions != null;

        /// <summary>
        /// Gets and sets the property ProducerId. 
        /// <para>
        /// The identifier of the producer.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 128)]
        public string ProducerId { get; set; }

        /// <summary>
        /// Checks to see if the ProducerId property is set.
        /// </summary>
        internal bool IsSetProducerId() => this.ProducerId != null;

        /// <summary>
        /// Gets and sets the property ProducerVersion. 
        /// <para>
        /// The producer Version.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 1024)]
        public string ProducerVersion { get; set; }

        /// <summary>
        /// Checks to see if the ProducerVersion property is set.
        /// </summary>
        internal bool IsSetProducerVersion() => this.ProducerVersion != null;

        /// <summary>
        /// Gets and sets the property SignalStrength. 
        /// <para>
        /// The signal Strength.
        /// </para>
        /// </summary>
        public SignalStrength SignalStrength { get; set; }

        /// <summary>
        /// Checks to see if the SignalStrength property is set.
        /// </summary>
        internal bool IsSetSignalStrength() => this.SignalStrength != null;

        /// <summary>
        /// Gets and sets the property SubjectRef. 
        /// <para>
        /// The subject Ref.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 1024)]
        public string SubjectRef { get; set; }

        /// <summary>
        /// Checks to see if the SubjectRef property is set.
        /// </summary>
        internal bool IsSetSubjectRef() => this.SubjectRef != null;
    }
}
