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

namespace Amazon.InspectorScan.Model
{
    /// <summary>
    /// Container for the parameters to the ScanSbom operation. Scans a provided CycloneDX
    /// 1.5 SBOM and reports on any discovered vulnerabilities. You can generate compatible
    /// SBOMs for resources using the <a href="https://docs.aws.amazon.com/inspector/latest/user/sbom-generator.html">Amazon
    /// Inspector SBOM generator</a>. <para> The output of this action reports NVD and CVSS
    /// scores when NVD and CVSS scores are available. Because the output reports both scores,
    /// you might notice a discrepency between them. However, you can triage the severity
    /// of either score depending on your chosen vendor. </para> <note> <para> This action
    /// supports a maximum of 5,000 components per request and supports a maximum response
    /// size of 10MB (compressed or uncompressed). </para> </note> <para> For information
    /// about the operating systems this API supports, see <a href="https://docs.aws.amazon.com/inspector/latest/user/supported.html#supported-os">Supported
    /// operating systems: Amazon Inspector Scans</a> in the <i>Amazon Inspector User Guide</i>.
    /// </para>
    /// </summary>
    public partial class ScanSbomRequest : AmazonInspectorScanRequest
    {
        /// <summary>
        /// Gets and sets the property OutputFormat. 
        /// <para>
        /// The output format for the vulnerability report.
        /// </para>
        /// </summary>
        public OutputFormat OutputFormat { get; set; }

        /// <summary>
        /// Checks to see if the OutputFormat property is set.
        /// </summary>
        internal bool IsSetOutputFormat() => this.OutputFormat != null;

        /// <summary>
        /// Gets and sets the property Sbom. 
        /// <para>
        /// The JSON file for the SBOM you want to scan. The SBOM must be in CycloneDX 1.5 format.
        /// This format limits you to passing 5000 components before throwing a <c>ValidException</c>
        /// error.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public Amazon.Runtime.Documents.Document Sbom { get; set; }

        /// <summary>
        /// Checks to see if the Sbom property is set.
        /// </summary>
        internal bool IsSetSbom() => !this.Sbom.IsNull();

        /// <summary>
        /// Gets and sets the property ScanDuplicates. 
        /// <para>
        /// Specifies whether to scan components that the SBOM identifies as duplicates. If <c>true</c>,
        /// the scan includes them. If <c>false</c> or not set, the scan skips them.
        /// </para>
        /// </summary>
        public bool? ScanDuplicates { get; set; }

        /// <summary>
        /// Checks to see if the ScanDuplicates property is set.
        /// </summary>
        internal bool IsSetScanDuplicates() => this.ScanDuplicates.HasValue;

        /// <summary>
        /// Gets and sets the property Truncated. 
        /// <para>
        /// Specifies whether to return only the ID and affected components for each vulnerability.
        /// The default is <c>false</c>.
        /// </para>
        /// </summary>
        public bool? Truncated { get; set; }

        /// <summary>
        /// Checks to see if the Truncated property is set.
        /// </summary>
        internal bool IsSetTruncated() => this.Truncated.HasValue;

        /// <summary>
        /// Gets and sets the property UseVendorAdvisories. 
        /// <para>
        /// Specifies whether to return vendor advisory IDs as vulnerabilities when available.
        /// Currently supported for Amazon Linux 2023 only. The default is <c>false</c>.
        /// </para>
        /// </summary>
        public bool? UseVendorAdvisories { get; set; }

        /// <summary>
        /// Checks to see if the UseVendorAdvisories property is set.
        /// </summary>
        internal bool IsSetUseVendorAdvisories() => this.UseVendorAdvisories.HasValue;
    }
}
