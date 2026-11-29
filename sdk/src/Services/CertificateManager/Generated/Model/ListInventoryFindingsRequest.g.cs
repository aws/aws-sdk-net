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
    /// Container for the parameters to the ListInventoryFindings operation. Lists the open
    /// findings for one certificate. Returns one page of findings and the total number of
    /// findings. A finding says that a certificate series has a problem you can fix, and
    /// how severe it is. A series is the set of certificates that one AWS Certificate Manager
    /// (ACM) certificate holds across renewals and reimports. A certificate's findings are
    /// the open findings of every series in which it is a current certificate. A rule that
    /// passes or does not apply produces no finding, so a certificate with no problems returns
    /// an empty list. Findings are sorted by severity, highest first, and then by RuleId
    /// in alphabetical order. Ties are broken in a fixed order that is unique to each finding,
    /// so paging returns every finding at least once. A finding can change while you page,
    /// for example when its severity rises. Then it is returned again, with its new values,
    /// at the top of a later page. Its FindingId does not change, so you can replace the
    /// copy you already have. To read the next page, repeat the request with the NextToken
    /// from the previous response. Keep the same CertificateIdentifier and Severity. A NextToken
    /// from a request with a different CertificateIdentifier or Severity returns ValidationException.
    /// Every response also reports the certificate's HighestFindingSeverity. It is NOT_EVALUATED
    /// until the certificate's findings have been evaluated. The caller must be the organization's
    /// management account or its delegated administrator. If the caller's account is not
    /// in an organization, or the caller is neither of these accounts, the operation returns
    /// AccessDeniedException. The message names the unmet condition. The operation returns
    /// ResourceNotFoundException in two cases, each with its own message: - The inventory
    /// is not configured: no PutInventoryConfiguration call has run. - The inventory has
    /// no certificate with the identifier. Do not match on the message to tell the cases
    /// apart. GetInventoryConfiguration says whether the inventory is configured. Before
    /// the first PutInventoryConfiguration call, only the management account can call it;
    /// a delegated administrator receives AccessDeniedException.
    /// </summary>
    public partial class ListInventoryFindingsRequest : AmazonCertificateManagerRequest
    {
        /// <summary>
        /// Gets and sets the property CertificateIdentifier. The identifier of the certificate
        /// whose findings to list, as SearchInventory returns it.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string CertificateIdentifier { get; set; }

        /// <summary>
        /// Checks to see if the CertificateIdentifier property is set.
        /// </summary>
        internal bool IsSetCertificateIdentifier() => this.CertificateIdentifier != null;

        /// <summary>
        /// Gets and sets the property MaxResults. The maximum number of findings to return, 1
        /// to 100. Defaults to 25.
        /// </summary>
        [AWSProperty(Min = 1, Max = 100)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// Checks to see if the MaxResults property is set.
        /// </summary>
        internal bool IsSetMaxResults() => this.MaxResults.HasValue;

        /// <summary>
        /// Gets and sets the property NextToken. The NextToken from the previous response, to
        /// read the next page.
        /// </summary>
        [AWSProperty(Min = 1, Max = 2048)]
        public string NextToken { get; set; }

        /// <summary>
        /// Checks to see if the NextToken property is set.
        /// </summary>
        internal bool IsSetNextToken() => this.NextToken != null;

        /// <summary>
        /// Gets and sets the property Severity. Return only findings of this severity. Omit it
        /// to return findings of every severity.
        /// </summary>
        public FindingSeverity Severity { get; set; }

        /// <summary>
        /// Checks to see if the Severity property is set.
        /// </summary>
        internal bool IsSetSeverity() => this.Severity != null;
    }
}
