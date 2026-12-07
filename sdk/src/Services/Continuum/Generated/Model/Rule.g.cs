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
    /// A single deny rule. The rule matches a package when all of its conditions are true.
    /// When several rules match, the strongest enforcement mode wins.
    /// </summary>
    public partial class Rule
    {
        /// <summary>
        /// Gets and sets the property DenyWhen. 
        /// <para>
        /// The conditions that must all be true for the rule to match.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DenyWhen DenyWhen { get; set; }

        /// <summary>
        /// Checks to see if the DenyWhen property is set.
        /// </summary>
        internal bool IsSetDenyWhen() => this.DenyWhen != null;

        /// <summary>
        /// Gets and sets the property EnforcementMode. 
        /// <para>
        /// What happens when the rule matches. ENFORCE denies the package. AUDIT records the
        /// match and allows the package.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public PolicyEnforcementMode EnforcementMode { get; set; }

        /// <summary>
        /// Checks to see if the EnforcementMode property is set.
        /// </summary>
        internal bool IsSetEnforcementMode() => this.EnforcementMode != null;

        /// <summary>
        /// Gets and sets the property RuleId. 
        /// <para>
        /// The identifier of the rule, unique within the policy. Policy exceptions and decision
        /// evidence refer to rules by this ID.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 128)]
        public string RuleId { get; set; }

        /// <summary>
        /// Checks to see if the RuleId property is set.
        /// </summary>
        internal bool IsSetRuleId() => this.RuleId != null;
    }
}
