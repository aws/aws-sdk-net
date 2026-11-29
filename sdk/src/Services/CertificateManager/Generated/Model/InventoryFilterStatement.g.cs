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
    /// A filter: one predicate, or And, Or, or Not over other statements. Set exactly one
    /// member. An And or Or list holds 1 to 15 statements. Statements nest at most 3 levels
    /// deep, and a filter holds at most 20 predicates in total. The request's Filter is level
    /// 1. Each statement inside an And, Or, or Not is one level deeper. For example, an And
    /// of Not statements that each hold a predicate is 3 levels deep.
    /// </summary>
    public partial class InventoryFilterStatement
    {
        /// <summary>
        /// Gets and sets the property And. Matches certificates that match every statement.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 15)]
        public List<InventoryFilterStatement> And { get; set; } = AWSConfigs.InitializeCollections ? new List<InventoryFilterStatement>() : null;

        /// <summary>
        /// Checks to see if the And property is set.
        /// </summary>
        internal bool IsSetAnd() => this.And != null && (this.And.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Filter. Matches certificates that match the predicate.
        /// </summary>
        public InventoryFilterPredicate Filter { get; set; }

        /// <summary>
        /// Checks to see if the Filter property is set.
        /// </summary>
        internal bool IsSetFilter() => this.Filter != null;

        /// <summary>
        /// Gets and sets the property Not. Matches certificates that do not match the statement.
        /// </summary>
        public InventoryFilterStatement Not { get; set; }

        /// <summary>
        /// Checks to see if the Not property is set.
        /// </summary>
        internal bool IsSetNot() => this.Not != null;

        /// <summary>
        /// Gets and sets the property Or. Matches certificates that match at least one statement.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 15)]
        public List<InventoryFilterStatement> Or { get; set; } = AWSConfigs.InitializeCollections ? new List<InventoryFilterStatement>() : null;

        /// <summary>
        /// Checks to see if the Or property is set.
        /// </summary>
        internal bool IsSetOr() => this.Or != null && (this.Or.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
