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
using Amazon.KiroAdmin.Endpoints;

namespace Amazon.KiroAdmin.Internal
{
    /// <summary>
    /// Kiro Admin endpoint provider.
    /// <para />
    /// Resolves endpoint for given set of <see cref="KiroAdminEndpointParameters"/>.
    /// Can throw <see cref="AmazonClientException"/> if endpoint resolution is unsuccessful.
    /// </summary>
    public class AmazonKiroAdminEndpointProvider : IEndpointProvider, IBddConditionEvaluator<AmazonKiroAdminEndpointProvider.Context>
    {
        private sealed class Context
        {
            public KiroAdminEndpointParameters Parameters { get; }
            public global::Amazon.Runtime.Internal.Endpoints.StandardLibrary.Partition PartitionResult { get; set; }

            public Context(KiroAdminEndpointParameters parameters)
            {
                Parameters = parameters;
            }
        }

        private static readonly int[] Nodes = BddNodeDecoder.Decode("/////wAAAAH/////AAAAAAAAAAkAAAADAAAAAQAAAAQF9eEHAAAAAgAAAAUAAAAGAAAAAwX14QMAAAAGAAAABAAAAAcF9eEGAAAABQX14QQAAAAIAAAABgX14QQF9eEFAAAABAX14QEF9eEC");
        private const int Root = 2;

        /// <summary>
        /// Resolves the endpoint for KiroAdminEndpointParameters.
        /// </summary>
        public Endpoint ResolveEndpoint(EndpointParameters parameters)
        {
            if (parameters == null)
            {
                throw new ArgumentNullException("parameters");
            }
            var typed = (KiroAdminEndpointParameters)parameters;
            if (typed.UseDualStack == null)
            {
                throw new AmazonClientException("UseDualStack parameter must be set for endpoint resolution");
            }

            var context = new Context(typed);
            var result = BddEvaluator.Evaluate(Nodes, Root, this, context);
            switch (result)
            {
                case 1:
                    throw new AmazonClientException("Invalid Configuration: Dualstack and custom endpoint are not supported");
                case 2:
                    return new Endpoint(context.Parameters.Endpoint);
                case 3:
                    throw new AmazonClientException("Kiro Admin is not available in the aws-eusc partition");
                case 4:
                    return new Endpoint($"https://dualstack.management.{context.Parameters.Region}.kiro.dev");
                case 5:
                    throw new AmazonClientException("DualStack is enabled but is not supported in this Region");
                case 6:
                    return new Endpoint($"https://management.{context.Parameters.Region}.kiro.dev");
                case 7:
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
                    return StringEquals(context.PartitionResult?.name, "aws-eusc");
                case 4:
                    return BooleanEquals(context.Parameters.UseDualStack, true);
                case 5:
                    return StringEquals(context.Parameters.Region, "us-east-1");
                case 6:
                    return StringEquals(context.Parameters.Region, "eu-central-1");
                default:
                    throw new AmazonClientException($"Unknown BDD condition index {conditionIndex}");
            }
        }
    }
}
