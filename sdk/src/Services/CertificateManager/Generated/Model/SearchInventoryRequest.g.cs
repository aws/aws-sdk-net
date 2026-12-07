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
    /// Container for the parameters to the SearchInventory operation. Searches Certificate
    /// inventory for organizations and returns one page of certificates, with the number
    /// that match. The certificate inventory is the set of certificates observed in the organization's
    /// accounts. Filter combines typed predicates with And, Or, and Not. Omit it to search
    /// every certificate. These limits apply: - An And or Or list holds 1 to 15 statements.
    /// - Statements nest at most 3 levels deep. Filter itself is level 1, and each statement
    /// inside an And, Or, or Not is one level deeper. For example, an And of Not statements
    /// that each hold a predicate is 3 levels deep. - A filter holds at most 20 predicates
    /// in total. Results are sorted by NotAfter, latest first, unless SortBy and SortOrder
    /// say otherwise. To read the next page, repeat the request with the NextToken from the
    /// previous response. Keep the same Filter, SortBy, and SortOrder. A NextToken from a
    /// search with a different Filter, SortBy, or SortOrder returns ValidationException.
    /// The caller must be the organization's management account or its delegated administrator.
    /// If the caller's account is not in an organization, or the caller is neither of these
    /// accounts, the operation returns AccessDeniedException. The message names the unmet
    /// condition. Before the first PutInventoryConfiguration call, the operation returns
    /// ResourceNotFoundException. Until then, only the management account can call it; a
    /// delegated administrator receives AccessDeniedException.
    /// </summary>
    public partial class SearchInventoryRequest : AmazonCertificateManagerRequest
    {
        /// <summary>
        /// Gets and sets the property Filter. Which certificates to return. Omit it to return
        /// every certificate.
        /// </summary>
        public InventoryFilterStatement Filter { get; set; }

        /// <summary>
        /// Checks to see if the Filter property is set.
        /// </summary>
        internal bool IsSetFilter() => this.Filter != null;

        /// <summary>
        /// Gets and sets the property MaxResults. The maximum number of certificates to return,
        /// 1 to 100. Defaults to 25.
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
        /// Gets and sets the property SortBy. The field to sort by. Defaults to NOT_AFTER.
        /// </summary>
        public SortField SortBy { get; set; }

        /// <summary>
        /// Checks to see if the SortBy property is set.
        /// </summary>
        internal bool IsSetSortBy() => this.SortBy != null;

        /// <summary>
        /// Gets and sets the property SortOrder. The sort direction. Defaults to DESCENDING.
        /// </summary>
        public InventorySortOrder SortOrder { get; set; }

        /// <summary>
        /// Checks to see if the SortOrder property is set.
        /// </summary>
        internal bool IsSetSortOrder() => this.SortOrder != null;
    }
}
