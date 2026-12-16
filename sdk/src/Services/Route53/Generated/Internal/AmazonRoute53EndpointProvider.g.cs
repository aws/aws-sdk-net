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
using Amazon.Route53.Endpoints;

namespace Amazon.Route53.Internal
{
    /// <summary>
    /// Amazon Route 53 endpoint provider.
    /// <para />
    /// Resolves endpoint for given set of <see cref="Route53EndpointParameters"/>.
    /// Can throw <see cref="AmazonClientException"/> if endpoint resolution is unsuccessful.
    /// </summary>
    public class AmazonRoute53EndpointProvider : IEndpointProvider, IBddConditionEvaluator<AmazonRoute53EndpointProvider.Context>
    {
        private sealed class Context
        {
            public Route53EndpointParameters Parameters { get; }
            public global::Amazon.Runtime.Internal.Endpoints.StandardLibrary.Partition PartitionResult { get; set; }

            public Context(Route53EndpointParameters parameters)
            {
                Parameters = parameters;
            }
        }

        private static readonly int[] Nodes = BddNodeDecoder.Decode("/////wAAAAH/////AAAAAAAAABsAAAADAAAAAQAAAAQF9eEZAAAAAgAAAAUF9eEZAAAAAwAAABMAAAAGAAAABAAAABIAAAAHAAAABQAAABEAAAAIAAAABgAAABkAAAAJAAAABwAAAA8AAAAKAAAACQX14QwAAAALAAAACgX14Q0AAAAMAAAACwX14Q4AAAANAAAADAX14Q8AAAAOAAAADQX14RAF9eEYAAAADQX14REAAAAQAAAADgX14RYF9eEXAAAABwX14QkF9eEIAAAABwX14QYF9eEEAAAABAAAABoAAAAUAAAABgAAABkAAAAVAAAABwAAABcAAAAWAAAACAX14RQF9eEVAAAACAAAABgF9eETAAAADgX14RIF9eETAAAABwX14QsF9eEKAAAABwX14QcF9eEFAAAAAwX14QEAAAAcAAAABwX14QIF9eED");
        private const int Root = 2;
        private static readonly EndpointAuthScheme[] AuthSchemes1 = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", null, "us-east-1", null, null) };
        private static readonly EndpointAuthScheme[] AuthSchemes2 = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", null, "cn-northwest-1", null, null) };
        private static readonly EndpointAuthScheme[] AuthSchemes3 = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", null, "us-gov-west-1", null, null) };
        private static readonly EndpointAuthScheme[] AuthSchemes4 = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", null, "us-iso-east-1", null, null) };
        private static readonly EndpointAuthScheme[] AuthSchemes5 = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", null, "us-isob-east-1", null, null) };
        private static readonly EndpointAuthScheme[] AuthSchemes6 = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", null, "eu-isoe-west-1", null, null) };
        private static readonly EndpointAuthScheme[] AuthSchemes7 = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", null, "us-isof-south-1", null, null) };
        private static readonly EndpointAuthScheme[] AuthSchemes8 = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", null, "eusc-de-east-1", null, null) };

        /// <summary>
        /// Resolves the endpoint for Route53EndpointParameters.
        /// </summary>
        public Endpoint ResolveEndpoint(EndpointParameters parameters)
        {
            if (parameters == null)
            {
                throw new ArgumentNullException("parameters");
            }
            var typed = (Route53EndpointParameters)parameters;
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
                    return new Endpoint("https://route53.amazonaws.com")
                    {
                        AuthSchemes = AuthSchemes1,
                    };
                case 5:
                    return new Endpoint("https://route53-fips.amazonaws.com")
                    {
                        AuthSchemes = AuthSchemes1,
                    };
                case 6:
                    return new Endpoint("https://route53.global.api.aws")
                    {
                        AuthSchemes = AuthSchemes1,
                    };
                case 7:
                    return new Endpoint("https://route53-fips.global.api.aws")
                    {
                        AuthSchemes = AuthSchemes1,
                    };
                case 8:
                    return new Endpoint("https://route53.amazonaws.com.cn")
                    {
                        AuthSchemes = AuthSchemes2,
                    };
                case 9:
                    return new Endpoint("https://route53.global.api.amazonwebservices.com.cn")
                    {
                        AuthSchemes = AuthSchemes2,
                    };
                case 10:
                    return new Endpoint("https://route53.us-gov.amazonaws.com")
                    {
                        AuthSchemes = AuthSchemes3,
                    };
                case 11:
                    return new Endpoint("https://route53.us-gov.api.aws")
                    {
                        AuthSchemes = AuthSchemes3,
                    };
                case 12:
                    return new Endpoint("https://route53.c2s.ic.gov")
                    {
                        AuthSchemes = AuthSchemes4,
                    };
                case 13:
                    return new Endpoint("https://route53.sc2s.sgov.gov")
                    {
                        AuthSchemes = AuthSchemes5,
                    };
                case 14:
                    return new Endpoint("https://route53.cloud.adc-e.uk")
                    {
                        AuthSchemes = AuthSchemes6,
                    };
                case 15:
                    return new Endpoint("https://route53.csp.hci.ic.gov")
                    {
                        AuthSchemes = AuthSchemes7,
                    };
                case 16:
                    return new Endpoint("https://route53.amazonaws.eu")
                    {
                        AuthSchemes = AuthSchemes8,
                    };
                case 17:
                    return new Endpoint("https://route53.global.api.amazonwebservices.eu")
                    {
                        AuthSchemes = AuthSchemes8,
                    };
                case 18:
                    return new Endpoint($"https://route53-fips.{context.PartitionResult?.dualStackDnsSuffix}")
                    {
                        AuthSchemes = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", null, $"{context.PartitionResult?.implicitGlobalRegion}", null, null) },
                    };
                case 19:
                    throw new AmazonClientException("FIPS and DualStack are enabled, but this partition does not support one or both");
                case 20:
                    return new Endpoint($"https://route53-fips.{context.PartitionResult?.dnsSuffix}")
                    {
                        AuthSchemes = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", null, $"{context.PartitionResult?.implicitGlobalRegion}", null, null) },
                    };
                case 21:
                    throw new AmazonClientException("FIPS is enabled but this partition does not support FIPS");
                case 22:
                    return new Endpoint($"https://route53.{context.PartitionResult?.dualStackDnsSuffix}")
                    {
                        AuthSchemes = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", null, $"{context.PartitionResult?.implicitGlobalRegion}", null, null) },
                    };
                case 23:
                    throw new AmazonClientException("DualStack is enabled but this partition does not support DualStack");
                case 24:
                    return new Endpoint($"https://route53.{context.PartitionResult?.dnsSuffix}")
                    {
                        AuthSchemes = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", null, $"{context.PartitionResult?.implicitGlobalRegion}", null, null) },
                    };
                case 25:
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
                    return StringEquals(context.PartitionResult?.name, "aws");
                case 5:
                    return StringEquals(context.PartitionResult?.name, "aws-cn");
                case 6:
                    return StringEquals(context.PartitionResult?.name, "aws-us-gov");
                case 7:
                    return BooleanEquals(context.Parameters.UseDualStack, true);
                case 8:
                    return BooleanEquals(context.PartitionResult?.supportsFIPS, true);
                case 9:
                    return StringEquals(context.PartitionResult?.name, "aws-iso");
                case 10:
                    return StringEquals(context.PartitionResult?.name, "aws-iso-b");
                case 11:
                    return StringEquals(context.PartitionResult?.name, "aws-iso-e");
                case 12:
                    return StringEquals(context.PartitionResult?.name, "aws-iso-f");
                case 13:
                    return StringEquals(context.PartitionResult?.name, "aws-eusc");
                case 14:
                    return BooleanEquals(context.PartitionResult?.supportsDualStack, true);
                default:
                    throw new AmazonClientException($"Unknown BDD condition index {conditionIndex}");
            }
        }
    }
}
