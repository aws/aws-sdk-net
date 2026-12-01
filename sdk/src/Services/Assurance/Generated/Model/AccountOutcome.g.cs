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

namespace Amazon.Assurance.Model
{
    /// <summary>
    /// The scored outcome of one member account in an organization assessment. Use it to
    /// find the accounts that need remediation.
    /// </summary>
    public partial class AccountOutcome
    {
        /// <summary>
        /// Gets and sets the property AccountId. 
        /// <para>
        /// The AWS account the outcome belongs to.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 12, Max = 12)]
        public string AccountId { get; set; }

        /// <summary>
        /// Checks to see if the AccountId property is set.
        /// </summary>
        internal bool IsSetAccountId() => this.AccountId != null;

        /// <summary>
        /// Gets and sets the property FindingsSummary. 
        /// <para>
        /// A summary of the findings.
        /// </para>
        /// </summary>
        [AWSProperty(Sensitive = true)]
        public string FindingsSummary { get; set; }

        /// <summary>
        /// Checks to see if the FindingsSummary property is set.
        /// </summary>
        internal bool IsSetFindingsSummary() => this.FindingsSummary != null;

        /// <summary>
        /// Gets and sets the property OutcomePercentage. 
        /// <para>
        /// The per-account compliance score.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 100)]
        public float? OutcomePercentage { get; set; }

        /// <summary>
        /// Checks to see if the OutcomePercentage property is set.
        /// </summary>
        internal bool IsSetOutcomePercentage() => this.OutcomePercentage.HasValue;
    }
}
