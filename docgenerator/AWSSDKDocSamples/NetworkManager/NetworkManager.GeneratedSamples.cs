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
