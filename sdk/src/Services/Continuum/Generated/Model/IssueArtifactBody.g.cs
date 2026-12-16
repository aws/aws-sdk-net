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
    /// The projected body of an artifact. The active member is selected by the artifact's
    /// artifactType, and for a type that carries more than one payload kind by the stored
    /// content's own discriminator; <c>raw</c> carries content for types with no defined
    /// shape yet and for content that did not match its shape.
    /// </summary>
    public partial class IssueArtifactBody
    {
        /// <summary>
        /// Gets and sets the property Patch. 
        /// <para>
        /// Projected content for a PATCH artifact: the remediation patch for one repository,
        /// with the descriptors needed to verify and apply it and the state of its delivery to
        /// the customer's own bucket or repository.
        /// </para>
        /// </summary>
        public PatchBody Patch { get; set; }

        /// <summary>
        /// Checks to see if the Patch property is set.
        /// </summary>
        internal bool IsSetPatch() => this.Patch != null;

        /// <summary>
        /// Gets and sets the property PrevalidationSignals. 
        /// <para>
        /// Projected content for an EVIDENCE artifact carrying prioritization's prevalidation
        /// signals.
        /// </para>
        /// </summary>
        public PrevalidationSignalsBody PrevalidationSignals { get; set; }

        /// <summary>
        /// Checks to see if the PrevalidationSignals property is set.
        /// </summary>
        internal bool IsSetPrevalidationSignals() => this.PrevalidationSignals != null;

        /// <summary>
        /// Gets and sets the property Raw. 
        /// <para>
        /// The raw.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 5242880)]
        public string Raw { get; set; }

        /// <summary>
        /// Checks to see if the Raw property is set.
        /// </summary>
        internal bool IsSetRaw() => this.Raw != null;

        /// <summary>
        /// Gets and sets the property RemediationProposal. 
        /// <para>
        /// Projected content for a REMEDIATION_PROPOSAL artifact: the patch the remediation agent
        /// produced, with the descriptors needed to apply and verify it.
        /// </para>
        /// </summary>
        public RemediationProposalBody RemediationProposal { get; set; }

        /// <summary>
        /// Checks to see if the RemediationProposal property is set.
        /// </summary>
        internal bool IsSetRemediationProposal() => this.RemediationProposal != null;

        /// <summary>
        /// Gets and sets the property ValidationEvidence. 
        /// <para>
        /// Projected content for a VALIDATION_EVIDENCE artifact: the validation agent's durable
        /// proof of exploitability.
        /// </para>
        /// </summary>
        public ValidationEvidenceBody ValidationEvidence { get; set; }

        /// <summary>
        /// Checks to see if the ValidationEvidence property is set.
        /// </summary>
        internal bool IsSetValidationEvidence() => this.ValidationEvidence != null;
    }
}
