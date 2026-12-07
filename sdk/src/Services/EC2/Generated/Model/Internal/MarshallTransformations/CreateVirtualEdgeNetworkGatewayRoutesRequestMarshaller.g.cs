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
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Amazon.Runtime;
using Amazon.Runtime.Internal;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;

using Amazon.EC2.Model;
#pragma warning disable CS0612,CS0618

namespace Amazon.EC2.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// CreateVirtualEdgeNetworkGatewayRoutes Request Marshaller
    /// </summary>
    public partial class CreateVirtualEdgeNetworkGatewayRoutesRequestMarshaller : IMarshaller<IRequest, CreateVirtualEdgeNetworkGatewayRoutesRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((CreateVirtualEdgeNetworkGatewayRoutesRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(CreateVirtualEdgeNetworkGatewayRoutesRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.EC2");
            request.HttpMethod = "POST";
            request.Parameters.Add("Action", "CreateVirtualEdgeNetworkGatewayRoutes");
            request.Parameters.Add("Version", "2016-11-15");

            if (publicRequest.IsSetDryRun())
            {
                request.Parameters.Add("DryRun", StringUtils.FromBool(publicRequest.DryRun.Value));
            }
            if (publicRequest.IsSetRoutes())
            {
                if (publicRequest.Routes.Count == 0)
                {
                    request.Parameters.Add("Route", "");
                }
                else
                {
                    int index0 = 1;
                    foreach (var item0 in publicRequest.Routes)
                    {
                        if (item0.IsSetIpv4DestinationCidrBlock())
                        {
                            request.Parameters.Add("Route" + "." + index0 + ".Ipv4DestinationCidrBlock", StringUtils.FromString(item0.Ipv4DestinationCidrBlock));
                        }
                        if (item0.IsSetIpv6DestinationCidrBlock())
                        {
                            request.Parameters.Add("Route" + "." + index0 + ".Ipv6DestinationCidrBlock", StringUtils.FromString(item0.Ipv6DestinationCidrBlock));
                        }
                        if (item0.IsSetReachabilityScopes())
                        {
                            if (item0.ReachabilityScopes.Count == 0)
                            {
                                request.Parameters.Add("Route" + "." + index0 + ".ReachabilityScope", "");
                            }
                            else
                            {
                                int index1 = 1;
                                foreach (var item1 in item0.ReachabilityScopes)
                                {
                                    request.Parameters.Add("Route" + "." + index0 + ".ReachabilityScope" + "." + index1, StringUtils.FromString(item1));
                                    index1++;
                                }
                            }
                        }
                        if (item0.IsSetRoutePreference())
                        {
                            request.Parameters.Add("Route" + "." + index0 + ".RoutePreference", StringUtils.FromInt(item0.RoutePreference.Value));
                        }
                        if (item0.IsSetTargetType())
                        {
                            request.Parameters.Add("Route" + "." + index0 + ".TargetType", StringUtils.FromString(item0.TargetType));
                        }
                        if (item0.IsSetTargets())
                        {
                            if (item0.Targets.Count == 0)
                            {
                                request.Parameters.Add("Route" + "." + index0 + ".Target", "");
                            }
                            else
                            {
                                int index1 = 1;
                                foreach (var item1 in item0.Targets)
                                {
                                    if (item1.IsSetIpv4Address())
                                    {
                                        request.Parameters.Add("Route" + "." + index0 + ".Target" + "." + index1 + ".Ipv4Address", StringUtils.FromString(item1.Ipv4Address));
                                    }
                                    if (item1.IsSetIpv6Address())
                                    {
                                        request.Parameters.Add("Route" + "." + index0 + ".Target" + "." + index1 + ".Ipv6Address", StringUtils.FromString(item1.Ipv6Address));
                                    }
                                    if (item1.IsSetSecondaryInterfaceId())
                                    {
                                        request.Parameters.Add("Route" + "." + index0 + ".Target" + "." + index1 + ".SecondaryInterfaceId", StringUtils.FromString(item1.SecondaryInterfaceId));
                                    }
                                    if (item1.IsSetSecondarySubnetId())
                                    {
                                        request.Parameters.Add("Route" + "." + index0 + ".Target" + "." + index1 + ".SecondarySubnetId", StringUtils.FromString(item1.SecondarySubnetId));
                                    }
                                    if (item1.IsSetWeight())
                                    {
                                        request.Parameters.Add("Route" + "." + index0 + ".Target" + "." + index1 + ".Weight", StringUtils.FromInt(item1.Weight.Value));
                                    }
                                    index1++;
                                }
                            }
                        }
                        index0++;
                    }
                }
            }
            if (publicRequest.IsSetVirtualEdgeNetworkGatewayRouteTableId())
            {
                request.Parameters.Add("VirtualEdgeNetworkGatewayRouteTableId", StringUtils.FromString(publicRequest.VirtualEdgeNetworkGatewayRouteTableId));
            }

#if !NETFRAMEWORK
            request.ContentStream = Amazon.Util.AWSSDKUtils.WriteParametersToPooledStream(request);
#else
            request.Content = Amazon.Util.AWSSDKUtils.GetRequestPayloadBytes(request);
#endif

            return request;
        }

        private static readonly CreateVirtualEdgeNetworkGatewayRoutesRequestMarshaller _instance = new();

        internal static CreateVirtualEdgeNetworkGatewayRoutesRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static CreateVirtualEdgeNetworkGatewayRoutesRequestMarshaller Instance => _instance;
    }
}
