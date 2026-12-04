using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Amazon.MarketplaceReporting;
using Amazon.MarketplaceReporting.Model;

namespace AWSSDKDocSamples.Amazon.MarketplaceReporting.Generated
{
    class MarketplaceReportingSamples : ISample
    {
        public void MarketplaceReportingCreateDataSubscription()
        {
            #region CreateDataSubscription-1

            var client = new AmazonMarketplaceReportingClient();
            var response = client.CreateDataSubscription(new CreateDataSubscriptionRequest
            {
                DatasetIdentifier = "arn:aws:aws-marketplace::123456789012:AWSMarketplace/ReportingData/BillingEvent_V1/Dataset/BilledRevenue_V1",
                DeliveryMethod = "S3",
                KmsKeyArn = "arn:aws:kms:us-east-1:123456789012:key/1234abcd-12ab-34cd-56ef-1234567890ab",
                S3Arn = "arn:aws:s3:::example-seller-reporting-bucket"
            });

            string dataSubscriptionIdentifier = response.DataSubscriptionIdentifier;

            #endregion
        }

        public void MarketplaceReportingCreateDataSubscription()
        {
            #region CreateDataSubscription-2

            var client = new AmazonMarketplaceReportingClient();
            var response = client.CreateDataSubscription(new CreateDataSubscriptionRequest
            {
                ClientToken = "7d3c1f0e-5b2a-4c9d-8e6f-0a1b2c3d4e5f",
                DatasetIdentifier = "arn:aws:aws-marketplace::123456789012:AWSMarketplace/ReportingData/BillingEvent_V1/Dataset/CollectionsAndDisbursements_V1",
                DeliveryMethod = "S3",
                KmsKeyArn = "arn:aws:kms:us-east-1:123456789012:key/1234abcd-12ab-34cd-56ef-1234567890ab",
                S3Arn = "arn:aws:s3:::example-seller-reporting-bucket",
                Tags = new Dictionary<string, string> {
                    { "environment", "production" },
                    { "team", "finance" }
                }
            });

            string dataSubscriptionIdentifier = response.DataSubscriptionIdentifier;

            #endregion
        }

        public void MarketplaceReportingDeleteDataSubscription()
        {
            #region DeleteDataSubscription-1

            var client = new AmazonMarketplaceReportingClient();
            var response = client.DeleteDataSubscription(new DeleteDataSubscriptionRequest
            {
                DataSubscriptionIdentifier = "arn:aws:aws-marketplace::123456789012:AWSMarketplace/ReportingData/BillingEvent_V1/DataSubscription/ds-0123456789abcde"
            });


            #endregion
        }

        public void MarketplaceReportingGetBuyerDashboard()
        {
            #region GetBuyerDashboard-1

            var client = new AmazonMarketplaceReportingClient();
            var response = client.GetBuyerDashboard(new GetBuyerDashboardRequest
            {
                DashboardIdentifier = "arn:aws:aws-marketplace::123456789012:AWSMarketplace/ReportingData/Agreement_V1/Dashboard/AgreementSummary_V1",
                EmbeddingDomains = new List<string> {
                    "https://*.amazon.com"
                }
            });

            string dashboardIdentifier = response.DashboardIdentifier;
            string embedUrl = response.EmbedUrl;
            List<string> embeddingDomains = response.EmbeddingDomains;

            #endregion
        }

        public void MarketplaceReportingGetBuyerDashboard()
        {
            #region GetBuyerDashboard-2

            var client = new AmazonMarketplaceReportingClient();
            var response = client.GetBuyerDashboard(new GetBuyerDashboardRequest
            {
                DashboardIdentifier = "arn:aws:aws-marketplace::123456789012:AWSMarketplace/ReportingData/BillingEvent_V1/Dashboard/CostAnalysis_V1",
                EmbeddingDomains = new List<string> {
                    "https://*.amazon.com"
                }
            });

            string dashboardIdentifier = response.DashboardIdentifier;
            string embedUrl = response.EmbedUrl;
            List<string> embeddingDomains = response.EmbeddingDomains;

            #endregion
        }

        public void MarketplaceReportingGetDataSubscription()
        {
            #region GetDataSubscription-1

            var client = new AmazonMarketplaceReportingClient();
            var response = client.GetDataSubscription(new GetDataSubscriptionRequest
            {
                DataSubscriptionIdentifier = "arn:aws:aws-marketplace::123456789012:AWSMarketplace/ReportingData/BillingEvent_V1/DataSubscription/ds-0123456789abcde"
            });

            DateTime? createTimestamp = response.CreateTimestamp;
            string dataSubscriptionIdentifier = response.DataSubscriptionIdentifier;
            string datasetIdentifier = response.DatasetIdentifier;
            DateTime? deliveryCompleteness = response.DeliveryCompleteness;
            DeliveryMethod deliveryMethod = response.DeliveryMethod;
            DeliveryStatus deliveryStatus = response.DeliveryStatus;
            string kmsKeyArn = response.KmsKeyArn;
            string s3Arn = response.S3Arn;

            #endregion
        }

        public void MarketplaceReportingListDataSubscriptions()
        {
            #region ListDataSubscriptions-1

            var client = new AmazonMarketplaceReportingClient();
            var response = client.ListDataSubscriptions(new ListDataSubscriptionsRequest
            {
                MaxResults = 10
            });

            List<DataSubscriptionSummary> dataSubscriptions = response.DataSubscriptions;

            #endregion
        }

        public void MarketplaceReportingListTagsForResource()
        {
            #region ListTagsForResource-1

            var client = new AmazonMarketplaceReportingClient();
            var response = client.ListTagsForResource(new ListTagsForResourceRequest
            {
                ResourceArn = "arn:aws:aws-marketplace::123456789012:AWSMarketplace/ReportingData/BillingEvent_V1/DataSubscription/ds-0123456789abcde"
            });

            Dictionary<string, string> tags = response.Tags;

            #endregion
        }

        public void MarketplaceReportingTagResource()
        {
            #region TagResource-1

            var client = new AmazonMarketplaceReportingClient();
            var response = client.TagResource(new TagResourceRequest
            {
                ResourceArn = "arn:aws:aws-marketplace::123456789012:AWSMarketplace/ReportingData/BillingEvent_V1/DataSubscription/ds-0123456789abcde",
                Tags = new Dictionary<string, string> {
                    { "environment", "production" },
                    { "team", "finance" }
                }
            });


            #endregion
        }

        public void MarketplaceReportingUntagResource()
        {
            #region UntagResource-1

            var client = new AmazonMarketplaceReportingClient();
            var response = client.UntagResource(new UntagResourceRequest
            {
                ResourceArn = "arn:aws:aws-marketplace::123456789012:AWSMarketplace/ReportingData/BillingEvent_V1/DataSubscription/ds-0123456789abcde",
                TagKeys = new List<string> {
                    "environment"
                }
            });


            #endregion
        }

        #region ISample Members
        public virtual void Run()
        {
        }
        #endregion
    }
}
