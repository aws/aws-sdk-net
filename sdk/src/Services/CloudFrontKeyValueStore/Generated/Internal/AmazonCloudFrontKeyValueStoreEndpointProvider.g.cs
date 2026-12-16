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
using Amazon.CloudFrontKeyValueStore.Endpoints;

namespace Amazon.CloudFrontKeyValueStore.Internal
{
    /// <summary>
    /// Amazon CloudFront KeyValueStore endpoint provider.
    /// <para />
    /// Resolves endpoint for given set of <see cref="CloudFrontKeyValueStoreEndpointParameters"/>.
    /// Can throw <see cref="AmazonClientException"/> if endpoint resolution is unsuccessful.
    /// </summary>
    public class AmazonCloudFrontKeyValueStoreEndpointProvider : IEndpointProvider, IBddConditionEvaluator<AmazonCloudFrontKeyValueStoreEndpointProvider.Context>
    {
        private sealed class Context
        {
            public CloudFrontKeyValueStoreEndpointParameters Parameters { get; }
            public global::Amazon.Runtime.Internal.Endpoints.StandardLibrary.Arn ParsedArn { get; set; }
            public string ArnType { get; set; }
            public global::Amazon.Runtime.Internal.Endpoints.StandardLibrary.Partition PartitionResult { get; set; }
            public global::Amazon.Runtime.Internal.Endpoints.StandardLibrary.URL Url { get; set; }

            public Context(CloudFrontKeyValueStoreEndpointParameters parameters)
            {
                Parameters = parameters;
            }
        }

        private static readonly int[] Nodes = BddNodeDecoder.Decode("/////wAAAAH/////AAAAAAAAAAMF9eEPAAAAAQAAAAQF9eEOAAAAAgAAAAUF9eENAAAAAwAAAAYF9eEMAAAABAAAAAcF9eELAAAABQX14QsAAAAIAAAABgAAAAkF9eEKAAAABwAAABAAAAAKAAAACAAAAAsF9eEJAAAACQX14QgAAAAMAAAACgAAAA0AAAAPAAAACwAAAA4F9eEGAAAADAAAAA8F9eEFAAAADQAAABUF9eEHAAAACQAAABYAAAARAAAACgAAABIAAAAUAAAACwAAABMF9eEGAAAADAAAABQF9eEFAAAADQAAABUF9eEEAAAADgX14QEF9eECAAAACgAAABcAAAAZAAAACwAAABgF9eEGAAAADAAAABkF9eEFAAAADQX14QMF9eEE");
        private const int Root = 2;
        private static readonly EndpointAuthScheme[] AuthSchemes1 = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4a", "cloudfront-keyvaluestore", null, new List<string> { "*" }, null) };

        /// <summary>
        /// Resolves the endpoint for CloudFrontKeyValueStoreEndpointParameters.
        /// </summary>
        public Endpoint ResolveEndpoint(EndpointParameters parameters)
        {
            if (parameters == null)
            {
                throw new ArgumentNullException("parameters");
            }
            var typed = (CloudFrontKeyValueStoreEndpointParameters)parameters;
            if (typed.UseFIPS == null)
            {
                throw new AmazonClientException("UseFIPS parameter must be set for endpoint resolution");
            }

            var context = new Context(typed);
            var result = BddEvaluator.Evaluate(Nodes, Root, this, context);
            switch (result)
            {
                case 1:
                    return new Endpoint($"{context.Url?.scheme}://{context.ParsedArn?.accountId}.{context.Url?.authority}{context.Url?.path}")
                    {
                        AuthSchemes = AuthSchemes1,
                    };
                case 2:
                    throw new AmazonClientException("Provided endpoint is not a valid URL");
                case 3:
                    throw new AmazonClientException("Invalid Configuration: FIPS and custom endpoint are not supported");
                case 4:
                    return new Endpoint($"https://{context.ParsedArn?.accountId}.cloudfront-kvs.global.api.aws")
                    {
                        AuthSchemes = AuthSchemes1,
                    };
                case 5:
                    throw new AmazonClientException($"Client was configured for partition `{context.PartitionResult?.name}` but Kvs ARN has `{context.ParsedArn?.partition}`");
                case 6:
                    throw new AmazonClientException("A valid partition could not be determined");
                case 7:
                    return new Endpoint($"https://{context.ParsedArn?.accountId}.cloudfront-kvs.global.api.amazonwebservices.eu")
                    {
                        AuthSchemes = AuthSchemes1,
                    };
                case 8:
                    throw new AmazonClientException("Invalid Configuration: FIPS is not supported with CloudFront-KeyValueStore.");
                case 9:
                    throw new AmazonClientException($"CloudFront-KeyValueStore is not supported in partition `{context.ParsedArn?.partition}`");
                case 10:
                    throw new AmazonClientException($"ARN resource type is invalid. Expected `key-value-store`, found: `{context.ArnType}`");
                case 11:
                    throw new AmazonClientException("No resource type found in the KVS ARN. Resource type must be `key-value-store`.");
                case 12:
                    throw new AmazonClientException($"Provided ARN must be a global resource ARN. Found: `{context.ParsedArn?.region}`");
                case 13:
                    throw new AmazonClientException($"Provided ARN is not a valid CloudFront Service ARN. Found: `{context.ParsedArn?.service}`");
                case 14:
                    throw new AmazonClientException("KVS ARN must be a valid ARN");
                case 15:
                    throw new AmazonClientException("KVS ARN must be provided to use this service");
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
                    return IsSet(context.Parameters.KvsARN);
                case 1:
                    return (context.ParsedArn = ParseArn(context.Parameters.KvsARN)) != null;
                case 2:
                    return StringEquals(context.ParsedArn?.service, "cloudfront");
                case 3:
                    return StringEquals(context.ParsedArn?.region, "");
                case 4:
                    return (context.ArnType = ListItemOrNull(context.ParsedArn?.resourceId, 0)) != null;
                case 5:
                    return StringEquals(context.ArnType, "");
                case 6:
                    return StringEquals(context.ArnType, "key-value-store");
                case 7:
                    return StringEquals(context.ParsedArn?.partition, "aws");
                case 8:
                    return StringEquals(context.ParsedArn?.partition, "aws-eusc");
                case 9:
                    return BooleanEquals(context.Parameters.UseFIPS, true);
                case 10:
                    return IsSet(context.Parameters.Region);
                case 11:
                    return (context.PartitionResult = Partition(context.Parameters.Region)) != null;
                case 12:
                    return StringEquals(context.ParsedArn?.partition, context.PartitionResult?.name);
                case 13:
                    return IsSet(context.Parameters.Endpoint);
                case 14:
                    return (context.Url = ParseURL(context.Parameters.Endpoint)) != null;
                default:
                    throw new AmazonClientException($"Unknown BDD condition index {conditionIndex}");
            }
        }
    }
}
