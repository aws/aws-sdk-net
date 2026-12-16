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

namespace Amazon.PartnerCentralAccount.Model
{
    /// <summary>
    /// Container for the parameters to the UpdateBusinessPlan operation. Updates a business
    /// plan and returns the updated plan. Only the fields that you provide change. The plan
    /// must be in <c>DRAFT</c> or <c>ACTIVE</c> status. If you change <c>EndedAt</c>, the
    /// new end date must be in the same UTC calendar year as the current one.
    /// </summary>
    public partial class UpdateBusinessPlanRequest : AmazonPartnerCentralAccountRequest
    {
        /// <summary>
        /// Gets and sets the property AnalysisDocument. 
        /// <para>
        /// The new narrative of the business plan, as Markdown text. It replaces the current
        /// narrative.
        /// </para>
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 0, Max = 51200)]
        public string AnalysisDocument { get; set; }

        /// <summary>
        /// Checks to see if the AnalysisDocument property is set.
        /// </summary>
        internal bool IsSetAnalysisDocument() => this.AnalysisDocument != null;

        /// <summary>
        /// Gets and sets the property Catalog. 
        /// <para>
        /// The catalog of the business plan. Use one of the following values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>AWS</c> - For production.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>Sandbox</c> - For testing.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string Catalog { get; set; }

        /// <summary>
        /// Checks to see if the Catalog property is set.
        /// </summary>
        internal bool IsSetCatalog() => this.Catalog != null;

        /// <summary>
        /// Gets and sets the property EndedAt. 
        /// <para>
        /// The new end date of the business plan. It must be in the same UTC calendar year as
        /// the current end date.
        /// </para>
        /// </summary>
        public DateTime? EndedAt { get; set; }

        /// <summary>
        /// Checks to see if the EndedAt property is set.
        /// </summary>
        internal bool IsSetEndedAt() => this.EndedAt.HasValue;

        /// <summary>
        /// Gets and sets the property Identifier. 
        /// <para>
        /// The business plan. Specify one of the following:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// The plan ID, for example <c>bp-a1b2c3d4e5f6g</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The plan's Amazon Resource Name (ARN). Its catalog must match <c>Catalog</c>.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 200)]
        public string Identifier { get; set; }

        /// <summary>
        /// Checks to see if the Identifier property is set.
        /// </summary>
        internal bool IsSetIdentifier() => this.Identifier != null;

        /// <summary>
        /// Gets and sets the property Location. 
        /// <para>
        /// The new location of the business plan. It must be the same as, or contain, the location
        /// of every item in the plan. For example, if an item's location is <c>CANADA_SUB_REGION</c>,
        /// the plan's location must be <c>CANADA_SUB_REGION</c>, <c>NORTH_AMERICA</c>, or <c>GLOBAL</c>.
        /// </para>
        /// </summary>
        public BusinessPlanLocation Location { get; set; }

        /// <summary>
        /// Checks to see if the Location property is set.
        /// </summary>
        internal bool IsSetLocation() => this.Location != null;

        /// <summary>
        /// Gets and sets the property Name. 
        /// <para>
        /// The new name of the business plan. It must be unique among your business plans in
        /// the catalog.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 255)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;
    }
}
