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

namespace Amazon.MarketplaceDiscovery.Model
{
    /// <summary>
    /// Summary information about a listing returned by search operations, including the listing
    /// name, description, badges, categories, pricing models, reviews, and associated products.
    /// </summary>
    public partial class ListingSummary
    {
        /// <summary>
        /// Gets and sets the property AssociatedEntities. 
        /// <para>
        /// The products associated with this listing.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Max = 50)]
        public List<ListingSummaryAssociatedEntity> AssociatedEntities { get; set; } = AWSConfigs.InitializeCollections ? new List<ListingSummaryAssociatedEntity>() : null;

        /// <summary>
        /// Checks to see if the AssociatedEntities property is set.
        /// </summary>
        internal bool IsSetAssociatedEntities() => this.AssociatedEntities != null && (this.AssociatedEntities.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Badges. 
        /// <para>
        /// Badges indicating special attributes of the listing.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Max = 20)]
        public List<ListingBadge> Badges { get; set; } = AWSConfigs.InitializeCollections ? new List<ListingBadge>() : null;

        /// <summary>
        /// Checks to see if the Badges property is set.
        /// </summary>
        internal bool IsSetBadges() => this.Badges != null && (this.Badges.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property CaseStudiesSummary. 
        /// <para>
        /// A summary of the case studies associated with the listing. Retrieve the case studies
        /// with <c>ListListingAttributes</c>.
        /// </para>
        /// </summary>
        public CaseStudiesSummary CaseStudiesSummary { get; set; }

        /// <summary>
        /// Checks to see if the CaseStudiesSummary property is set.
        /// </summary>
        internal bool IsSetCaseStudiesSummary() => this.CaseStudiesSummary != null;

        /// <summary>
        /// Gets and sets the property Catalog. 
        /// <para>
        /// The name of the catalog that the listing belongs to.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 255)]
        public string Catalog { get; set; }

        /// <summary>
        /// Checks to see if the Catalog property is set.
        /// </summary>
        internal bool IsSetCatalog() => this.Catalog != null;

        /// <summary>
        /// Gets and sets the property Categories. 
        /// <para>
        /// The categories that classify this listing into logical groups.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Max = 30)]
        public List<Category> Categories { get; set; } = AWSConfigs.InitializeCollections ? new List<Category>() : null;

        /// <summary>
        /// Checks to see if the Categories property is set.
        /// </summary>
        internal bool IsSetCategories() => this.Categories != null && (this.Categories.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property FulfillmentOptionSummaries. 
        /// <para>
        /// A summary of fulfillment options available for the listing.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Max = 20)]
        public List<FulfillmentOptionSummary> FulfillmentOptionSummaries { get; set; } = AWSConfigs.InitializeCollections ? new List<FulfillmentOptionSummary>() : null;

        /// <summary>
        /// Checks to see if the FulfillmentOptionSummaries property is set.
        /// </summary>
        internal bool IsSetFulfillmentOptionSummaries() => this.FulfillmentOptionSummaries != null && (this.FulfillmentOptionSummaries.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property ListingId. 
        /// <para>
        /// The unique identifier of the listing.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 255)]
        public string ListingId { get; set; }

        /// <summary>
        /// Checks to see if the ListingId property is set.
        /// </summary>
        internal bool IsSetListingId() => this.ListingId != null;

        /// <summary>
        /// Gets and sets the property ListingName. 
        /// <para>
        /// The human-readable display name of the listing.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 1024)]
        public string ListingName { get; set; }

        /// <summary>
        /// Checks to see if the ListingName property is set.
        /// </summary>
        internal bool IsSetListingName() => this.ListingName != null;

        /// <summary>
        /// Gets and sets the property LogoThumbnailUrl. 
        /// <para>
        /// The URL of the logo thumbnail image for the listing.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 2048)]
        public string LogoThumbnailUrl { get; set; }

        /// <summary>
        /// Checks to see if the LogoThumbnailUrl property is set.
        /// </summary>
        internal bool IsSetLogoThumbnailUrl() => this.LogoThumbnailUrl != null;

        /// <summary>
        /// Gets and sets the property PaymentProtocols. 
        /// <para>
        /// The payment protocols that the listing supports.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 10)]
        public List<PaymentProtocol> PaymentProtocols { get; set; } = AWSConfigs.InitializeCollections ? new List<PaymentProtocol>() : null;

        /// <summary>
        /// Checks to see if the PaymentProtocols property is set.
        /// </summary>
        internal bool IsSetPaymentProtocols() => this.PaymentProtocols != null && (this.PaymentProtocols.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property PricingModels. 
        /// <para>
        /// The pricing models for offers associated with this listing.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Max = 20)]
        public List<PricingModel> PricingModels { get; set; } = AWSConfigs.InitializeCollections ? new List<PricingModel>() : null;

        /// <summary>
        /// Checks to see if the PricingModels property is set.
        /// </summary>
        internal bool IsSetPricingModels() => this.PricingModels != null && (this.PricingModels.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property PricingUnits. 
        /// <para>
        /// The pricing units that define the billing dimensions for offers associated with this
        /// listing.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Max = 20)]
        public List<PricingUnit> PricingUnits { get; set; } = AWSConfigs.InitializeCollections ? new List<PricingUnit>() : null;

        /// <summary>
        /// Checks to see if the PricingUnits property is set.
        /// </summary>
        internal bool IsSetPricingUnits() => this.PricingUnits != null && (this.PricingUnits.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Publisher. 
        /// <para>
        /// The entity who created and published the listing.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public SellerInformation Publisher { get; set; }

        /// <summary>
        /// Checks to see if the Publisher property is set.
        /// </summary>
        internal bool IsSetPublisher() => this.Publisher != null;

        /// <summary>
        /// Gets and sets the property ReviewSummary. 
        /// <para>
        /// A summary of customer reviews for the listing.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public ReviewSummary ReviewSummary { get; set; }

        /// <summary>
        /// Checks to see if the ReviewSummary property is set.
        /// </summary>
        internal bool IsSetReviewSummary() => this.ReviewSummary != null;

        /// <summary>
        /// Gets and sets the property SellerEngagements. 
        /// <para>
        /// The seller engagement options available for this listing, such as buying now, requesting
        /// a private offer, or requesting a demo.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 100)]
        public List<SellerEngagement> SellerEngagements { get; set; } = AWSConfigs.InitializeCollections ? new List<SellerEngagement>() : null;

        /// <summary>
        /// Checks to see if the SellerEngagements property is set.
        /// </summary>
        internal bool IsSetSellerEngagements() => this.SellerEngagements != null && (this.SellerEngagements.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property ShortDescription. 
        /// <para>
        /// A 1–3 sentence summary describing the key aspects of the listing.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 1024)]
        public string ShortDescription { get; set; }

        /// <summary>
        /// Checks to see if the ShortDescription property is set.
        /// </summary>
        internal bool IsSetShortDescription() => this.ShortDescription != null;

        /// <summary>
        /// Gets and sets the property TrustCenterSummary. 
        /// <para>
        /// A summary of trust center sources and certifications associated with the listing.
        /// </para>
        /// </summary>
        public TrustCenterSummary TrustCenterSummary { get; set; }

        /// <summary>
        /// Checks to see if the TrustCenterSummary property is set.
        /// </summary>
        internal bool IsSetTrustCenterSummary() => this.TrustCenterSummary != null;

        /// <summary>
        /// Gets and sets the property UseCaseSummary. 
        /// <para>
        /// A summary of the use cases the listing is written for: the name and identifier of
        /// each, without descriptions. The summary is empty when the listing has none.
        /// </para>
        /// </summary>
        public UseCaseSummary UseCaseSummary { get; set; }

        /// <summary>
        /// Checks to see if the UseCaseSummary property is set.
        /// </summary>
        internal bool IsSetUseCaseSummary() => this.UseCaseSummary != null;
    }
}
