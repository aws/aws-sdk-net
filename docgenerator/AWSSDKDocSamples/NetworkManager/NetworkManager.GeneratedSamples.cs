using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Amazon.NetworkManager;
using Amazon.NetworkManager.Model;

namespace AWSSDKDocSamples.Amazon.NetworkManager.Generated
{
    class NetworkManagerSamples : ISample
    {
        public void NetworkManagerAssociateNetworkScopePrincipal()
        {
            #region AssociateNetworkScopePrincipal-1

            var client = new AmazonNetworkManagerClient();
            var response = client.AssociateNetworkScopePrincipal(new AssociateNetworkScopePrincipalRequest
            {
                NetworkScopeId = "network-scope-0123456789abcdef0",
                Principal = "444455556666"
            });

            string networkScopeId = response.NetworkScopeId;
            string principal = response.Principal;
            List<string> principalRegions = response.PrincipalRegions;
            NetworkScopePrincipalState state = response.State;

            #endregion
        }

        public void NetworkManagerCreateNetworkScope()
        {
            #region CreateNetworkScope-1

            var client = new AmazonNetworkManagerClient();
            var response = client.CreateNetworkScope(new CreateNetworkScopeRequest
            {
                AccessMode = "ACCOUNTS",
                ClientToken = "a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                Name = "production-network",
                NetworkScopeRegions = new List<string> {
                    "us-east-1",
                    "us-west-2"
                }
            });

            NetworkScope networkScope = response.NetworkScope;

            #endregion
        }

        public void NetworkManagerCreateSseConnect()
        {
            #region CreateSseConnect-1

            var client = new AmazonNetworkManagerClient();
            var response = client.CreateSseConnect(new CreateSseConnectRequest
            {
                Description = "Branch internet egress",
                SseLicenseModel = "BRING_YOUR_OWN_LICENSE",
                SseRegions = new List<string> {
                    "aa-example-1",
                    "aa-example-2"
                },
                SseVendor = "PALO_ALTO",
                Tags = new List<Tag> {
                    new Tag {
                        Key = "Name",
                        Value = "branch-egress"
                    }
                }
            });

            SseConnect sseConnect = response.SseConnect;

            #endregion
        }

        public void NetworkManagerCreateSseConnectAttachment()
        {
            #region CreateSseConnectAttachment-1

            var client = new AmazonNetworkManagerClient();
            var response = client.CreateSseConnectAttachment(new CreateSseConnectAttachmentRequest
            {
                CoreNetworkId = "core-network-1234567890abcdef0",
                SseConnectArn = "arn:aws:networkmanager::111122223333:sse-connect/sse-connect-1234567890abcdef0"
            });

            SseConnectAttachment sseConnectAttachment = response.SseConnectAttachment;

            #endregion
        }

        public void NetworkManagerCreateSseConnectTransitGatewayAttachment()
        {
            #region CreateSseConnectTransitGatewayAttachment-1

            var client = new AmazonNetworkManagerClient();
            var response = client.CreateSseConnectTransitGatewayAttachment(new CreateSseConnectTransitGatewayAttachmentRequest
            {
                SseConnectId = "sse-connect-1234567890abcdef0",
                TransitGatewayArn = "arn:aws:ec2:aa-example-1:111122223333:transit-gateway/tgw-1234567890abcdef0"
            });

            SseConnectTransitGatewayAttachment sseConnectTransitGatewayAttachment = response.SseConnectTransitGatewayAttachment;

            #endregion
        }

        public void NetworkManagerDeleteNetworkScope()
        {
            #region DeleteNetworkScope-1

            var client = new AmazonNetworkManagerClient();
            var response = client.DeleteNetworkScope(new DeleteNetworkScopeRequest
            {
                NetworkScopeId = "network-scope-0123456789abcdef0"
            });

            NetworkScope networkScope = response.NetworkScope;

            #endregion
        }

        public void NetworkManagerDeleteSseConnect()
        {
            #region DeleteSseConnect-1

            var client = new AmazonNetworkManagerClient();
            var response = client.DeleteSseConnect(new DeleteSseConnectRequest
            {
                SseConnectId = "sse-connect-1234567890abcdef0"
            });

            SseConnect sseConnect = response.SseConnect;

            #endregion
        }

        public void NetworkManagerDeleteSseConnectTransitGatewayAttachment()
        {
            #region DeleteSseConnectTransitGatewayAttachment-1

            var client = new AmazonNetworkManagerClient();
            var response = client.DeleteSseConnectTransitGatewayAttachment(new DeleteSseConnectTransitGatewayAttachmentRequest
            {
                SseConnectTransitGatewayAttachmentId = "sse-connect-tgw-attach-1234567890abcdef0"
            });

            SseConnectTransitGatewayAttachment sseConnectTransitGatewayAttachment = response.SseConnectTransitGatewayAttachment;

            #endregion
        }

        public void NetworkManagerDisassociateNetworkScopePrincipal()
        {
            #region DisassociateNetworkScopePrincipal-1

            var client = new AmazonNetworkManagerClient();
            var response = client.DisassociateNetworkScopePrincipal(new DisassociateNetworkScopePrincipalRequest
            {
                NetworkScopeId = "network-scope-0123456789abcdef0",
                Principal = "444455556666"
            });

            string networkScopeId = response.NetworkScopeId;
            string principal = response.Principal;
            NetworkScopePrincipalState state = response.State;

            #endregion
        }

        public void NetworkManagerGetNetworkScope()
        {
            #region GetNetworkScope-1

            var client = new AmazonNetworkManagerClient();
            var response = client.GetNetworkScope(new GetNetworkScopeRequest
            {
                NetworkScopeId = "network-scope-0123456789abcdef0"
            });

            NetworkScope networkScope = response.NetworkScope;

            #endregion
        }

        public void NetworkManagerGetSseConnect()
        {
            #region GetSseConnect-1

            var client = new AmazonNetworkManagerClient();
            var response = client.GetSseConnect(new GetSseConnectRequest
            {
                SseConnectId = "sse-connect-1234567890abcdef0"
            });

            SseConnect sseConnect = response.SseConnect;

            #endregion
        }

        public void NetworkManagerGetSseConnectAttachment()
        {
            #region GetSseConnectAttachment-1

            var client = new AmazonNetworkManagerClient();
            var response = client.GetSseConnectAttachment(new GetSseConnectAttachmentRequest
            {
                AttachmentId = "attachment-1234567890abcdef0"
            });

            SseConnectAttachment sseConnectAttachment = response.SseConnectAttachment;

            #endregion
        }

        public void NetworkManagerGetSseConnectRoutes()
        {
            #region GetSseConnectRoutes-1

            var client = new AmazonNetworkManagerClient();
            var response = client.GetSseConnectRoutes(new GetSseConnectRoutesRequest
            {
                RegionName = "aa-example-1",
                SseConnectId = "sse-connect-1234567890abcdef0"
            });

            List<SseConnectRoute> routes = response.Routes;

            #endregion
        }

        public void NetworkManagerGetSseConnectTransitGatewayAttachment()
        {
            #region GetSseConnectTransitGatewayAttachment-1

            var client = new AmazonNetworkManagerClient();
            var response = client.GetSseConnectTransitGatewayAttachment(new GetSseConnectTransitGatewayAttachmentRequest
            {
                SseConnectTransitGatewayAttachmentId = "sse-connect-tgw-attach-1234567890abcdef0"
            });

            SseConnectTransitGatewayAttachment sseConnectTransitGatewayAttachment = response.SseConnectTransitGatewayAttachment;

            #endregion
        }

        public void NetworkManagerListCoreNetworkDryRunRoutes()
        {
            #region ListCoreNetworkDryRunRoutes-1

            var client = new AmazonNetworkManagerClient();
            var response = client.ListCoreNetworkDryRunRoutes(new ListCoreNetworkDryRunRoutesRequest
            {
                CoreNetworkId = "core-network-0123456789abcdef0",
                DryRunChangeStates = new List<string> {
                    "ADDED"
                },
                EdgeLocation = "aa-example-1",
                MaxResults = 10,
                PolicyVersionId = 2,
                SegmentName = "prod"
            });

            List<NetworkRoute> networkRoutes = response.NetworkRoutes;

            #endregion
        }

        public void NetworkManagerListNetworkScopePrincipals()
        {
            #region ListNetworkScopePrincipals-1

            var client = new AmazonNetworkManagerClient();
            var response = client.ListNetworkScopePrincipals(new ListNetworkScopePrincipalsRequest
            {
                MaxResults = 10,
                NetworkScopeId = "network-scope-0123456789abcdef0"
            });

            List<NetworkScopePrincipal> networkScopePrincipals = response.NetworkScopePrincipals;

            #endregion
        }

        public void NetworkManagerListNetworkScopes()
        {
            #region ListNetworkScopes-1

            var client = new AmazonNetworkManagerClient();
            var response = client.ListNetworkScopes(new ListNetworkScopesRequest
            {
                MaxResults = 10
            });

            List<NetworkScopeSummary> networkScopes = response.NetworkScopes;

            #endregion
        }

        public void NetworkManagerListSseConnects()
        {
            #region ListSseConnects-1

            var client = new AmazonNetworkManagerClient();
            var response = client.ListSseConnects(new ListSseConnectsRequest
            {
            });

            List<SseConnect> sseConnects = response.SseConnects;

            #endregion
        }

        public void NetworkManagerListSseConnectTransitGatewayAttachments()
        {
            #region ListSseConnectTransitGatewayAttachments-1

            var client = new AmazonNetworkManagerClient();
            var response = client.ListSseConnectTransitGatewayAttachments(new ListSseConnectTransitGatewayAttachmentsRequest
            {
                SseConnectId = "sse-connect-1234567890abcdef0"
            });

            List<SseConnectTransitGatewayAttachment> sseConnectTransitGatewayAttachments = response.SseConnectTransitGatewayAttachments;

            #endregion
        }

        public void NetworkManagerListSSERegions()
        {
            #region ListSSERegions-1

            var client = new AmazonNetworkManagerClient();
            var response = client.ListSSERegions(new ListSSERegionsRequest
            {
                SseVendor = "PALO_ALTO"
            });

            List<string> regions = response.Regions;

            #endregion
        }

        public void NetworkManagerStartCoreNetworkPolicyDryRun()
        {
            #region StartCoreNetworkPolicyDryRun-1

            var client = new AmazonNetworkManagerClient();
            var response = client.StartCoreNetworkPolicyDryRun(new StartCoreNetworkPolicyDryRunRequest
            {
                ClientToken = "a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                CoreNetworkId = "core-network-0123456789abcdef0",
                PolicyVersionId = 2
            });

            string coreNetworkId = response.CoreNetworkId;
            DryRunState dryRunState = response.DryRunState;
            int? policyVersionId = response.PolicyVersionId;

            #endregion
        }

        public void NetworkManagerUpdateNetworkScope()
        {
            #region UpdateNetworkScope-1

            var client = new AmazonNetworkManagerClient();
            var response = client.UpdateNetworkScope(new UpdateNetworkScopeRequest
            {
                NetworkScopeId = "network-scope-0123456789abcdef0",
                NetworkScopeRegions = new List<string> {
                    "us-east-1",
                    "us-west-2",
                    "eu-west-1"
                }
            });

            NetworkScope networkScope = response.NetworkScope;

            #endregion
        }

        public void NetworkManagerUpdateSseConnect()
        {
            #region UpdateSseConnect-1

            var client = new AmazonNetworkManagerClient();
            var response = client.UpdateSseConnect(new UpdateSseConnectRequest
            {
                SseConnectId = "sse-connect-1234567890abcdef0",
                SseRegions = new List<string> {
                    "aa-example-1",
                    "aa-example-2",
                    "aa-example-3"
                }
            });

            SseConnect sseConnect = response.SseConnect;

            #endregion
        }

        #region ISample Members
        public virtual void Run()
        {
        }
        #endregion
    }
}
