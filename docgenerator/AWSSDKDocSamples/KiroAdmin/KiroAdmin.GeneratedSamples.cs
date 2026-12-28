using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Amazon.KiroAdmin;
using Amazon.KiroAdmin.Model;

namespace AWSSDKDocSamples.Amazon.KiroAdmin.Generated
{
    class KiroAdminSamples : ISample
    {
        public void KiroAdminBatchDescribeGroups()
        {
            #region BatchDescribeGroups-1

            var client = new AmazonKiroAdminClient();
            var response = client.BatchDescribeGroups(new BatchDescribeGroupsRequest
            {
                GroupIds = new List<string> {
                    "b2c3d4e5-6789-01ab-cdef-444455556666"
                },
                ProfileArn = "arn:aws:codewhisperer:us-east-1:111122223333:profile/EXAMPLE12345"
            });

            List<BatchDescribeGroupsError> errors = response.Errors;
            List<Group> groups = response.Groups;

            #endregion
        }

        public void KiroAdminBatchDescribeUsers()
        {
            #region BatchDescribeUsers-1

            var client = new AmazonKiroAdminClient();
            var response = client.BatchDescribeUsers(new BatchDescribeUsersRequest
            {
                ProfileArn = "arn:aws:codewhisperer:us-east-1:111122223333:profile/EXAMPLE12345",
                UserIds = new List<string> {
                    "a1b2c3d4-5678-90ab-cdef-111122223333"
                }
            });

            List<BatchDescribeUsersError> errors = response.Errors;
            List<User> users = response.Users;

            #endregion
        }

        public void KiroAdminCreateAssignment()
        {
            #region CreateAssignment-1

            var client = new AmazonKiroAdminClient();
            var response = client.CreateAssignment(new CreateAssignmentRequest
            {
                PrincipalId = "a1b2c3d4-5678-90ab-cdef-111122223333",
                PrincipalType = "USER",
                SubscriptionType = "KIRO_PRO"
            });


            #endregion
        }

        public void KiroAdminCreateProfile()
        {
            #region CreateProfile-1

            var client = new AmazonKiroAdminClient();
            var response = client.CreateProfile(new CreateProfileRequest
            {
                Description = "Kiro profile for the engineering organization",
                IdentitySource = new IdentitySource { SsoIdentitySource = new SSOIdentitySource {
                    InstanceArn = "arn:aws:sso:::instance/ssoins-1234567890abcdef",
                    SsoRegion = "us-east-1"
                } },
                ProfileName = "ExampleProfile",
                ReferenceTrackerConfiguration = new ReferenceTrackerConfiguration { RecommendationsWithReferences = "ALLOW" }
            });

            string profileArn = response.ProfileArn;

            #endregion
        }

        public void KiroAdminDeleteAssignment()
        {
            #region DeleteAssignment-1

            var client = new AmazonKiroAdminClient();
            var response = client.DeleteAssignment(new DeleteAssignmentRequest
            {
                DeletionMode = "END_OF_PERIOD",
                PrincipalId = "a1b2c3d4-5678-90ab-cdef-111122223333",
                PrincipalType = "USER"
            });


            #endregion
        }

        public void KiroAdminDeleteProfile()
        {
            #region DeleteProfile-1

            var client = new AmazonKiroAdminClient();
            var response = client.DeleteProfile(new DeleteProfileRequest
            {
                ProfileArn = "arn:aws:codewhisperer:us-east-1:111122223333:profile/EXAMPLE12345"
            });


            #endregion
        }

        public void KiroAdminGetPaymentModelEligibility()
        {
            #region GetPaymentModelEligibility-1

            var client = new AmazonKiroAdminClient();
            var response = client.GetPaymentModelEligibility(new GetPaymentModelEligibilityRequest
            {
            });

            bool? isIndividualSubscriptionAllowed = response.IsIndividualSubscriptionAllowed;
            bool? isMemberAccount = response.IsMemberAccount;
            PaymentModel paymentModel = response.PaymentModel;

            #endregion
        }

        public void KiroAdminListAssignments()
        {
            #region ListAssignments-1

            var client = new AmazonKiroAdminClient();
            var response = client.ListAssignments(new ListAssignmentsRequest
            {
                AssignmentCategory = "SUBSCRIPTION",
                MaxResults = 10
            });

            List<AssignmentSummary> assignments = response.Assignments;

            #endregion
        }

        public void KiroAdminListCreditPurchases()
        {
            #region ListCreditPurchases-1

            var client = new AmazonKiroAdminClient();
            var response = client.ListCreditPurchases(new ListCreditPurchasesRequest
            {
                MaxResults = 10,
                Status = "ACTIVE"
            });

            List<CreditPurchase> creditPurchases = response.CreditPurchases;

            #endregion
        }

        public void KiroAdminListGroups()
        {
            #region ListGroups-1

            var client = new AmazonKiroAdminClient();
            var response = client.ListGroups(new ListGroupsRequest
            {
                MaxResults = 10,
                ProfileArn = "arn:aws:codewhisperer:us-east-1:111122223333:profile/EXAMPLE12345"
            });

            List<Group> groups = response.Groups;

            #endregion
        }

        public void KiroAdminListProfiles()
        {
            #region ListProfiles-1

            var client = new AmazonKiroAdminClient();
            var response = client.ListProfiles(new ListProfilesRequest
            {
                MaxResults = 10
            });

            List<Profile> profiles = response.Profiles;

            #endregion
        }

        public void KiroAdminListUsageLimits()
        {
            #region ListUsageLimits-1

            var client = new AmazonKiroAdminClient();
            var response = client.ListUsageLimits(new ListUsageLimitsRequest
            {
                MaxResults = 10,
                Scope = "POOL"
            });

            List<UsageLimitSummary> usageLimits = response.UsageLimits;

            #endregion
        }

        public void KiroAdminListUsers()
        {
            #region ListUsers-1

            var client = new AmazonKiroAdminClient();
            var response = client.ListUsers(new ListUsersRequest
            {
                MaxResults = 10,
                ProfileArn = "arn:aws:codewhisperer:us-east-1:111122223333:profile/EXAMPLE12345"
            });

            string nextToken = response.NextToken;
            List<User> users = response.Users;

            #endregion
        }

        public void KiroAdminSetUsageLimit()
        {
            #region SetUsageLimit-1

            var client = new AmazonKiroAdminClient();
            var response = client.SetUsageLimit(new SetUsageLimitRequest
            {
                ResourceType = "CREDIT",
                Scope = "USER",
                ScopeId = "a1b2c3d4-5678-90ab-cdef-111122223333",
                UsageLimit = 500
            });

            DateTime? effectiveFrom = response.EffectiveFrom;
            ResourceType resourceType = response.ResourceType;
            UsageLimitScope scope = response.Scope;
            string scopeId = response.ScopeId;
            double? usageLimit = response.UsageLimit;

            #endregion
        }

        public void KiroAdminUpdateAssignment()
        {
            #region UpdateAssignment-1

            var client = new AmazonKiroAdminClient();
            var response = client.UpdateAssignment(new UpdateAssignmentRequest
            {
                PrincipalId = "a1b2c3d4-5678-90ab-cdef-111122223333",
                PrincipalType = "USER",
                SubscriptionType = "KIRO_PRO_PLUS"
            });


            #endregion
        }

        public void KiroAdminUpdateProfile()
        {
            #region UpdateProfile-1

            var client = new AmazonKiroAdminClient();
            var response = client.UpdateProfile(new UpdateProfileRequest
            {
                Description = "Kiro profile for all engineering teams",
                ProfileArn = "arn:aws:codewhisperer:us-east-1:111122223333:profile/EXAMPLE12345",
                ProfileName = "RenamedProfile"
            });

            string profileArn = response.ProfileArn;

            #endregion
        }

        #region ISample Members
        public virtual void Run()
        {
        }
        #endregion
    }
}
