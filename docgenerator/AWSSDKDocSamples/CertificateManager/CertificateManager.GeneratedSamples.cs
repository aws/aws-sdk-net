using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Amazon.CertificateManager;
using Amazon.CertificateManager.Model;

namespace AWSSDKDocSamples.Amazon.CertificateManager.Generated
{
    class CertificateManagerSamples : ISample
    {
        public void CertificateManagerDeleteMemberCertificate()
        {
            #region DeleteMemberCertificate-1

            var client = new AmazonCertificateManagerClient();
            var response = client.DeleteMemberCertificate(new DeleteMemberCertificateRequest
            {
                CertificateArn = "arn:aws:acm:us-west-2:444455556666:certificate/1a2b3c4d-5678-90ab-cdef-EXAMPLE22222"
            });


            #endregion
        }

        public void CertificateManagerDeleteMemberCertificate()
        {
            #region DeleteMemberCertificate-2

            var client = new AmazonCertificateManagerClient();
            var response = client.DeleteMemberCertificate(new DeleteMemberCertificateRequest
            {
                CertificateArn = "arn:aws:acm:us-west-2:444455556666:certificate/1a2b3c4d-5678-90ab-cdef-EXAMPLE22222"
            });


            #endregion
        }

        public void CertificateManagerDeleteMemberCertificateAuthority()
        {
            #region DeleteMemberCertificateAuthority-1

            var client = new AmazonCertificateManagerClient();
            var response = client.DeleteMemberCertificateAuthority(new DeleteMemberCertificateAuthorityRequest
            {
                CertificateAuthorityArn = "arn:aws:acm-pca:us-west-2:444455556666:certificate-authority/12345678-1234-1234-1234-123456789012",
                PermanentDeletionTimeInDays = 7
            });


            #endregion
        }

        public void CertificateManagerDeleteMemberCertificateAuthority()
        {
            #region DeleteMemberCertificateAuthority-2

            var client = new AmazonCertificateManagerClient();
            var response = client.DeleteMemberCertificateAuthority(new DeleteMemberCertificateAuthorityRequest
            {
                CertificateAuthorityArn = "arn:aws:acm-pca:us-west-2:444455556666:certificate-authority/12345678-1234-1234-1234-123456789012"
            });


            #endregion
        }

        public void CertificateManagerGetInventoryConfiguration()
        {
            #region GetInventoryConfiguration-1

            var client = new AmazonCertificateManagerClient();
            var response = client.GetInventoryConfiguration(new GetInventoryConfigurationRequest
            {
            });

            InventoryConfiguration configuration = response.Configuration;

            #endregion
        }

        public void CertificateManagerGetInventoryConfiguration()
        {
            #region GetInventoryConfiguration-2

            var client = new AmazonCertificateManagerClient();
            var response = client.GetInventoryConfiguration(new GetInventoryConfigurationRequest
            {
            });

            InventoryConfiguration configuration = response.Configuration;

            #endregion
        }

        public void CertificateManagerGetInventoryConfiguration()
        {
            #region GetInventoryConfiguration-3

            var client = new AmazonCertificateManagerClient();
            var response = client.GetInventoryConfiguration(new GetInventoryConfigurationRequest
            {
            });

            InventoryConfiguration configuration = response.Configuration;

            #endregion
        }

        public void CertificateManagerGetInventoryConfiguration()
        {
            #region GetInventoryConfiguration-4

            var client = new AmazonCertificateManagerClient();
            var response = client.GetInventoryConfiguration(new GetInventoryConfigurationRequest
            {
            });


            #endregion
        }

        public void CertificateManagerGetInventoryInsights()
        {
            #region GetInventoryInsights-1

            var client = new AmazonCertificateManagerClient();
            var response = client.GetInventoryInsights(new GetInventoryInsightsRequest
            {
                RequestedAggregates = new List<InventoryAggregateRequest> {
                    new InventoryAggregateRequest { ExpiryWindow = new InventoryExpiryWindowOptions {  } },
                    new InventoryAggregateRequest { IssuanceType = new InventoryIssuanceTypeOptions {  } },
                    new InventoryAggregateRequest { InUse = new InventoryInUseOptions {  } }
                }
            });

            List<InventoryAggregateResult> aggregates = response.Aggregates;
            long? certificateCount = response.CertificateCount;
            DateTime? updatedAt = response.UpdatedAt;

            #endregion
        }

        public void CertificateManagerGetInventoryInsights()
        {
            #region GetInventoryInsights-2

            var client = new AmazonCertificateManagerClient();
            var response = client.GetInventoryInsights(new GetInventoryInsightsRequest
            {
                RequestedAggregates = new List<InventoryAggregateRequest> {
                    new InventoryAggregateRequest { HighestFindingSeverity = new InventoryHighestFindingSeverityOptions {  } }
                }
            });

            List<InventoryAggregateResult> aggregates = response.Aggregates;
            long? certificateCount = response.CertificateCount;
            DateTime? updatedAt = response.UpdatedAt;

            #endregion
        }

        public void CertificateManagerGetInventoryInsights()
        {
            #region GetInventoryInsights-3

            var client = new AmazonCertificateManagerClient();
            var response = client.GetInventoryInsights(new GetInventoryInsightsRequest
            {
                RequestedAggregates = new List<InventoryAggregateRequest> {
                    new InventoryAggregateRequest { HighestFindingSeverity = new InventoryHighestFindingSeverityOptions { GroupBy = "CERTIFICATE_TYPE" } }
                }
            });

            List<InventoryAggregateResult> aggregates = response.Aggregates;
            long? certificateCount = response.CertificateCount;
            DateTime? updatedAt = response.UpdatedAt;

            #endregion
        }

        public void CertificateManagerGetInventoryInsights()
        {
            #region GetInventoryInsights-4

            var client = new AmazonCertificateManagerClient();
            var response = client.GetInventoryInsights(new GetInventoryInsightsRequest
            {
                RequestedAggregates = new List<InventoryAggregateRequest> {
                    new InventoryAggregateRequest { ExpiryWindow = new InventoryExpiryWindowOptions {  } },
                    new InventoryAggregateRequest { Region = new InventoryRegionOptions {  } }
                }
            });

            List<InventoryAggregateResult> aggregates = response.Aggregates;
            long? certificateCount = response.CertificateCount;

            #endregion
        }

        public void CertificateManagerGetInventoryInsights()
        {
            #region GetInventoryInsights-5

            var client = new AmazonCertificateManagerClient();
            var response = client.GetInventoryInsights(new GetInventoryInsightsRequest
            {
                RequestedAggregates = new List<InventoryAggregateRequest> {
                    new InventoryAggregateRequest { IssuanceType = new InventoryIssuanceTypeOptions {  } },
                    new InventoryAggregateRequest { IssuanceType = new InventoryIssuanceTypeOptions {  } }
                }
            });


            #endregion
        }

        public void CertificateManagerListInventoryFindings()
        {
            #region ListInventoryFindings-1

            var client = new AmazonCertificateManagerClient();
            var response = client.ListInventoryFindings(new ListInventoryFindingsRequest
            {
                CertificateIdentifier = "38fdac0e1a578bcf38ca654a0d2722da2dfe9bc6b77d803ee20218f9025d0883"
            });

            List<InventoryFinding> findings = response.Findings;
            CertificateHealthSeverity highestFindingSeverity = response.HighestFindingSeverity;
            long? totalCount = response.TotalCount;
            TotalCountRelation totalCountRelation = response.TotalCountRelation;

            #endregion
        }

        public void CertificateManagerListInventoryFindings()
        {
            #region ListInventoryFindings-2

            var client = new AmazonCertificateManagerClient();
            var response = client.ListInventoryFindings(new ListInventoryFindingsRequest
            {
                CertificateIdentifier = "5b2d8e1f4a7c0936d2e5f8b1a4c7d0e3f6a9b2c5d8e1f4a7b0c3d6e9f2a5b8c1"
            });

            List<InventoryFinding> findings = response.Findings;
            CertificateHealthSeverity highestFindingSeverity = response.HighestFindingSeverity;
            long? totalCount = response.TotalCount;
            TotalCountRelation totalCountRelation = response.TotalCountRelation;

            #endregion
        }

        public void CertificateManagerListInventoryFindings()
        {
            #region ListInventoryFindings-3

            var client = new AmazonCertificateManagerClient();
            var response = client.ListInventoryFindings(new ListInventoryFindingsRequest
            {
                CertificateIdentifier = "9c1e4b7a2d5f8036e9b2c5f8a1d4e7b0c3f6a9d2e5b8c1f4a7d0e3b6c9f2a5d8"
            });


            #endregion
        }

        public void CertificateManagerListInventoryFindings()
        {
            #region ListInventoryFindings-4

            var client = new AmazonCertificateManagerClient();
            var response = client.ListInventoryFindings(new ListInventoryFindingsRequest
            {
                CertificateIdentifier = "38fdac0e1a578bcf38ca654a0d2722da2dfe9bc6b77d803ee20218f9025d0883",
                NextToken = "AAEXAMPLENextTokenFindings1111",
                Severity = "CRITICAL"
            });


            #endregion
        }

        public void CertificateManagerListInventoryRelatedResources()
        {
            #region ListInventoryRelatedResources-1

            var client = new AmazonCertificateManagerClient();
            var response = client.ListInventoryRelatedResources(new ListInventoryRelatedResourcesRequest
            {
                CertificateIdentifier = "3f8a2c1d9b7e6f504a3c2b1d0e9f8a7b6c5d4e3f2a1b0c9d8e7f6a5b4c3d2e91"
            });

            List<InventoryRelatedResource> relatedResources = response.RelatedResources;
            long? totalCount = response.TotalCount;
            TotalCountRelation totalCountRelation = response.TotalCountRelation;

            #endregion
        }

        public void CertificateManagerListInventoryRelatedResources()
        {
            #region ListInventoryRelatedResources-2

            var client = new AmazonCertificateManagerClient();
            var response = client.ListInventoryRelatedResources(new ListInventoryRelatedResourcesRequest
            {
                CertificateIdentifier = "3f8a2c1d9b7e6f504a3c2b1d0e9f8a7b6c5d4e3f2a1b0c9d8e7f6a5b4c3d2e91",
                NextToken = "AAEXAMPLENextTokenRelated11111"
            });


            #endregion
        }

        public void CertificateManagerListInventoryUsages()
        {
            #region ListInventoryUsages-1

            var client = new AmazonCertificateManagerClient();
            var response = client.ListInventoryUsages(new ListInventoryUsagesRequest
            {
                CertificateIdentifier = "3f8a2c1d9b7e6f504a3c2b1d0e9f8a7b6c5d4e3f2a1b0c9d8e7f6a5b4c3d2e91",
                MaxResults = 25
            });

            long? totalCount = response.TotalCount;
            TotalCountRelation totalCountRelation = response.TotalCountRelation;
            List<InventoryUsage> usages = response.Usages;

            #endregion
        }

        public void CertificateManagerListInventoryUsages()
        {
            #region ListInventoryUsages-2

            var client = new AmazonCertificateManagerClient();
            var response = client.ListInventoryUsages(new ListInventoryUsagesRequest
            {
                CertificateIdentifier = "9c1e4b7a2d5f8036e9b2c5f8a1d4e7b0c3f6a9d2e5b8c1f4a7d0e3b6c9f2a5d8"
            });


            #endregion
        }

        public void CertificateManagerPutInventoryConfiguration()
        {
            #region PutInventoryConfiguration-1

            var client = new AmazonCertificateManagerClient();
            var response = client.PutInventoryConfiguration(new PutInventoryConfigurationRequest
            {
                AccountScope = new AccountScope { Mode = "ALL_ACCOUNTS" },
                InventoryTier = "ESSENTIALS",
                RegionalScope = new RegionalScope {
                    Mode = "INCLUDE",
                    Regions = new List<string> {
                        "us-east-1",
                        "eu-west-1"
                    }
                },
                Status = "ENABLED"
            });

            InventoryConfiguration configuration = response.Configuration;

            #endregion
        }

        public void CertificateManagerPutInventoryConfiguration()
        {
            #region PutInventoryConfiguration-2

            var client = new AmazonCertificateManagerClient();
            var response = client.PutInventoryConfiguration(new PutInventoryConfigurationRequest
            {
                AccountScope = new AccountScope { Mode = "ALL_ACCOUNTS" },
                InventoryTier = "PRO",
                LifecycleManagement = new LifecycleManagement { Status = "ENABLED" },
                RegionalScope = new RegionalScope { Mode = "ALL_REGIONS" },
                Status = "ENABLED"
            });

            InventoryConfiguration configuration = response.Configuration;

            #endregion
        }

        public void CertificateManagerPutInventoryConfiguration()
        {
            #region PutInventoryConfiguration-3

            var client = new AmazonCertificateManagerClient();
            var response = client.PutInventoryConfiguration(new PutInventoryConfigurationRequest
            {
                AccountScope = new AccountScope { Mode = "ALL_ACCOUNTS" },
                ExpiryNotification = new InventoryExpiryNotification {
                    Channel = "SNS",
                    Enabled = true,
                    Frequency = "DAILY",
                    LeadTimeDays = 30,
                    TopicArn = "arn:aws:sns:us-east-1:111122223333:cert-expiry"
                },
                InventoryTier = "ESSENTIALS",
                RegionalScope = new RegionalScope { Mode = "ALL_REGIONS" },
                Status = "ENABLED"
            });

            InventoryConfiguration configuration = response.Configuration;

            #endregion
        }

        public void CertificateManagerPutInventoryConfiguration()
        {
            #region PutInventoryConfiguration-4

            var client = new AmazonCertificateManagerClient();
            var response = client.PutInventoryConfiguration(new PutInventoryConfigurationRequest
            {
                AccountScope = new AccountScope { Mode = "ALL_ACCOUNTS" },
                RegionalScope = new RegionalScope { Mode = "ALL_REGIONS" },
                Status = "ENABLED"
            });


            #endregion
        }

        public void CertificateManagerPutInventoryConfiguration()
        {
            #region PutInventoryConfiguration-5

            var client = new AmazonCertificateManagerClient();
            var response = client.PutInventoryConfiguration(new PutInventoryConfigurationRequest
            {
                AccountScope = new AccountScope { Mode = "ALL_ACCOUNTS" },
                RegionalScope = new RegionalScope { Mode = "ALL_REGIONS" },
                Status = "DISABLED"
            });

            InventoryConfiguration configuration = response.Configuration;

            #endregion
        }

        public void CertificateManagerPutInventoryConfiguration()
        {
            #region PutInventoryConfiguration-6

            var client = new AmazonCertificateManagerClient();
            var response = client.PutInventoryConfiguration(new PutInventoryConfigurationRequest
            {
                AccountScope = new AccountScope { Mode = "ALL_ACCOUNTS" },
                RegionalScope = new RegionalScope {
                    Mode = "INCLUDE",
                    Regions = new List<string> {
                        "us-east-1",
                        "eu-west-1"
                    }
                },
                Status = "ENABLED"
            });

            InventoryConfiguration configuration = response.Configuration;

            #endregion
        }

        public void CertificateManagerPutInventoryConfiguration()
        {
            #region PutInventoryConfiguration-7

            var client = new AmazonCertificateManagerClient();
            var response = client.PutInventoryConfiguration(new PutInventoryConfigurationRequest
            {
                AccountScope = new AccountScope { Mode = "ALL_ACCOUNTS" },
                RegionalScope = new RegionalScope { Mode = "ALL_REGIONS" },
                Status = "ENABLED"
            });


            #endregion
        }

        public void CertificateManagerPutInventoryConfiguration()
        {
            #region PutInventoryConfiguration-8

            var client = new AmazonCertificateManagerClient();
            var response = client.PutInventoryConfiguration(new PutInventoryConfigurationRequest
            {
                AccountScope = new AccountScope { Mode = "ALL_ACCOUNTS" },
                InventoryTier = "PRO",
                RegionalScope = new RegionalScope { Mode = "ALL_REGIONS" },
                Status = "ENABLED"
            });


            #endregion
        }

        public void CertificateManagerPutInventoryConfiguration()
        {
            #region PutInventoryConfiguration-9

            var client = new AmazonCertificateManagerClient();
            var response = client.PutInventoryConfiguration(new PutInventoryConfigurationRequest
            {
                AccountScope = new AccountScope { Mode = "ALL_ACCOUNTS" },
                InventoryTier = "PRO",
                RegionalScope = new RegionalScope { Mode = "ALL_REGIONS" },
                Status = "ENABLED"
            });


            #endregion
        }

        public void CertificateManagerRenewMemberCertificate()
        {
            #region RenewMemberCertificate-1

            var client = new AmazonCertificateManagerClient();
            var response = client.RenewMemberCertificate(new RenewMemberCertificateRequest
            {
                CertificateArn = "arn:aws:acm:us-west-2:444455556666:certificate/1a2b3c4d-5678-90ab-cdef-EXAMPLE22222"
            });


            #endregion
        }

        public void CertificateManagerRenewMemberCertificate()
        {
            #region RenewMemberCertificate-2

            var client = new AmazonCertificateManagerClient();
            var response = client.RenewMemberCertificate(new RenewMemberCertificateRequest
            {
                CertificateArn = "arn:aws:acm:us-west-2:444455556666:certificate/1a2b3c4d-5678-90ab-cdef-EXAMPLE22222"
            });


            #endregion
        }

        public void CertificateManagerRestoreMemberCertificateAuthority()
        {
            #region RestoreMemberCertificateAuthority-1

            var client = new AmazonCertificateManagerClient();
            var response = client.RestoreMemberCertificateAuthority(new RestoreMemberCertificateAuthorityRequest
            {
                CertificateAuthorityArn = "arn:aws:acm-pca:us-west-2:444455556666:certificate-authority/12345678-1234-1234-1234-123456789012"
            });


            #endregion
        }

        public void CertificateManagerRestoreMemberCertificateAuthority()
        {
            #region RestoreMemberCertificateAuthority-2

            var client = new AmazonCertificateManagerClient();
            var response = client.RestoreMemberCertificateAuthority(new RestoreMemberCertificateAuthorityRequest
            {
                CertificateAuthorityArn = "arn:aws:acm-pca:us-west-2:444455556666:certificate-authority/12345678-1234-1234-1234-123456789012"
            });


            #endregion
        }

        public void CertificateManagerRevokeMemberCertificate()
        {
            #region RevokeMemberCertificate-1

            var client = new AmazonCertificateManagerClient();
            var response = client.RevokeMemberCertificate(new RevokeMemberCertificateRequest
            {
                CertificateArn = "arn:aws:acm:us-west-2:444455556666:certificate/1a2b3c4d-5678-90ab-cdef-EXAMPLE22222",
                RevocationReason = "KEY_COMPROMISE"
            });

            string certificateArn = response.CertificateArn;

            #endregion
        }

        public void CertificateManagerRevokeMemberCertificate()
        {
            #region RevokeMemberCertificate-2

            var client = new AmazonCertificateManagerClient();
            var response = client.RevokeMemberCertificate(new RevokeMemberCertificateRequest
            {
                CertificateArn = "arn:aws:acm:us-west-2:444455556666:certificate/1a2b3c4d-5678-90ab-cdef-EXAMPLE22222",
                RevocationReason = "SUPERSEDED"
            });


            #endregion
        }

        public void CertificateManagerRevokeMemberIssuedCertificate()
        {
            #region RevokeMemberIssuedCertificate-1

            var client = new AmazonCertificateManagerClient();
            var response = client.RevokeMemberIssuedCertificate(new RevokeMemberIssuedCertificateRequest
            {
                CertificateAuthorityArn = "arn:aws:acm-pca:us-west-2:444455556666:certificate-authority/12345678-1234-1234-1234-123456789012",
                CertificateSerial = "79:3f:0d:5b:6a:04:12:5e:2c:9c:fb:52:37:35:98:fe",
                RevocationReason = "KEY_COMPROMISE"
            });


            #endregion
        }

        public void CertificateManagerRevokeMemberIssuedCertificate()
        {
            #region RevokeMemberIssuedCertificate-2

            var client = new AmazonCertificateManagerClient();
            var response = client.RevokeMemberIssuedCertificate(new RevokeMemberIssuedCertificateRequest
            {
                CertificateAuthorityArn = "arn:aws:acm-pca:us-west-2:444455556666:certificate-authority/12345678-1234-1234-1234-123456789012",
                CertificateSerial = "79:3f:0d:5b:6a:04:12:5e:2c:9c:fb:52:37:35:98:fe",
                RevocationReason = "SUPERSEDED"
            });


            #endregion
        }

        public void CertificateManagerSearchInventory()
        {
            #region SearchInventory-1

            var client = new AmazonCertificateManagerClient();
            var response = client.SearchInventory(new SearchInventoryRequest
            {
                Filter = new InventoryFilterStatement { And = new List<InventoryFilterStatement> {
                    new InventoryFilterStatement { Filter = new InventoryFilterPredicate { Domain = new DomainPredicate {
                        Match = "IN_DOMAIN",
                        Value = "example.com"
                    } } },
                    new InventoryFilterStatement { Filter = new InventoryFilterPredicate { NotAfter = new InventoryTimeRange { Before = new DateTime(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc) } } }
                } },
                MaxResults = 1,
                SortBy = "NOT_AFTER",
                SortOrder = "ASCENDING"
            });

            List<InventoryCertificate> certificates = response.Certificates;
            string nextToken = response.NextToken;
            long? totalCount = response.TotalCount;
            TotalCountRelation totalCountRelation = response.TotalCountRelation;

            #endregion
        }

        public void CertificateManagerSearchInventory()
        {
            #region SearchInventory-2

            var client = new AmazonCertificateManagerClient();
            var response = client.SearchInventory(new SearchInventoryRequest
            {
            });


            #endregion
        }

        public void CertificateManagerUpdateMemberCertificateAuthority()
        {
            #region UpdateMemberCertificateAuthority-1

            var client = new AmazonCertificateManagerClient();
            var response = client.UpdateMemberCertificateAuthority(new UpdateMemberCertificateAuthorityRequest
            {
                CertificateAuthorityArn = "arn:aws:acm-pca:us-west-2:444455556666:certificate-authority/12345678-1234-1234-1234-123456789012",
                Status = "DISABLED"
            });


            #endregion
        }

        public void CertificateManagerUpdateMemberCertificateAuthority()
        {
            #region UpdateMemberCertificateAuthority-2

            var client = new AmazonCertificateManagerClient();
            var response = client.UpdateMemberCertificateAuthority(new UpdateMemberCertificateAuthorityRequest
            {
                CertificateAuthorityArn = "arn:aws:acm-pca:us-west-2:444455556666:certificate-authority/12345678-1234-1234-1234-123456789012",
                RevocationConfiguration = new PrivateCaRevocationConfiguration { OcspConfiguration = new PrivateCaOcspConfiguration { Enabled = true } }
            });


            #endregion
        }

        public void CertificateManagerUpdateMemberCertificateOptions()
        {
            #region UpdateMemberCertificateOptions-1

            var client = new AmazonCertificateManagerClient();
            var response = client.UpdateMemberCertificateOptions(new UpdateMemberCertificateOptionsRequest
            {
                CertificateArn = "arn:aws:acm:us-west-2:444455556666:certificate/1a2b3c4d-5678-90ab-cdef-EXAMPLE22222",
                Options = new AcmCertificateOptions { ValidationMethod = "DNS" }
            });


            #endregion
        }

        public void CertificateManagerUpdateMemberCertificateOptions()
        {
            #region UpdateMemberCertificateOptions-2

            var client = new AmazonCertificateManagerClient();
            var response = client.UpdateMemberCertificateOptions(new UpdateMemberCertificateOptionsRequest
            {
                CertificateArn = "arn:aws:acm:us-west-2:444455556666:certificate/1a2b3c4d-5678-90ab-cdef-EXAMPLE22222",
                Options = new AcmCertificateOptions { ValidationMethod = "DNS" }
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
