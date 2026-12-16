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
using Amazon.SignerData.Endpoints;

namespace Amazon.SignerData.Internal
{
    /// <summary>
    /// AWS Signer Data Plane endpoint provider.
    /// <para />
    /// Resolves endpoint for given set of <see cref="SignerDataEndpointParameters"/>.
    /// Can throw <see cref="AmazonClientException"/> if endpoint resolution is unsuccessful.
    /// </summary>
    public class AmazonSignerDataEndpointProvider : IEndpointProvider, IBddConditionEvaluator<AmazonSignerDataEndpointProvider.Context>
    {
        private sealed class Context
        {
            public SignerDataEndpointParameters Parameters { get; }
            public global::Amazon.Runtime.Internal.Endpoints.StandardLibrary.Partition PartitionResult { get; set; }

            public Context(SignerDataEndpointParameters parameters)
            {
                Parameters = parameters;
            }
        }

        private static readonly int[] Nodes = BddNodeDecoder.Decode("/////wAAAAH/////AAAAAAX14QEAAAADAAAAAQAAAAQF9eEAAAAAAgAAAAYAAAAFAAAAAwX14QQF9eEFAAAAAwX14QIF9eED");
        private const int Root = 2;

        /// <summary>
        /// Resolves the endpoint for SignerDataEndpointParameters.
        /// </summary>
        public Endpoint ResolveEndpoint(EndpointParameters parameters)
        {
            if (parameters == null)
            {
                throw new ArgumentNullException("parameters");
            }
            var typed = (SignerDataEndpointParameters)parameters;
            if (typed.Region == null)
            {
                throw new AmazonClientException("Region parameter must be set for endpoint resolution");
            }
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
                    return new Endpoint(context.Parameters.Endpoint);
                case 2:
                    return new Endpoint($"https://data-signer-fips.{context.Parameters.Region}.{context.PartitionResult?.dualStackDnsSuffix}");
                case 3:
                    return new Endpoint($"https://data-signer-fips.{context.Parameters.Region}.{context.PartitionResult?.dnsSuffix}");
                case 4:
                    return new Endpoint($"https://data-signer.{context.Parameters.Region}.{context.PartitionResult?.dualStackDnsSuffix}");
                case 5:
                    return new Endpoint($"https://data-signer.{context.Parameters.Region}.{context.PartitionResult?.dnsSuffix}");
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
                    return (context.PartitionResult = Partition(context.Parameters.Region)) != null;
                case 2:
                    return BooleanEquals(context.Parameters.UseFIPS, true);
                case 3:
                    return BooleanEquals(context.Parameters.UseDualStack, true);
                default:
                    throw new AmazonClientException($"Unknown BDD condition index {conditionIndex}");
            }
        }
    }
}
