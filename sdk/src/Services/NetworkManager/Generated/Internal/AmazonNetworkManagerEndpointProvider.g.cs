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
using Amazon.Runtime;
using Amazon.Runtime.Endpoints;
using static Amazon.Runtime.Internal.Endpoints.StandardLibrary.Fn;
using Amazon.Runtime.Internal.Endpoints;
using Amazon.Runtime.Internal.Endpoints.StandardLibrary;
using Amazon.NetworkManager.Endpoints;

namespace Amazon.NetworkManager.Internal
{
    /// <summary>
    /// AWS Network Manager endpoint provider.
    /// <para />
    /// Resolves endpoint for given set of <see cref="NetworkManagerEndpointParameters"/>.
    /// Can throw <see cref="AmazonClientException"/> if endpoint resolution is unsuccessful.
    /// </summary>
    public class AmazonNetworkManagerEndpointProvider : IEndpointProvider, IBddConditionEvaluator<AmazonNetworkManagerEndpointProvider.Context>
    {
        private sealed class Context
        {
            public NetworkManagerEndpointParameters Parameters { get; }
            public global::Amazon.Runtime.Internal.Endpoints.StandardLibrary.Partition PartitionResult { get; set; }
            public global::Amazon.Runtime.Internal.Endpoints.StandardLibrary.Arn Arn { get; set; }
            public string ResourceType { get; set; }

            public Context(NetworkManagerEndpointParameters parameters)
            {
                Parameters = parameters;
            }
        }

        private static readonly int[] Nodes = BddNodeDecoder.Decode("/////wAAAAH/////AAAAAAAAACIAAAADAAAAAQAAAAQF9eEVAAAAAgAAAAUF9eEVAAAAAwAAABsAAAAGAAAABAAAAAcAAAANAAAABQAAAAgAAAANAAAABgAAAAkAAAANAAAABwAAAAoAAAANAAAACAAAAAsAAAANAAAACQAAAAwAAAANAAAACgAAABsAAAANAAAADAAAABQAAAAOAAAADgAAABEAAAAPAAAAEAX14RAAAAAQAAAAEQX14RQF9eEOAAAADwAAABIF9eEFAAAAEAX14Q8AAAATAAAAEQX14RIF9eENAAAADQAAABUF9eEGAAAADgAAABgAAAAWAAAAEAX14RAAAAAXAAAAEQX14RMF9eEMAAAADwAAABkF9eEFAAAAEAX14Q8AAAAaAAAAEQX14REF9eELAAAACwAAABwF9eEKAAAADAAAAB8AAAAdAAAADgAAAB4F9eEJAAAADwX14QgF9eEFAAAADQAAACAF9eEGAAAADgAAACEF9eEHAAAADwX14QQF9eEFAAAADAX14QEAAAAjAAAADgX14QIF9eED");
        private const int Root = 2;
        private static readonly EndpointAuthScheme[] AuthSchemes1 = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", "networkmanager", "us-gov-west-1", null, null) };
        private static readonly EndpointAuthScheme[] AuthSchemes2 = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", "networkmanager", "us-west-2", null, null) };

        /// <summary>
        /// Resolves the endpoint for NetworkManagerEndpointParameters.
        /// </summary>
        public Endpoint ResolveEndpoint(EndpointParameters parameters)
        {
            if (parameters == null)
            {
                throw new ArgumentNullException("parameters");
            }
            var typed = (NetworkManagerEndpointParameters)parameters;
            if (typed.UseDualStack == null)
            {
                throw new AmazonClientException("UseDualStack parameter must be set for endpoint resolution");
            }
            if (typed.UseFIPS == null)
            {
                throw new AmazonClientException("UseFIPS parameter must be set for endpoint resolution");
            }

            var context = new Context(typed);
            var result = BddEvaluator.Evaluate(Nodes, Root, this, context);
            switch (result)
            {
                case 1:
                    throw new AmazonClientException("Invalid Configuration: FIPS and custom endpoint are not supported");
                case 2:
                    throw new AmazonClientException("Invalid Configuration: Dualstack and custom endpoint are not supported");
                case 3:
                    return new Endpoint(context.Parameters.Endpoint);
                case 4:
                    return new Endpoint($"https://networkmanager-fips.{context.Parameters.Region}.{context.PartitionResult?.dualStackDnsSuffix}")
                    {
                        AuthSchemes = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", "networkmanager", $"{context.Parameters.Region}", null, null) },
                    };
                case 5:
                    throw new AmazonClientException("DualStack is enabled but this partition does not support DualStack");
                case 6:
                    throw new AmazonClientException("FIPS is enabled but this partition does not support FIPS");
                case 7:
                    return new Endpoint($"https://networkmanager-fips.{context.Parameters.Region}.{context.PartitionResult?.dnsSuffix}")
                    {
                        AuthSchemes = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", "networkmanager", $"{context.Parameters.Region}", null, null) },
                    };
                case 8:
                    return new Endpoint($"https://networkmanager.{context.Parameters.Region}.{context.PartitionResult?.dualStackDnsSuffix}")
                    {
                        AuthSchemes = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", "networkmanager", $"{context.Parameters.Region}", null, null) },
                    };
                case 9:
                    return new Endpoint($"https://networkmanager.{context.Parameters.Region}.{context.PartitionResult?.dnsSuffix}")
                    {
                        AuthSchemes = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", "networkmanager", $"{context.Parameters.Region}", null, null) },
                    };
                case 10:
                    throw new AmazonClientException($"Invalid Configuration: Region {context.Parameters.Region} is not a valid host label");
                case 11:
                    return new Endpoint($"https://networkmanager-fips.{context.PartitionResult?.implicitGlobalRegion}.{context.PartitionResult?.dualStackDnsSuffix}")
                    {
                        AuthSchemes = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", null, $"{context.PartitionResult?.implicitGlobalRegion}", null, null) },
                    };
                case 12:
                    return new Endpoint($"https://networkmanager-fips.{context.PartitionResult?.implicitGlobalRegion}.{context.PartitionResult?.dnsSuffix}")
                    {
                        AuthSchemes = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", null, $"{context.PartitionResult?.implicitGlobalRegion}", null, null) },
                    };
                case 13:
                    return new Endpoint($"https://networkmanager.{context.PartitionResult?.implicitGlobalRegion}.{context.PartitionResult?.dualStackDnsSuffix}")
                    {
                        AuthSchemes = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", null, $"{context.PartitionResult?.implicitGlobalRegion}", null, null) },
                    };
                case 14:
                    return new Endpoint($"https://networkmanager.{context.PartitionResult?.implicitGlobalRegion}.{context.PartitionResult?.dnsSuffix}")
                    {
                        AuthSchemes = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", null, $"{context.PartitionResult?.implicitGlobalRegion}", null, null) },
                    };
                case 15:
                    return new Endpoint($"https://networkmanager.us-gov-west-1.{context.PartitionResult?.dualStackDnsSuffix}")
                    {
                        AuthSchemes = AuthSchemes1,
                    };
                case 16:
                    return new Endpoint($"https://networkmanager.us-gov-west-1.{context.PartitionResult?.dnsSuffix}")
                    {
                        AuthSchemes = AuthSchemes1,
                    };
                case 17:
                    return new Endpoint($"https://networkmanager-fips.us-west-2.{context.PartitionResult?.dualStackDnsSuffix}")
                    {
                        AuthSchemes = AuthSchemes2,
                    };
                case 18:
                    return new Endpoint($"https://networkmanager.us-west-2.{context.PartitionResult?.dualStackDnsSuffix}")
                    {
                        AuthSchemes = AuthSchemes2,
                    };
                case 19:
                    return new Endpoint($"https://networkmanager-fips.us-west-2.{context.PartitionResult?.dnsSuffix}")
                    {
                        AuthSchemes = AuthSchemes2,
                    };
                case 20:
                    return new Endpoint($"https://networkmanager.us-west-2.{context.PartitionResult?.dnsSuffix}")
                    {
                        AuthSchemes = AuthSchemes2,
                    };
                case 21:
                    throw new AmazonClientException("Invalid Configuration: Missing Region");
                default:
                    throw new AmazonClientException("Cannot resolve endpoint");
            }
        }

        /// <summary>
        /// Evaluates the BDD condition at <paramref name="conditionIndex"/> against the context.
        /// </summary>
        bool IBddConditionEvaluator<Context>.EvaluateCondition(int conditionIndex, Context context)
        {
            switch (conditionIndex)
            {
                case 0:
                    return IsSet(context.Parameters.Endpoint);
                case 1:
                    return IsSet(context.Parameters.Region);
                case 2:
                    return (context.PartitionResult = Partition(context.Parameters.Region)) != null;
                case 3:
                    return BooleanEquals((context.Parameters.NetworkAgentRegional ?? false), true);
                case 4:
                    return IsSet(context.Parameters.OperationType);
                case 5:
                    return IsSet(context.Parameters.ResourceARN);
                case 6:
                    return StringEquals(context.Parameters.OperationType, "TAGGING");
                case 7:
                    return (context.Arn = ParseArn(context.Parameters.ResourceARN)) != null;
                case 8:
                    return (context.ResourceType = ListItemOrNull(context.Arn?.resourceId, 0)) != null;
                case 9:
                    return StringEquals(context.ResourceType, "network-scope");
                case 10:
                    return StringEquals(context.Arn?.service, "networkmanager");
                case 11:
                    return IsValidHostLabel(context.Parameters.Region, false);
                case 12:
                    return BooleanEquals(context.Parameters.UseFIPS, true);
                case 13:
                    return BooleanEquals(context.PartitionResult?.supportsFIPS, true);
                case 14:
                    return BooleanEquals(context.Parameters.UseDualStack, true);
                case 15:
                    return BooleanEquals(context.PartitionResult?.supportsDualStack, true);
                case 16:
                    return StringEquals(context.PartitionResult?.name, "aws-us-gov");
                case 17:
                    return StringEquals(context.PartitionResult?.name, "aws");
                default:
                    throw new AmazonClientException($"Unknown BDD condition index {conditionIndex}");
            }
        }
    }
}
