using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Amazon.Wickr;
using Amazon.Wickr.Model;

namespace AWSSDKDocSamples.Amazon.Wickr.Generated
{
    class WickrSamples : ISample
    {
        public void WickrBatchCreateUser()
        {
            #region BatchCreateUser-1

            var client = new AmazonWickrClient();
            var response = client.BatchCreateUser(new BatchCreateUserRequest
            {
                ClientToken = "550e8400-e29b-41d4-a716-446655440000",
                NetworkId = "12345678",
                Users = new List<BatchCreateUserRequestItem> {
                    new BatchCreateUserRequestItem {
                        CodeValidation = true,
                        FirstName = "John",
                        InviteCode = "INVITE123",
                        InviteCodeTtl = 7,
                        LastName = "Doe",
                        SecurityGroupIds = new List<string> {
                            "BCTY8Qhe"
                        },
                        Username = "john.doe@example.com"
                    },
                    new BatchCreateUserRequestItem {
                        FirstName = "Jane",
                        LastName = "Smith",
                        SecurityGroupIds = new List<string> {
                            "BCTY8Qhe"
                        },
                        Username = "jane.smith@example.com"
                    }
                }
            });

            List<BatchUserErrorResponseItem> failed = response.Failed;
            List<User> successful = response.Successful;

            #endregion
        }

        public void WickrBatchCreateUser()
        {
            #region BatchCreateUser-2

            var client = new AmazonWickrClient();
            var response = client.BatchCreateUser(new BatchCreateUserRequest
            {
                NetworkId = "12345678",
                Users = new List<BatchCreateUserRequestItem> {
                    new BatchCreateUserRequestItem {
                        FirstName = "Alice",
                        LastName = "Johnson",
                        SecurityGroupIds = new List<string> {
                            "BCTY8Qhe"
                        },
                        Username = "alice.johnson@example.com"
                    },
                    new BatchCreateUserRequestItem {
                        FirstName = "Bob",
                        LastName = "Wilson",
                        SecurityGroupIds = new List<string> {
                            "BCTY8Qhe"
                        },
                        Username = "existing.user@example.com"
                    }
                }
            });

            List<BatchUserErrorResponseItem> failed = response.Failed;
            List<User> successful = response.Successful;

            #endregion
        }

        public void WickrBatchDeleteUser()
        {
            #region BatchDeleteUser-1

            var client = new AmazonWickrClient();
            var response = client.BatchDeleteUser(new BatchDeleteUserRequest
            {
                ClientToken = "6ba7b814-9dad-11d1-80b4-00c04fd430c8",
                NetworkId = "12345678",
                UserIds = new List<string> {
                    "123",
                    "456"
                }
            });

            List<BatchUserErrorResponseItem> failed = response.Failed;
            string message = response.Message;
            List<BatchUserSuccessResponseItem> successful = response.Successful;

            #endregion
        }

        public void WickrBatchDeleteUser()
        {
            #region BatchDeleteUser-2

            var client = new AmazonWickrClient();
            var response = client.BatchDeleteUser(new BatchDeleteUserRequest
            {
                NetworkId = "12345678",
                UserIds = new List<string> {
                    "123",
                    "456"
                }
            });

            List<BatchUserErrorResponseItem> failed = response.Failed;
            string message = response.Message;
            List<BatchUserSuccessResponseItem> successful = response.Successful;

            #endregion
        }

        public void WickrBatchLookupUserUname()
        {
            #region BatchLookupUserUname-1

            var client = new AmazonWickrClient();
            var response = client.BatchLookupUserUname(new BatchLookupUserUnameRequest
            {
                ClientToken = "f47ac10b-58cc-4372-a567-0e02b2c3d479",
                NetworkId = "12345678",
                Unames = new List<string> {
                    "a1b2c3d4e5f6",
                    "g7h8i9j0k1l2"
                }
            });

            List<BatchUnameErrorResponseItem> failed = response.Failed;
            string message = response.Message;
            List<BatchUnameSuccessResponseItem> successful = response.Successful;

            #endregion
        }

        public void WickrBatchLookupUserUname()
        {
            #region BatchLookupUserUname-2

            var client = new AmazonWickrClient();
            var response = client.BatchLookupUserUname(new BatchLookupUserUnameRequest
            {
                NetworkId = "12345678",
                Unames = new List<string> {
                    "a1b2c3d4e5f6",
                    "invaliduname"
                }
            });

            List<BatchUnameErrorResponseItem> failed = response.Failed;
            string message = response.Message;
            List<BatchUnameSuccessResponseItem> successful = response.Successful;

            #endregion
        }

        public void WickrBatchReinviteUser()
        {
            #region BatchReinviteUser-1

            var client = new AmazonWickrClient();
            var response = client.BatchReinviteUser(new BatchReinviteUserRequest
            {
                NetworkId = "12345678",
                UserIds = new List<string> {
                    "12345",
                    "67890"
                }
            });

            List<BatchUserErrorResponseItem> failed = response.Failed;
            List<BatchUserSuccessResponseItem> successful = response.Successful;

            #endregion
        }

        public void WickrBatchReinviteUser()
        {
            #region BatchReinviteUser-2

            var client = new AmazonWickrClient();
            var response = client.BatchReinviteUser(new BatchReinviteUserRequest
            {
                NetworkId = "12345678",
                UserIds = new List<string> {
                    "12345",
                    "99999"
                }
            });

            List<BatchUserErrorResponseItem> failed = response.Failed;
            List<BatchUserSuccessResponseItem> successful = response.Successful;

            #endregion
        }

        public void WickrBatchReinviteUser()
        {
            #region BatchReinviteUser-3

            var client = new AmazonWickrClient();
            var response = client.BatchReinviteUser(new BatchReinviteUserRequest
            {
                NetworkId = "12345678",
                UserIds = new List<string> {
                    "54321"
                }
            });

            List<BatchUserErrorResponseItem> failed = response.Failed;
            List<BatchUserSuccessResponseItem> successful = response.Successful;

            #endregion
        }

        public void WickrBatchResetDevicesForUser()
        {
            #region BatchResetDevicesForUser-1

            var client = new AmazonWickrClient();
            var response = client.BatchResetDevicesForUser(new BatchResetDevicesForUserRequest
            {
                AppIds = new List<string> {
                    "d3135a42dcb6437780b16c3ca9581fe64e6822773cd6b965d25fc9929c89aca6",
                    "e4246b53edc7548891c27d4da0692fe75f7933884de7c076e36gca030d90bdb7"
                },
                NetworkId = "12345678",
                UserId = "12345"
            });

            List<BatchDeviceErrorResponseItem> failed = response.Failed;
            string message = response.Message;
            List<BatchDeviceSuccessResponseItem> successful = response.Successful;

            #endregion
        }

        public void WickrBatchResetDevicesForUser()
        {
            #region BatchResetDevicesForUser-2

            var client = new AmazonWickrClient();
            var response = client.BatchResetDevicesForUser(new BatchResetDevicesForUserRequest
            {
                AppIds = new List<string> {
                    "d3135a42dcb6437780b16c3ca9581fe64e6822773cd6b965d25fc9929c89aca6",
                    "invalid-app-id"
                },
                NetworkId = "12345678",
                UserId = "12345"
            });

            List<BatchDeviceErrorResponseItem> failed = response.Failed;
            string message = response.Message;
            List<BatchDeviceSuccessResponseItem> successful = response.Successful;

            #endregion
        }

        public void WickrBatchResetDevicesForUser()
        {
            #region BatchResetDevicesForUser-3

            var client = new AmazonWickrClient();
            var response = client.BatchResetDevicesForUser(new BatchResetDevicesForUserRequest
            {
                AppIds = new List<string> {
                    "d3135a42dcb6437780b16c3ca9581fe64e6822773cd6b965d25fc9929c89aca6"
                },
                NetworkId = "00000000",
                UserId = "12345"
            });


            #endregion
        }

        public void WickrBatchToggleUserSuspendStatus()
        {
            #region BatchToggleUserSuspendStatus-1

            var client = new AmazonWickrClient();
            var response = client.BatchToggleUserSuspendStatus(new BatchToggleUserSuspendStatusRequest
            {
                ClientToken = "6ba7b815-9dad-11d1-80b4-00c04fd430c8",
                NetworkId = "12345678",
                Suspend = true,
                UserIds = new List<string> {
                    "123",
                    "456"
                }
            });

            List<BatchUserErrorResponseItem> failed = response.Failed;
            string message = response.Message;
            List<BatchUserSuccessResponseItem> successful = response.Successful;

            #endregion
        }

        public void WickrBatchToggleUserSuspendStatus()
        {
            #region BatchToggleUserSuspendStatus-2

            var client = new AmazonWickrClient();
            var response = client.BatchToggleUserSuspendStatus(new BatchToggleUserSuspendStatusRequest
            {
                NetworkId = "12345678",
                Suspend = false,
                UserIds = new List<string> {
                    "123",
                    "456"
                }
            });

            List<BatchUserErrorResponseItem> failed = response.Failed;
            string message = response.Message;
            List<BatchUserSuccessResponseItem> successful = response.Successful;

            #endregion
        }

        public void WickrCreateBot()
        {
            #region CreateBot-1

            var client = new AmazonWickrClient();
            var response = client.CreateBot(new CreateBotRequest
            {
                Challenge = "SecureP@ssw0rd123",
                DisplayName = "Analytics Bot",
                GroupId = "analytics_group",
                NetworkId = "12345678",
                Username = "analytics_bot"
            });

            string botId = response.BotId;
            string displayName = response.DisplayName;
            string groupId = response.GroupId;
            string networkId = response.NetworkId;
            string username = response.Username;

            #endregion
        }

        public void WickrCreateBot()
        {
            #region CreateBot-2

            var client = new AmazonWickrClient();
            var response = client.CreateBot(new CreateBotRequest
            {
                Challenge = "SecureP@ssw0rd123",
                DisplayName = "Support Bot",
                GroupId = "default_group",
                NetworkId = "12345678",
                Username = "support_bot"
            });


            #endregion
        }

        public void WickrCreateBot()
        {
            #region CreateBot-3

            var client = new AmazonWickrClient();
            var response = client.CreateBot(new CreateBotRequest
            {
                Challenge = "SecureP@ssw0rd123",
                DisplayName = "Test Bot",
                GroupId = "default_group",
                NetworkId = "12345678",
                Username = "bot@invalid"
            });


            #endregion
        }

        public void WickrCreateDataRetentionBot()
        {
            #region CreateDataRetentionBot-1

            var client = new AmazonWickrClient();
            var response = client.CreateDataRetentionBot(new CreateDataRetentionBotRequest
            {
                NetworkId = "12345678"
            });

            string message = response.Message;

            #endregion
        }

        public void WickrCreateDataRetentionBot()
        {
            #region CreateDataRetentionBot-2

            var client = new AmazonWickrClient();
            var response = client.CreateDataRetentionBot(new CreateDataRetentionBotRequest
            {
                NetworkId = "12345678"
            });


            #endregion
        }

        public void WickrCreateDataRetentionBotChallenge()
        {
            #region CreateDataRetentionBotChallenge-1

            var client = new AmazonWickrClient();
            var response = client.CreateDataRetentionBotChallenge(new CreateDataRetentionBotChallengeRequest
            {
                NetworkId = "12345678"
            });

            string challenge = response.Challenge;

            #endregion
        }

        public void WickrCreateNetwork()
        {
            #region CreateNetwork-1

            var client = new AmazonWickrClient();
            var response = client.CreateNetwork(new CreateNetworkRequest
            {
                AccessLevel = "PREMIUM",
                EnablePremiumFreeTrial = false,
                NetworkName = "Production Network"
            });

            string networkId = response.NetworkId;
            string networkName = response.NetworkName;

            #endregion
        }

        public void WickrCreateNetwork()
        {
            #region CreateNetwork-2

            var client = new AmazonWickrClient();
            var response = client.CreateNetwork(new CreateNetworkRequest
            {
                AccessLevel = "PREMIUM",
                EnablePremiumFreeTrial = true,
                NetworkName = "Trial Network"
            });

            string networkId = response.NetworkId;
            string networkName = response.NetworkName;

            #endregion
        }

        public void WickrCreateNetwork()
        {
            #region CreateNetwork-3

            var client = new AmazonWickrClient();
            var response = client.CreateNetwork(new CreateNetworkRequest
            {
                AccessLevel = "STANDARD",
                NetworkName = "This network name is way too long"
            });


            #endregion
        }

        public void WickrCreateSecurityGroup()
        {
            #region CreateSecurityGroup-1

            var client = new AmazonWickrClient();
            var response = client.CreateSecurityGroup(new CreateSecurityGroupRequest
            {
                Name = "engineering",
                NetworkId = "12345678",
                SecurityGroupSettings = new SecurityGroupSettingsRequest {
                    FederationMode = 1,
                    LockoutThreshold = 10
                }
            });

            SecurityGroup securityGroup = response.SecurityGroup;

            #endregion
        }

        public void WickrCreateSecurityGroup()
        {
            #region CreateSecurityGroup-2

            var client = new AmazonWickrClient();
            var response = client.CreateSecurityGroup(new CreateSecurityGroupRequest
            {
                Name = "",
                NetworkId = "12345678",
                SecurityGroupSettings = new SecurityGroupSettingsRequest { FederationMode = 1 }
            });


            #endregion
        }

        public void WickrDeleteBot()
        {
            #region DeleteBot-1

            var client = new AmazonWickrClient();
            var response = client.DeleteBot(new DeleteBotRequest
            {
                BotId = "98765",
                NetworkId = "12345678"
            });

            string message = response.Message;

            #endregion
        }

        public void WickrDeleteBot()
        {
            #region DeleteBot-2

            var client = new AmazonWickrClient();
            var response = client.DeleteBot(new DeleteBotRequest
            {
                BotId = "99999",
                NetworkId = "12345678"
            });


            #endregion
        }

        public void WickrDeleteDataRetentionBot()
        {
            #region DeleteDataRetentionBot-1

            var client = new AmazonWickrClient();
            var response = client.DeleteDataRetentionBot(new DeleteDataRetentionBotRequest
            {
                NetworkId = "12345678"
            });

            string message = response.Message;

            #endregion
        }

        public void WickrDeleteNetwork()
        {
            #region DeleteNetwork-1

            var client = new AmazonWickrClient();
            var response = client.DeleteNetwork(new DeleteNetworkRequest
            {
                NetworkId = "12345678"
            });

            string message = response.Message;

            #endregion
        }

        public void WickrDeleteNetwork()
        {
            #region DeleteNetwork-2

            var client = new AmazonWickrClient();
            var response = client.DeleteNetwork(new DeleteNetworkRequest
            {
                NetworkId = "99999999"
            });


            #endregion
        }

        public void WickrDeleteSecurityGroup()
        {
            #region DeleteSecurityGroup-1

            var client = new AmazonWickrClient();
            var response = client.DeleteSecurityGroup(new DeleteSecurityGroupRequest
            {
                GroupId = "def67890",
                NetworkId = "12345678"
            });

            string groupId = response.GroupId;
            string message = response.Message;
            string networkId = response.NetworkId;

            #endregion
        }

        public void WickrDeleteSecurityGroup()
        {
            #region DeleteSecurityGroup-2

            var client = new AmazonWickrClient();
            var response = client.DeleteSecurityGroup(new DeleteSecurityGroupRequest
            {
                GroupId = "invalid99",
                NetworkId = "12345678"
            });


            #endregion
        }

        public void WickrGetBot()
        {
            #region GetBot-1

            var client = new AmazonWickrClient();
            var response = client.GetBot(new GetBotRequest
            {
                BotId = "98765",
                NetworkId = "12345678"
            });

            string botId = response.BotId;
            string displayName = response.DisplayName;
            string groupId = response.GroupId;
            bool? hasChallenge = response.HasChallenge;
            string lastLogin = response.LastLogin;
            string pubkey = response.Pubkey;
            int? status = response.Status;
            bool? suspended = response.Suspended;
            string uname = response.Uname;
            string username = response.Username;

            #endregion
        }

        public void WickrGetBot()
        {
            #region GetBot-2

            var client = new AmazonWickrClient();
            var response = client.GetBot(new GetBotRequest
            {
                BotId = "99999",
                NetworkId = "12345678"
            });


            #endregion
        }

        public void WickrGetBotsCount()
        {
            #region GetBotsCount-1

            var client = new AmazonWickrClient();
            var response = client.GetBotsCount(new GetBotsCountRequest
            {
                NetworkId = "12345678"
            });

            int? active = response.Active;
            int? pending = response.Pending;
            int? total = response.Total;

            #endregion
        }

        public void WickrGetBotsCount()
        {
            #region GetBotsCount-2

            var client = new AmazonWickrClient();
            var response = client.GetBotsCount(new GetBotsCountRequest
            {
                NetworkId = "12345678"
            });

            int? active = response.Active;
            int? pending = response.Pending;
            int? total = response.Total;

            #endregion
        }

        public void WickrGetDataRetentionBot()
        {
            #region GetDataRetentionBot-1

            var client = new AmazonWickrClient();
            var response = client.GetDataRetentionBot(new GetDataRetentionBotRequest
            {
                NetworkId = "12345678"
            });

            bool? botExists = response.BotExists;
            string botName = response.BotName;
            bool? isBotActive = response.IsBotActive;
            bool? isDataRetentionBotRegistered = response.IsDataRetentionBotRegistered;
            bool? isDataRetentionServiceEnabled = response.IsDataRetentionServiceEnabled;
            bool? isPubkeyMsgAcked = response.IsPubkeyMsgAcked;

            #endregion
        }

        public void WickrGetDataRetentionBot()
        {
            #region GetDataRetentionBot-2

            var client = new AmazonWickrClient();
            var response = client.GetDataRetentionBot(new GetDataRetentionBotRequest
            {
                NetworkId = "12345678"
            });

            bool? botExists = response.BotExists;
            string botName = response.BotName;
            bool? isBotActive = response.IsBotActive;
            bool? isDataRetentionBotRegistered = response.IsDataRetentionBotRegistered;
            bool? isDataRetentionServiceEnabled = response.IsDataRetentionServiceEnabled;
            bool? isPubkeyMsgAcked = response.IsPubkeyMsgAcked;

            #endregion
        }

        public void WickrGetGuestUserHistoryCount()
        {
            #region GetGuestUserHistoryCount-1

            var client = new AmazonWickrClient();
            var response = client.GetGuestUserHistoryCount(new GetGuestUserHistoryCountRequest
            {
                NetworkId = "12345678"
            });

            List<GuestUserHistoryCount> history = response.History;

            #endregion
        }

        public void WickrGetGuestUserHistoryCount()
        {
            #region GetGuestUserHistoryCount-2

            var client = new AmazonWickrClient();
            var response = client.GetGuestUserHistoryCount(new GetGuestUserHistoryCountRequest
            {
                NetworkId = "87654321"
            });

            List<GuestUserHistoryCount> history = response.History;

            #endregion
        }

        public void WickrGetNetwork()
        {
            #region GetNetwork-1

            var client = new AmazonWickrClient();
            var response = client.GetNetwork(new GetNetworkRequest
            {
                NetworkId = "12345678"
            });

            AccessLevel accessLevel = response.AccessLevel;
            string awsAccountId = response.AwsAccountId;
            int? migrationState = response.MigrationState;
            string networkArn = response.NetworkArn;
            string networkId = response.NetworkId;
            string networkName = response.NetworkName;
            int? standing = response.Standing;

            #endregion
        }

        public void WickrGetNetwork()
        {
            #region GetNetwork-2

            var client = new AmazonWickrClient();
            var response = client.GetNetwork(new GetNetworkRequest
            {
                NetworkId = "99999999"
            });


            #endregion
        }

        public void WickrGetNetworkSettings()
        {
            #region GetNetworkSettings-1

            var client = new AmazonWickrClient();
            var response = client.GetNetworkSettings(new GetNetworkSettingsRequest
            {
                NetworkId = "12345678"
            });

            List<Setting> settings = response.Settings;

            #endregion
        }

        public void WickrGetNetworkSettings()
        {
            #region GetNetworkSettings-2

            var client = new AmazonWickrClient();
            var response = client.GetNetworkSettings(new GetNetworkSettingsRequest
            {
                NetworkId = "87654321"
            });

            List<Setting> settings = response.Settings;

            #endregion
        }

        public void WickrGetNetworkSettings()
        {
            #region GetNetworkSettings-3

            var client = new AmazonWickrClient();
            var response = client.GetNetworkSettings(new GetNetworkSettingsRequest
            {
                NetworkId = "99999999"
            });


            #endregion
        }

        public void WickrGetOidcInfo()
        {
            #region GetOidcInfo-1

            var client = new AmazonWickrClient();
            var response = client.GetOidcInfo(new GetOidcInfoRequest
            {
                NetworkId = "12345678"
            });

            OidcConfigInfo openidConnectInfo = response.OpenidConnectInfo;

            #endregion
        }

        public void WickrGetOidcInfo()
        {
            #region GetOidcInfo-2

            var client = new AmazonWickrClient();
            var response = client.GetOidcInfo(new GetOidcInfoRequest
            {
                NetworkId = "12345678"
            });

            OidcConfigInfo openidConnectInfo = response.OpenidConnectInfo;

            #endregion
        }

        public void WickrGetOpentdfConfig()
        {
            #region GetOpentdfConfig-1

            var client = new AmazonWickrClient();
            var response = client.GetOpentdfConfig(new GetOpentdfConfigRequest
            {
                NetworkId = "12345678"
            });

            string clientId = response.ClientId;
            string clientSecret = response.ClientSecret;
            string domain = response.Domain;
            string provider = response.Provider;

            #endregion
        }

        public void WickrGetOpentdfConfig()
        {
            #region GetOpentdfConfig-2

            var client = new AmazonWickrClient();
            var response = client.GetOpentdfConfig(new GetOpentdfConfigRequest
            {
                NetworkId = "12345678"
            });

            string clientId = response.ClientId;
            string clientSecret = response.ClientSecret;
            string domain = response.Domain;
            string provider = response.Provider;

            #endregion
        }

        public void WickrGetSecurityGroup()
        {
            #region GetSecurityGroup-1

            var client = new AmazonWickrClient();
            var response = client.GetSecurityGroup(new GetSecurityGroupRequest
            {
                GroupId = "abc12345",
                NetworkId = "12345678"
            });

            SecurityGroup securityGroup = response.SecurityGroup;

            #endregion
        }

        public void WickrGetSecurityGroup()
        {
            #region GetSecurityGroup-2

            var client = new AmazonWickrClient();
            var response = client.GetSecurityGroup(new GetSecurityGroupRequest
            {
                GroupId = "invalid99",
                NetworkId = "12345678"
            });


            #endregion
        }

        public void WickrGetServerlessDataRetentionResources()
        {
            #region GetServerlessDataRetentionResources-1

            var client = new AmazonWickrClient();
            var response = client.GetServerlessDataRetentionResources(new GetServerlessDataRetentionResourcesRequest
            {
                NetworkId = "12345678"
            });

            string kmsKeyArn = response.KmsKeyArn;
            string passwordRecoveryKmsKeyArn = response.PasswordRecoveryKmsKeyArn;
            string s3BucketName = response.S3BucketName;

            #endregion
        }

        public void WickrGetUser()
        {
            #region GetUser-1

            var client = new AmazonWickrClient();
            var response = client.GetUser(new GetUserRequest
            {
                NetworkId = "12345678",
                UserId = "12345"
            });

            string firstName = response.FirstName;
            bool? isAdmin = response.IsAdmin;
            int? lastActivity = response.LastActivity;
            int? lastLogin = response.LastLogin;
            string lastName = response.LastName;
            List<string> securityGroupIds = response.SecurityGroupIds;
            int? status = response.Status;
            bool? suspended = response.Suspended;
            string userId = response.UserId;
            string username = response.Username;

            #endregion
        }

        public void WickrGetUser()
        {
            #region GetUser-2

            var client = new AmazonWickrClient();
            var response = client.GetUser(new GetUserRequest
            {
                EndTime = new DateTime(2024, 1, 17, 14, 0, 0, DateTimeKind.Utc),
                NetworkId = "12345678",
                StartTime = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                UserId = "12345"
            });

            string firstName = response.FirstName;
            bool? isAdmin = response.IsAdmin;
            int? lastActivity = response.LastActivity;
            int? lastLogin = response.LastLogin;
            string lastName = response.LastName;
            List<string> securityGroupIds = response.SecurityGroupIds;
            int? status = response.Status;
            bool? suspended = response.Suspended;
            string userId = response.UserId;
            string username = response.Username;

            #endregion
        }

        public void WickrGetUser()
        {
            #region GetUser-3

            var client = new AmazonWickrClient();
            var response = client.GetUser(new GetUserRequest
            {
                NetworkId = "12345678",
                UserId = "99999"
            });


            #endregion
        }

        public void WickrGetUser()
        {
            #region GetUser-4

            var client = new AmazonWickrClient();
            var response = client.GetUser(new GetUserRequest
            {
                NetworkId = "12345678",
                UserId = "99999"
            });


            #endregion
        }

        public void WickrGetUsersCount()
        {
            #region GetUsersCount-1

            var client = new AmazonWickrClient();
            var response = client.GetUsersCount(new GetUsersCountRequest
            {
                NetworkId = "12345678"
            });

            int? active = response.Active;
            int? pending = response.Pending;
            int? rejected = response.Rejected;
            int? remaining = response.Remaining;
            int? total = response.Total;

            #endregion
        }

        public void WickrGetUsersCount()
        {
            #region GetUsersCount-2

            var client = new AmazonWickrClient();
            var response = client.GetUsersCount(new GetUsersCountRequest
            {
                NetworkId = "87654321"
            });

            int? active = response.Active;
            int? pending = response.Pending;
            int? rejected = response.Rejected;
            int? remaining = response.Remaining;
            int? total = response.Total;

            #endregion
        }

        public void WickrListBlockedGuestUsers()
        {
            #region ListBlockedGuestUsers-1

            var client = new AmazonWickrClient();
            var response = client.ListBlockedGuestUsers(new ListBlockedGuestUsersRequest
            {
                MaxResults = 10,
                NetworkId = "12345678",
                SortDirection = "DESC",
                SortFields = "modified"
            });

            List<BlockedGuestUser> blocklist = response.Blocklist;
            string nextToken = response.NextToken;

            #endregion
        }

        public void WickrListBlockedGuestUsers()
        {
            #region ListBlockedGuestUsers-2

            var client = new AmazonWickrClient();
            var response = client.ListBlockedGuestUsers(new ListBlockedGuestUsersRequest
            {
                NetworkId = "12345678",
                Username = "john.doe@example.com"
            });

            List<BlockedGuestUser> blocklist = response.Blocklist;

            #endregion
        }

        public void WickrListBlockedGuestUsers()
        {
            #region ListBlockedGuestUsers-3

            var client = new AmazonWickrClient();
            var response = client.ListBlockedGuestUsers(new ListBlockedGuestUsersRequest
            {
                NetworkId = "12345678"
            });

            List<BlockedGuestUser> blocklist = response.Blocklist;

            #endregion
        }

        public void WickrListBots()
        {
            #region ListBots-1

            var client = new AmazonWickrClient();
            var response = client.ListBots(new ListBotsRequest
            {
                MaxResults = 10,
                NetworkId = "12345678",
                SortDirection = "ASC",
                SortFields = "username"
            });

            List<Bot> bots = response.Bots;
            string nextToken = response.NextToken;

            #endregion
        }

        public void WickrListBots()
        {
            #region ListBots-2

            var client = new AmazonWickrClient();
            var response = client.ListBots(new ListBotsRequest
            {
                DisplayName = "Support",
                MaxResults = 10,
                NetworkId = "12345678",
                Status = 2
            });

            List<Bot> bots = response.Bots;

            #endregion
        }

        public void WickrListDevicesForUser()
        {
            #region ListDevicesForUser-1

            var client = new AmazonWickrClient();
            var response = client.ListDevicesForUser(new ListDevicesForUserRequest
            {
                MaxResults = 10,
                NetworkId = "12345678",
                SortDirection = "DESC",
                SortFields = "appId",
                UserId = "12345"
            });

            List<BasicDeviceObject> devices = response.Devices;

            #endregion
        }

        public void WickrListDevicesForUser()
        {
            #region ListDevicesForUser-2

            var client = new AmazonWickrClient();
            var response = client.ListDevicesForUser(new ListDevicesForUserRequest
            {
                MaxResults = 10,
                NetworkId = "12345678",
                NextToken = "v1:pagination:6ba7b810-9dad-11d1-80b4-00c04fd430c8",
                UserId = "12345"
            });

            List<BasicDeviceObject> devices = response.Devices;
            string nextToken = response.NextToken;

            #endregion
        }

        public void WickrListDevicesForUser()
        {
            #region ListDevicesForUser-3

            var client = new AmazonWickrClient();
            var response = client.ListDevicesForUser(new ListDevicesForUserRequest
            {
                MaxResults = 10,
                NetworkId = "12345678",
                UserId = "99999"
            });


            #endregion
        }

        public void WickrListGuestUsers()
        {
            #region ListGuestUsers-1

            var client = new AmazonWickrClient();
            var response = client.ListGuestUsers(new ListGuestUsersRequest
            {
                MaxResults = 20,
                NetworkId = "12345678",
                SortDirection = "DESC",
                SortFields = "billingPeriod"
            });

            List<GuestUser> guestlist = response.Guestlist;
            string nextToken = response.NextToken;

            #endregion
        }

        public void WickrListGuestUsers()
        {
            #region ListGuestUsers-2

            var client = new AmazonWickrClient();
            var response = client.ListGuestUsers(new ListGuestUsersRequest
            {
                BillingPeriod = "2024-01",
                MaxResults = 10,
                NetworkId = "12345678"
            });

            List<GuestUser> guestlist = response.Guestlist;
            string nextToken = response.NextToken;

            #endregion
        }

        public void WickrListGuestUsers()
        {
            #region ListGuestUsers-3

            var client = new AmazonWickrClient();
            var response = client.ListGuestUsers(new ListGuestUsersRequest
            {
                NetworkId = "87654321"
            });

            List<GuestUser> guestlist = response.Guestlist;

            #endregion
        }

        public void WickrListNetworks()
        {
            #region ListNetworks-1

            var client = new AmazonWickrClient();
            var response = client.ListNetworks(new ListNetworksRequest
            {
                MaxResults = 10,
                SortDirection = "ASC",
                SortFields = "networkName"
            });

            List<Network> networks = response.Networks;
            string nextToken = response.NextToken;

            #endregion
        }

        public void WickrListNetworks()
        {
            #region ListNetworks-2

            var client = new AmazonWickrClient();
            var response = client.ListNetworks(new ListNetworksRequest
            {
                MaxResults = 10
            });

            List<Network> networks = response.Networks;

            #endregion
        }

        public void WickrListSecurityGroups()
        {
            #region ListSecurityGroups-1

            var client = new AmazonWickrClient();
            var response = client.ListSecurityGroups(new ListSecurityGroupsRequest
            {
                MaxResults = 10,
                NetworkId = "12345678",
                SortDirection = "ASC",
                SortFields = "name"
            });

            string nextToken = response.NextToken;
            List<SecurityGroup> securityGroups = response.SecurityGroups;

            #endregion
        }

        public void WickrListSecurityGroups()
        {
            #region ListSecurityGroups-2

            var client = new AmazonWickrClient();
            var response = client.ListSecurityGroups(new ListSecurityGroupsRequest
            {
                MaxResults = 10,
                NetworkId = "12345678"
            });

            List<SecurityGroup> securityGroups = response.SecurityGroups;

            #endregion
        }

        public void WickrListSecurityGroupUsers()
        {
            #region ListSecurityGroupUsers-1

            var client = new AmazonWickrClient();
            var response = client.ListSecurityGroupUsers(new ListSecurityGroupUsersRequest
            {
                GroupId = "abc12345",
                MaxResults = 10,
                NetworkId = "12345678",
                SortDirection = "ASC",
                SortFields = "username"
            });

            string nextToken = response.NextToken;
            List<User> users = response.Users;

            #endregion
        }

        public void WickrListUsers()
        {
            #region ListUsers-1

            var client = new AmazonWickrClient();
            var response = client.ListUsers(new ListUsersRequest
            {
                MaxResults = 20,
                NetworkId = "12345678",
                SortDirection = "ASC",
                SortFields = "username"
            });

            string nextToken = response.NextToken;
            List<User> users = response.Users;

            #endregion
        }

        public void WickrListUsers()
        {
            #region ListUsers-2

            var client = new AmazonWickrClient();
            var response = client.ListUsers(new ListUsersRequest
            {
                GroupId = "BCTY8Qhe",
                MaxResults = 10,
                NetworkId = "12345678",
                Status = 1
            });

            List<User> users = response.Users;

            #endregion
        }

        public void WickrListUsers()
        {
            #region ListUsers-3

            var client = new AmazonWickrClient();
            var response = client.ListUsers(new ListUsersRequest
            {
                NetworkId = "12345678"
            });

            List<User> users = response.Users;

            #endregion
        }

        public void WickrPutServerlessDataRetentionResources()
        {
            #region PutServerlessDataRetentionResources-1

            var client = new AmazonWickrClient();
            var response = client.PutServerlessDataRetentionResources(new PutServerlessDataRetentionResourcesRequest
            {
                KmsKeyArn = "arn:aws:kms:us-west-2:123456789012:key/abcdef01-2345-6789-abcd-ef0123456789",
                NetworkId = "12345678",
                PasswordRecoveryKmsKeyArn = "arn:aws:kms:us-west-2:123456789012:key/fedcba98-7654-3210-fedc-ba9876543210",
                S3BucketName = "wickr-dr-bucket-123456789012"
            });

            string message = response.Message;

            #endregion
        }

        public void WickrRegisterOidcConfig()
        {
            #region RegisterOidcConfig-1

            var client = new AmazonWickrClient();
            var response = client.RegisterOidcConfig(new RegisterOidcConfigRequest
            {
                CompanyId = "us-east-1-company123",
                Issuer = "https://login.example.com",
                NetworkId = "12345678",
                Scopes = "openid profile email",
                SsoTokenBufferMinutes = 5,
                UserId = "email"
            });

            string clientId = response.ClientId;
            string companyId = response.CompanyId;
            string issuer = response.Issuer;
            string redirectUrl = response.RedirectUrl;
            string scopes = response.Scopes;
            int? ssoTokenBufferMinutes = response.SsoTokenBufferMinutes;
            string userId = response.UserId;

            #endregion
        }

        public void WickrRegisterOidcConfig()
        {
            #region RegisterOidcConfig-2

            var client = new AmazonWickrClient();
            var response = client.RegisterOidcConfig(new RegisterOidcConfigRequest
            {
                CompanyId = "",
                Issuer = "https://login.example.com",
                NetworkId = "12345678",
                Scopes = "openid profile email"
            });


            #endregion
        }

        public void WickrRegisterOidcConfig()
        {
            #region RegisterOidcConfig-3

            var client = new AmazonWickrClient();
            var response = client.RegisterOidcConfig(new RegisterOidcConfigRequest
            {
                CompanyId = "invalid-company123",
                Issuer = "https://login.example.com",
                NetworkId = "12345678",
                Scopes = "openid profile email"
            });


            #endregion
        }

        public void WickrRegisterOidcConfigTest()
        {
            #region RegisterOidcConfigTest-1

            var client = new AmazonWickrClient();
            var response = client.RegisterOidcConfigTest(new RegisterOidcConfigTestRequest
            {
                Issuer = "https://login.example.com",
                NetworkId = "12345678",
                Scopes = "openid profile email"
            });

            string authorizationEndpoint = response.AuthorizationEndpoint;
            string issuer = response.Issuer;
            string tokenEndpoint = response.TokenEndpoint;
            string userinfoEndpoint = response.UserinfoEndpoint;

            #endregion
        }

        public void WickrRegisterOidcConfigTest()
        {
            #region RegisterOidcConfigTest-2

            var client = new AmazonWickrClient();
            var response = client.RegisterOidcConfigTest(new RegisterOidcConfigTestRequest
            {
                Issuer = "",
                NetworkId = "12345678",
                Scopes = "openid profile email"
            });


            #endregion
        }

        public void WickrRegisterOidcConfigTest()
        {
            #region RegisterOidcConfigTest-3

            var client = new AmazonWickrClient();
            var response = client.RegisterOidcConfigTest(new RegisterOidcConfigTestRequest
            {
                Issuer = "https://blocked-endpoint.com",
                NetworkId = "12345678",
                Scopes = "openid profile email"
            });


            #endregion
        }

        public void WickrRegisterOpentdfConfig()
        {
            #region RegisterOpentdfConfig-1

            var client = new AmazonWickrClient();
            var response = client.RegisterOpentdfConfig(new RegisterOpentdfConfigRequest
            {
                ClientId = "client123",
                ClientSecret = "secret456",
                Domain = "https://api.sample.com",
                NetworkId = "12345678",
                Provider = "virtru"
            });

            string clientId = response.ClientId;
            string clientSecret = response.ClientSecret;
            string domain = response.Domain;
            string provider = response.Provider;

            #endregion
        }

        public void WickrRegisterOpentdfConfig()
        {
            #region RegisterOpentdfConfig-2

            var client = new AmazonWickrClient();
            var response = client.RegisterOpentdfConfig(new RegisterOpentdfConfigRequest
            {
                ClientId = "client123",
                ClientSecret = "secret456",
                Domain = "https://api.sample.com",
                DryRun = true,
                NetworkId = "12345678",
                Provider = "virtru"
            });

            string clientId = response.ClientId;
            string clientSecret = response.ClientSecret;
            string domain = response.Domain;
            string provider = response.Provider;

            #endregion
        }

        public void WickrRegisterOpentdfConfig()
        {
            #region RegisterOpentdfConfig-3

            var client = new AmazonWickrClient();
            var response = client.RegisterOpentdfConfig(new RegisterOpentdfConfigRequest
            {
                ClientId = "client123",
                ClientSecret = "secret456",
                Domain = "https://api.sample.com",
                DryRun = true,
                NetworkId = "12345678",
                Provider = "virtru"
            });


            #endregion
        }

        public void WickrRegisterOpentdfConfig()
        {
            #region RegisterOpentdfConfig-4

            var client = new AmazonWickrClient();
            var response = client.RegisterOpentdfConfig(new RegisterOpentdfConfigRequest
            {
                ClientId = "client123",
                ClientSecret = "secret456",
                Domain = "https://api.sample.com",
                NetworkId = "12345678",
                Provider = "invalid provider"
            });


            #endregion
        }

        public void WickrRegisterOpentdfConfig()
        {
            #region RegisterOpentdfConfig-5

            var client = new AmazonWickrClient();
            var response = client.RegisterOpentdfConfig(new RegisterOpentdfConfigRequest
            {
                ClientId = "client123",
                ClientSecret = "secret456",
                Domain = "https://api.sample.com",
                NetworkId = "99999999",
                Provider = "virtru"
            });


            #endregion
        }

        public void WickrRegisterServerlessDataRetentionPortfolio()
        {
            #region RegisterServerlessDataRetentionPortfolio-1

            var client = new AmazonWickrClient();
            var response = client.RegisterServerlessDataRetentionPortfolio(new RegisterServerlessDataRetentionPortfolioRequest
            {
                NetworkId = "12345678"
            });

            string portfolioId = response.PortfolioId;

            #endregion
        }

        public void WickrStartServerlessDataRetentionBotDevice()
        {
            #region StartServerlessDataRetentionBotDevice-1

            var client = new AmazonWickrClient();
            var response = client.StartServerlessDataRetentionBotDevice(new StartServerlessDataRetentionBotDeviceRequest
            {
                NetworkId = "12345678"
            });

            string message = response.Message;

            #endregion
        }

        public void WickrStopDataRetentionBotDevice()
        {
            #region StopDataRetentionBotDevice-1

            var client = new AmazonWickrClient();
            var response = client.StopDataRetentionBotDevice(new StopDataRetentionBotDeviceRequest
            {
                DataRetentionType = "serverless",
                NetworkId = "12345678"
            });

            string message = response.Message;

            #endregion
        }

        public void WickrStopDataRetentionBotDevice()
        {
            #region StopDataRetentionBotDevice-2

            var client = new AmazonWickrClient();
            var response = client.StopDataRetentionBotDevice(new StopDataRetentionBotDeviceRequest
            {
                DataRetentionType = "dockerimage",
                NetworkId = "12345678"
            });

            string message = response.Message;

            #endregion
        }

        public void WickrUpdateBot()
        {
            #region UpdateBot-1

            var client = new AmazonWickrClient();
            var response = client.UpdateBot(new UpdateBotRequest
            {
                BotId = "98765",
                DisplayName = "Updated Support Bot",
                GroupId = "support_group",
                NetworkId = "12345678"
            });

            string message = response.Message;

            #endregion
        }

        public void WickrUpdateBot()
        {
            #region UpdateBot-2

            var client = new AmazonWickrClient();
            var response = client.UpdateBot(new UpdateBotRequest
            {
                BotId = "99999",
                DisplayName = "Updated Bot",
                NetworkId = "12345678"
            });


            #endregion
        }

        public void WickrUpdateDataRetention()
        {
            #region UpdateDataRetention-1

            var client = new AmazonWickrClient();
            var response = client.UpdateDataRetention(new UpdateDataRetentionRequest
            {
                ActionType = "ENABLE",
                NetworkId = "12345678"
            });

            string message = response.Message;

            #endregion
        }

        public void WickrUpdateDataRetention()
        {
            #region UpdateDataRetention-2

            var client = new AmazonWickrClient();
            var response = client.UpdateDataRetention(new UpdateDataRetentionRequest
            {
                ActionType = "DISABLE",
                NetworkId = "12345678"
            });

            string message = response.Message;

            #endregion
        }

        public void WickrUpdateDataRetention()
        {
            #region UpdateDataRetention-3

            var client = new AmazonWickrClient();
            var response = client.UpdateDataRetention(new UpdateDataRetentionRequest
            {
                ActionType = "PUBKEY_MSG_ACK",
                NetworkId = "12345678"
            });

            string message = response.Message;

            #endregion
        }

        public void WickrUpdateGuestUser()
        {
            #region UpdateGuestUser-1

            var client = new AmazonWickrClient();
            var response = client.UpdateGuestUser(new UpdateGuestUserRequest
            {
                Block = true,
                NetworkId = "12345678",
                UsernameHash = "032c36d5623781204592a69269ed9480d604484269c8a4c2d39528885a56470d"
            });

            string message = response.Message;

            #endregion
        }

        public void WickrUpdateGuestUser()
        {
            #region UpdateGuestUser-2

            var client = new AmazonWickrClient();
            var response = client.UpdateGuestUser(new UpdateGuestUserRequest
            {
                Block = false,
                NetworkId = "12345678",
                UsernameHash = "032c36d5623781204592a69269ed9480d604484269c8a4c2d39528885a56470d"
            });

            string message = response.Message;

            #endregion
        }

        public void WickrUpdateGuestUser()
        {
            #region UpdateGuestUser-3

            var client = new AmazonWickrClient();
            var response = client.UpdateGuestUser(new UpdateGuestUserRequest
            {
                Block = true,
                NetworkId = "12345678",
                UsernameHash = "032c36d5623781204592a69269ed9480d604484269c8a4c2d39528885a56470d"
            });


            #endregion
        }

        public void WickrUpdateNetwork()
        {
            #region UpdateNetwork-1

            var client = new AmazonWickrClient();
            var response = client.UpdateNetwork(new UpdateNetworkRequest
            {
                NetworkId = "12345678",
                NetworkName = "Updated Network Name"
            });

            string message = response.Message;

            #endregion
        }

        public void WickrUpdateNetwork()
        {
            #region UpdateNetwork-2

            var client = new AmazonWickrClient();
            var response = client.UpdateNetwork(new UpdateNetworkRequest
            {
                NetworkId = "12345678",
                NetworkName = "This name is way too long for a network"
            });


            #endregion
        }

        public void WickrUpdateNetwork()
        {
            #region UpdateNetwork-3

            var client = new AmazonWickrClient();
            var response = client.UpdateNetwork(new UpdateNetworkRequest
            {
                NetworkId = "99999999",
                NetworkName = "New Name"
            });


            #endregion
        }

        public void WickrUpdateNetworkSettings()
        {
            #region UpdateNetworkSettings-1

            var client = new AmazonWickrClient();
            var response = client.UpdateNetworkSettings(new UpdateNetworkSettingsRequest
            {
                NetworkId = "12345678",
                Settings = new NetworkSettings {
                    DataRetention = true,
                    EnableClientMetrics = true
                }
            });

            List<Setting> settings = response.Settings;

            #endregion
        }

        public void WickrUpdateNetworkSettings()
        {
            #region UpdateNetworkSettings-2

            var client = new AmazonWickrClient();
            var response = client.UpdateNetworkSettings(new UpdateNetworkSettingsRequest
            {
                NetworkId = "12345678",
                Settings = new NetworkSettings { EnableClientMetrics = false }
            });

            List<Setting> settings = response.Settings;

            #endregion
        }

        public void WickrUpdateNetworkSettings()
        {
            #region UpdateNetworkSettings-3

            var client = new AmazonWickrClient();
            var response = client.UpdateNetworkSettings(new UpdateNetworkSettingsRequest
            {
                NetworkId = "12345678",
                Settings = new NetworkSettings { EnableClientMetrics = true }
            });

            List<Setting> settings = response.Settings;

            #endregion
        }

        public void WickrUpdateNetworkSettings()
        {
            #region UpdateNetworkSettings-4

            var client = new AmazonWickrClient();
            var response = client.UpdateNetworkSettings(new UpdateNetworkSettingsRequest
            {
                NetworkId = "12345678",
                Settings = new NetworkSettings { EnableClientMetrics = false }
            });


            #endregion
        }

        public void WickrUpdateNetworkSettings()
        {
            #region UpdateNetworkSettings-5

            var client = new AmazonWickrClient();
            var response = client.UpdateNetworkSettings(new UpdateNetworkSettingsRequest
            {
                NetworkId = "99999999",
                Settings = new NetworkSettings { EnableClientMetrics = true }
            });


            #endregion
        }

        public void WickrUpdateNetworkSettings()
        {
            #region UpdateNetworkSettings-6

            var client = new AmazonWickrClient();
            var response = client.UpdateNetworkSettings(new UpdateNetworkSettingsRequest
            {
                NetworkId = "12345678",
                Settings = new NetworkSettings { DataRetention = true }
            });


            #endregion
        }

        public void WickrUpdateSecurityGroup()
        {
            #region UpdateSecurityGroup-1

            var client = new AmazonWickrClient();
            var response = client.UpdateSecurityGroup(new UpdateSecurityGroupRequest
            {
                GroupId = "abc12345",
                Name = "Updated Group Name",
                NetworkId = "12345678",
                SecurityGroupSettings = new SecurityGroupSettings { LockoutThreshold = 15 }
            });

            SecurityGroup securityGroup = response.SecurityGroup;

            #endregion
        }

        public void WickrUpdateSecurityGroup()
        {
            #region UpdateSecurityGroup-2

            var client = new AmazonWickrClient();
            var response = client.UpdateSecurityGroup(new UpdateSecurityGroupRequest
            {
                GroupId = "invalid99",
                Name = "New Name",
                NetworkId = "12345678"
            });


            #endregion
        }

        public void WickrUpdateUser()
        {
            #region UpdateUser-1

            var client = new AmazonWickrClient();
            var response = client.UpdateUser(new UpdateUserRequest
            {
                NetworkId = "12345678",
                UserDetails = new UpdateUserDetails {
                    FirstName = "Jonathan",
                    LastName = "Doe",
                    SecurityGroupIds = new List<string> {
                        "BCTY8Qhe",
                        "DEPT001"
                    },
                    Username = "john.doe@example.com"
                },
                UserId = "12345"
            });

            string firstName = response.FirstName;
            string lastName = response.LastName;
            int? modified = response.Modified;
            string networkId = response.NetworkId;
            List<string> securityGroupIds = response.SecurityGroupIds;
            int? status = response.Status;
            bool? suspended = response.Suspended;
            string userId = response.UserId;

            #endregion
        }

        public void WickrUpdateUser()
        {
            #region UpdateUser-2

            var client = new AmazonWickrClient();
            var response = client.UpdateUser(new UpdateUserRequest
            {
                NetworkId = "12345678",
                UserDetails = new UpdateUserDetails {
                    CodeValidation = true,
                    FirstName = "Jane",
                    InviteCode = "NEWINVITE789",
                    InviteCodeTtl = 14,
                    LastName = "Smith",
                    Username = "jane.smith@example.com"
                },
                UserId = "12345"
            });

            bool? codeValidation = response.CodeValidation;
            string firstName = response.FirstName;
            string inviteCode = response.InviteCode;
            int? inviteExpiration = response.InviteExpiration;
            string lastName = response.LastName;
            int? modified = response.Modified;
            string networkId = response.NetworkId;
            int? status = response.Status;
            bool? suspended = response.Suspended;
            string userId = response.UserId;

            #endregion
        }

        public void WickrUpdateUser()
        {
            #region UpdateUser-3

            var client = new AmazonWickrClient();
            var response = client.UpdateUser(new UpdateUserRequest
            {
                NetworkId = "12345678",
                UserDetails = new UpdateUserDetails {
                    FirstName = "Non",
                    LastName = "Existent",
                    Username = "nonexistent@example.com"
                },
                UserId = "99999"
            });


            #endregion
        }

        public void WickrUpdateUser()
        {
            #region UpdateUser-4

            var client = new AmazonWickrClient();
            var response = client.UpdateUser(new UpdateUserRequest
            {
                NetworkId = "12345678",
                UserDetails = new UpdateUserDetails {
                    FirstName = "John",
                    LastName = "Doe",
                    SecurityGroupIds = new List<string> {
                        "BCTY8Qhe"
                    },
                    Username = "john.doe@example.com"
                },
                UserId = "99999"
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
