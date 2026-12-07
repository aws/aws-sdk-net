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
    /// CreateVirtualEdgeNetworkGatewayAllowedAdvertisement Request Marshaller
    /// </summary>
    public partial class CreateVirtualEdgeNetworkGatewayAllowedAdvertisementRequestMarshaller : IMarshaller<IRequest, CreateVirtualEdgeNetworkGatewayAllowedAdvertisementRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((CreateVirtualEdgeNetworkGatewayAllowedAdvertisementRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(CreateVirtualEdgeNetworkGatewayAllowedAdvertisementRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.EC2");
            request.HttpMethod = "POST";
            request.Parameters.Add("Action", "CreateVirtualEdgeNetworkGatewayAllowedAdvertisement");
            request.Parameters.Add("Version", "2016-11-15");

            if (publicRequest.IsSetDryRun())
            {
                request.Parameters.Add("DryRun", StringUtils.FromBool(publicRequest.DryRun.Value));
            }
            if (publicRequest.IsSetIpamPoolId())
            {
                request.Parameters.Add("IpamPoolId", StringUtils.FromString(publicRequest.IpamPoolId));
            }
            if (publicRequest.IsSetIpv4CidrBlock())
            {
                request.Parameters.Add("Ipv4CidrBlock", StringUtils.FromString(publicRequest.Ipv4CidrBlock));
            }
            if (publicRequest.IsSetIpv4NetmaskLength())
            {
                request.Parameters.Add("Ipv4NetmaskLength", StringUtils.FromInt(publicRequest.Ipv4NetmaskLength.Value));
            }
            if (publicRequest.IsSetIpv6CidrBlock())
            {
                request.Parameters.Add("Ipv6CidrBlock", StringUtils.FromString(publicRequest.Ipv6CidrBlock));
            }
            if (publicRequest.IsSetIpv6NetmaskLength())
            {
                request.Parameters.Add("Ipv6NetmaskLength", StringUtils.FromInt(publicRequest.Ipv6NetmaskLength.Value));
            }
            if (publicRequest.IsSetTypes())
            {
                if (publicRequest.Types.Count == 0)
                {
                    request.Parameters.Add("Type", "");
                }
                else
                {
                    int index0 = 1;
                    foreach (var item0 in publicRequest.Types)
                    {
                        request.Parameters.Add("Type" + "." + index0, StringUtils.FromString(item0));
                        index0++;
                    }
                }
            }
            if (publicRequest.IsSetVirtualEdgeNetworkGatewayId())
            {
                request.Parameters.Add("VirtualEdgeNetworkGatewayId", StringUtils.FromString(publicRequest.VirtualEdgeNetworkGatewayId));
            }

#if !NETFRAMEWORK
            request.ContentStream = Amazon.Util.AWSSDKUtils.WriteParametersToPooledStream(request);
#else
            request.Content = Amazon.Util.AWSSDKUtils.GetRequestPayloadBytes(request);
#endif

            return request;
        }

        private static readonly CreateVirtualEdgeNetworkGatewayAllowedAdvertisementRequestMarshaller _instance = new();

        internal static CreateVirtualEdgeNetworkGatewayAllowedAdvertisementRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static CreateVirtualEdgeNetworkGatewayAllowedAdvertisementRequestMarshaller Instance => _instance;
    }
}
