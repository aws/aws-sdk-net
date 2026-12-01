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
    /// This is the response object from the GetPackageDecision operation.
    /// </summary>
    public partial class GetPackageDecisionResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property CanonicalPurl. 
        /// <para>
        /// The package URL (purl) that was evaluated, as accepted by the service.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 7, Max = 4096)]
        public string CanonicalPurl { get; set; }

        /// <summary>
        /// Checks to see if the CanonicalPurl property is set.
        /// </summary>
        internal bool IsSetCanonicalPurl() => this.CanonicalPurl != null;

        /// <summary>
        /// Gets and sets the property CompletedAt. 
        /// <para>
        /// The time the decision was recorded.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? CompletedAt { get; set; }

        /// <summary>
        /// Checks to see if the CompletedAt property is set.
        /// </summary>
        internal bool IsSetCompletedAt() => this.CompletedAt.HasValue;

        /// <summary>
        /// Gets and sets the property DecisionId. 
        /// <para>
        /// The ID of the decision.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string DecisionId { get; set; }

        /// <summary>
        /// Checks to see if the DecisionId property is set.
        /// </summary>
        internal bool IsSetDecisionId() => this.DecisionId != null;

        /// <summary>
        /// Gets and sets the property EnforcementAction. 
        /// <para>
        /// The action the caller was told to take. It differs from evaluatedAction only when
        /// enforcementMode is AUDIT.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public PackageAction EnforcementAction { get; set; }

        /// <summary>
        /// Checks to see if the EnforcementAction property is set.
        /// </summary>
        internal bool IsSetEnforcementAction() => this.EnforcementAction != null;

        /// <summary>
        /// Gets and sets the property EnforcementMode. 
        /// <para>
        /// The strongest enforcement mode among matches that a policy exception didn't suppress:
        /// ENFORCE for the malicious-package baseline or an enforced rule, AUDIT for an audit-mode
        /// rule. NONE when there is no such match, including when policy exceptions suppressed
        /// every match.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public EnforcementMode EnforcementMode { get; set; }

        /// <summary>
        /// Checks to see if the EnforcementMode property is set.
        /// </summary>
        internal bool IsSetEnforcementMode() => this.EnforcementMode != null;

        /// <summary>
        /// Gets and sets the property EvaluatedAction. 
        /// <para>
        /// The result of policy evaluation: DENY when the malicious-package baseline or a deny
        /// rule matched and no policy exception suppressed it, otherwise ALLOW.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public PackageAction EvaluatedAction { get; set; }

        /// <summary>
        /// Checks to see if the EvaluatedAction property is set.
        /// </summary>
        internal bool IsSetEvaluatedAction() => this.EvaluatedAction != null;

        /// <summary>
        /// Gets and sets the property EvaluatedAt. 
        /// <para>
        /// The time the package was evaluated. Policy exceptions are applied based on this time.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? EvaluatedAt { get; set; }

        /// <summary>
        /// Checks to see if the EvaluatedAt property is set.
        /// </summary>
        internal bool IsSetEvaluatedAt() => this.EvaluatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property Reason. 
        /// <para>
        /// Why the decision was made.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DecisionReason Reason { get; set; }

        /// <summary>
        /// Checks to see if the Reason property is set.
        /// </summary>
        internal bool IsSetReason() => this.Reason != null;
    }
}
