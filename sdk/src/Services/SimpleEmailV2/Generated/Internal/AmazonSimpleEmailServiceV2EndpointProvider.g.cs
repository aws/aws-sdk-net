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
using Amazon.SimpleEmailV2.Endpoints;

namespace Amazon.SimpleEmailV2.Internal
{
    /// <summary>
    /// Amazon Simple Email Service endpoint provider.
    /// <para />
    /// Resolves endpoint for given set of <see cref="SimpleEmailServiceV2EndpointParameters"/>.
    /// Can throw <see cref="AmazonClientException"/> if endpoint resolution is unsuccessful.
    /// </summary>
    public class AmazonSimpleEmailServiceV2EndpointProvider : IEndpointProvider, IBddConditionEvaluator<AmazonSimpleEmailServiceV2EndpointProvider.Context>
    {
        private sealed class Context
        {
            public SimpleEmailServiceV2EndpointParameters Parameters { get; }
            public global::Amazon.Runtime.Internal.Endpoints.StandardLibrary.Partition PartitionResult { get; set; }

            public Context(SimpleEmailServiceV2EndpointParameters parameters)
            {
                Parameters = parameters;
            }
        }

        private static readonly int[] Nodes = BddNodeDecoder.Decode("/////wAAAAH/////AAAAAAAAAAMAAAAEAAAAAQAAAAUAAAAEAAAABAAAAA4F9eESAAAAAgAAABAAAAAGAAAABAAAAA4AAAAHAAAABQAAAAoAAAAIAAAABgAAAAkF9eERAAAABwX14RAF9eEDAAAABgAAAAwAAAALAAAACQX14Q4F9eEPAAAABwAAAA0F9eENAAAACQX14QwF9eENAAAABQX14QkAAAAPAAAABgX14QoF9eELAAAAAwAAABEF9eEIAAAABAAAABcAAAASAAAABQX14QcAAAATAAAABgAAABUAAAAUAAAACAX14QQF9eEGAAAABwAAABYF9eEDAAAACAX14QIF9eEFAAAABQX14QcF9eEB");
        private const int Root = 2;
        private static readonly EndpointAuthScheme[] AuthSchemes1 = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4a", "ses", null, new List<string> { "*" }, null) };

        /// <summary>
        /// Resolves the endpoint for SimpleEmailServiceV2EndpointParameters.
        /// </summary>
        public Endpoint ResolveEndpoint(EndpointParameters parameters)
        {
            if (parameters == null)
            {
                throw new ArgumentNullException("parameters");
            }
            var typed = (SimpleEmailServiceV2EndpointParameters)parameters;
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
                    return new Endpoint(context.Parameters.Endpoint)
                    {
                        AuthSchemes = AuthSchemes1,
                    };
                case 2:
                    return new Endpoint($"https://{context.Parameters.EndpointId}.endpoints.email.us-gov.{context.PartitionResult?.dualStackDnsSuffix}")
                    {
                        AuthSchemes = AuthSchemes1,
                    };
                case 3:
                    throw new AmazonClientException("DualStack is enabled but this partition does not support DualStack");
                case 4:
                    return new Endpoint($"https://{context.Parameters.EndpointId}.endpoints.email.us-gov.{context.PartitionResult?.dnsSuffix}")
                    {
                        AuthSchemes = AuthSchemes1,
                    };
                case 5:
                    return new Endpoint($"https://{context.Parameters.EndpointId}.endpoints.email.global.{context.PartitionResult?.dualStackDnsSuffix}")
                    {
                        AuthSchemes = AuthSchemes1,
                    };
                case 6:
                    return new Endpoint($"https://{context.Parameters.EndpointId}.endpoints.email.{context.PartitionResult?.dnsSuffix}")
                    {
                        AuthSchemes = AuthSchemes1,
                    };
                case 7:
                    throw new AmazonClientException("Invalid Configuration: FIPS is not supported with multi-region endpoints");
                case 8:
                    throw new AmazonClientException("EndpointId must be a valid host label");
                case 9:
                    throw new AmazonClientException("Invalid Configuration: FIPS and custom endpoint are not supported");
                case 10:
                    throw new AmazonClientException("Invalid Configuration: Dualstack and custom endpoint are not supported");
                case 11:
                    return new Endpoint(context.Parameters.Endpoint);
                case 12:
                    return new Endpoint($"https://email-fips.{context.Parameters.Region}.{context.PartitionResult?.dualStackDnsSuffix}");
                case 13:
                    throw new AmazonClientException("FIPS and DualStack are enabled, but this partition does not support one or both");
                case 14:
                    return new Endpoint($"https://email-fips.{context.Parameters.Region}.{context.PartitionResult?.dnsSuffix}");
                case 15:
                    throw new AmazonClientException("FIPS is enabled but this partition does not support FIPS");
                case 16:
                    return new Endpoint($"https://email.{context.Parameters.Region}.{context.PartitionResult?.dualStackDnsSuffix}");
                case 17:
                    return new Endpoint($"https://email.{context.Parameters.Region}.{context.PartitionResult?.dnsSuffix}");
                case 18:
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
                    return IsSet(context.Parameters.Region);
                case 1:
                    return (context.PartitionResult = Partition(context.Parameters.Region)) != null;
                case 2:
                    return IsSet(context.Parameters.EndpointId);
                case 3:
                    return IsValidHostLabel(context.Parameters.EndpointId, true);
                case 4:
                    return IsSet(context.Parameters.Endpoint);
                case 5:
                    return BooleanEquals(context.Parameters.UseFIPS, true);
                case 6:
                    return BooleanEquals(context.Parameters.UseDualStack, true);
                case 7:
                    return BooleanEquals(context.PartitionResult?.supportsDualStack, true);
                case 8:
                    return StringEquals(context.PartitionResult?.name, "aws-us-gov");
                case 9:
                    return BooleanEquals(context.PartitionResult?.supportsFIPS, true);
                default:
                    throw new AmazonClientException($"Unknown BDD condition index {conditionIndex}");
            }
        }
    }
}
