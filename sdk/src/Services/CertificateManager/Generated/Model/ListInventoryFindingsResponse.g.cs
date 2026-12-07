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
    /// This is the response object from the ListInventoryFindings operation.
    /// </summary>
    public partial class ListInventoryFindingsResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property Findings. The findings on this page. They are sorted by
        /// severity, highest first, then by RuleId in alphabetical order, then in an order unique
        /// to each finding. A later page can start with findings that changed since the first
        /// page was returned. A changed finding that sorts before the position the NextToken
        /// records is returned again once, with its new values.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Max = 100)]
        public List<InventoryFinding> Findings { get; set; } = AWSConfigs.InitializeCollections ? new List<InventoryFinding>() : null;

        /// <summary>
        /// Checks to see if the Findings property is set.
        /// </summary>
        internal bool IsSetFindings() => this.Findings != null && (this.Findings.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property HighestFindingSeverity. The certificate's health, as SearchInventory
        /// reports it. It is the highest severity among the certificate's open findings, HEALTHY,
        /// or NOT_APPLICABLE. It is NOT_EVALUATED when the certificate's findings have not been
        /// evaluated yet.
        /// </summary>
        [AWSProperty(Required = true)]
        public CertificateHealthSeverity HighestFindingSeverity { get; set; }

        /// <summary>
        /// Checks to see if the HighestFindingSeverity property is set.
        /// </summary>
        internal bool IsSetHighestFindingSeverity() => this.HighestFindingSeverity != null;

        /// <summary>
        /// Gets and sets the property NextToken. Pass this value as NextToken to read the next
        /// page. Absent on the last page. The token is opaque; do not parse or build one. A later
        /// page also returns any finding that changed after the first page was returned.
        /// </summary>
        public string NextToken { get; set; }

        /// <summary>
        /// Checks to see if the NextToken property is set.
        /// </summary>
        internal bool IsSetNextToken() => this.NextToken != null;

        /// <summary>
        /// Gets and sets the property TotalCount. How many findings match in total, not only
        /// on this page. Counted when each page is read, so it can change between pages if the
        /// inventory changes.
        /// </summary>
        [AWSProperty(Required = true)]
        public long? TotalCount { get; set; }

        /// <summary>
        /// Checks to see if the TotalCount property is set.
        /// </summary>
        internal bool IsSetTotalCount() => this.TotalCount.HasValue;

        /// <summary>
        /// Gets and sets the property TotalCountRelation. Whether TotalCount is exact or a lower
        /// bound.
        /// </summary>
        [AWSProperty(Required = true)]
        public TotalCountRelation TotalCountRelation { get; set; }

        /// <summary>
        /// Checks to see if the TotalCountRelation property is set.
        /// </summary>
        internal bool IsSetTotalCountRelation() => this.TotalCountRelation != null;
    }
}
