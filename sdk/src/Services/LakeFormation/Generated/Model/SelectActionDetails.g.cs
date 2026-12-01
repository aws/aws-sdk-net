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

namespace Amazon.LakeFormation.Model
{
    /// <summary>
    /// Details about a principal's <c>SELECT</c> access on a table.
    /// </summary>
    public partial class SelectActionDetails
    {
        /// <summary>
        /// Gets and sets the property AuthorizedColumns. 
        /// <para>
        /// The columns the principal can access. Present only when access is limited to some
        /// columns.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<string> AuthorizedColumns { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the AuthorizedColumns property is set.
        /// </summary>
        internal bool IsSetAuthorizedColumns() => this.AuthorizedColumns != null && (this.AuthorizedColumns.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property CellFilters. 
        /// <para>
        /// The row filter that applies to each column. Present only when different row filters
        /// apply to different columns.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<CellFilter> CellFilters { get; set; } = AWSConfigs.InitializeCollections ? new List<CellFilter>() : null;

        /// <summary>
        /// Checks to see if the CellFilters property is set.
        /// </summary>
        internal bool IsSetCellFilters() => this.CellFilters != null && (this.CellFilters.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property RowFilter. 
        /// <para>
        /// The row filter that applies to the principal's access. Present only when access is
        /// limited to some rows.
        /// </para>
        /// </summary>
        public RowFilter RowFilter { get; set; }

        /// <summary>
        /// Checks to see if the RowFilter property is set.
        /// </summary>
        internal bool IsSetRowFilter() => this.RowFilter != null;
    }
}
