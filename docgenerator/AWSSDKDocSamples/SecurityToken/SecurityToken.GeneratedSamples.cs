using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Amazon.SecurityToken;
using Amazon.SecurityToken.Model;

namespace AWSSDKDocSamples.Amazon.SecurityToken.Generated
{
    class SecurityTokenServiceSamples : ISample
    {
        public void SecurityTokenServiceAssumeRole()
        {
            #region AssumeRole-1

            var client = new AmazonSecurityTokenServiceClient();
            var response = client.AssumeRole(new AssumeRoleRequest
            {
                ExternalId = "123ABC",
                Policy = "escaped-JSON-IAM-POLICY",
                RoleArn = "arn:aws:iam::123456789012:role/demo",
                RoleSessionName = "testAssumeRoleSession",
                Tags = new List<Tag> {
                    new Tag {
                        Key = "Project",
                        Value = "Unicorn"
                    },
                    new Tag {
                        Key = "Team",
                        Value = "Automation"
                    },
                    new Tag {
                        Key = "Cost-Center",
                        Value = "12345"
                    }
                },
                TransitiveTagKeys = new List<string> {
                    "Project",
                    "Cost-Center"
                }
            });

            AssumedRoleUser assumedRoleUser = response.AssumedRoleUser;
            Credentials credentials = response.Credentials;
            int? packedPolicySize = response.PackedPolicySize;

            #endregion
        }

        public void SecurityTokenServiceAssumeRoleWithSAML()
        {
            #region AssumeRoleWithSAML-1

            var client = new AmazonSecurityTokenServiceClient();
            var response = client.AssumeRoleWithSAML(new AssumeRoleWithSAMLRequest
            {
                DurationSeconds = 3600,
                PrincipalArn = "arn:aws:iam::123456789012:saml-provider/SAML-test",
                RoleArn = "arn:aws:iam::123456789012:role/TestSaml",
                SAMLAssertion = "VERYLONGENCODEDASSERTIONEXAMPLExzYW1sOkF1ZGllbmNlPmJsYW5rPC9zYW1sOkF1ZGllbmNlPjwvc2FtbDpBdWRpZW5jZVJlc3RyaWN0aW9uPjwvc2FtbDpDb25kaXRpb25zPjxzYW1sOlN1YmplY3Q+PHNhbWw6TmFtZUlEIEZvcm1hdD0idXJuOm9hc2lzOm5hbWVzOnRjOlNBTUw6Mi4wOm5hbWVpZC1mb3JtYXQ6dHJhbnNpZW50Ij5TYW1sRXhhbXBsZTwvc2FtbDpOYW1lSUQ+PHNhbWw6U3ViamVjdENvbmZpcm1hdGlvbiBNZXRob2Q9InVybjpvYXNpczpuYW1lczp0YzpTQU1MOjIuMDpjbTpiZWFyZXIiPjxzYW1sOlN1YmplY3RDb25maXJtYXRpb25EYXRhIE5vdE9uT3JBZnRlcj0iMjAxOS0xMS0wMVQyMDoyNTowNS4xNDVaIiBSZWNpcGllbnQ9Imh0dHBzOi8vc2lnbmluLmF3cy5hbWF6b24uY29tL3NhbWwiLz48L3NhbWw6U3ViamVjdENvbmZpcm1hdGlvbj48L3NhbWw6U3ViamVjdD48c2FtbDpBdXRoblN0YXRlbWVudCBBdXRoPD94bWwgdmpSZXNwb25zZT4="
            });

            AssumedRoleUser assumedRoleUser = response.AssumedRoleUser;
            string audience = response.Audience;
            Credentials credentials = response.Credentials;
            string issuer = response.Issuer;
            string nameQualifier = response.NameQualifier;
            int? packedPolicySize = response.PackedPolicySize;
            string subject = response.Subject;
            string subjectType = response.SubjectType;

            #endregion
        }

        public void SecurityTokenServiceAssumeRoleWithWebIdentity()
        {
            #region AssumeRoleWithWebIdentity-1

            var client = new AmazonSecurityTokenServiceClient();
            var response = client.AssumeRoleWithWebIdentity(new AssumeRoleWithWebIdentityRequest
            {
                DurationSeconds = 3600,
                Policy = "escaped-JSON-IAM-POLICY",
                ProviderId = "www.amazon.com",
                RoleArn = "arn:aws:iam::123456789012:role/FederatedWebIdentityRole",
                RoleSessionName = "app1",
                WebIdentityToken = "Atza%7CIQEBLjAsAhRFiXuWpUXuRvQ9PZL3GMFcYevydwIUFAHZwXZXXXXXXXXJnrulxKDHwy87oGKPznh0D6bEQZTSCzyoCtL_8S07pLpr0zMbn6w1lfVZKNTBdDansFBmtGnIsIapjI6xKR02Yc_2bQ8LZbUXSGm6Ry6_BG7PrtLZtj_dfCTj92xNGed-CrKqjG7nPBjNIL016GGvuS5gSvPRUxWES3VYfm1wl7WTI7jn-Pcb6M-buCgHhFOzTQxod27L9CqnOLio7N3gZAGpsp6n1-AJBOCJckcyXe2c6uD0srOJeZlKUm2eTDVMf8IehDVI0r1QOnTV6KzzAI3OY87Vd_cVMQ"
            });

            AssumedRoleUser assumedRoleUser = response.AssumedRoleUser;
            string audience = response.Audience;
            Credentials credentials = response.Credentials;
            int? packedPolicySize = response.PackedPolicySize;
            string provider = response.Provider;
            string subjectFromWebIdentityToken = response.SubjectFromWebIdentityToken;

            #endregion
        }

        public void SecurityTokenServiceAssumeRoot()
        {
            #region AssumeRoot-1

            var client = new AmazonSecurityTokenServiceClient();
            var response = client.AssumeRoot(new AssumeRootRequest
            {
                DurationSeconds = 900,
                TargetPrincipal = "111122223333",
                TaskPolicyArn = new PolicyDescriptorType { Arn = "arn:aws:iam::aws:policy/root-task/S3UnlockBucketPolicy" }
            });

            Credentials credentials = response.Credentials;
            string sourceIdentity = response.SourceIdentity;

            #endregion
        }

        public void SecurityTokenServiceDecodeAuthorizationMessage()
        {
            #region DecodeAuthorizationMessage-1

            var client = new AmazonSecurityTokenServiceClient();
            var response = client.DecodeAuthorizationMessage(new DecodeAuthorizationMessageRequest
            {
                EncodedMessage = "<encoded-message>"
            });

            string decodedMessage = response.DecodedMessage;

            #endregion
        }

        public void SecurityTokenServiceGetCallerIdentity()
        {
            #region GetCallerIdentity-1

            var client = new AmazonSecurityTokenServiceClient();
            var response = client.GetCallerIdentity(new GetCallerIdentityRequest
            {
            });

            string account = response.Account;
            string arn = response.Arn;
            string userId = response.UserId;

            #endregion
        }

        public void SecurityTokenServiceGetCallerIdentity()
        {
            #region GetCallerIdentity-2

            var client = new AmazonSecurityTokenServiceClient();
            var response = client.GetCallerIdentity(new GetCallerIdentityRequest
            {
            });

            string account = response.Account;
            string arn = response.Arn;
            string userId = response.UserId;

            #endregion
        }

        public void SecurityTokenServiceGetCallerIdentity()
        {
            #region GetCallerIdentity-3

            var client = new AmazonSecurityTokenServiceClient();
            var response = client.GetCallerIdentity(new GetCallerIdentityRequest
            {
            });

            string account = response.Account;
            string arn = response.Arn;
            string userId = response.UserId;

            #endregion
        }

        public void SecurityTokenServiceGetCertificate()
        {
            #region GetCertificate-1

            var client = new AmazonSecurityTokenServiceClient();
            var response = client.GetCertificate(new GetCertificateRequest
            {
                CertificateSigningRequest = "-----BEGIN CERTIFICATE REQUEST-----\nMIIBETCBuAIBADAAMFkwEwYHKoZIzj0CAQYIKoZIzj0DAQcDQgAEXAMPLE...\n-----END CERTIFICATE REQUEST-----",
                MaxDurationSeconds = 3600
            });

            string certificate = response.Certificate;
            string certificateChain = response.CertificateChain;
            DateTime? notAfter = response.NotAfter;
            DateTime? notBefore = response.NotBefore;
            string subject = response.Subject;

            #endregion
        }

        public void SecurityTokenServiceGetFederationToken()
        {
            #region GetFederationToken-1

            var client = new AmazonSecurityTokenServiceClient();
            var response = client.GetFederationToken(new GetFederationTokenRequest
            {
                DurationSeconds = 3600,
                Name = "testFedUserSession",
                Policy = "escaped-JSON-IAM-POLICY",
                Tags = new List<Tag> {
                    new Tag {
                        Key = "Project",
                        Value = "Pegasus"
                    },
                    new Tag {
                        Key = "Cost-Center",
                        Value = "98765"
                    }
                }
            });

            Credentials credentials = response.Credentials;
            FederatedUser federatedUser = response.FederatedUser;
            int? packedPolicySize = response.PackedPolicySize;

            #endregion
        }

        public void SecurityTokenServiceGetScopedCredentials()
        {
            #region GetScopedCredentials-1

            var client = new AmazonSecurityTokenServiceClient();
            var response = client.GetScopedCredentials(new GetScopedCredentialsRequest
            {
                DurationSeconds = 3600,
                Policy = "{\"Version\":\"2012-10-17\",\"Statement\":[{\"Effect\":\"Allow\",\"Action\":\"s3:GetObject\",\"Resource\":\"arn:aws:s3:::example-bucket/*\"}]}"
            });

            Credentials credentials = response.Credentials;
            int? scopedPoliciesCount = response.ScopedPoliciesCount;
            ScopedSession sessionInfo = response.SessionInfo;
            string sourceIdentity = response.SourceIdentity;

            #endregion
        }

        public void SecurityTokenServiceGetSessionToken()
        {
            #region GetSessionToken-1

            var client = new AmazonSecurityTokenServiceClient();
            var response = client.GetSessionToken(new GetSessionTokenRequest
            {
                DurationSeconds = 3600,
                SerialNumber = "YourMFASerialNumber",
                TokenCode = "123456"
            });

            Credentials credentials = response.Credentials;

            #endregion
        }

        public void SecurityTokenServiceGetTrustBundles()
        {
            #region GetTrustBundles-1

            var client = new AmazonSecurityTokenServiceClient();
            var response = client.GetTrustBundles(new GetTrustBundlesRequest
            {
                ProviderArn = "arn:aws:iam::444455556666:workload-identity-provider/provider-id"
            });

            List<TrustBundleEntry> trustBundles = response.TrustBundles;

            #endregion
        }

        public void SecurityTokenServiceIssueWorkloadIdentityContext()
        {
            #region IssueWorkloadIdentityContext-1

            var client = new AmazonSecurityTokenServiceClient();
            var response = client.IssueWorkloadIdentityContext(new IssueWorkloadIdentityContextRequest
            {
                AttestationDocument = "{\"ClusterName\":\"prod-cluster\",\"Namespace\":\"payments\",\"ServiceAccount\":\"checkout\"}",
                DurationSeconds = 60,
                SessionDurationSeconds = 3600,
                TargetRoleArn = "arn:aws:iam::444455556666:role/checkout-role",
                WorkloadIdentityTemplateArn = "arn:aws:iam::444455556666:workload-identity-template/checkout"
            });

            string audience = response.Audience;
            DateTime? expiration = response.Expiration;
            ProvidedContext providedContext = response.ProvidedContext;
            DateTime? sessionExpiration = response.SessionExpiration;
            string subject = response.Subject;

            #endregion
        }

        #region ISample Members
        public virtual void Run()
        {
        }
        #endregion
    }
}
