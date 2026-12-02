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
using System.Linq;
using System.Collections.Generic;
using Amazon.NetworkManager.Model;
using Amazon.Runtime;
using Amazon.Runtime.Internal;
using Amazon.Runtime.Endpoints;
using Amazon.Util;
using Amazon.NetworkManager.Endpoints;

#pragma warning disable 1591

namespace Amazon.NetworkManager.Internal
{
    /// <summary>
    /// AWS Network Manager endpoint resolver.
    /// <para />
    /// Custom <see cref="PipelineHandler"/> responsible for resolving endpoint and setting authentication parameters for NetworkManager service requests.
    /// <para />
    /// Collects values for <see cref="NetworkManagerEndpointParameters"/> and then tries to resolve endpoint by calling
    /// <c>ResolveEndpoint</c> method on <see cref="GlobalEndpoints.Provider"/> if present, otherwise uses <see cref="AmazonNetworkManagerEndpointProvider"/>.
    /// <para />
    /// Responsible for setting authentication and HTTP headers provided by resolved endpoint.
    /// </summary>
    public class AmazonNetworkManagerEndpointResolver : BaseEndpointResolver
    {
        protected override void ServiceSpecificHandler(IExecutionContext executionContext, EndpointParameters parameters)
        {
            InjectHostPrefix(executionContext.RequestContext);
        }

        protected override EndpointParameters MapEndpointsParameters(IRequestContext requestContext)
        {
            var config = (AmazonNetworkManagerConfig)requestContext.ClientConfig;
            var result = new NetworkManagerEndpointParameters();
            result.Region = requestContext.Request.AlternateEndpoint?.SystemName ?? config.RegionEndpoint?.SystemName;
            result.UseDualStack = config.UseDualstackEndpoint;
            result.UseFIPS = config.UseFIPSEndpoint;
            result.Endpoint = config.ServiceURL;

            // The region needs to be determined from the ServiceURL if not set.
            var regionEndpoint = config.RegionEndpoint;
            if (regionEndpoint == null && !string.IsNullOrEmpty(config.ServiceURL))
            {
                // Use the specified signing region if it was provided alongside a custom ServiceURL
                if (!string.IsNullOrEmpty(config.AuthenticationRegion))
                {
                    result.Region = config.AuthenticationRegion;
                }
                else // try to extract a region from the custom ServiceURL
                {
                    var regionName = AWSSDKUtils.DetermineRegion(config.ServiceURL);
                    result.Region = RegionEndpoint.GetBySystemName(regionName).SystemName;
                }
            }

            // To support legacy endpoint overriding rules in the endpoints.json
            if (result.Region == "us-east-1-regional")
            {
                result.Region = "us-east-1";
            }

            // Use AlternateEndpoint region override if set
            if (requestContext.Request.AlternateEndpoint != null)
            {
                result.Region = requestContext.Request.AlternateEndpoint.SystemName;
            }

            // Assign staticContextParams and contextParam per operation
            if (requestContext.RequestName == "AssociateNetworkScopePrincipalRequest")
            {
                result.NetworkAgentRegional = true;
                return result;
            }
            if (requestContext.RequestName == "CreateNetworkScopeRequest")
            {
                result.NetworkAgentRegional = true;
                return result;
            }
            if (requestContext.RequestName == "DeleteNetworkScopeRequest")
            {
                result.NetworkAgentRegional = true;
                return result;
            }
            if (requestContext.RequestName == "DisassociateNetworkScopePrincipalRequest")
            {
                result.NetworkAgentRegional = true;
                return result;
            }
            if (requestContext.RequestName == "GetNetworkScopeRequest")
            {
                result.NetworkAgentRegional = true;
                return result;
            }
            if (requestContext.RequestName == "ListNetworkScopePrincipalsRequest")
            {
                result.NetworkAgentRegional = true;
                return result;
            }
            if (requestContext.RequestName == "ListNetworkScopesRequest")
            {
                result.NetworkAgentRegional = true;
                return result;
            }
            if (requestContext.RequestName == "ListTagsForResourceRequest")
            {
                result.OperationType = "TAGGING";
                var request = (ListTagsForResourceRequest)requestContext.OriginalRequest;
                result.ResourceARN = request.ResourceArn;
                return result;
            }
            if (requestContext.RequestName == "TagResourceRequest")
            {
                result.OperationType = "TAGGING";
                var request = (TagResourceRequest)requestContext.OriginalRequest;
                result.ResourceARN = request.ResourceArn;
                return result;
            }
            if (requestContext.RequestName == "UntagResourceRequest")
            {
                result.OperationType = "TAGGING";
                var request = (UntagResourceRequest)requestContext.OriginalRequest;
                result.ResourceARN = request.ResourceArn;
                return result;
            }
            if (requestContext.RequestName == "UpdateNetworkScopeRequest")
            {
                result.NetworkAgentRegional = true;
                return result;
            }

            return result;
        }
    }
}
