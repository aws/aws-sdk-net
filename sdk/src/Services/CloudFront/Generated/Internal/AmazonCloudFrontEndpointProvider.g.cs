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
using Amazon.CloudFront.Endpoints;

namespace Amazon.CloudFront.Internal
{
    /// <summary>
    /// Amazon CloudFront endpoint provider.
    /// <para />
    /// Resolves endpoint for given set of <see cref="CloudFrontEndpointParameters"/>.
    /// Can throw <see cref="AmazonClientException"/> if endpoint resolution is unsuccessful.
    /// </summary>
    public class AmazonCloudFrontEndpointProvider : IEndpointProvider, IBddConditionEvaluator<AmazonCloudFrontEndpointProvider.Context>
    {
        private sealed class Context
        {
            public CloudFrontEndpointParameters Parameters { get; }
            public global::Amazon.Runtime.Internal.Endpoints.StandardLibrary.Partition PartitionResult { get; set; }

            public Context(CloudFrontEndpointParameters parameters)
            {
                Parameters = parameters;
            }
        }

        private static readonly int[] Nodes = BddNodeDecoder.Decode("/////wAAAAH/////AAAAAAAAABIAAAADAAAAAQAAAAQF9eERAAAAAgAAAAUF9eERAAAAAwAAAAwAAAAGAAAABAAAAAkAAAAHAAAABgX14QYAAAAIAAAABwX14QgF9eEQAAAABQX14QQAAAAKAAAABwX14QkAAAALAAAACQX14Q4F9eEPAAAABAAAAA8AAAANAAAABgX14QcAAAAOAAAACAX14QwF9eENAAAABQX14QUAAAAQAAAACAAAABEF9eELAAAACQX14QoF9eELAAAAAwX14QEAAAATAAAABAX14QIF9eED");
        private const int Root = 2;
        private static readonly EndpointAuthScheme[] AuthSchemes1 = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", null, "us-east-1", null, null) };
        private static readonly EndpointAuthScheme[] AuthSchemes2 = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", null, "cn-northwest-1", null, null) };
        private static readonly EndpointAuthScheme[] AuthSchemes3 = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", null, "eusc-de-east-1", null, null) };

        /// <summary>
        /// Resolves the endpoint for CloudFrontEndpointParameters.
        /// </summary>
        public Endpoint ResolveEndpoint(EndpointParameters parameters)
        {
            if (parameters == null)
            {
                throw new ArgumentNullException("parameters");
            }
            var typed = (CloudFrontEndpointParameters)parameters;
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
                    return new Endpoint("https://cloudfront.global.api.aws")
                    {
                        AuthSchemes = AuthSchemes1,
                    };
                case 5:
                    return new Endpoint("https://cloudfront-fips.global.api.aws")
                    {
                        AuthSchemes = AuthSchemes1,
                    };
                case 6:
                    return new Endpoint("https://cloudfront.cn-northwest-1.amazonaws.com.cn")
                    {
                        AuthSchemes = AuthSchemes2,
                    };
                case 7:
                    return new Endpoint("https://cloudfront-fips.cn-northwest-1.amazonaws.com.cn")
                    {
                        AuthSchemes = AuthSchemes2,
                    };
                case 8:
                    return new Endpoint("https://cloudfront.amazonaws.eu")
                    {
                        AuthSchemes = AuthSchemes3,
                    };
                case 9:
                    return new Endpoint("https://cloudfront.global.api.amazonwebservices.eu")
                    {
                        AuthSchemes = AuthSchemes3,
                    };
                case 10:
                    return new Endpoint($"https://cloudfront-fips.{context.PartitionResult?.dualStackDnsSuffix}")
                    {
                        AuthSchemes = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", null, $"{context.PartitionResult?.implicitGlobalRegion}", null, null) },
                    };
                case 11:
                    throw new AmazonClientException("FIPS and DualStack are enabled, but this partition does not support one or both");
                case 12:
                    return new Endpoint($"https://cloudfront-fips.{context.PartitionResult?.dnsSuffix}")
                    {
                        AuthSchemes = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", null, $"{context.PartitionResult?.implicitGlobalRegion}", null, null) },
                    };
                case 13:
                    throw new AmazonClientException("FIPS is enabled but this partition does not support FIPS");
                case 14:
                    return new Endpoint($"https://cloudfront.{context.PartitionResult?.dualStackDnsSuffix}")
                    {
                        AuthSchemes = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", null, $"{context.PartitionResult?.implicitGlobalRegion}", null, null) },
                    };
                case 15:
                    throw new AmazonClientException("DualStack is enabled but this partition does not support DualStack");
                case 16:
                    return new Endpoint($"https://cloudfront.{context.PartitionResult?.dnsSuffix}")
                    {
                        AuthSchemes = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", null, $"{context.PartitionResult?.implicitGlobalRegion}", null, null) },
                    };
                case 17:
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
                    return StringEquals(context.PartitionResult?.name, "aws");
                case 6:
                    return StringEquals(context.PartitionResult?.name, "aws-cn");
                case 7:
                    return StringEquals(context.PartitionResult?.name, "aws-eusc");
                case 8:
                    return BooleanEquals(context.PartitionResult?.supportsFIPS, true);
                case 9:
                    return BooleanEquals(context.PartitionResult?.supportsDualStack, true);
                default:
                    throw new AmazonClientException($"Unknown BDD condition index {conditionIndex}");
            }
        }
    }
}
