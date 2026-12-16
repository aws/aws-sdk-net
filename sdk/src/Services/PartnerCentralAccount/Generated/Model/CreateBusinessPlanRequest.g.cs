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
    /// Container for the parameters to the CreateBusinessPlan operation. Creates a business
    /// plan in <c>DRAFT</c> status. The UTC calendar year of <c>EndedAt</c> is the plan year,
    /// and it must be the current year or the next year. Plan names must be unique in your
    /// account for each catalog. If you don't provide an <c>AnalysisDocument</c>, the plan
    /// starts with a narrative template. <para> The <i>Rate of business plans per account
    /// per year</i> quota limits how many business plans you can create each year. For more
    /// information, see <a href="https://docs.aws.amazon.com/partner-central/latest/developer-guide/account-quotas.html">Quotas
    /// for the AWS Partner Central Account API</a>. For more information about business plans,
    /// see <a href="https://docs.aws.amazon.com/partner-central/latest/developer-guide/working-with-business-plans-api.html">Working
    /// with business plans</a> in the <i>AWS Partner Central Developer Guide</i>. </para>
    /// </summary>
    public partial class CreateBusinessPlanRequest : AmazonPartnerCentralAccountRequest
    {
        /// <summary>
        /// Gets and sets the property AnalysisDocument. 
        /// <para>
        /// The narrative of the business plan, as Markdown text. If you don't provide it, the
        /// plan starts with a narrative template.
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
        /// The catalog to create the business plan in. Use one of the following values:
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
        /// Gets and sets the property ClientToken. 
        /// <para>
        /// A unique, case-sensitive identifier that you provide to ensure that the operation
        /// completes no more than one time. If you retry a request with the same token and the
        /// same parameters, the operation doesn't make the change again and returns the result
        /// of the first request. If you use the same token with different parameters, the operation
        /// returns a <c>ConflictException</c>. If you use an AWS SDK and don't provide a token,
        /// the SDK generates one.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string ClientToken { get; set; }

        /// <summary>
        /// Checks to see if the ClientToken property is set.
        /// </summary>
        internal bool IsSetClientToken() => this.ClientToken != null;

        /// <summary>
        /// Gets and sets the property EndedAt. 
        /// <para>
        /// The end date of the business plan. You must provide this value. Its UTC calendar year
        /// is the plan year, which must be the current year or the next year.
        /// </para>
        /// </summary>
        public DateTime? EndedAt { get; set; }

        /// <summary>
        /// Checks to see if the EndedAt property is set.
        /// </summary>
        internal bool IsSetEndedAt() => this.EndedAt.HasValue;

        /// <summary>
        /// Gets and sets the property Location. 
        /// <para>
        /// The location that the business plan covers. Locations have four levels: <c>GLOBAL</c>,
        /// a geographic region such as <c>NORTH_AMERICA</c>, a sub-region such as <c>CANADA_SUB_REGION</c>,
        /// and a country, as an ISO 3166-1 alpha-2 code such as <c>CA</c>. Each level contains
        /// the levels below it.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public BusinessPlanLocation Location { get; set; }

        /// <summary>
        /// Checks to see if the Location property is set.
        /// </summary>
        internal bool IsSetLocation() => this.Location != null;

        /// <summary>
        /// Gets and sets the property Name. 
        /// <para>
        /// The name of the business plan. It must be unique among your business plans in the
        /// catalog, including canceled and completed plans.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 255)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property Tags. 
        /// <para>
        /// The tags to add to the business plan. Business plan responses don't include tags.
        /// To get a plan's tags, call <c>ListTagsForResource</c>.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 200)]
        public List<Tag> Tags { get; set; } = AWSConfigs.InitializeCollections ? new List<Tag>() : null;

        /// <summary>
        /// Checks to see if the Tags property is set.
        /// </summary>
        internal bool IsSetTags() => this.Tags != null && (this.Tags.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
