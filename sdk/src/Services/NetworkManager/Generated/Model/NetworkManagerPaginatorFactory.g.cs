/*
 * Copyright Amazon.com, Inc. or its affiliates. All Rights Reserved.
 * 
 * Licensed under the Apache License, Version 2.0 (the "License").
 * You may not use this file except in compliance with the License.
 * A copy of the License is located at
 * 
 *  http://aws.amazon.com/apache2.0
 * 
 * or in the "license" file accompanying this file. This file is distributed
 * on an "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either
 * express or implied. See the License for the specific language governing
 * permissions and limitations under the License.
 */

/*
 * Do not modify this file. This file is generated from the smithy.json service model.
 */
#pragma warning disable CS0612,CS0618

namespace Amazon.NetworkManager.Model
{
    /// <summary>
    /// Paginators for the NetworkManager service
    /// </summary>
    public class NetworkManagerPaginatorFactory : INetworkManagerPaginatorFactory
    {
        private readonly IAmazonNetworkManager client;

        internal NetworkManagerPaginatorFactory(IAmazonNetworkManager client)
        {
            this.client = client;
        }

        /// <summary>
        /// Paginator for DescribeGlobalNetworks operation
        /// </summary>
        public IDescribeGlobalNetworksPaginator DescribeGlobalNetworks(DescribeGlobalNetworksRequest request)
        {
            return new DescribeGlobalNetworksPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for GetConnectPeerAssociations operation
        /// </summary>
        public IGetConnectPeerAssociationsPaginator GetConnectPeerAssociations(GetConnectPeerAssociationsRequest request)
        {
            return new GetConnectPeerAssociationsPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for GetConnections operation
        /// </summary>
        public IGetConnectionsPaginator GetConnections(GetConnectionsRequest request)
        {
            return new GetConnectionsPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for GetCoreNetworkChangeEvents operation
        /// </summary>
        public IGetCoreNetworkChangeEventsPaginator GetCoreNetworkChangeEvents(GetCoreNetworkChangeEventsRequest request)
        {
            return new GetCoreNetworkChangeEventsPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for GetCoreNetworkChangeSet operation
        /// </summary>
        public IGetCoreNetworkChangeSetPaginator GetCoreNetworkChangeSet(GetCoreNetworkChangeSetRequest request)
        {
            return new GetCoreNetworkChangeSetPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for GetCustomerGatewayAssociations operation
        /// </summary>
        public IGetCustomerGatewayAssociationsPaginator GetCustomerGatewayAssociations(GetCustomerGatewayAssociationsRequest request)
        {
            return new GetCustomerGatewayAssociationsPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for GetDevices operation
        /// </summary>
        public IGetDevicesPaginator GetDevices(GetDevicesRequest request)
        {
            return new GetDevicesPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for GetLinkAssociations operation
        /// </summary>
        public IGetLinkAssociationsPaginator GetLinkAssociations(GetLinkAssociationsRequest request)
        {
            return new GetLinkAssociationsPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for GetLinks operation
        /// </summary>
        public IGetLinksPaginator GetLinks(GetLinksRequest request)
        {
            return new GetLinksPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for GetNetworkResourceCounts operation
        /// </summary>
        public IGetNetworkResourceCountsPaginator GetNetworkResourceCounts(GetNetworkResourceCountsRequest request)
        {
            return new GetNetworkResourceCountsPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for GetNetworkResourceRelationships operation
        /// </summary>
        public IGetNetworkResourceRelationshipsPaginator GetNetworkResourceRelationships(GetNetworkResourceRelationshipsRequest request)
        {
            return new GetNetworkResourceRelationshipsPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for GetNetworkResources operation
        /// </summary>
        public IGetNetworkResourcesPaginator GetNetworkResources(GetNetworkResourcesRequest request)
        {
            return new GetNetworkResourcesPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for GetNetworkRoutes operation
        /// </summary>
        public IGetNetworkRoutesPaginator GetNetworkRoutes(GetNetworkRoutesRequest request)
        {
            return new GetNetworkRoutesPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for GetNetworkTelemetry operation
        /// </summary>
        public IGetNetworkTelemetryPaginator GetNetworkTelemetry(GetNetworkTelemetryRequest request)
        {
            return new GetNetworkTelemetryPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for GetSites operation
        /// </summary>
        public IGetSitesPaginator GetSites(GetSitesRequest request)
        {
            return new GetSitesPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for GetSseConnectRoutes operation
        /// </summary>
        public IGetSseConnectRoutesPaginator GetSseConnectRoutes(GetSseConnectRoutesRequest request)
        {
            return new GetSseConnectRoutesPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for GetTransitGatewayConnectPeerAssociations operation
        /// </summary>
        public IGetTransitGatewayConnectPeerAssociationsPaginator GetTransitGatewayConnectPeerAssociations(GetTransitGatewayConnectPeerAssociationsRequest request)
        {
            return new GetTransitGatewayConnectPeerAssociationsPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for GetTransitGatewayRegistrations operation
        /// </summary>
        public IGetTransitGatewayRegistrationsPaginator GetTransitGatewayRegistrations(GetTransitGatewayRegistrationsRequest request)
        {
            return new GetTransitGatewayRegistrationsPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListAttachmentNatConfigurations operation
        /// </summary>
        public IListAttachmentNatConfigurationsPaginator ListAttachmentNatConfigurations(ListAttachmentNatConfigurationsRequest request)
        {
            return new ListAttachmentNatConfigurationsPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListAttachmentRoutingPolicyAssociations operation
        /// </summary>
        public IListAttachmentRoutingPolicyAssociationsPaginator ListAttachmentRoutingPolicyAssociations(ListAttachmentRoutingPolicyAssociationsRequest request)
        {
            return new ListAttachmentRoutingPolicyAssociationsPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListAttachments operation
        /// </summary>
        public IListAttachmentsPaginator ListAttachments(ListAttachmentsRequest request)
        {
            return new ListAttachmentsPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListConnectPeers operation
        /// </summary>
        public IListConnectPeersPaginator ListConnectPeers(ListConnectPeersRequest request)
        {
            return new ListConnectPeersPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListContextChanges operation
        /// </summary>
        public IListContextChangesPaginator ListContextChanges(ListContextChangesRequest request)
        {
            return new ListContextChangesPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListContextStoreAssociations operation
        /// </summary>
        public IListContextStoreAssociationsPaginator ListContextStoreAssociations(ListContextStoreAssociationsRequest request)
        {
            return new ListContextStoreAssociationsPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListContextStores operation
        /// </summary>
        public IListContextStoresPaginator ListContextStores(ListContextStoresRequest request)
        {
            return new ListContextStoresPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListContexts operation
        /// </summary>
        public IListContextsPaginator ListContexts(ListContextsRequest request)
        {
            return new ListContextsPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListCoreNetworkDryRunRoutes operation
        /// </summary>
        public IListCoreNetworkDryRunRoutesPaginator ListCoreNetworkDryRunRoutes(ListCoreNetworkDryRunRoutesRequest request)
        {
            return new ListCoreNetworkDryRunRoutesPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListCoreNetworkPolicyVersions operation
        /// </summary>
        public IListCoreNetworkPolicyVersionsPaginator ListCoreNetworkPolicyVersions(ListCoreNetworkPolicyVersionsRequest request)
        {
            return new ListCoreNetworkPolicyVersionsPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListCoreNetworkPrefixListAssociations operation
        /// </summary>
        public IListCoreNetworkPrefixListAssociationsPaginator ListCoreNetworkPrefixListAssociations(ListCoreNetworkPrefixListAssociationsRequest request)
        {
            return new ListCoreNetworkPrefixListAssociationsPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListCoreNetworkRoutingInformation operation
        /// </summary>
        public IListCoreNetworkRoutingInformationPaginator ListCoreNetworkRoutingInformation(ListCoreNetworkRoutingInformationRequest request)
        {
            return new ListCoreNetworkRoutingInformationPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListCoreNetworks operation
        /// </summary>
        public IListCoreNetworksPaginator ListCoreNetworks(ListCoreNetworksRequest request)
        {
            return new ListCoreNetworksPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListNetworkScopePrincipals operation
        /// </summary>
        public IListNetworkScopePrincipalsPaginator ListNetworkScopePrincipals(ListNetworkScopePrincipalsRequest request)
        {
            return new ListNetworkScopePrincipalsPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListNetworkScopes operation
        /// </summary>
        public IListNetworkScopesPaginator ListNetworkScopes(ListNetworkScopesRequest request)
        {
            return new ListNetworkScopesPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListPeerings operation
        /// </summary>
        public IListPeeringsPaginator ListPeerings(ListPeeringsRequest request)
        {
            return new ListPeeringsPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListSSERegions operation
        /// </summary>
        public IListSSERegionsPaginator ListSSERegions(ListSSERegionsRequest request)
        {
            return new ListSSERegionsPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListSseConnectTransitGatewayAttachments operation
        /// </summary>
        public IListSseConnectTransitGatewayAttachmentsPaginator ListSseConnectTransitGatewayAttachments(ListSseConnectTransitGatewayAttachmentsRequest request)
        {
            return new ListSseConnectTransitGatewayAttachmentsPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListSseConnects operation
        /// </summary>
        public IListSseConnectsPaginator ListSseConnects(ListSseConnectsRequest request)
        {
            return new ListSseConnectsPaginator(this.client, request);
        }
    }
}
