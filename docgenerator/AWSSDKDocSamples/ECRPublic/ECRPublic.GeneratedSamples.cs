using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Amazon.ECRPublic;
using Amazon.ECRPublic.Model;

namespace AWSSDKDocSamples.Amazon.ECRPublic.Generated
{
    class ECRPublicSamples : ISample
    {
        public void ECRPublicAssociateRepositories()
        {
            #region AssociateRepositories-1

            var client = new AmazonECRPublicClient();
            var response = client.AssociateRepositories(new AssociateRepositoriesRequest
            {
                AssociatedRepositoryName = "my-free-repository",
                AssociatedRepositoryType = "FREE",
                RepositoryName = "my-premium-repository",
                RepositoryType = "PREMIUM"
            });

            string associatedRepositoryName = response.AssociatedRepositoryName;
            RepositoryType associatedRepositoryType = response.AssociatedRepositoryType;
            string registryId = response.RegistryId;
            string repositoryName = response.RepositoryName;
            RepositoryType repositoryType = response.RepositoryType;

            #endregion
        }

        public void ECRPublicCreatePremiumRepository()
        {
            #region CreatePremiumRepository-1

            var client = new AmazonECRPublicClient();
            var response = client.CreatePremiumRepository(new CreatePremiumRepositoryRequest
            {
                CatalogData = new RepositoryCatalogDataInput {
                    Architectures = new List<string> {
                        "x86-64",
                        "ARM 64"
                    },
                    Categories = new List<string> {
                        "BASE_IMAGES",
                        "SECURITY"
                    },
                    Description = "Hardened base image with premium support",
                    OperatingSystems = new List<string> {
                        "Linux"
                    }
                },
                MarketplaceProducts = new List<string> {
                    "prod-ad8EXAMPLE651"
                },
                RepositoryName = "my-premium-repository"
            });

            RepositoryCatalogData catalogData = response.CatalogData;
            PremiumRepository premiumRepository = response.PremiumRepository;

            #endregion
        }

        public void ECRPublicDeletePremiumRepository()
        {
            #region DeletePremiumRepository-1

            var client = new AmazonECRPublicClient();
            var response = client.DeletePremiumRepository(new DeletePremiumRepositoryRequest
            {
                RepositoryName = "my-premium-repository"
            });

            PremiumRepository premiumRepository = response.PremiumRepository;

            #endregion
        }

        public void ECRPublicDeletePremiumRepositoryPolicy()
        {
            #region DeletePremiumRepositoryPolicy-1

            var client = new AmazonECRPublicClient();
            var response = client.DeletePremiumRepositoryPolicy(new DeletePremiumRepositoryPolicyRequest
            {
                RepositoryName = "my-premium-repository"
            });

            string policyText = response.PolicyText;
            string registryId = response.RegistryId;
            string repositoryName = response.RepositoryName;

            #endregion
        }

        public void ECRPublicDescribeEntitledImages()
        {
            #region DescribeEntitledImages-1

            var client = new AmazonECRPublicClient();
            var response = client.DescribeEntitledImages(new DescribeEntitledImagesRequest
            {
                RegistryAlias = "example-alias",
                RepositoryName = "my-premium-repository"
            });

            List<EntitledImageDetail> imageDetails = response.ImageDetails;
            string registryAlias = response.RegistryAlias;
            string repositoryName = response.RepositoryName;

            #endregion
        }

        public void ECRPublicDescribeEntitledImageTags()
        {
            #region DescribeEntitledImageTags-1

            var client = new AmazonECRPublicClient();
            var response = client.DescribeEntitledImageTags(new DescribeEntitledImageTagsRequest
            {
                RegistryAlias = "example-alias",
                RepositoryName = "my-premium-repository"
            });

            List<EntitledImageTagDetail> imageTagDetails = response.ImageTagDetails;
            string registryAlias = response.RegistryAlias;
            string repositoryName = response.RepositoryName;

            #endregion
        }

        public void ECRPublicDescribeEntitledRepositories()
        {
            #region DescribeEntitledRepositories-1

            var client = new AmazonECRPublicClient();
            var response = client.DescribeEntitledRepositories(new DescribeEntitledRepositoriesRequest
            {
            });

            List<EntitledRepository> repositories = response.Repositories;

            #endregion
        }

        public void ECRPublicDescribeImageScanFindings()
        {
            #region DescribeImageScanFindings-1

            var client = new AmazonECRPublicClient();
            var response = client.DescribeImageScanFindings(new DescribeImageScanFindingsRequest
            {
                ImageId = new ImageIdentifier { ImageDigest = "sha256:f5c12bd3e4b8b1a2a3a5d5d0e6c4b3a2f1e0d9c8b7a6f5e4d3c2b1a0f9e8d7c6" },
                RepositoryName = "my-premium-repository",
                RepositoryType = "PREMIUM"
            });

            ImageIdentifier imageId = response.ImageId;
            ImageScanFindings imageScanFindings = response.ImageScanFindings;
            ImageScanStatus imageScanStatus = response.ImageScanStatus;
            string registryId = response.RegistryId;
            string repositoryName = response.RepositoryName;

            #endregion
        }

        public void ECRPublicDescribePremiumRepositories()
        {
            #region DescribePremiumRepositories-1

            var client = new AmazonECRPublicClient();
            var response = client.DescribePremiumRepositories(new DescribePremiumRepositoriesRequest
            {
            });

            List<PremiumRepository> repositories = response.Repositories;

            #endregion
        }

        public void ECRPublicDisassociateRepositories()
        {
            #region DisassociateRepositories-1

            var client = new AmazonECRPublicClient();
            var response = client.DisassociateRepositories(new DisassociateRepositoriesRequest
            {
                AssociatedRepositoryName = "my-free-repository",
                AssociatedRepositoryType = "FREE",
                RepositoryName = "my-premium-repository",
                RepositoryType = "PREMIUM"
            });

            string associatedRepositoryName = response.AssociatedRepositoryName;
            RepositoryType associatedRepositoryType = response.AssociatedRepositoryType;
            string registryId = response.RegistryId;
            string repositoryName = response.RepositoryName;
            RepositoryType repositoryType = response.RepositoryType;

            #endregion
        }

        public void ECRPublicGetDownloadUrlForPublisherReport()
        {
            #region GetDownloadUrlForPublisherReport-1

            var client = new AmazonECRPublicClient();
            var response = client.GetDownloadUrlForPublisherReport(new GetDownloadUrlForPublisherReportRequest
            {
                ReportId = "k3x9q0m2v7b1n8z4c6w5ta"
            });

            string downloadUrl = response.DownloadUrl;
            string reportId = response.ReportId;

            #endregion
        }

        public void ECRPublicGetPremiumRepositoryCatalogData()
        {
            #region GetPremiumRepositoryCatalogData-1

            var client = new AmazonECRPublicClient();
            var response = client.GetPremiumRepositoryCatalogData(new GetPremiumRepositoryCatalogDataRequest
            {
                RepositoryName = "my-premium-repository"
            });

            RepositoryCatalogData catalogData = response.CatalogData;
            string registryId = response.RegistryId;
            string repositoryName = response.RepositoryName;

            #endregion
        }

        public void ECRPublicGetPremiumRepositoryPolicy()
        {
            #region GetPremiumRepositoryPolicy-1

            var client = new AmazonECRPublicClient();
            var response = client.GetPremiumRepositoryPolicy(new GetPremiumRepositoryPolicyRequest
            {
                RepositoryName = "my-premium-repository"
            });

            string policyText = response.PolicyText;
            string registryId = response.RegistryId;
            string repositoryName = response.RepositoryName;

            #endregion
        }

        public void ECRPublicListPublisherReports()
        {
            #region ListPublisherReports-1

            var client = new AmazonECRPublicClient();
            var response = client.ListPublisherReports(new ListPublisherReportsRequest
            {
                Granularity = "MONTHLY",
                ReportType = "SUMMARY"
            });

            List<PublisherReport> reports = response.Reports;

            #endregion
        }

        public void ECRPublicPutPremiumRepositoryCatalogData()
        {
            #region PutPremiumRepositoryCatalogData-1

            var client = new AmazonECRPublicClient();
            var response = client.PutPremiumRepositoryCatalogData(new PutPremiumRepositoryCatalogDataRequest
            {
                CatalogData = new RepositoryCatalogDataInput {
                    Architectures = new List<string> {
                        "x86-64",
                        "ARM 64"
                    },
                    Categories = new List<string> {
                        "BASE_IMAGES",
                        "SECURITY"
                    },
                    Description = "Hardened base image with premium support",
                    OperatingSystems = new List<string> {
                        "Linux"
                    }
                },
                RepositoryName = "my-premium-repository"
            });

            RepositoryCatalogData catalogData = response.CatalogData;
            string registryId = response.RegistryId;
            string repositoryName = response.RepositoryName;

            #endregion
        }

        public void ECRPublicPutPremiumRepositoryProducts()
        {
            #region PutPremiumRepositoryProducts-1

            var client = new AmazonECRPublicClient();
            var response = client.PutPremiumRepositoryProducts(new PutPremiumRepositoryProductsRequest
            {
                MarketplaceProducts = new List<string> {
                    "prod-ad8EXAMPLE651",
                    "prod-9f2EXAMPLE108"
                },
                RepositoryName = "my-premium-repository"
            });

            List<string> marketplaceProducts = response.MarketplaceProducts;
            string registryId = response.RegistryId;
            string repositoryName = response.RepositoryName;

            #endregion
        }

        public void ECRPublicSetImageStatus()
        {
            #region SetImageStatus-1

            var client = new AmazonECRPublicClient();
            var response = client.SetImageStatus(new SetImageStatusRequest
            {
                DeprecationPeriodDays = 90,
                ImageId = new ImageIdentifier { ImageDigest = "sha256:f5c12bd3e4b8b1a2a3a5d5d0e6c4b3a2f1e0d9c8b7a6f5e4d3c2b1a0f9e8d7c6" },
                RepositoryName = "my-premium-repository",
                RepositoryType = "PREMIUM",
                Status = "DEPRECATED"
            });

            ImageIdentifier imageId = response.ImageId;
            string repositoryName = response.RepositoryName;
            RepositoryType repositoryType = response.RepositoryType;
            DateTime? scheduledDeletionAt = response.ScheduledDeletionAt;
            ImageStatus status = response.Status;

            #endregion
        }

        public void ECRPublicSetPremiumRepositoryPolicy()
        {
            #region SetPremiumRepositoryPolicy-1

            var client = new AmazonECRPublicClient();
            var response = client.SetPremiumRepositoryPolicy(new SetPremiumRepositoryPolicyRequest
            {
                PolicyText = "{\"Version\":\"2012-10-17\",\"Statement\":[{\"Sid\":\"AllowDescribe\",\"Effect\":\"Allow\",\"Principal\":{\"AWS\":\"arn:aws:iam::123456789012:role/ExampleRole\"},\"Action\":[\"ecr-public:DescribePremiumRepositories\"]}]}",
                RepositoryName = "my-premium-repository"
            });

            string policyText = response.PolicyText;
            string registryId = response.RegistryId;
            string repositoryName = response.RepositoryName;

            #endregion
        }

        public void ECRPublicSetRepositoryState()
        {
            #region SetRepositoryState-1

            var client = new AmazonECRPublicClient();
            var response = client.SetRepositoryState(new SetRepositoryStateRequest
            {
                RepositoryName = "my-premium-repository",
                RepositoryType = "PREMIUM",
                State = "AVAILABLE"
            });

            string registryId = response.RegistryId;
            string repositoryName = response.RepositoryName;
            RepositoryType repositoryType = response.RepositoryType;
            RepositoryState state = response.State;

            #endregion
        }

        #region ISample Members
        public virtual void Run()
        {
        }
        #endregion
    }
}
