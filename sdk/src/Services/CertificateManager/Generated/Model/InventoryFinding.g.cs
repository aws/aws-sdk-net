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

namespace Amazon.CertificateManager.Model
{
    /// <summary>
    /// One open finding: a problem a rule found in what it evaluated. Only open findings
    /// are returned, so a finding has no status.
    /// </summary>
    public partial class InventoryFinding
    {
        /// <summary>
        /// Gets and sets the property Actual. What the rule found, up to 1,024 characters. Absent
        /// when the rule does not describe it.
        /// </summary>
        [AWSProperty(Min = 1, Max = 1024)]
        public string Actual { get; set; }

        /// <summary>
        /// Checks to see if the Actual property is set.
        /// </summary>
        internal bool IsSetActual() => this.Actual != null;

        /// <summary>
        /// Gets and sets the property CertificateIdentifier. The identifier of the certificate
        /// whose findings were requested.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string CertificateIdentifier { get; set; }

        /// <summary>
        /// Checks to see if the CertificateIdentifier property is set.
        /// </summary>
        internal bool IsSetCertificateIdentifier() => this.CertificateIdentifier != null;

        /// <summary>
        /// Gets and sets the property EvaluatedAt. When the finding was opened or its content
        /// last changed, to the second. A change in severity counts as a change in content. Evaluating
        /// an unchanged finding again does not change this time.
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? EvaluatedAt { get; set; }

        /// <summary>
        /// Checks to see if the EvaluatedAt property is set.
        /// </summary>
        internal bool IsSetEvaluatedAt() => this.EvaluatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property Expected. What the rule requires, up to 1,024 characters.
        /// Absent when the rule does not describe it.
        /// </summary>
        [AWSProperty(Min = 1, Max = 1024)]
        public string Expected { get; set; }

        /// <summary>
        /// Checks to see if the Expected property is set.
        /// </summary>
        internal bool IsSetExpected() => this.Expected != null;

        /// <summary>
        /// Gets and sets the property FindingId. Identifies the finding. It stays the same for
        /// the same rule and the same evaluated subject, across evaluations and pages. Use it
        /// to recognize a finding that is returned again. It is opaque: do not parse it or build
        /// one.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string FindingId { get; set; }

        /// <summary>
        /// Checks to see if the FindingId property is set.
        /// </summary>
        internal bool IsSetFindingId() => this.FindingId != null;

        /// <summary>
        /// Gets and sets the property Reason. Why the rule fired, for a rule with more than one
        /// cause. FindingReason lists which rules return which reasons. Absent for a rule with
        /// one cause.
        /// </summary>
        public FindingReason Reason { get; set; }

        /// <summary>
        /// Checks to see if the Reason property is set.
        /// </summary>
        internal bool IsSetReason() => this.Reason != null;

        /// <summary>
        /// Gets and sets the property Remediation. How to resolve the finding, up to 1,024 characters.
        /// Absent when the rule does not describe it.
        /// </summary>
        [AWSProperty(Min = 1, Max = 1024)]
        public string Remediation { get; set; }

        /// <summary>
        /// Checks to see if the Remediation property is set.
        /// </summary>
        internal bool IsSetRemediation() => this.Remediation != null;

        /// <summary>
        /// Gets and sets the property RuleId. The rule that produced the finding.
        /// </summary>
        [AWSProperty(Required = true)]
        public FindingRuleId RuleId { get; set; }

        /// <summary>
        /// Checks to see if the RuleId property is set.
        /// </summary>
        internal bool IsSetRuleId() => this.RuleId != null;

        /// <summary>
        /// Gets and sets the property Scope. What the rule evaluated.
        /// </summary>
        [AWSProperty(Required = true)]
        public FindingScope Scope { get; set; }

        /// <summary>
        /// Checks to see if the Scope property is set.
        /// </summary>
        internal bool IsSetScope() => this.Scope != null;

        /// <summary>
        /// Gets and sets the property Severity. How severe the finding is.
        /// </summary>
        [AWSProperty(Required = true)]
        public FindingSeverity Severity { get; set; }

        /// <summary>
        /// Checks to see if the Severity property is set.
        /// </summary>
        internal bool IsSetSeverity() => this.Severity != null;
    }
}
