using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Amazon.MarketplaceDiscovery;
using Amazon.MarketplaceDiscovery.Model;

namespace AWSSDKDocSamples.Amazon.MarketplaceDiscovery.Generated
{
    class MarketplaceDiscoverySamples : ISample
    {
        public void MarketplaceDiscoveryBatchGetOffer()
        {
            #region BatchGetOffer-1

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.BatchGetOffer(new BatchGetOfferRequest
            {
                Requests = new List<BatchGetOfferRequestEntry> {
                    new BatchGetOfferRequestEntry {
                        Locale = "en-US",
                        OfferId = "offer-sampleContractId"
                    },
                    new BatchGetOfferRequestEntry {
                        Locale = "en-US",
                        OfferId = "offer-doesNotExist"
                    }
                }
            });

            List<BatchGetError> errors = response.Errors;
            List<GetOfferResult> offers = response.Offers;

            #endregion
        }

        public void MarketplaceDiscoveryBatchGetProduct()
        {
            #region BatchGetProduct-1

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.BatchGetProduct(new BatchGetProductRequest
            {
                Requests = new List<BatchGetProductRequestEntry> {
                    new BatchGetProductRequestEntry {
                        Locale = "en-US",
                        ProductId = "prod-sampleSaasId"
                    },
                    new BatchGetProductRequestEntry {
                        Locale = "en-US",
                        ProductId = "prod-doesNotExist"
                    }
                }
            });

            List<BatchGetError> errors = response.Errors;
            List<GetProductResult> products = response.Products;

            #endregion
        }

        public void MarketplaceDiscoveryGetListing()
        {
            #region GetListing-1

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.GetListing(new GetListingRequest
            {
                ListingId = "prodview-sampleSaasId",
                Locale = "en-US"
            });

            List<ListingAssociatedEntity> associatedEntities = response.AssociatedEntities;
            List<ListingBadge> badges = response.Badges;
            string catalog = response.Catalog;
            List<Category> categories = response.Categories;
            List<FulfillmentOptionSummary> fulfillmentOptionSummaries = response.FulfillmentOptionSummaries;
            List<string> highlights = response.Highlights;
            string listingId = response.ListingId;
            string listingName = response.ListingName;
            string locale = response.Locale;
            string logoThumbnailUrl = response.LogoThumbnailUrl;
            string longDescription = response.LongDescription;
            List<PricingModel> pricingModels = response.PricingModels;
            List<PricingUnit> pricingUnits = response.PricingUnits;
            List<PromotionalMedia> promotionalMedia = response.PromotionalMedia;
            SellerInformation publisher = response.Publisher;
            List<PurchaseIndicator> purchaseIndicators = response.PurchaseIndicators;
            List<Resource> resources = response.Resources;
            ReviewSummary reviewSummary = response.ReviewSummary;
            List<SellerEngagement> sellerEngagements = response.SellerEngagements;
            string shortDescription = response.ShortDescription;
            List<UseCaseEntry> useCases = response.UseCases;

            #endregion
        }

        public void MarketplaceDiscoveryGetListing()
        {
            #region GetListing-2

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.GetListing(new GetListingRequest
            {
                ListingId = "prodview-sampleAmiId",
                Locale = "en-US"
            });

            List<ListingAssociatedEntity> associatedEntities = response.AssociatedEntities;
            List<ListingBadge> badges = response.Badges;
            string catalog = response.Catalog;
            List<Category> categories = response.Categories;
            List<FulfillmentOptionSummary> fulfillmentOptionSummaries = response.FulfillmentOptionSummaries;
            List<string> highlights = response.Highlights;
            string listingId = response.ListingId;
            string listingName = response.ListingName;
            string locale = response.Locale;
            string logoThumbnailUrl = response.LogoThumbnailUrl;
            string longDescription = response.LongDescription;
            List<PricingModel> pricingModels = response.PricingModels;
            List<PricingUnit> pricingUnits = response.PricingUnits;
            List<PromotionalMedia> promotionalMedia = response.PromotionalMedia;
            SellerInformation publisher = response.Publisher;
            List<PurchaseIndicator> purchaseIndicators = response.PurchaseIndicators;
            List<Resource> resources = response.Resources;
            ReviewSummary reviewSummary = response.ReviewSummary;
            List<SellerEngagement> sellerEngagements = response.SellerEngagements;
            string shortDescription = response.ShortDescription;
            List<UseCaseEntry> useCases = response.UseCases;

            #endregion
        }

        public void MarketplaceDiscoveryGetListing()
        {
            #region GetListing-3

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.GetListing(new GetListingRequest
            {
                ListingId = "prodview-sampleMultiProductId",
                Locale = "en-US"
            });

            List<ListingAssociatedEntity> associatedEntities = response.AssociatedEntities;
            List<ListingBadge> badges = response.Badges;
            string catalog = response.Catalog;
            List<Category> categories = response.Categories;
            List<FulfillmentOptionSummary> fulfillmentOptionSummaries = response.FulfillmentOptionSummaries;
            List<string> highlights = response.Highlights;
            string integrationGuide = response.IntegrationGuide;
            string listingId = response.ListingId;
            string listingName = response.ListingName;
            string locale = response.Locale;
            string logoThumbnailUrl = response.LogoThumbnailUrl;
            string longDescription = response.LongDescription;
            List<PricingModel> pricingModels = response.PricingModels;
            List<PricingUnit> pricingUnits = response.PricingUnits;
            List<PromotionalMedia> promotionalMedia = response.PromotionalMedia;
            SellerInformation publisher = response.Publisher;
            List<PurchaseIndicator> purchaseIndicators = response.PurchaseIndicators;
            List<Resource> resources = response.Resources;
            ReviewSummary reviewSummary = response.ReviewSummary;
            List<SellerEngagement> sellerEngagements = response.SellerEngagements;
            string shortDescription = response.ShortDescription;
            List<UseCaseEntry> useCases = response.UseCases;

            #endregion
        }

        public void MarketplaceDiscoveryGetListing()
        {
            #region GetListing-4

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.GetListing(new GetListingRequest
            {
                ListingId = "prodview-sampleNoSubscriptionId",
                Locale = "en-US"
            });

            List<ListingAssociatedEntity> associatedEntities = response.AssociatedEntities;
            List<ListingBadge> badges = response.Badges;
            string catalog = response.Catalog;
            List<Category> categories = response.Categories;
            List<FulfillmentOptionSummary> fulfillmentOptionSummaries = response.FulfillmentOptionSummaries;
            List<string> highlights = response.Highlights;
            string listingId = response.ListingId;
            string listingName = response.ListingName;
            string locale = response.Locale;
            string logoThumbnailUrl = response.LogoThumbnailUrl;
            string longDescription = response.LongDescription;
            List<PricingModel> pricingModels = response.PricingModels;
            List<PricingUnit> pricingUnits = response.PricingUnits;
            List<PromotionalMedia> promotionalMedia = response.PromotionalMedia;
            SellerInformation publisher = response.Publisher;
            List<PurchaseIndicator> purchaseIndicators = response.PurchaseIndicators;
            List<Resource> resources = response.Resources;
            List<SellerEngagement> sellerEngagements = response.SellerEngagements;
            string shortDescription = response.ShortDescription;
            List<UseCaseEntry> useCases = response.UseCases;

            #endregion
        }

        public void MarketplaceDiscoveryGetListing()
        {
            #region GetListing-5

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.GetListing(new GetListingRequest
            {
                ListingId = "prodview-sampleUnavailableId",
                Locale = "en-US"
            });

            List<ListingAssociatedEntity> associatedEntities = response.AssociatedEntities;
            List<ListingBadge> badges = response.Badges;
            string catalog = response.Catalog;
            List<Category> categories = response.Categories;
            List<FulfillmentOptionSummary> fulfillmentOptionSummaries = response.FulfillmentOptionSummaries;
            List<string> highlights = response.Highlights;
            string listingId = response.ListingId;
            string listingName = response.ListingName;
            string locale = response.Locale;
            string logoThumbnailUrl = response.LogoThumbnailUrl;
            string longDescription = response.LongDescription;
            List<PricingModel> pricingModels = response.PricingModels;
            List<PricingUnit> pricingUnits = response.PricingUnits;
            List<PromotionalMedia> promotionalMedia = response.PromotionalMedia;
            SellerInformation publisher = response.Publisher;
            List<PurchaseIndicator> purchaseIndicators = response.PurchaseIndicators;
            List<Resource> resources = response.Resources;
            List<SellerEngagement> sellerEngagements = response.SellerEngagements;
            string shortDescription = response.ShortDescription;
            List<UseCaseEntry> useCases = response.UseCases;

            #endregion
        }

        public void MarketplaceDiscoveryGetOffer()
        {
            #region GetOffer-1

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.GetOffer(new GetOfferRequest
            {
                Locale = "en-US",
                OfferId = "offer-sampleContractId"
            });

            string agreementProposalId = response.AgreementProposalId;
            List<OfferAssociatedEntity> associatedEntities = response.AssociatedEntities;
            DateTime? availableFromTime = response.AvailableFromTime;
            List<PurchaseOptionBadge> badges = response.Badges;
            string catalog = response.Catalog;
            DateTime? expirationTime = response.ExpirationTime;
            string locale = response.Locale;
            string offerId = response.OfferId;
            string offerName = response.OfferName;
            PricingModel pricingModel = response.PricingModel;
            string replacementAgreementId = response.ReplacementAgreementId;
            Dictionary<string, List<SellerComplianceDocument>> sellerComplianceDocuments = response.SellerComplianceDocuments;
            SellerInformation sellerOfRecord = response.SellerOfRecord;

            #endregion
        }

        public void MarketplaceDiscoveryGetOffer()
        {
            #region GetOffer-2

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.GetOffer(new GetOfferRequest
            {
                Locale = "en-US",
                OfferId = "offer-sampleContractId"
            });

            string agreementProposalId = response.AgreementProposalId;
            string amendmentAgreementId = response.AmendmentAgreementId;
            List<OfferAssociatedEntity> associatedEntities = response.AssociatedEntities;
            DateTime? availableFromTime = response.AvailableFromTime;
            List<PurchaseOptionBadge> badges = response.Badges;
            string catalog = response.Catalog;
            DateTime? expirationTime = response.ExpirationTime;
            string locale = response.Locale;
            string offerId = response.OfferId;
            string offerName = response.OfferName;
            PricingModel pricingModel = response.PricingModel;
            SellerInformation sellerOfRecord = response.SellerOfRecord;

            #endregion
        }

        public void MarketplaceDiscoveryGetOffer()
        {
            #region GetOffer-3

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.GetOffer(new GetOfferRequest
            {
                Locale = "en-US",
                OfferId = "offer-sampleUsageId"
            });

            string agreementProposalId = response.AgreementProposalId;
            List<OfferAssociatedEntity> associatedEntities = response.AssociatedEntities;
            List<PurchaseOptionBadge> badges = response.Badges;
            string catalog = response.Catalog;
            DateTime? expirationTime = response.ExpirationTime;
            string locale = response.Locale;
            string offerId = response.OfferId;
            string offerName = response.OfferName;
            PricingModel pricingModel = response.PricingModel;
            string replacementAgreementId = response.ReplacementAgreementId;
            SellerInformation sellerOfRecord = response.SellerOfRecord;

            #endregion
        }

        public void MarketplaceDiscoveryGetOffer()
        {
            #region GetOffer-4

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.GetOffer(new GetOfferRequest
            {
                Locale = "en-US",
                OfferId = "offer-sampleByolId"
            });

            string agreementProposalId = response.AgreementProposalId;
            List<OfferAssociatedEntity> associatedEntities = response.AssociatedEntities;
            List<PurchaseOptionBadge> badges = response.Badges;
            string catalog = response.Catalog;
            DateTime? expirationTime = response.ExpirationTime;
            string locale = response.Locale;
            string offerId = response.OfferId;
            string offerName = response.OfferName;
            PricingModel pricingModel = response.PricingModel;
            string replacementAgreementId = response.ReplacementAgreementId;
            SellerInformation sellerOfRecord = response.SellerOfRecord;

            #endregion
        }

        public void MarketplaceDiscoveryGetOffer()
        {
            #region GetOffer-5

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.GetOffer(new GetOfferRequest
            {
                Locale = "en-US",
                OfferId = "offer-sampleFreeId"
            });

            string agreementProposalId = response.AgreementProposalId;
            List<OfferAssociatedEntity> associatedEntities = response.AssociatedEntities;
            List<PurchaseOptionBadge> badges = response.Badges;
            string catalog = response.Catalog;
            DateTime? expirationTime = response.ExpirationTime;
            string locale = response.Locale;
            string offerId = response.OfferId;
            string offerName = response.OfferName;
            PricingModel pricingModel = response.PricingModel;
            string replacementAgreementId = response.ReplacementAgreementId;
            SellerInformation sellerOfRecord = response.SellerOfRecord;

            #endregion
        }

        public void MarketplaceDiscoveryGetOfferSet()
        {
            #region GetOfferSet-1

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.GetOfferSet(new GetOfferSetRequest
            {
                Locale = "en-US",
                OfferSetId = "offerset-sampleId"
            });

            List<OfferSetAssociatedEntity> associatedEntities = response.AssociatedEntities;
            DateTime? availableFromTime = response.AvailableFromTime;
            List<PurchaseOptionBadge> badges = response.Badges;
            string buyerNotes = response.BuyerNotes;
            string catalog = response.Catalog;
            DateTime? expirationTime = response.ExpirationTime;
            string locale = response.Locale;
            string offerSetId = response.OfferSetId;
            string offerSetName = response.OfferSetName;
            SellerInformation sellerOfRecord = response.SellerOfRecord;

            #endregion
        }

        public void MarketplaceDiscoveryGetOfferSet()
        {
            #region GetOfferSet-2

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.GetOfferSet(new GetOfferSetRequest
            {
                OfferSetId = "offerset-sampleMinimalId"
            });

            List<OfferSetAssociatedEntity> associatedEntities = response.AssociatedEntities;
            List<PurchaseOptionBadge> badges = response.Badges;
            string catalog = response.Catalog;
            string offerSetId = response.OfferSetId;
            SellerInformation sellerOfRecord = response.SellerOfRecord;

            #endregion
        }

        public void MarketplaceDiscoveryGetOfferSet()
        {
            #region GetOfferSet-3

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.GetOfferSet(new GetOfferSetRequest
            {
                Locale = "en-US",
                OfferSetId = "offerset-samplePerpetualId"
            });

            List<OfferSetAssociatedEntity> associatedEntities = response.AssociatedEntities;
            DateTime? availableFromTime = response.AvailableFromTime;
            List<PurchaseOptionBadge> badges = response.Badges;
            string buyerNotes = response.BuyerNotes;
            string catalog = response.Catalog;
            string locale = response.Locale;
            string offerSetId = response.OfferSetId;
            string offerSetName = response.OfferSetName;
            SellerInformation sellerOfRecord = response.SellerOfRecord;

            #endregion
        }

        public void MarketplaceDiscoveryGetOfferTerms()
        {
            #region GetOfferTerms-1

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.GetOfferTerms(new GetOfferTermsRequest
            {
                Locale = "en-US",
                OfferId = "offer-sampleUsageBasedId"
            });

            string locale = response.Locale;
            List<OfferTerm> offerTerms = response.OfferTerms;

            #endregion
        }

        public void MarketplaceDiscoveryGetOfferTerms()
        {
            #region GetOfferTerms-2

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.GetOfferTerms(new GetOfferTermsRequest
            {
                Locale = "en-US",
                OfferId = "offer-sampleRegionalPricingId"
            });

            string locale = response.Locale;
            List<OfferTerm> offerTerms = response.OfferTerms;

            #endregion
        }

        public void MarketplaceDiscoveryGetOfferTerms()
        {
            #region GetOfferTerms-3

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.GetOfferTerms(new GetOfferTermsRequest
            {
                Locale = "en-US",
                OfferId = "offer-sampleByolId"
            });

            string locale = response.Locale;
            List<OfferTerm> offerTerms = response.OfferTerms;

            #endregion
        }

        public void MarketplaceDiscoveryGetOfferTerms()
        {
            #region GetOfferTerms-4

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.GetOfferTerms(new GetOfferTermsRequest
            {
                Locale = "en-US",
                OfferId = "offer-sampleConfigUpfrontId"
            });

            string locale = response.Locale;
            List<OfferTerm> offerTerms = response.OfferTerms;

            #endregion
        }

        public void MarketplaceDiscoveryGetOfferTerms()
        {
            #region GetOfferTerms-5

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.GetOfferTerms(new GetOfferTermsRequest
            {
                Locale = "en-US",
                OfferId = "offer-sampleFreeTrialId"
            });

            string locale = response.Locale;
            List<OfferTerm> offerTerms = response.OfferTerms;

            #endregion
        }

        public void MarketplaceDiscoveryGetOfferTerms()
        {
            #region GetOfferTerms-6

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.GetOfferTerms(new GetOfferTermsRequest
            {
                Locale = "en-US",
                OfferId = "offer-sampleRecurringId"
            });

            string locale = response.Locale;
            List<OfferTerm> offerTerms = response.OfferTerms;

            #endregion
        }

        public void MarketplaceDiscoveryGetOfferTerms()
        {
            #region GetOfferTerms-7

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.GetOfferTerms(new GetOfferTermsRequest
            {
                Locale = "en-US",
                OfferId = "offer-sampleVariableId"
            });

            string locale = response.Locale;
            List<OfferTerm> offerTerms = response.OfferTerms;

            #endregion
        }

        public void MarketplaceDiscoveryGetOfferTerms()
        {
            #region GetOfferTerms-8

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.GetOfferTerms(new GetOfferTermsRequest
            {
                Locale = "en-US",
                OfferId = "offer-sampleVariableAutoApproveId"
            });

            string locale = response.Locale;
            List<OfferTerm> offerTerms = response.OfferTerms;

            #endregion
        }

        public void MarketplaceDiscoveryGetOfferTerms()
        {
            #region GetOfferTerms-9

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.GetOfferTerms(new GetOfferTermsRequest
            {
                Locale = "en-US",
                OfferId = "offer-sampleRenewalId"
            });

            string locale = response.Locale;
            List<OfferTerm> offerTerms = response.OfferTerms;

            #endregion
        }

        public void MarketplaceDiscoveryGetOfferTerms()
        {
            #region GetOfferTerms-10

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.GetOfferTerms(new GetOfferTermsRequest
            {
                Locale = "en-US",
                OfferId = "offer-sampleRenewalFixedId"
            });

            string locale = response.Locale;
            List<OfferTerm> offerTerms = response.OfferTerms;

            #endregion
        }

        public void MarketplaceDiscoveryGetOfferTerms()
        {
            #region GetOfferTerms-11

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.GetOfferTerms(new GetOfferTermsRequest
            {
                Locale = "en-US",
                OfferId = "offer-sampleRenewalNoPriceIncreaseId"
            });

            string locale = response.Locale;
            List<OfferTerm> offerTerms = response.OfferTerms;

            #endregion
        }

        public void MarketplaceDiscoveryGetOfferTerms()
        {
            #region GetOfferTerms-12

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.GetOfferTerms(new GetOfferTermsRequest
            {
                Locale = "en-US",
                OfferId = "offer-sampleSupportId"
            });

            string locale = response.Locale;
            List<OfferTerm> offerTerms = response.OfferTerms;

            #endregion
        }

        public void MarketplaceDiscoveryGetOfferTerms()
        {
            #region GetOfferTerms-13

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.GetOfferTerms(new GetOfferTermsRequest
            {
                Locale = "en-US",
                OfferId = "offer-sampleValidityId"
            });

            string locale = response.Locale;
            List<OfferTerm> offerTerms = response.OfferTerms;

            #endregion
        }

        public void MarketplaceDiscoveryGetOfferTerms()
        {
            #region GetOfferTerms-14

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.GetOfferTerms(new GetOfferTermsRequest
            {
                Locale = "en-US",
                OfferId = "offer-sampleNetPaymentId"
            });

            string locale = response.Locale;
            List<OfferTerm> offerTerms = response.OfferTerms;

            #endregion
        }

        public void MarketplaceDiscoveryGetOfferTerms()
        {
            #region GetOfferTerms-15

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.GetOfferTerms(new GetOfferTermsRequest
            {
                Locale = "en-US",
                OfferId = "offer-sampleCommitmentId"
            });

            string locale = response.Locale;
            List<OfferTerm> offerTerms = response.OfferTerms;

            #endregion
        }

        public void MarketplaceDiscoveryGetPrincipalOffer()
        {
            #region GetPrincipalOffer-1

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.GetPrincipalOffer(new GetPrincipalOfferRequest
            {
                Locale = "en-US",
                PrincipalOfferId = "po-samplePrincipalOfferId"
            });

            string agreementProposalId = response.AgreementProposalId;
            DateTime? availableFromTime = response.AvailableFromTime;
            List<PurchaseOptionBadge> badges = response.Badges;
            string catalog = response.Catalog;
            DateTime? expirationTime = response.ExpirationTime;
            string locale = response.Locale;
            string principalOfferId = response.PrincipalOfferId;
            string principalOfferName = response.PrincipalOfferName;
            SellerInformation sellerOfRecord = response.SellerOfRecord;

            #endregion
        }

        public void MarketplaceDiscoveryGetPrincipalOfferTerms()
        {
            #region GetPrincipalOfferTerms-1

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.GetPrincipalOfferTerms(new GetPrincipalOfferTermsRequest
            {
                Locale = "en-US",
                PrincipalOfferId = "po-samplePrincipalOfferId"
            });

            string locale = response.Locale;
            List<PrincipalOfferTerm> terms = response.Terms;

            #endregion
        }

        public void MarketplaceDiscoveryGetProduct()
        {
            #region GetProduct-1

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.GetProduct(new GetProductRequest
            {
                Locale = "en-US",
                ProductId = "prod-sampleSaasId"
            });

            string catalog = response.Catalog;
            List<Category> categories = response.Categories;
            DeployedOnAwsStatus deployedOnAws = response.DeployedOnAws;
            List<FulfillmentOptionSummary> fulfillmentOptionSummaries = response.FulfillmentOptionSummaries;
            List<string> highlights = response.Highlights;
            string listingId = response.ListingId;
            string locale = response.Locale;
            string logoThumbnailUrl = response.LogoThumbnailUrl;
            string longDescription = response.LongDescription;
            SellerInformation manufacturer = response.Manufacturer;
            string productId = response.ProductId;
            string productName = response.ProductName;
            List<PromotionalMedia> promotionalMedia = response.PromotionalMedia;
            List<PurchaseIndicator> purchaseIndicators = response.PurchaseIndicators;
            List<Resource> resources = response.Resources;
            List<SellerEngagement> sellerEngagements = response.SellerEngagements;
            string shortDescription = response.ShortDescription;

            #endregion
        }

        public void MarketplaceDiscoveryGetProduct()
        {
            #region GetProduct-2

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.GetProduct(new GetProductRequest
            {
                Locale = "en-US",
                ProductId = "prod-sampleAmiId"
            });

            string catalog = response.Catalog;
            List<Category> categories = response.Categories;
            DeployedOnAwsStatus deployedOnAws = response.DeployedOnAws;
            List<FulfillmentOptionSummary> fulfillmentOptionSummaries = response.FulfillmentOptionSummaries;
            List<string> highlights = response.Highlights;
            string listingId = response.ListingId;
            string locale = response.Locale;
            string logoThumbnailUrl = response.LogoThumbnailUrl;
            string longDescription = response.LongDescription;
            SellerInformation manufacturer = response.Manufacturer;
            string productId = response.ProductId;
            string productName = response.ProductName;
            List<PromotionalMedia> promotionalMedia = response.PromotionalMedia;
            List<PurchaseIndicator> purchaseIndicators = response.PurchaseIndicators;
            List<Resource> resources = response.Resources;
            List<SellerEngagement> sellerEngagements = response.SellerEngagements;
            string shortDescription = response.ShortDescription;

            #endregion
        }

        public void MarketplaceDiscoveryGetProduct()
        {
            #region GetProduct-3

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.GetProduct(new GetProductRequest
            {
                Locale = "en-US",
                ProductId = "prod-sampleProServId"
            });

            string catalog = response.Catalog;
            List<Category> categories = response.Categories;
            DeployedOnAwsStatus deployedOnAws = response.DeployedOnAws;
            List<FulfillmentOptionSummary> fulfillmentOptionSummaries = response.FulfillmentOptionSummaries;
            List<string> highlights = response.Highlights;
            string listingId = response.ListingId;
            string locale = response.Locale;
            string logoThumbnailUrl = response.LogoThumbnailUrl;
            string longDescription = response.LongDescription;
            SellerInformation manufacturer = response.Manufacturer;
            string productId = response.ProductId;
            string productName = response.ProductName;
            List<PromotionalMedia> promotionalMedia = response.PromotionalMedia;
            List<PurchaseIndicator> purchaseIndicators = response.PurchaseIndicators;
            List<Resource> resources = response.Resources;
            List<SellerEngagement> sellerEngagements = response.SellerEngagements;
            string shortDescription = response.ShortDescription;

            #endregion
        }

        public void MarketplaceDiscoveryGetProduct()
        {
            #region GetProduct-4

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.GetProduct(new GetProductRequest
            {
                Locale = "en-US",
                ProductId = "prod-sampleNoSubscriptionId"
            });

            string catalog = response.Catalog;
            List<Category> categories = response.Categories;
            DeployedOnAwsStatus deployedOnAws = response.DeployedOnAws;
            List<FulfillmentOptionSummary> fulfillmentOptionSummaries = response.FulfillmentOptionSummaries;
            List<string> highlights = response.Highlights;
            string listingId = response.ListingId;
            string locale = response.Locale;
            string logoThumbnailUrl = response.LogoThumbnailUrl;
            string longDescription = response.LongDescription;
            SellerInformation manufacturer = response.Manufacturer;
            string productId = response.ProductId;
            string productName = response.ProductName;
            List<PromotionalMedia> promotionalMedia = response.PromotionalMedia;
            List<PurchaseIndicator> purchaseIndicators = response.PurchaseIndicators;
            List<Resource> resources = response.Resources;
            List<SellerEngagement> sellerEngagements = response.SellerEngagements;
            string shortDescription = response.ShortDescription;

            #endregion
        }

        public void MarketplaceDiscoveryGetProduct()
        {
            #region GetProduct-5

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.GetProduct(new GetProductRequest
            {
                Locale = "en-US",
                ProductId = "prod-sampleUnavailableId"
            });

            string catalog = response.Catalog;
            List<Category> categories = response.Categories;
            DeployedOnAwsStatus deployedOnAws = response.DeployedOnAws;
            List<FulfillmentOptionSummary> fulfillmentOptionSummaries = response.FulfillmentOptionSummaries;
            List<string> highlights = response.Highlights;
            string listingId = response.ListingId;
            string locale = response.Locale;
            string logoThumbnailUrl = response.LogoThumbnailUrl;
            string longDescription = response.LongDescription;
            SellerInformation manufacturer = response.Manufacturer;
            string productId = response.ProductId;
            string productName = response.ProductName;
            List<PromotionalMedia> promotionalMedia = response.PromotionalMedia;
            List<PurchaseIndicator> purchaseIndicators = response.PurchaseIndicators;
            List<Resource> resources = response.Resources;
            List<SellerEngagement> sellerEngagements = response.SellerEngagements;
            string shortDescription = response.ShortDescription;

            #endregion
        }

        public void MarketplaceDiscoveryListFulfillmentOptions()
        {
            #region ListFulfillmentOptions-1

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.ListFulfillmentOptions(new ListFulfillmentOptionsRequest
            {
                Locale = "en-US",
                ProductId = "prod-sampleAmiId"
            });

            List<FulfillmentOption> fulfillmentOptions = response.FulfillmentOptions;
            string locale = response.Locale;

            #endregion
        }

        public void MarketplaceDiscoveryListFulfillmentOptions()
        {
            #region ListFulfillmentOptions-2

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.ListFulfillmentOptions(new ListFulfillmentOptionsRequest
            {
                Locale = "en-US",
                ProductId = "prod-sampleApiId"
            });

            List<FulfillmentOption> fulfillmentOptions = response.FulfillmentOptions;
            string locale = response.Locale;

            #endregion
        }

        public void MarketplaceDiscoveryListFulfillmentOptions()
        {
            #region ListFulfillmentOptions-3

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.ListFulfillmentOptions(new ListFulfillmentOptionsRequest
            {
                Locale = "en-US",
                ProductId = "prod-sampleApiAgenticCommerceId"
            });

            List<FulfillmentOption> fulfillmentOptions = response.FulfillmentOptions;
            string locale = response.Locale;

            #endregion
        }

        public void MarketplaceDiscoveryListFulfillmentOptions()
        {
            #region ListFulfillmentOptions-4

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.ListFulfillmentOptions(new ListFulfillmentOptionsRequest
            {
                Locale = "en-US",
                ProductId = "prod-sampleApiAgenticCommerceKmsId"
            });

            List<FulfillmentOption> fulfillmentOptions = response.FulfillmentOptions;
            string locale = response.Locale;

            #endregion
        }

        public void MarketplaceDiscoveryListFulfillmentOptions()
        {
            #region ListFulfillmentOptions-5

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.ListFulfillmentOptions(new ListFulfillmentOptionsRequest
            {
                Locale = "en-US",
                ProductId = "prod-sampleCftId"
            });

            List<FulfillmentOption> fulfillmentOptions = response.FulfillmentOptions;
            string locale = response.Locale;

            #endregion
        }

        public void MarketplaceDiscoveryListFulfillmentOptions()
        {
            #region ListFulfillmentOptions-6

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.ListFulfillmentOptions(new ListFulfillmentOptionsRequest
            {
                Locale = "en-US",
                ProductId = "prod-sampleContainerId"
            });

            List<FulfillmentOption> fulfillmentOptions = response.FulfillmentOptions;
            string locale = response.Locale;

            #endregion
        }

        public void MarketplaceDiscoveryListFulfillmentOptions()
        {
            #region ListFulfillmentOptions-7

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.ListFulfillmentOptions(new ListFulfillmentOptionsRequest
            {
                Locale = "en-US",
                ProductId = "prod-sampleHelmId"
            });

            List<FulfillmentOption> fulfillmentOptions = response.FulfillmentOptions;
            string locale = response.Locale;

            #endregion
        }

        public void MarketplaceDiscoveryListFulfillmentOptions()
        {
            #region ListFulfillmentOptions-8

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.ListFulfillmentOptions(new ListFulfillmentOptionsRequest
            {
                Locale = "en-US",
                ProductId = "prod-sampleEksId"
            });

            List<FulfillmentOption> fulfillmentOptions = response.FulfillmentOptions;
            string locale = response.Locale;

            #endregion
        }

        public void MarketplaceDiscoveryListFulfillmentOptions()
        {
            #region ListFulfillmentOptions-9

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.ListFulfillmentOptions(new ListFulfillmentOptionsRequest
            {
                Locale = "en-US",
                ProductId = "prod-sampleImageBuilderId"
            });

            List<FulfillmentOption> fulfillmentOptions = response.FulfillmentOptions;
            string locale = response.Locale;

            #endregion
        }

        public void MarketplaceDiscoveryListFulfillmentOptions()
        {
            #region ListFulfillmentOptions-10

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.ListFulfillmentOptions(new ListFulfillmentOptionsRequest
            {
                Locale = "en-US",
                ProductId = "prod-sampleDataExchangeId"
            });

            List<FulfillmentOption> fulfillmentOptions = response.FulfillmentOptions;
            string locale = response.Locale;

            #endregion
        }

        public void MarketplaceDiscoveryListFulfillmentOptions()
        {
            #region ListFulfillmentOptions-11

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.ListFulfillmentOptions(new ListFulfillmentOptionsRequest
            {
                Locale = "en-US",
                ProductId = "prod-sampleProServId"
            });

            List<FulfillmentOption> fulfillmentOptions = response.FulfillmentOptions;
            string locale = response.Locale;

            #endregion
        }

        public void MarketplaceDiscoveryListFulfillmentOptions()
        {
            #region ListFulfillmentOptions-12

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.ListFulfillmentOptions(new ListFulfillmentOptionsRequest
            {
                Locale = "en-US",
                ProductId = "prod-sampleSaasId"
            });

            List<FulfillmentOption> fulfillmentOptions = response.FulfillmentOptions;
            string locale = response.Locale;

            #endregion
        }

        public void MarketplaceDiscoveryListFulfillmentOptions()
        {
            #region ListFulfillmentOptions-13

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.ListFulfillmentOptions(new ListFulfillmentOptionsRequest
            {
                Locale = "en-US",
                ProductId = "prod-sampleSmAlgoId"
            });

            List<FulfillmentOption> fulfillmentOptions = response.FulfillmentOptions;
            string locale = response.Locale;

            #endregion
        }

        public void MarketplaceDiscoveryListFulfillmentOptions()
        {
            #region ListFulfillmentOptions-14

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.ListFulfillmentOptions(new ListFulfillmentOptionsRequest
            {
                Locale = "en-US",
                ProductId = "prod-sampleSmModelId"
            });

            List<FulfillmentOption> fulfillmentOptions = response.FulfillmentOptions;
            string locale = response.Locale;

            #endregion
        }

        public void MarketplaceDiscoveryListFulfillmentOptions()
        {
            #region ListFulfillmentOptions-15

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.ListFulfillmentOptions(new ListFulfillmentOptionsRequest
            {
                Locale = "en-US",
                ProductId = "prod-sampleEcrPublicId"
            });

            List<FulfillmentOption> fulfillmentOptions = response.FulfillmentOptions;
            string locale = response.Locale;

            #endregion
        }

        public void MarketplaceDiscoveryListListingAttributes()
        {
            #region ListListingAttributes-1

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.ListListingAttributes(new ListListingAttributesRequest
            {
                AttributeTypes = new List<string> {
                    "CASE_STUDY"
                },
                ListingId = "prodview-sampleListingId",
                Locale = "en-US"
            });

            List<ListingAttributeResults> listingAttributes = response.ListingAttributes;
            string locale = response.Locale;

            #endregion
        }

        public void MarketplaceDiscoveryListListingAttributes()
        {
            #region ListListingAttributes-2

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.ListListingAttributes(new ListListingAttributesRequest
            {
                AttributeTypes = new List<string> {
                    "CASE_STUDY"
                },
                ListingId = "prodview-sampleListingId",
                Locale = "en-US",
                MaxResults = 1
            });

            List<ListingAttributeResults> listingAttributes = response.ListingAttributes;
            string locale = response.Locale;
            string nextToken = response.NextToken;

            #endregion
        }

        public void MarketplaceDiscoveryListListingAttributes()
        {
            #region ListListingAttributes-3

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.ListListingAttributes(new ListListingAttributesRequest
            {
                AttributeTypes = new List<string> {
                    "SPECIALIZATION_DETAIL"
                },
                ListingId = "prodview-sampleListingId",
                Locale = "en-US"
            });

            List<ListingAttributeResults> listingAttributes = response.ListingAttributes;
            string locale = response.Locale;

            #endregion
        }

        public void MarketplaceDiscoveryListListingAttributes()
        {
            #region ListListingAttributes-4

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.ListListingAttributes(new ListListingAttributesRequest
            {
                AttributeTypes = new List<string> {
                    "TRUST_CENTER_SOURCE",
                    "TRUST_CENTER_CERTIFICATION",
                    "TRUST_CENTER_DOCUMENT"
                },
                ListingId = "prodview-sampleListingId",
                Locale = "en-US",
                MaxResults = 25
            });

            List<ListingAttributeResults> listingAttributes = response.ListingAttributes;
            string locale = response.Locale;

            #endregion
        }

        public void MarketplaceDiscoveryListListingAttributes()
        {
            #region ListListingAttributes-5

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.ListListingAttributes(new ListListingAttributesRequest
            {
                AttributeTypes = new List<string> {
                    "TRUST_CENTER_CERTIFICATION"
                },
                ListingId = "prodview-sampleListingId",
                Locale = "en-US"
            });

            List<ListingAttributeResults> listingAttributes = response.ListingAttributes;
            string locale = response.Locale;

            #endregion
        }

        public void MarketplaceDiscoveryListListingAttributes()
        {
            #region ListListingAttributes-6

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.ListListingAttributes(new ListListingAttributesRequest
            {
                AttributeTypes = new List<string> {
                    "TRUST_CENTER_DOCUMENT"
                },
                ListingId = "prodview-sampleListingId",
                Locale = "en-US"
            });

            List<ListingAttributeResults> listingAttributes = response.ListingAttributes;
            string locale = response.Locale;

            #endregion
        }

        public void MarketplaceDiscoveryListListingAttributes()
        {
            #region ListListingAttributes-7

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.ListListingAttributes(new ListListingAttributesRequest
            {
                AttributeTypes = new List<string> {
                    "TRUST_CENTER_DOCUMENT"
                },
                ListingId = "prodview-sampleListingId",
                Locale = "en-US"
            });

            List<ListingAttributeResults> listingAttributes = response.ListingAttributes;
            string locale = response.Locale;

            #endregion
        }

        public void MarketplaceDiscoveryListListingAttributes()
        {
            #region ListListingAttributes-8

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.ListListingAttributes(new ListListingAttributesRequest
            {
                AttributeTypes = new List<string> {
                    "TRUST_CENTER_DOCUMENT"
                },
                ListingId = "prodview-sampleListingId",
                Locale = "en-US"
            });

            List<ListingAttributeResults> listingAttributes = response.ListingAttributes;
            string locale = response.Locale;

            #endregion
        }

        public void MarketplaceDiscoveryListListingAttributes()
        {
            #region ListListingAttributes-9

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.ListListingAttributes(new ListListingAttributesRequest
            {
                AttributeTypes = new List<string> {
                    "TRUST_CENTER_CONTROL"
                },
                ListingId = "prodview-sampleListingId",
                Locale = "en-US"
            });

            List<ListingAttributeResults> listingAttributes = response.ListingAttributes;
            string locale = response.Locale;

            #endregion
        }

        public void MarketplaceDiscoveryListListingAttributes()
        {
            #region ListListingAttributes-10

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.ListListingAttributes(new ListListingAttributesRequest
            {
                AttributeTypes = new List<string> {
                    "TRUST_CENTER_FAQ"
                },
                ListingId = "prodview-sampleListingId",
                Locale = "en-US"
            });

            List<ListingAttributeResults> listingAttributes = response.ListingAttributes;
            string locale = response.Locale;

            #endregion
        }

        public void MarketplaceDiscoveryListListingAttributes()
        {
            #region ListListingAttributes-11

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.ListListingAttributes(new ListListingAttributesRequest
            {
                AttributeTypes = new List<string> {
                    "TRUST_CENTER_UPDATE"
                },
                ListingId = "prodview-sampleListingId",
                Locale = "en-US"
            });

            List<ListingAttributeResults> listingAttributes = response.ListingAttributes;
            string locale = response.Locale;

            #endregion
        }

        public void MarketplaceDiscoveryListListingAttributes()
        {
            #region ListListingAttributes-12

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.ListListingAttributes(new ListListingAttributesRequest
            {
                AttributeTypes = new List<string> {
                    "TRUST_CENTER_CERTIFICATION"
                },
                ListingId = "prodview-sampleNonApplicableId",
                Locale = "en-US"
            });

            List<ListingAttributeResults> listingAttributes = response.ListingAttributes;
            string locale = response.Locale;

            #endregion
        }

        public void MarketplaceDiscoveryListPurchaseOptions()
        {
            #region ListPurchaseOptions-1

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.ListPurchaseOptions(new ListPurchaseOptionsRequest
            {
                Filters = new List<PurchaseOptionFilter> {
                    new PurchaseOptionFilter {
                        FilterType = "PRODUCT_ID",
                        FilterValues = new List<string> {
                            "prod-sampleOfferId"
                        }
                    }
                },
                Locale = "en-US"
            });

            List<PurchaseOptionSummary> purchaseOptions = response.PurchaseOptions;

            #endregion
        }

        public void MarketplaceDiscoveryListPurchaseOptions()
        {
            #region ListPurchaseOptions-2

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.ListPurchaseOptions(new ListPurchaseOptionsRequest
            {
                Filters = new List<PurchaseOptionFilter> {
                    new PurchaseOptionFilter {
                        FilterType = "SELLER_OF_RECORD_PROFILE_ID",
                        FilterValues = new List<string> {
                            "seller-sampleResellerId"
                        }
                    },
                    new PurchaseOptionFilter {
                        FilterType = "PURCHASE_OPTION_TYPE",
                        FilterValues = new List<string> {
                            "OFFERSET"
                        }
                    },
                    new PurchaseOptionFilter {
                        FilterType = "VISIBILITY_SCOPE",
                        FilterValues = new List<string> {
                            "PRIVATE"
                        }
                    }
                },
                Locale = "en-US"
            });

            List<PurchaseOptionSummary> purchaseOptions = response.PurchaseOptions;

            #endregion
        }

        public void MarketplaceDiscoveryListPurchaseOptions()
        {
            #region ListPurchaseOptions-3

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.ListPurchaseOptions(new ListPurchaseOptionsRequest
            {
                Filters = new List<PurchaseOptionFilter> {
                    new PurchaseOptionFilter {
                        FilterType = "SELLER_OF_RECORD_PROFILE_ID",
                        FilterValues = new List<string> {
                            "seller-sampleSellerId"
                        }
                    },
                    new PurchaseOptionFilter {
                        FilterType = "PURCHASE_OPTION_TYPE",
                        FilterValues = new List<string> {
                            "PRINCIPAL_OFFER"
                        }
                    }
                },
                Locale = "en-US"
            });

            List<PurchaseOptionSummary> purchaseOptions = response.PurchaseOptions;

            #endregion
        }

        public void MarketplaceDiscoverySearchFacets()
        {
            #region SearchFacets-1

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.SearchFacets(new SearchFacetsRequest
            {
                FacetTypes = new List<string> {
                    "FULFILLMENT_OPTION_TYPE",
                    "PRICING_MODEL"
                },
                Filters = new List<SearchFilter> {
                    new SearchFilter {
                        FilterType = "CATEGORY",
                        FilterValues = new List<string> {
                            "machine-learning"
                        }
                    }
                },
                Locale = "en-US",
                SearchText = "analytics"
            });

            Dictionary<string, List<ListingFacet>> listingFacets = response.ListingFacets;
            long? totalResults = response.TotalResults;

            #endregion
        }

        public void MarketplaceDiscoverySearchFacets()
        {
            #region SearchFacets-2

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.SearchFacets(new SearchFacetsRequest
            {
                FacetTypes = new List<string> {
                    "PRICING_MODEL",
                    "AVERAGE_CUSTOMER_RATING"
                },
                Filters = new List<SearchFilter> {
                    new SearchFilter {
                        FilterType = "CATEGORY",
                        FilterValues = new List<string> {
                            "security"
                        }
                    },
                    new SearchFilter {
                        FilterType = "MIN_AVERAGE_CUSTOMER_RATING",
                        FilterValues = new List<string> {
                            "3.0"
                        }
                    },
                    new SearchFilter {
                        FilterType = "MAX_AVERAGE_CUSTOMER_RATING",
                        FilterValues = new List<string> {
                            "5.0"
                        }
                    }
                },
                Locale = "en-US"
            });

            Dictionary<string, List<ListingFacet>> listingFacets = response.ListingFacets;
            long? totalResults = response.TotalResults;

            #endregion
        }

        public void MarketplaceDiscoverySearchFacets()
        {
            #region SearchFacets-3

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.SearchFacets(new SearchFacetsRequest
            {
                FacetTypes = new List<string> {
                    "SPECIALIZATION",
                    "SPECIALIZATION_CATEGORY"
                },
                Filters = new List<SearchFilter> {
                    new SearchFilter {
                        FilterType = "SPECIALIZATION",
                        FilterValues = new List<string> {
                            "spec-0ae8wm2xxde76e"
                        }
                    }
                },
                Locale = "en-US"
            });

            Dictionary<string, List<ListingFacet>> listingFacets = response.ListingFacets;
            long? totalResults = response.TotalResults;

            #endregion
        }

        public void MarketplaceDiscoverySearchFacets()
        {
            #region SearchFacets-4

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.SearchFacets(new SearchFacetsRequest
            {
                FacetTypes = new List<string> {
                    "CERTIFICATES"
                },
                Locale = "en-US"
            });

            Dictionary<string, List<ListingFacet>> listingFacets = response.ListingFacets;
            long? totalResults = response.TotalResults;

            #endregion
        }

        public void MarketplaceDiscoverySearchFacets()
        {
            #region SearchFacets-5

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.SearchFacets(new SearchFacetsRequest
            {
                FacetTypes = new List<string> {
                    "TRUST_CENTER"
                },
                Locale = "en-US"
            });

            Dictionary<string, List<ListingFacet>> listingFacets = response.ListingFacets;
            long? totalResults = response.TotalResults;

            #endregion
        }

        public void MarketplaceDiscoverySearchListings()
        {
            #region SearchListings-1

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.SearchListings(new SearchListingsRequest
            {
                Filters = new List<SearchFilter> {
                    new SearchFilter {
                        FilterType = "CATEGORY",
                        FilterValues = new List<string> {
                            "machine-learning"
                        }
                    },
                    new SearchFilter {
                        FilterType = "FULFILLMENT_OPTION_TYPE",
                        FilterValues = new List<string> {
                            "SAAS"
                        }
                    },
                    new SearchFilter {
                        FilterType = "CERTIFICATES",
                        FilterValues = new List<string> {
                            "ISO_27001"
                        }
                    }
                },
                Locale = "en-US",
                MaxResults = 25,
                SearchText = "computer vision",
                SortBy = "RELEVANCE",
                SortOrder = "DESCENDING"
            });

            List<ListingSummary> listingSummaries = response.ListingSummaries;
            string nextToken = response.NextToken;
            long? totalResults = response.TotalResults;

            #endregion
        }

        public void MarketplaceDiscoverySearchListings()
        {
            #region SearchListings-2

            var client = new AmazonMarketplaceDiscoveryClient();
            var response = client.SearchListings(new SearchListingsRequest
            {
                Filters = new List<SearchFilter> {
                    new SearchFilter {
                        FilterType = "TRUST_CENTER",
                        FilterValues = new List<string> {
                            "HAS_TRUST_CENTER"
                        }
                    }
                },
                Locale = "en-US",
                MaxResults = 1,
                SearchText = "security"
            });

            List<ListingSummary> listingSummaries = response.ListingSummaries;
            string nextToken = response.NextToken;
            long? totalResults = response.TotalResults;

            #endregion
        }

        #region ISample Members
        public virtual void Run()
        {
        }
        #endregion
    }
}
