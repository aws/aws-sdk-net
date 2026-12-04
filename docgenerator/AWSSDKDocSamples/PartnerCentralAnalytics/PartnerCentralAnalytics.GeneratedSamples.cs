using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Amazon.PartnerCentralAnalytics;
using Amazon.PartnerCentralAnalytics.Model;

namespace AWSSDKDocSamples.Amazon.PartnerCentralAnalytics.Generated
{
    class PartnerCentralAnalyticsSamples : ISample
    {
        public void PartnerCentralAnalyticsCreateDataSubscription()
        {
            #region CreateDataSubscription-1

            var client = new AmazonPartnerCentralAnalyticsClient();
            var response = client.CreateDataSubscription(new CreateDataSubscriptionRequest
            {
                Catalog = "AWS",
                DatasetName = "opportunity_pipeline",
                DeliveryMethod = "S3",
                KmsKeyArn = "arn:aws:kms:us-east-1:123456789012:key/1234abcd-12ab-34cd-56ef-1234567890ab",
                S3Arn = "arn:aws:s3:::example-partner-analytics-bucket"
            });

            string dataSubscriptionIdentifier = response.DataSubscriptionIdentifier;

            #endregion
        }

        public void PartnerCentralAnalyticsCreateDataSubscription()
        {
            #region CreateDataSubscription-2

            var client = new AmazonPartnerCentralAnalyticsClient();
            var response = client.CreateDataSubscription(new CreateDataSubscriptionRequest
            {
                Catalog = "AWS",
                ClientToken = "7d3c1f0e-5b2a-4c9d-8e6f-0a1b2c3d4e5f",
                DatasetName = "leads",
                DeliveryMethod = "S3",
                KmsKeyArn = "arn:aws:kms:us-east-1:123456789012:key/1234abcd-12ab-34cd-56ef-1234567890ab",
                S3Arn = "arn:aws:s3:::example-partner-analytics-bucket",
                Tags = new Dictionary<string, string> {
                    { "environment", "production" },
                    { "team", "analytics" }
                }
            });

            string dataSubscriptionIdentifier = response.DataSubscriptionIdentifier;

            #endregion
        }

        public void PartnerCentralAnalyticsDeleteDataSubscription()
        {
            #region DeleteDataSubscription-1

            var client = new AmazonPartnerCentralAnalyticsClient();
            var response = client.DeleteDataSubscription(new DeleteDataSubscriptionRequest
            {
                Catalog = "AWS",
                DataSubscriptionIdentifier = "arn:aws:partnercentral::123456789012:catalog/AWS/ReportingData/Opportunity_V1/DataSubscription/ds-0123456789abcde"
            });


            #endregion
        }

        public void PartnerCentralAnalyticsGetDataSubscription()
        {
            #region GetDataSubscription-1

            var client = new AmazonPartnerCentralAnalyticsClient();
            var response = client.GetDataSubscription(new GetDataSubscriptionRequest
            {
                Catalog = "AWS",
                DataSubscriptionIdentifier = "arn:aws:partnercentral::123456789012:catalog/AWS/ReportingData/Opportunity_V1/DataSubscription/ds-0123456789abcde"
            });

            string catalog = response.Catalog;
            DateTime? createTimestamp = response.CreateTimestamp;
            string dataSubscriptionIdentifier = response.DataSubscriptionIdentifier;
            string datasetName = response.DatasetName;
            DateTime? deliveredThrough = response.DeliveredThrough;
            DateTime? deliveryCompleteness = response.DeliveryCompleteness;
            DeliveryMethod deliveryMethod = response.DeliveryMethod;
            DeliveryState deliveryState = response.DeliveryState;
            DeliveryStatus deliveryStatus = response.DeliveryStatus;
            string kmsKeyArn = response.KmsKeyArn;
            DateTime? lastDeliveryTime = response.LastDeliveryTime;
            string s3Arn = response.S3Arn;

            #endregion
        }

        public void PartnerCentralAnalyticsListDataSubscriptions()
        {
            #region ListDataSubscriptions-1

            var client = new AmazonPartnerCentralAnalyticsClient();
            var response = client.ListDataSubscriptions(new ListDataSubscriptionsRequest
            {
                Catalog = "AWS",
                MaxResults = 10
            });

            List<DataSubscriptionSummary> dataSubscriptions = response.DataSubscriptions;

            #endregion
        }

        public void PartnerCentralAnalyticsListTagsForResource()
        {
            #region ListTagsForResource-1

            var client = new AmazonPartnerCentralAnalyticsClient();
            var response = client.ListTagsForResource(new ListTagsForResourceRequest
            {
                Catalog = "AWS",
                ResourceArn = "arn:aws:partnercentral::123456789012:catalog/AWS/ReportingData/Opportunity_V1/DataSubscription/ds-0123456789abcde"
            });

            Dictionary<string, string> tags = response.Tags;

            #endregion
        }

        public void PartnerCentralAnalyticsTagResource()
        {
            #region TagResource-1

            var client = new AmazonPartnerCentralAnalyticsClient();
            var response = client.TagResource(new TagResourceRequest
            {
                Catalog = "AWS",
                ResourceArn = "arn:aws:partnercentral::123456789012:catalog/AWS/ReportingData/Opportunity_V1/DataSubscription/ds-0123456789abcde",
                Tags = new Dictionary<string, string> {
                    { "environment", "production" },
                    { "team", "analytics" }
                }
            });


            #endregion
        }

        public void PartnerCentralAnalyticsUntagResource()
        {
            #region UntagResource-1

            var client = new AmazonPartnerCentralAnalyticsClient();
            var response = client.UntagResource(new UntagResourceRequest
            {
                Catalog = "AWS",
                ResourceArn = "arn:aws:partnercentral::123456789012:catalog/AWS/ReportingData/Opportunity_V1/DataSubscription/ds-0123456789abcde",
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
