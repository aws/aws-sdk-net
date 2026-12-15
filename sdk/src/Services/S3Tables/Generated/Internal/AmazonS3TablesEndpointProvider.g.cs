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
using Amazon.S3Tables.Endpoints;

namespace Amazon.S3Tables.Internal
{
    /// <summary>
    /// Amazon S3 Tables endpoint provider.
    /// <para />
    /// Resolves endpoint for given set of <see cref="S3TablesEndpointParameters"/>.
    /// Can throw <see cref="AmazonClientException"/> if endpoint resolution is unsuccessful.
    /// </summary>
    public class AmazonS3TablesEndpointProvider : IEndpointProvider, IBddConditionEvaluator<AmazonS3TablesEndpointProvider.Context>
    {
        private sealed class Context
        {
            public S3TablesEndpointParameters Parameters { get; }
            public global::Amazon.Runtime.Internal.Endpoints.StandardLibrary.URL ParsedEndpoint { get; set; }
            public global::Amazon.Runtime.Internal.Endpoints.StandardLibrary.Partition PartitionResult { get; set; }
            public global::Amazon.Runtime.Internal.Endpoints.StandardLibrary.Arn ParsedTableResourceArn { get; set; }
            public string TableResourceAccountId { get; set; }

            public Context(S3TablesEndpointParameters parameters)
            {
                Parameters = parameters;
            }
        }

        private static readonly int[] Nodes = BddNodeDecoder.Decode("/////wAAAAH/////AAAAAAAAAA0AAAADAAAAAQAAABoAAAAEAAAAAwAAAAUF9eERAAAABQAAAAYF9eERAAAADQAAAAkAAAAHAAAADgAAAAgF9eEQAAAADwX14Q4F9eEPAAAADgAAAAsAAAAKAAAAEAX14QwF9eENAAAADwAAAAwF9eELAAAAEAX14QoF9eELAAAAAQAAABgAAAAOAAAAAwAAAA8F9eERAAAABQAAABAF9eERAAAABgAAABEF9eECAAAABwAAABIF9eECAAAACAAAABMF9eECAAAACQAAABQF9eECAAAACgAAABUF9eECAAAACwAAABYF9eEDAAAADAAAABcF9eEEAAAADQX14QUF9eEGAAAAAgAAABkAAAAaAAAABAAAABwAAAAaAAAADQX14QcAAAAbAAAADgX14QgF9eEJAAAABgAAAB0F9eECAAAABwAAAB4F9eECAAAACAAAAB8F9eECAAAACQAAACAF9eECAAAACgX14QEF9eEC");
        private const int Root = 2;

        /// <summary>
        /// Resolves the endpoint for S3TablesEndpointParameters.
        /// </summary>
        public Endpoint ResolveEndpoint(EndpointParameters parameters)
        {
            if (parameters == null)
            {
                throw new ArgumentNullException("parameters");
            }
            var typed = (S3TablesEndpointParameters)parameters;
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
                    return new Endpoint($"{context.ParsedEndpoint?.scheme}://{context.TableResourceAccountId}.{context.ParsedEndpoint?.authority}{context.ParsedEndpoint?.path}");
                case 2:
                    throw new AmazonClientException("The S3 Tables PutRows data-plane endpoint requires an s3tables ARN with a valid account ID");
                case 3:
                    throw new AmazonClientException($"The addressed ARN is in partition {context.ParsedTableResourceArn?.partition} but the client resolves to {context.PartitionResult?.name}");
                case 4:
                    throw new AmazonClientException($"The addressed ARN is in region {context.ParsedTableResourceArn?.region} but the client is configured for {context.Parameters.Region}");
                case 5:
                    return new Endpoint($"https://{context.TableResourceAccountId}.putrows.s3tables-data-fips.{context.Parameters.Region}.{context.PartitionResult?.dualStackDnsSuffix}")
                    {
                        AuthSchemes = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", "s3tables", $"{context.Parameters.Region}", null, null) },
                    };
                case 6:
                    return new Endpoint($"https://{context.TableResourceAccountId}.putrows.s3tables-data.{context.Parameters.Region}.{context.PartitionResult?.dualStackDnsSuffix}")
                    {
                        AuthSchemes = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", "s3tables", $"{context.Parameters.Region}", null, null) },
                    };
                case 7:
                    throw new AmazonClientException("Invalid Configuration: FIPS and custom endpoint are not supported");
                case 8:
                    throw new AmazonClientException("Invalid Configuration: Dualstack and custom endpoint are not supported");
                case 9:
                    return new Endpoint(context.Parameters.Endpoint);
                case 10:
                    return new Endpoint($"https://s3tables-fips.{context.Parameters.Region}.{context.PartitionResult?.dualStackDnsSuffix}");
                case 11:
                    throw new AmazonClientException("FIPS and DualStack are enabled, but this partition does not support one or both");
                case 12:
                    return new Endpoint($"https://s3tables-fips.{context.Parameters.Region}.{context.PartitionResult?.dnsSuffix}");
                case 13:
                    throw new AmazonClientException("FIPS is enabled but this partition does not support FIPS");
                case 14:
                    return new Endpoint($"https://s3tables.{context.Parameters.Region}.{context.PartitionResult?.dualStackDnsSuffix}");
                case 15:
                    throw new AmazonClientException("DualStack is enabled but this partition does not support DualStack");
                case 16:
                    return new Endpoint($"https://s3tables.{context.Parameters.Region}.{context.PartitionResult?.dnsSuffix}");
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
                    return BooleanEquals((context.Parameters.IsPutRowsEndpoint ?? false), true);
                case 1:
                    return IsSet(context.Parameters.Endpoint);
                case 2:
                    return (context.ParsedEndpoint = ParseURL(context.Parameters.Endpoint)) != null;
                case 3:
                    return IsSet(context.Parameters.Region);
                case 4:
                    return SubstringEquals(context.ParsedEndpoint?.authority, 0, 8, false, "putrows.");
                case 5:
                    return (context.PartitionResult = Partition(context.Parameters.Region)) != null;
                case 6:
                    return IsSet(context.Parameters.TableResourceArn);
                case 7:
                    return (context.ParsedTableResourceArn = ParseArn(context.Parameters.TableResourceArn)) != null;
                case 8:
                    return (context.TableResourceAccountId = context.ParsedTableResourceArn?.accountId) != null;
                case 9:
                    return IsValidHostLabel(context.TableResourceAccountId, false);
                case 10:
                    return StringEquals(context.ParsedTableResourceArn?.service, "s3tables");
                case 11:
                    return StringEquals(context.ParsedTableResourceArn?.partition, context.PartitionResult?.name);
                case 12:
                    return StringEquals(context.ParsedTableResourceArn?.region, context.Parameters.Region);
                case 13:
                    return BooleanEquals(context.Parameters.UseFIPS, true);
                case 14:
                    return BooleanEquals(context.Parameters.UseDualStack, true);
                case 15:
                    return BooleanEquals(context.PartitionResult?.supportsDualStack, true);
                case 16:
                    return BooleanEquals(context.PartitionResult?.supportsFIPS, true);
                default:
                    throw new AmazonClientException($"Unknown BDD condition index {conditionIndex}");
            }
        }
    }
}
