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
using Amazon.AgentDiscovery.Endpoints;

namespace Amazon.AgentDiscovery.Internal
{
    /// <summary>
    /// Agent Discovery endpoint provider.
    /// <para />
    /// Resolves endpoint for given set of <see cref="AgentDiscoveryEndpointParameters"/>.
    /// Can throw <see cref="AmazonClientException"/> if endpoint resolution is unsuccessful.
    /// </summary>
    public class AmazonAgentDiscoveryEndpointProvider : IEndpointProvider, IBddConditionEvaluator<AmazonAgentDiscoveryEndpointProvider.Context>
    {
        private sealed class Context
        {
            public AgentDiscoveryEndpointParameters Parameters { get; }
            public global::Amazon.Runtime.Internal.Endpoints.StandardLibrary.Partition PartitionResult { get; set; }

            public Context(AgentDiscoveryEndpointParameters parameters)
            {
                Parameters = parameters;
            }
        }

        private static readonly int[] Nodes = BddNodeDecoder.Decode("/////wAAAAH/////AAAAAAAAAAoAAAADAAAAAQAAAAQF9eEKAAAAAgAAAAUF9eEKAAAAAwX14QQAAAAGAAAABAX14QUAAAAHAAAABQX14QYAAAAIAAAABgX14QcAAAAJAAAABwX14QgF9eEJAAAAAwX14QEAAAALAAAABwX14QIF9eED");
        private const int Root = 2;
        private static readonly EndpointAuthScheme[] AuthSchemes1 = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", "agent-discovery", "us-east-1", null, null) };
        private static readonly EndpointAuthScheme[] AuthSchemes2 = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", "agent-discovery", "eu-west-1", null, null) };
        private static readonly EndpointAuthScheme[] AuthSchemes3 = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", "agent-discovery", "ap-northeast-1", null, null) };

        /// <summary>
        /// Resolves the endpoint for AgentDiscoveryEndpointParameters.
        /// </summary>
        public Endpoint ResolveEndpoint(EndpointParameters parameters)
        {
            if (parameters == null)
            {
                throw new ArgumentNullException("parameters");
            }
            var typed = (AgentDiscoveryEndpointParameters)parameters;
            if (typed.UseFIPS == null)
            {
                throw new AmazonClientException("UseFIPS parameter must be set for endpoint resolution");
            }
            if (typed.UseDualStack == null)
            {
                throw new AmazonClientException("UseDualStack parameter must be set for endpoint resolution");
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
                    throw new AmazonClientException("FIPS is enabled but Agent Discovery does not have a FIPS endpoint");
                case 5:
                    return new Endpoint("https://agent-discovery.us-east-1.api.aws")
                    {
                        AuthSchemes = AuthSchemes1,
                    };
                case 6:
                    return new Endpoint("https://agent-discovery.eu-west-1.api.aws")
                    {
                        AuthSchemes = AuthSchemes2,
                    };
                case 7:
                    return new Endpoint("https://agent-discovery.ap-northeast-1.api.aws")
                    {
                        AuthSchemes = AuthSchemes3,
                    };
                case 8:
                    return new Endpoint($"https://agent-discovery.{context.Parameters.Region}.{context.PartitionResult?.dualStackDnsSuffix}");
                case 9:
                    return new Endpoint($"https://agent-discovery.{context.Parameters.Region}.{context.PartitionResult?.dnsSuffix}");
                case 10:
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
                    return BooleanEquals(context.Parameters.UseFIPS, true);
                case 4:
                    return StringEquals(context.Parameters.Region, "us-east-1");
                case 5:
                    return StringEquals(context.Parameters.Region, "eu-west-1");
                case 6:
                    return StringEquals(context.Parameters.Region, "ap-northeast-1");
                case 7:
                    return BooleanEquals(context.Parameters.UseDualStack, true);
                default:
                    throw new AmazonClientException($"Unknown BDD condition index {conditionIndex}");
            }
        }
    }
}
