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
    /// One item of evidence recorded for a decision. Exactly one member is set.
    /// </summary>
    public partial class DecisionEvidence
    {
        /// <summary>
        /// Gets and sets the property MandatoryBaseline. 
        /// <para>
        /// The service-managed malicious-package baseline matched the package.
        /// </para>
        /// </summary>
        public MandatoryBaselineEvidence MandatoryBaseline { get; set; }

        /// <summary>
        /// Checks to see if the MandatoryBaseline property is set.
        /// </summary>
        internal bool IsSetMandatoryBaseline() => this.MandatoryBaseline != null;

        /// <summary>
        /// Gets and sets the property PolicyException. 
        /// <para>
        /// A policy exception suppressed one or more matching rules.
        /// </para>
        /// </summary>
        public PolicyExceptionEvidence PolicyException { get; set; }

        /// <summary>
        /// Checks to see if the PolicyException property is set.
        /// </summary>
        internal bool IsSetPolicyException() => this.PolicyException != null;

        /// <summary>
        /// Gets and sets the property PolicyRuleMatch. 
        /// <para>
        /// A rule in one of your policies matched the package.
        /// </para>
        /// </summary>
        public PolicyRuleMatchEvidence PolicyRuleMatch { get; set; }

        /// <summary>
        /// Checks to see if the PolicyRuleMatch property is set.
        /// </summary>
        internal bool IsSetPolicyRuleMatch() => this.PolicyRuleMatch != null;
    }
}
