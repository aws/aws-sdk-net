using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Amazon.CloudFront;
using Amazon.CloudFront.Model;

namespace AWSSDKDocSamples.Amazon.CloudFront.Generated
{
    class CloudFrontSamples : ISample
    {
        public void CloudFrontCreateDistribution()
        {
            #region CreateDistribution-1

            var client = new AmazonCloudFrontClient();
            var response = client.CreateDistribution(new CreateDistributionRequest
            {
                DistributionConfig = new DistributionConfig {
                    CacheTagConfig = new CacheTagConfig { HeaderName = "x-amz-meta-cache-tag" },
                    CallerReference = "my-distribution-2025",
                    Comment = "Distribution with tag invalidation enabled",
                    DefaultCacheBehavior = new DefaultCacheBehavior {
                        CachePolicyId = "658327ea-f89d-4fab-a63d-7e88639e58f6",
                        TargetOriginId = "myOrigin",
                        ViewerProtocolPolicy = "redirect-to-https"
                    },
                    Enabled = true,
                    Origins = new Origins {
                        Items = new List<Origin> {
                            new Origin {
                                CustomOriginConfig = new CustomOriginConfig {
                                    HTTPPort = 80,
                                    HTTPSPort = 443,
                                    OriginProtocolPolicy = "https-only",
                                    OriginSslProtocols = new OriginSslProtocols {
                                        Items = new List<string> {
                                            "TLSv1.2"
                                        },
                                        Quantity = 1
                                    }
                                },
                                DomainName = "example.com",
                                Id = "myOrigin"
                            }
                        },
                        Quantity = 1
                    }
                }
            });

            Distribution distribution = response.Distribution;
            string eTag = response.ETag;
            string location = response.Location;

            #endregion
        }

        public void CloudFrontCreateFunction()
        {
            #region CreateFunction-1

            var client = new AmazonCloudFrontClient();
            var response = client.CreateFunction(new CreateFunctionRequest
            {
                FunctionCode = new MemoryStream(function-code.js),
                FunctionConfig = new FunctionConfig {
                    Comment = "my-function-comment",
                    KeyValueStoreAssociations = new KeyValueStoreAssociations {
                        Items = new List<KeyValueStoreAssociation> {
                            new KeyValueStoreAssociation { KeyValueStoreARN = "arn:aws:cloudfront::123456789012:key-value-store/54947df8-0e9e-4471-a2f9-9af509fb5889" }
                        },
                        Quantity = 1
                    },
                    Runtime = "cloudfront-js-2.0"
                },
                Name = "my-function-name"
            });

            string eTag = response.ETag;
            FunctionSummary functionSummary = response.FunctionSummary;
            string location = response.Location;

            #endregion
        }

        public void CloudFrontCreateInvalidation()
        {
            #region CreateInvalidation-1

            var client = new AmazonCloudFrontClient();
            var response = client.CreateInvalidation(new CreateInvalidationRequest
            {
                DistributionId = "E1A2SI6ABUP8J5",
                InvalidationBatch = new InvalidationBatch {
                    CallerReference = "my-mixed-invalidation-2025",
                    Paths = new Paths {
                        Items = new List<string> {
                            "/index.html",
                            "#user1",
                            "/images/*",
                            "#product-category:electronics"
                        },
                        Quantity = 4
                    }
                }
            });

            Invalidation invalidation = response.Invalidation;
            string location = response.Location;

            #endregion
        }

        public void CloudFrontCreateInvalidation()
        {
            #region CreateInvalidation-2

            var client = new AmazonCloudFrontClient();
            var response = client.CreateInvalidation(new CreateInvalidationRequest
            {
                DistributionId = "E1A2SI6ABUP8J5",
                InvalidationBatch = new InvalidationBatch {
                    CallerReference = "my-tag-invalidation-2025",
                    Paths = new Paths {
                        Items = new List<string> {
                            "#user1",
                            "#product-category:electronics",
                            "#image-version:v2"
                        },
                        Quantity = 3
                    }
                }
            });

            Invalidation invalidation = response.Invalidation;
            string location = response.Location;

            #endregion
        }

        public void CloudFrontCreateKeyValueStore()
        {
            #region CreateKeyValueStore-1

            var client = new AmazonCloudFrontClient();
            var response = client.CreateKeyValueStore(new CreateKeyValueStoreRequest
            {
                Comment = "my-key-valuestore-comment",
                ImportSource = new ImportSource {
                    SourceARN = "arn:aws:s3:::amzn-s3-demo-bucket/validJSON.json",
                    SourceType = "S3"
                },
                Name = "my-keyvaluestore-name"
            });

            string eTag = response.ETag;
            KeyValueStore keyValueStore = response.KeyValueStore;
            string location = response.Location;

            #endregion
        }

        public void CloudFrontCreateVpcOrigin()
        {
            #region CreateVpcOrigin-1

            var client = new AmazonCloudFrontClient();
            var response = client.CreateVpcOrigin(new CreateVpcOriginRequest
            {
                VpcOriginEndpointConfig = new VpcOriginEndpointConfig {
                    Arn = "arn:aws:elasticloadbalancing:us-west-2:123456789012:loadbalancer/app/my-alb-us-west-2/e6aa5c7d26415c6d",
                    HTTPPort = 80,
                    HTTPSPort = 443,
                    Name = "my-vpcorigin-name",
                    OriginProtocolPolicy = "match-viewer",
                    OriginSslProtocols = new OriginSslProtocols {
                        Items = new List<string> {
                            "TLSv1.1",
                            "TLSv1.2"
                        },
                        Quantity = 2
                    }
                }
            });

            string eTag = response.ETag;
            string location = response.Location;
            VpcOrigin vpcOrigin = response.VpcOrigin;

            #endregion
        }

        public void CloudFrontDeleteKeyValueStore()
        {
            #region DeleteKeyValueStore-1

            var client = new AmazonCloudFrontClient();
            var response = client.DeleteKeyValueStore(new DeleteKeyValueStoreRequest
            {
                IfMatch = "ETVPDKIKX0DER",
                Name = "my-keyvaluestore-name"
            });


            #endregion
        }

        public void CloudFrontDeleteVpcOrigin()
        {
            #region DeleteVpcOrigin-1

            var client = new AmazonCloudFrontClient();
            var response = client.DeleteVpcOrigin(new DeleteVpcOriginRequest
            {
                Id = "vo_BQwjxxQxjCaBcQLzJUFkDM",
                IfMatch = "E1F83G8C2ARO7P"
            });

            string eTag = response.ETag;
            VpcOrigin vpcOrigin = response.VpcOrigin;

            #endregion
        }

        public void CloudFrontDescribeKeyValueStore()
        {
            #region DescribeKeyValueStore-1

            var client = new AmazonCloudFrontClient();
            var response = client.DescribeKeyValueStore(new DescribeKeyValueStoreRequest
            {
                Name = "my-keyvaluestore-name"
            });

            string eTag = response.ETag;
            KeyValueStore keyValueStore = response.KeyValueStore;

            #endregion
        }

        public void CloudFrontGetVpcOrigin()
        {
            #region GetVpcOrigin-1

            var client = new AmazonCloudFrontClient();
            var response = client.GetVpcOrigin(new GetVpcOriginRequest
            {
                Id = "vo_BQwjxxQxjCaBcQLzJUFkDM"
            });

            string eTag = response.ETag;
            VpcOrigin vpcOrigin = response.VpcOrigin;

            #endregion
        }

        public void CloudFrontListDistributionsByVpcOriginId()
        {
            #region ListDistributionsByVpcOriginId-1

            var client = new AmazonCloudFrontClient();
            var response = client.ListDistributionsByVpcOriginId(new ListDistributionsByVpcOriginIdRequest
            {
                VpcOriginId = "vo_BQwjxxQxjCaBcQLzJUFkDM"
            });

            DistributionIdList distributionIdList = response.DistributionIdList;

            #endregion
        }

        public void CloudFrontListKeyValueStores()
        {
            #region ListKeyValueStores-1

            var client = new AmazonCloudFrontClient();
            var response = client.ListKeyValueStores(new ListKeyValueStoresRequest
            {
                Status = "READY"
            });

            KeyValueStoreList keyValueStoreList = response.KeyValueStoreList;

            #endregion
        }

        public void CloudFrontListVpcOrigins()
        {
            #region ListVpcOrigins-1

            var client = new AmazonCloudFrontClient();
            var response = client.ListVpcOrigins(new ListVpcOriginsRequest
            {
            });

            VpcOriginList vpcOriginList = response.VpcOriginList;

            #endregion
        }

        public void CloudFrontUpdateFunction()
        {
            #region UpdateFunction-1

            var client = new AmazonCloudFrontClient();
            var response = client.UpdateFunction(new UpdateFunctionRequest
            {
                FunctionCode = new MemoryStream(function-code-changed.js),
                FunctionConfig = new FunctionConfig {
                    Comment = "my-changed-comment",
                    KeyValueStoreAssociations = new KeyValueStoreAssociations {
                        Items = new List<KeyValueStoreAssociation> {
                            new KeyValueStoreAssociation { KeyValueStoreARN = "arn:aws:cloudfront::123456789012:key-value-store/54947df8-0e9e-4471-a2f9-9af509fb5889" }
                        },
                        Quantity = 1
                    },
                    Runtime = "cloudfront-js-2.0"
                },
                IfMatch = "ETVPDKIKX0DER",
                Name = "my-function-name"
            });

            string eTag = response.ETag;
            FunctionSummary functionSummary = response.FunctionSummary;

            #endregion
        }

        public void CloudFrontUpdateKeyValueStore()
        {
            #region UpdateKeyValueStore-1

            var client = new AmazonCloudFrontClient();
            var response = client.UpdateKeyValueStore(new UpdateKeyValueStoreRequest
            {
                Comment = "my-changed-comment",
                IfMatch = "ETVPDKIKX0DER",
                Name = "my-keyvaluestore-name"
            });

            string eTag = response.ETag;
            KeyValueStore keyValueStore = response.KeyValueStore;

            #endregion
        }

        public void CloudFrontUpdateVpcOrigin()
        {
            #region UpdateVpcOrigin-1

            var client = new AmazonCloudFrontClient();
            var response = client.UpdateVpcOrigin(new UpdateVpcOriginRequest
            {
                Id = "vo_BQwjxxQxjCaBcQLzJUFkDM",
                IfMatch = "ETVPDKIKX0DER",
                VpcOriginEndpointConfig = new VpcOriginEndpointConfig {
                    Arn = "arn:aws:elasticloadbalancing:us-west-2:123456789012:loadbalancer/app/my-alb-us-west-2/e6aa5c7d26415c6d",
                    HTTPPort = 80,
                    HTTPSPort = 443,
                    Name = "my-vpcorigin-name",
                    OriginProtocolPolicy = "match-viewer",
                    OriginSslProtocols = new OriginSslProtocols {
                        Items = new List<string> {
                            "TLSv1.1",
                            "TLSv1.2"
                        },
                        Quantity = 2
                    }
                }
            });

            string eTag = response.ETag;
            VpcOrigin vpcOrigin = response.VpcOrigin;

            #endregion
        }

        #region ISample Members
        public virtual void Run()
        {
        }
        #endregion
    }
}
