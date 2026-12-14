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
    /// Per-scan cap on new issues. When a scan produces more pursued findings than the cap,
    /// Continuum starts issues for the highest-ranked findings (severity, then CVSS base
    /// score) after the scan completes, and records the rest as NOT_PURSUED with notPursuedReason
    /// ISSUE_BUDGET. Like scan-produced findings not pursued because of the focus mode, those
    /// findings are retained by the service but are not returned by GetCodeFinding or ListCodeFindings.
    /// The cap applies only to findings a scan produces, never to findings submitted with
    /// CreateCodeFinding. 0 removes the cap. The cap in force when a scan starts applies
    /// to that scan; a change takes effect at the next scan.
    /// </summary>
    public partial class IssueBudget
    {
        /// <summary>
        /// Gets and sets the property MaxIssuesPerScan. 
        /// <para>
        /// Maximum new issues per scan, 1 to 1000. 0 removes the cap.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 0, Max = 1000)]
        public int? MaxIssuesPerScan { get; set; }

        /// <summary>
        /// Checks to see if the MaxIssuesPerScan property is set.
        /// </summary>
        internal bool IsSetMaxIssuesPerScan() => this.MaxIssuesPerScan.HasValue;
    }
}
