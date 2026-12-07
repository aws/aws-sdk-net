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
    /// Container for the parameters to the ListInventoryRelatedResources operation. Lists
    /// the resources that one certificate maps to: AWS Certificate Manager certificates,
    /// AWS Private Certificate Authority (AWS Private CA) certificates, and AWS Private CA
    /// certificate authorities. Returns one page of related resources and the total number
    /// of related resources. Related resources are sorted by ResourceArn, in ascending order.
    /// To read the next page, repeat the request with the NextToken from the previous response
    /// and the same CertificateIdentifier. A NextToken from a request for a different certificate
    /// returns ValidationException. The caller must be the organization's management account
    /// or its delegated administrator. If the caller's account is not in an organization,
    /// or the caller is neither of these accounts, the operation returns AccessDeniedException.
    /// The message names the unmet condition. The operation returns ResourceNotFoundException
    /// before the first PutInventoryConfiguration call. Until then, only the management account
    /// can call it; a delegated administrator receives AccessDeniedException. It also returns
    /// ResourceNotFoundException when the inventory has no certificate with the identifier.
    /// </summary>
    public partial class ListInventoryRelatedResourcesRequest : AmazonCertificateManagerRequest
    {
        /// <summary>
        /// Gets and sets the property CertificateIdentifier. The identifier of the certificate
        /// whose related resources to list, as SearchInventory returns it.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string CertificateIdentifier { get; set; }

        /// <summary>
        /// Checks to see if the CertificateIdentifier property is set.
        /// </summary>
        internal bool IsSetCertificateIdentifier() => this.CertificateIdentifier != null;

        /// <summary>
        /// Gets and sets the property MaxResults. The maximum number of related resources to
        /// return, 1 to 100. Defaults to 25.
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
    }
}
