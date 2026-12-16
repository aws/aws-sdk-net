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
using Amazon.GeoRoutes.Endpoints;

namespace Amazon.GeoRoutes.Internal
{
    /// <summary>
    /// Amazon Location Service Routes V2 endpoint provider.
    /// <para />
    /// Resolves endpoint for given set of <see cref="GeoRoutesEndpointParameters"/>.
    /// Can throw <see cref="AmazonClientException"/> if endpoint resolution is unsuccessful.
    /// </summary>
    public class AmazonGeoRoutesEndpointProvider : IEndpointProvider, IBddConditionEvaluator<AmazonGeoRoutesEndpointProvider.Context>
    {
        private sealed class Context
        {
            public GeoRoutesEndpointParameters Parameters { get; }
            public global::Amazon.Runtime.Internal.Endpoints.StandardLibrary.Partition PartitionResult { get; set; }

            public Context(GeoRoutesEndpointParameters parameters)
            {
                Parameters = parameters;
            }
        }

        private static readonly int[] Nodes = BddNodeDecoder.Decode("/////wAAAAH/////AAAAAAAAABQAAAADAAAAAQAAAAQF9eETAAAAAgAAAAUF9eETAAAAAwAAAAwAAAAGAAAABAAAAAsAAAAHAAAABQAAAAoAAAAIAAAABgAAAAkF9eESAAAABwX14RAF9eERAAAABgX14QsF9eEIAAAABgX14QcF9eEEAAAABAAAABMAAAANAAAABQAAABIAAAAOAAAABgAAABAAAAAPAAAACAX14Q4F9eEPAAAABwAAABEF9eENAAAACAX14QwF9eENAAAABgX14QkF9eEKAAAABgX14QUF9eEGAAAAAwX14QEAAAAVAAAABgX14QIF9eED");
        private const int Root = 2;

        /// <summary>
        /// Resolves the endpoint for GeoRoutesEndpointParameters.
        /// </summary>
        public Endpoint ResolveEndpoint(EndpointParameters parameters)
        {
            if (parameters == null)
            {
                throw new ArgumentNullException("parameters");
            }
            var typed = (GeoRoutesEndpointParameters)parameters;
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
                    return new Endpoint($"https://routes.geo.{context.Parameters.Region}.{context.PartitionResult?.dnsSuffix}");
                case 5:
                    return new Endpoint($"https://routes.geo-fips.{context.Parameters.Region}.{context.PartitionResult?.dualStackDnsSuffix}");
                case 6:
                    return new Endpoint($"https://routes.geo-fips.{context.Parameters.Region}.{context.PartitionResult?.dnsSuffix}");
                case 7:
                    return new Endpoint($"https://routes.geo.{context.Parameters.Region}.{context.PartitionResult?.dualStackDnsSuffix}");
                case 8:
                    return new Endpoint($"https://routes.geo.{context.Parameters.Region}.us-gov.{context.PartitionResult?.dnsSuffix}");
                case 9:
                    return new Endpoint($"https://routes.geo-fips.{context.Parameters.Region}.us-gov.{context.PartitionResult?.dualStackDnsSuffix}");
                case 10:
                    return new Endpoint($"https://routes.geo-fips.{context.Parameters.Region}.us-gov.{context.PartitionResult?.dnsSuffix}");
                case 11:
                    return new Endpoint($"https://routes.geo.{context.Parameters.Region}.us-gov.{context.PartitionResult?.dualStackDnsSuffix}");
                case 12:
                    return new Endpoint($"https://geo-routes-fips.{context.Parameters.Region}.{context.PartitionResult?.dualStackDnsSuffix}");
                case 13:
                    throw new AmazonClientException("FIPS and DualStack are enabled, but this partition does not support one or both");
                case 14:
                    return new Endpoint($"https://geo-routes-fips.{context.Parameters.Region}.{context.PartitionResult?.dnsSuffix}");
                case 15:
                    throw new AmazonClientException("FIPS is enabled but this partition does not support FIPS");
                case 16:
                    return new Endpoint($"https://geo-routes.{context.Parameters.Region}.{context.PartitionResult?.dualStackDnsSuffix}");
                case 17:
                    throw new AmazonClientException("DualStack is enabled but this partition does not support DualStack");
                case 18:
                    return new Endpoint($"https://geo-routes.{context.Parameters.Region}.{context.PartitionResult?.dnsSuffix}");
                case 19:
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
                    return StringEquals(context.PartitionResult?.name, "aws-us-gov");
                case 6:
                    return BooleanEquals(context.Parameters.UseDualStack, true);
                case 7:
                    return BooleanEquals(context.PartitionResult?.supportsDualStack, true);
                case 8:
                    return BooleanEquals(context.PartitionResult?.supportsFIPS, true);
                default:
                    throw new AmazonClientException($"Unknown BDD condition index {conditionIndex}");
            }
        }
    }
}
