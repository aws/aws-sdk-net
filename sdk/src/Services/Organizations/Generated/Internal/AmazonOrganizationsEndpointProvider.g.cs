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
using Amazon.Organizations.Endpoints;

namespace Amazon.Organizations.Internal
{
    /// <summary>
    /// AWS Organizations endpoint provider.
    /// <para />
    /// Resolves endpoint for given set of <see cref="OrganizationsEndpointParameters"/>.
    /// Can throw <see cref="AmazonClientException"/> if endpoint resolution is unsuccessful.
    /// </summary>
    public class AmazonOrganizationsEndpointProvider : IEndpointProvider, IBddConditionEvaluator<AmazonOrganizationsEndpointProvider.Context>
    {
        private sealed class Context
        {
            public OrganizationsEndpointParameters Parameters { get; }
            public global::Amazon.Runtime.Internal.Endpoints.StandardLibrary.Partition PartitionResult { get; set; }

            public Context(OrganizationsEndpointParameters parameters)
            {
                Parameters = parameters;
            }
        }

        private static readonly int[] Nodes = BddNodeDecoder.Decode("/////wAAAAH/////AAAAAAAAAA4AAAADAAAAAQAAAAQF9eENAAAAAgAAAAUF9eENAAAAAwAAAAgAAAAGAAAABAAAAAcF9eEMAAAABwX14QoF9eELAAAABAAAAAsAAAAJAAAABQX14QQAAAAKAAAABgX14QgF9eEJAAAABQX14QUAAAAMAAAABgAAAA0F9eEHAAAABwX14QYF9eEHAAAAAwX14QEAAAAPAAAABAX14QIF9eED");
        private const int Root = 2;
        private static readonly EndpointAuthScheme[] AuthSchemes1 = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", null, "us-gov-west-1", null, null) };

        /// <summary>
        /// Resolves the endpoint for OrganizationsEndpointParameters.
        /// </summary>
        public Endpoint ResolveEndpoint(EndpointParameters parameters)
        {
            if (parameters == null)
            {
                throw new ArgumentNullException("parameters");
            }
            var typed = (OrganizationsEndpointParameters)parameters;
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
                    return new Endpoint("https://organizations.us-gov-west-1.amazonaws.com")
                    {
                        AuthSchemes = AuthSchemes1,
                    };
                case 5:
                    return new Endpoint("https://organizations.us-gov-west-1.api.aws")
                    {
                        AuthSchemes = AuthSchemes1,
                    };
                case 6:
                    return new Endpoint($"https://organizations-fips.{context.PartitionResult?.implicitGlobalRegion}.{context.PartitionResult?.dualStackDnsSuffix}")
                    {
                        AuthSchemes = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", null, $"{context.PartitionResult?.implicitGlobalRegion}", null, null) },
                    };
                case 7:
                    throw new AmazonClientException("FIPS and DualStack are enabled, but this partition does not support one or both");
                case 8:
                    return new Endpoint($"https://organizations-fips.{context.PartitionResult?.implicitGlobalRegion}.{context.PartitionResult?.dnsSuffix}")
                    {
                        AuthSchemes = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", null, $"{context.PartitionResult?.implicitGlobalRegion}", null, null) },
                    };
                case 9:
                    throw new AmazonClientException("FIPS is enabled but this partition does not support FIPS");
                case 10:
                    return new Endpoint($"https://organizations.{context.PartitionResult?.implicitGlobalRegion}.{context.PartitionResult?.dualStackDnsSuffix}")
                    {
                        AuthSchemes = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", null, $"{context.PartitionResult?.implicitGlobalRegion}", null, null) },
                    };
                case 11:
                    throw new AmazonClientException("DualStack is enabled but this partition does not support DualStack");
                case 12:
                    return new Endpoint($"https://organizations.{context.PartitionResult?.implicitGlobalRegion}.{context.PartitionResult?.dnsSuffix}")
                    {
                        AuthSchemes = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", null, $"{context.PartitionResult?.implicitGlobalRegion}", null, null) },
                    };
                case 13:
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
                    return BooleanEquals(context.Parameters.UseDualStack, true);
                case 5:
                    return StringEquals(context.PartitionResult?.name, "aws-us-gov");
                case 6:
                    return BooleanEquals(context.PartitionResult?.supportsFIPS, true);
                case 7:
                    return BooleanEquals(context.PartitionResult?.supportsDualStack, true);
                default:
                    throw new AmazonClientException($"Unknown BDD condition index {conditionIndex}");
            }
        }
    }
}
