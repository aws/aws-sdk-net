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
using Amazon.S3.Endpoints;

namespace Amazon.S3.Internal
{
    /// <summary>
    /// Amazon S3 endpoint provider.
    /// <para />
    /// Resolves endpoint for given set of <see cref="S3EndpointParameters"/>.
    /// Can throw <see cref="AmazonClientException"/> if endpoint resolution is unsuccessful.
    /// </summary>
    public class AmazonS3EndpointProvider : IEndpointProvider, IBddConditionEvaluator<AmazonS3EndpointProvider.Context>
    {
        private sealed class Context
        {
            public S3EndpointParameters Parameters { get; }
            public global::Amazon.Runtime.Internal.Endpoints.StandardLibrary.Partition PartitionResult { get; set; }
            public string AccessPointSuffix { get; set; }
            public string RegionPrefix { get; set; }
            public string OutpostIdSsa2 { get; set; }
            public string HardwareType { get; set; }
            public string S3eDs { get; set; }
            public string S3eFips { get; set; }
            public string S3eAuth { get; set; }
            public global::Amazon.Runtime.Internal.Endpoints.StandardLibrary.URL Url { get; set; }
            public global::Amazon.Runtime.Internal.Endpoints.StandardLibrary.Arn BucketArn { get; set; }
            public string S3expressAvailabilityZoneId { get; set; }
            public string UriEncodedBucket { get; set; }
            public string ArnType { get; set; }
            public string AccessPointNameSsa1 { get; set; }
            public global::Amazon.Runtime.Internal.Endpoints.StandardLibrary.Partition BucketPartition { get; set; }
            public string OutpostIdSsa1 { get; set; }
            public string OutpostType { get; set; }
            public string AccessPointNameSsa2 { get; set; }

            public Context(S3EndpointParameters parameters)
            {
                Parameters = parameters;
            }
        }

        private static readonly int[] Nodes = BddNodeDecoder.Decode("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");
        private const int Root = 2;
        private static readonly EndpointAuthScheme[] AuthSchemes1 = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", "s3", "us-east-1", null, true) };
        private static readonly EndpointAuthScheme[] AuthSchemes2 = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4a", "s3", null, new List<string> { "*" }, true) };

        /// <summary>
        /// Resolves the endpoint for S3EndpointParameters.
        /// </summary>
        public Endpoint ResolveEndpoint(EndpointParameters parameters)
        {
            if (parameters == null)
            {
                throw new ArgumentNullException("parameters");
            }
            var typed = (S3EndpointParameters)parameters;
            if (typed.UseFIPS == null)
            {
                throw new AmazonClientException("UseFIPS parameter must be set for endpoint resolution");
            }
            if (typed.UseDualStack == null)
            {
                throw new AmazonClientException("UseDualStack parameter must be set for endpoint resolution");
            }
            if (typed.ForcePathStyle == null)
            {
                throw new AmazonClientException("ForcePathStyle parameter must be set for endpoint resolution");
            }
            if (typed.Accelerate == null)
            {
                throw new AmazonClientException("Accelerate parameter must be set for endpoint resolution");
            }
            if (typed.UseGlobalEndpoint == null)
            {
                throw new AmazonClientException("UseGlobalEndpoint parameter must be set for endpoint resolution");
            }
            if (typed.DisableMultiRegionAccessPoints == null)
            {
                throw new AmazonClientException("DisableMultiRegionAccessPoints parameter must be set for endpoint resolution");
            }

            var context = new Context(typed);
            var result = BddEvaluator.Evaluate(Nodes, Root, this, context);
            switch (result)
            {
                case 0:
                    throw new AmazonClientException("Cannot resolve endpoint");
                case 1:
                    throw new AmazonClientException("Accelerate cannot be used with FIPS");
                case 2:
                    throw new AmazonClientException("Cannot set dual-stack in combination with a custom endpoint.");
                case 3:
                    throw new AmazonClientException("A custom endpoint cannot be combined with FIPS");
                case 4:
                    throw new AmazonClientException("A custom endpoint cannot be combined with S3 Accelerate");
                case 5:
                    throw new AmazonClientException("Partition does not support FIPS");
                case 6:
                    throw new AmazonClientException("S3Express does not support S3 Accelerate.");
                case 7:
                    return new Endpoint($"{context.Url?.scheme}://{context.Url?.authority}/{context.UriEncodedBucket}{context.Url?.path}")
                    {
                        AuthSchemes = new EndpointAuthScheme[] { new EndpointAuthScheme($"{context.S3eAuth}", "s3express", $"{context.Parameters.Region}", null, true) },
                        Attributes = new PropertyBag { ["backend"] = "S3Express" },
                    };
                case 8:
                    return new Endpoint($"{context.Url?.scheme}://{context.Parameters.Bucket}.{context.Url?.authority}{context.Url?.path}")
                    {
                        AuthSchemes = new EndpointAuthScheme[] { new EndpointAuthScheme($"{context.S3eAuth}", "s3express", $"{context.Parameters.Region}", null, true) },
                        Attributes = new PropertyBag { ["backend"] = "S3Express" },
                    };
                case 9:
                    throw new AmazonClientException("S3Express bucket name is not a valid virtual hostable name.");
                case 10:
                    return new Endpoint($"https://s3express-control{context.S3eFips}{context.S3eDs}.{context.Parameters.Region}.{context.PartitionResult?.dnsSuffix}/{context.UriEncodedBucket}")
                    {
                        AuthSchemes = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", "s3express", $"{context.Parameters.Region}", null, true) },
                        Attributes = new PropertyBag { ["backend"] = "S3Express" },
                    };
                case 11:
                    return new Endpoint($"https://{context.Parameters.Bucket}.s3express{context.S3eFips}-{context.S3expressAvailabilityZoneId}{context.S3eDs}.{context.Parameters.Region}.{context.PartitionResult?.dnsSuffix}")
                    {
                        AuthSchemes = new EndpointAuthScheme[] { new EndpointAuthScheme($"{context.S3eAuth}", "s3express", $"{context.Parameters.Region}", null, true) },
                        Attributes = new PropertyBag { ["backend"] = "S3Express" },
                    };
                case 12:
                    throw new AmazonClientException("Unrecognized S3Express bucket name format.");
                case 13:
                    return new Endpoint($"{context.Url?.scheme}://{context.Url?.authority}{context.Url?.path}")
                    {
                        AuthSchemes = new EndpointAuthScheme[] { new EndpointAuthScheme($"{context.S3eAuth}", "s3express", $"{context.Parameters.Region}", null, true) },
                        Attributes = new PropertyBag { ["backend"] = "S3Express" },
                    };
                case 14:
                    return new Endpoint($"https://s3express-control{context.S3eFips}{context.S3eDs}.{context.Parameters.Region}.{context.PartitionResult?.dnsSuffix}")
                    {
                        AuthSchemes = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", "s3express", $"{context.Parameters.Region}", null, true) },
                        Attributes = new PropertyBag { ["backend"] = "S3Express" },
                    };
                case 15:
                    throw new AmazonClientException("Expected a endpoint to be specified but no endpoint was found");
                case 16:
                    return new Endpoint($"https://{context.Parameters.Bucket}.ec2.{context.Url?.authority}")
                    {
                        AuthSchemes = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4a", "s3-outposts", null, new List<string> { "*" }, true), new EndpointAuthScheme("sigv4", "s3-outposts", $"{context.Parameters.Region}", null, true) },
                    };
                case 17:
                    return new Endpoint($"https://{context.Parameters.Bucket}.ec2.s3-outposts.{context.Parameters.Region}.{context.PartitionResult?.dnsSuffix}")
                    {
                        AuthSchemes = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4a", "s3-outposts", null, new List<string> { "*" }, true), new EndpointAuthScheme("sigv4", "s3-outposts", $"{context.Parameters.Region}", null, true) },
                    };
                case 18:
                    return new Endpoint($"https://{context.Parameters.Bucket}.op-{context.OutpostIdSsa2}.{context.Url?.authority}")
                    {
                        AuthSchemes = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4a", "s3-outposts", null, new List<string> { "*" }, true), new EndpointAuthScheme("sigv4", "s3-outposts", $"{context.Parameters.Region}", null, true) },
                    };
                case 19:
                    return new Endpoint($"https://{context.Parameters.Bucket}.op-{context.OutpostIdSsa2}.s3-outposts.{context.Parameters.Region}.{context.PartitionResult?.dnsSuffix}")
                    {
                        AuthSchemes = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4a", "s3-outposts", null, new List<string> { "*" }, true), new EndpointAuthScheme("sigv4", "s3-outposts", $"{context.Parameters.Region}", null, true) },
                    };
                case 20:
                    throw new AmazonClientException($"Unrecognized hardware type: \"Expected hardware type o or e but got {context.HardwareType}\"");
                case 21:
                    throw new AmazonClientException("Invalid Outposts Bucket alias - it must be a valid bucket name.");
                case 22:
                    throw new AmazonClientException("Invalid ARN: The outpost Id must only contain a-z, A-Z, 0-9 and `-`.");
                case 23:
                    throw new AmazonClientException($"Custom endpoint `{context.Parameters.Endpoint}` was not a valid URI");
                case 24:
                    throw new AmazonClientException("S3 Accelerate cannot be used in this region");
                case 25:
                    return new Endpoint($"https://{context.Parameters.Bucket}.s3-fips.dualstack.us-east-1.{context.PartitionResult?.dnsSuffix}")
                    {
                        AuthSchemes = AuthSchemes1,
                    };
                case 26:
                    return new Endpoint($"https://{context.Parameters.Bucket}.s3-fips.dualstack.{context.Parameters.Region}.{context.PartitionResult?.dnsSuffix}")
                    {
                        AuthSchemes = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", "s3", $"{context.Parameters.Region}", null, true) },
                    };
                case 27:
                    return new Endpoint($"https://{context.Parameters.Bucket}.s3-fips.us-east-1.{context.PartitionResult?.dnsSuffix}")
                    {
                        AuthSchemes = AuthSchemes1,
                    };
                case 28:
                    return new Endpoint($"https://{context.Parameters.Bucket}.s3-fips.{context.Parameters.Region}.{context.PartitionResult?.dnsSuffix}")
                    {
                        AuthSchemes = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", "s3", $"{context.Parameters.Region}", null, true) },
                    };
                case 29:
                    return new Endpoint($"https://{context.Parameters.Bucket}.s3-accelerate.dualstack.us-east-1.{context.PartitionResult?.dnsSuffix}")
                    {
                        AuthSchemes = AuthSchemes1,
                    };
                case 30:
                    return new Endpoint($"https://{context.Parameters.Bucket}.s3-accelerate.dualstack.{context.PartitionResult?.dnsSuffix}")
                    {
                        AuthSchemes = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", "s3", $"{context.Parameters.Region}", null, true) },
                    };
                case 31:
                    return new Endpoint($"https://{context.Parameters.Bucket}.s3.dualstack.us-east-1.{context.PartitionResult?.dnsSuffix}")
                    {
                        AuthSchemes = AuthSchemes1,
                    };
                case 32:
                    return new Endpoint($"https://{context.Parameters.Bucket}.s3.dualstack.{context.Parameters.Region}.{context.PartitionResult?.dnsSuffix}")
                    {
                        AuthSchemes = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", "s3", $"{context.Parameters.Region}", null, true) },
                    };
                case 33:
                    return new Endpoint($"{context.Url?.scheme}://{context.Url?.authority}{context.Url?.normalizedPath}{context.Parameters.Bucket}")
                    {
                        AuthSchemes = AuthSchemes1,
                    };
                case 34:
                    return new Endpoint($"{context.Url?.scheme}://{context.Parameters.Bucket}.{context.Url?.authority}{context.Url?.path}")
                    {
                        AuthSchemes = AuthSchemes1,
                    };
                case 35:
                    return new Endpoint($"{context.Url?.scheme}://{context.Url?.authority}{context.Url?.normalizedPath}{context.Parameters.Bucket}")
                    {
                        AuthSchemes = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", "s3", $"{context.Parameters.Region}", null, true) },
                    };
                case 36:
                    return new Endpoint($"{context.Url?.scheme}://{context.Parameters.Bucket}.{context.Url?.authority}{context.Url?.path}")
                    {
                        AuthSchemes = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", "s3", $"{context.Parameters.Region}", null, true) },
                    };
                case 37:
                    return new Endpoint($"https://{context.Parameters.Bucket}.s3-accelerate.{context.PartitionResult?.dnsSuffix}")
                    {
                        AuthSchemes = AuthSchemes1,
                    };
                case 38:
                    return new Endpoint($"https://{context.Parameters.Bucket}.s3-accelerate.{context.PartitionResult?.dnsSuffix}")
                    {
                        AuthSchemes = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", "s3", $"{context.Parameters.Region}", null, true) },
                    };
                case 39:
                    return new Endpoint($"https://{context.Parameters.Bucket}.s3.{context.PartitionResult?.dnsSuffix}")
                    {
                        AuthSchemes = AuthSchemes1,
                    };
                case 40:
                    return new Endpoint($"https://{context.Parameters.Bucket}.s3.{context.PartitionResult?.dnsSuffix}")
                    {
                        AuthSchemes = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", "s3", $"{context.Parameters.Region}", null, true) },
                    };
                case 41:
                    return new Endpoint($"https://{context.Parameters.Bucket}.s3.{context.Parameters.Region}.{context.PartitionResult?.dnsSuffix}")
                    {
                        AuthSchemes = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", "s3", $"{context.Parameters.Region}", null, true) },
                    };
                case 42:
                    throw new AmazonClientException("Invalid region: region was not a valid DNS name.");
                case 43:
                    throw new AmazonClientException("S3 Object Lambda does not support Dual-stack");
                case 44:
                    throw new AmazonClientException("S3 Object Lambda does not support S3 Accelerate");
                case 45:
                    throw new AmazonClientException("Access points are not supported for this operation");
                case 46:
                    throw new AmazonClientException($"Invalid configuration: region from ARN `{context.BucketArn?.region}` does not match client region `{context.Parameters.Region}` and UseArnRegion is `false`");
                case 47:
                    throw new AmazonClientException("Invalid ARN: Missing account id");
                case 48:
                    return new Endpoint($"{context.Url?.scheme}://{context.AccessPointNameSsa1}-{context.BucketArn?.accountId}.{context.Url?.authority}{context.Url?.path}")
                    {
                        AuthSchemes = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", "s3-object-lambda", $"{context.BucketArn?.region}", null, true) },
                    };
                case 49:
                    return new Endpoint($"https://{context.AccessPointNameSsa1}-{context.BucketArn?.accountId}.s3-object-lambda-fips.{context.BucketArn?.region}.{context.BucketPartition?.dnsSuffix}")
                    {
                        AuthSchemes = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", "s3-object-lambda", $"{context.BucketArn?.region}", null, true) },
                    };
                case 50:
                    return new Endpoint($"https://{context.AccessPointNameSsa1}-{context.BucketArn?.accountId}.s3-object-lambda.{context.BucketArn?.region}.{context.BucketPartition?.dnsSuffix}")
                    {
                        AuthSchemes = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", "s3-object-lambda", $"{context.BucketArn?.region}", null, true) },
                    };
                case 51:
                    throw new AmazonClientException($"Invalid ARN: The access point name may only contain a-z, A-Z, 0-9 and `-`. Found: `{context.AccessPointNameSsa1}`");
                case 52:
                    throw new AmazonClientException($"Invalid ARN: The account id may only contain a-z, A-Z, 0-9 and `-`. Found: `{context.BucketArn?.accountId}`");
                case 53:
                    throw new AmazonClientException($"Invalid region in ARN: `{context.BucketArn?.region}` (invalid DNS name)");
                case 54:
                    throw new AmazonClientException($"Client was configured for partition `{context.PartitionResult?.name}` but ARN (`{context.Parameters.Bucket}`) has `{context.BucketPartition?.name}`");
                case 55:
                    throw new AmazonClientException("Invalid ARN: The ARN may only contain a single resource component after `accesspoint`.");
                case 56:
                    throw new AmazonClientException("Invalid ARN: bucket ARN is missing a region");
                case 57:
                    throw new AmazonClientException("Invalid ARN: Expected a resource of the format `accesspoint:<accesspoint name>` but no name was provided");
                case 58:
                    throw new AmazonClientException($"Invalid ARN: Object Lambda ARNs only support `accesspoint` arn types, but found: `{context.ArnType}`");
                case 59:
                    throw new AmazonClientException("Access Points do not support S3 Accelerate");
                case 60:
                    return new Endpoint($"https://{context.AccessPointNameSsa1}-{context.BucketArn?.accountId}.s3-accesspoint-fips.dualstack.{context.BucketArn?.region}.{context.BucketPartition?.dnsSuffix}")
                    {
                        AuthSchemes = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", "s3", $"{context.BucketArn?.region}", null, true) },
                    };
                case 61:
                    return new Endpoint($"https://{context.AccessPointNameSsa1}-{context.BucketArn?.accountId}.s3-accesspoint-fips.{context.BucketArn?.region}.{context.BucketPartition?.dnsSuffix}")
                    {
                        AuthSchemes = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", "s3", $"{context.BucketArn?.region}", null, true) },
                    };
                case 62:
                    return new Endpoint($"https://{context.AccessPointNameSsa1}-{context.BucketArn?.accountId}.s3-accesspoint.dualstack.{context.BucketArn?.region}.{context.BucketPartition?.dnsSuffix}")
                    {
                        AuthSchemes = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", "s3", $"{context.BucketArn?.region}", null, true) },
                    };
                case 63:
                    return new Endpoint($"{context.Url?.scheme}://{context.AccessPointNameSsa1}-{context.BucketArn?.accountId}.{context.Url?.authority}{context.Url?.path}")
                    {
                        AuthSchemes = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", "s3", $"{context.BucketArn?.region}", null, true) },
                    };
                case 64:
                    return new Endpoint($"https://{context.AccessPointNameSsa1}-{context.BucketArn?.accountId}.s3-accesspoint.{context.BucketArn?.region}.{context.BucketPartition?.dnsSuffix}")
                    {
                        AuthSchemes = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", "s3", $"{context.BucketArn?.region}", null, true) },
                    };
                case 65:
                    throw new AmazonClientException($"Invalid ARN: The ARN was not for the S3 service, found: {context.BucketArn?.service}");
                case 66:
                    throw new AmazonClientException("S3 MRAP does not support dual-stack");
                case 67:
                    throw new AmazonClientException("S3 MRAP does not support FIPS");
                case 68:
                    throw new AmazonClientException("S3 MRAP does not support S3 Accelerate");
                case 69:
                    throw new AmazonClientException("Invalid configuration: Multi-Region Access Point ARNs are disabled.");
                case 70:
                    return new Endpoint($"https://{context.AccessPointNameSsa1}.accesspoint.s3-global.{context.PartitionResult?.dnsSuffix}")
                    {
                        AuthSchemes = AuthSchemes2,
                    };
                case 71:
                    throw new AmazonClientException($"Client was configured for partition `{context.PartitionResult?.name}` but bucket referred to partition `{context.BucketArn?.partition}`");
                case 72:
                    throw new AmazonClientException("Invalid Access Point Name");
                case 73:
                    throw new AmazonClientException("S3 Outposts does not support Dual-stack");
                case 74:
                    throw new AmazonClientException("S3 Outposts does not support FIPS");
                case 75:
                    throw new AmazonClientException("S3 Outposts does not support S3 Accelerate");
                case 76:
                    throw new AmazonClientException("Invalid Arn: Outpost Access Point ARN contains sub resources");
                case 77:
                    return new Endpoint($"https://{context.AccessPointNameSsa2}-{context.BucketArn?.accountId}.{context.OutpostIdSsa1}.{context.Url?.authority}")
                    {
                        AuthSchemes = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4a", "s3-outposts", null, new List<string> { "*" }, true), new EndpointAuthScheme("sigv4", "s3-outposts", $"{context.BucketArn?.region}", null, true) },
                    };
                case 78:
                    return new Endpoint($"https://{context.AccessPointNameSsa2}-{context.BucketArn?.accountId}.{context.OutpostIdSsa1}.s3-outposts.{context.BucketArn?.region}.{context.BucketPartition?.dnsSuffix}")
                    {
                        AuthSchemes = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4a", "s3-outposts", null, new List<string> { "*" }, true), new EndpointAuthScheme("sigv4", "s3-outposts", $"{context.BucketArn?.region}", null, true) },
                    };
                case 79:
                    throw new AmazonClientException($"Invalid ARN: The access point name may only contain a-z, A-Z, 0-9 and `-`. Found: `{context.AccessPointNameSsa2}`");
                case 80:
                    throw new AmazonClientException($"Expected an outpost type `accesspoint`, found {context.OutpostType}");
                case 81:
                    throw new AmazonClientException("Invalid ARN: expected an access point name");
                case 82:
                    throw new AmazonClientException("Invalid ARN: Expected a 4-component resource");
                case 83:
                    throw new AmazonClientException($"Invalid ARN: The outpost Id may only contain a-z, A-Z, 0-9 and `-`. Found: `{context.OutpostIdSsa1}`");
                case 84:
                    throw new AmazonClientException("Invalid ARN: The Outpost Id was not set");
                case 85:
                    throw new AmazonClientException($"Invalid ARN: Unrecognized format: {context.Parameters.Bucket} (type: {context.ArnType})");
                case 86:
                    throw new AmazonClientException("Invalid ARN: No ARN type specified");
                case 87:
                    throw new AmazonClientException($"Invalid ARN: `{context.Parameters.Bucket}` was not a valid ARN");
                case 88:
                    throw new AmazonClientException("Path-style addressing cannot be used with ARN buckets");
                case 89:
                    return new Endpoint($"https://s3-fips.dualstack.us-east-1.{context.PartitionResult?.dnsSuffix}/{context.UriEncodedBucket}")
                    {
                        AuthSchemes = AuthSchemes1,
                    };
                case 90:
                    return new Endpoint($"https://s3-fips.dualstack.{context.Parameters.Region}.{context.PartitionResult?.dnsSuffix}/{context.UriEncodedBucket}")
                    {
                        AuthSchemes = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", "s3", $"{context.Parameters.Region}", null, true) },
                    };
                case 91:
                    return new Endpoint($"https://s3-fips.us-east-1.{context.PartitionResult?.dnsSuffix}/{context.UriEncodedBucket}")
                    {
                        AuthSchemes = AuthSchemes1,
                    };
                case 92:
                    return new Endpoint($"https://s3-fips.{context.Parameters.Region}.{context.PartitionResult?.dnsSuffix}/{context.UriEncodedBucket}")
                    {
                        AuthSchemes = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", "s3", $"{context.Parameters.Region}", null, true) },
                    };
                case 93:
                    return new Endpoint($"https://s3.dualstack.us-east-1.{context.PartitionResult?.dnsSuffix}/{context.UriEncodedBucket}")
                    {
                        AuthSchemes = AuthSchemes1,
                    };
                case 94:
                    return new Endpoint($"https://s3.dualstack.{context.Parameters.Region}.{context.PartitionResult?.dnsSuffix}/{context.UriEncodedBucket}")
                    {
                        AuthSchemes = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", "s3", $"{context.Parameters.Region}", null, true) },
                    };
                case 95:
                    return new Endpoint($"{context.Url?.scheme}://{context.Url?.authority}{context.Url?.normalizedPath}{context.UriEncodedBucket}")
                    {
                        AuthSchemes = AuthSchemes1,
                    };
                case 96:
                    return new Endpoint($"{context.Url?.scheme}://{context.Url?.authority}{context.Url?.normalizedPath}{context.UriEncodedBucket}")
                    {
                        AuthSchemes = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", "s3", $"{context.Parameters.Region}", null, true) },
                    };
                case 97:
                    return new Endpoint($"https://s3.{context.PartitionResult?.dnsSuffix}/{context.UriEncodedBucket}")
                    {
                        AuthSchemes = AuthSchemes1,
                    };
                case 98:
                    return new Endpoint($"https://s3.{context.PartitionResult?.dnsSuffix}/{context.UriEncodedBucket}")
                    {
                        AuthSchemes = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", "s3", $"{context.Parameters.Region}", null, true) },
                    };
                case 99:
                    return new Endpoint($"https://s3.{context.Parameters.Region}.{context.PartitionResult?.dnsSuffix}/{context.UriEncodedBucket}")
                    {
                        AuthSchemes = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", "s3", $"{context.Parameters.Region}", null, true) },
                    };
                case 100:
                    throw new AmazonClientException("Path-style addressing cannot be used with S3 Accelerate");
                case 101:
                    return new Endpoint($"{context.Url?.scheme}://{context.Url?.authority}{context.Url?.path}")
                    {
                        AuthSchemes = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", "s3-object-lambda", $"{context.Parameters.Region}", null, true) },
                    };
                case 102:
                    return new Endpoint($"https://s3-object-lambda-fips.{context.Parameters.Region}.{context.PartitionResult?.dnsSuffix}")
                    {
                        AuthSchemes = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", "s3-object-lambda", $"{context.Parameters.Region}", null, true) },
                    };
                case 103:
                    return new Endpoint($"https://s3-object-lambda.{context.Parameters.Region}.{context.PartitionResult?.dnsSuffix}")
                    {
                        AuthSchemes = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", "s3-object-lambda", $"{context.Parameters.Region}", null, true) },
                    };
                case 104:
                    return new Endpoint($"https://s3-fips.dualstack.us-east-1.{context.PartitionResult?.dnsSuffix}")
                    {
                        AuthSchemes = AuthSchemes1,
                    };
                case 105:
                    return new Endpoint($"https://s3-fips.dualstack.{context.Parameters.Region}.{context.PartitionResult?.dnsSuffix}")
                    {
                        AuthSchemes = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", "s3", $"{context.Parameters.Region}", null, true) },
                    };
                case 106:
                    return new Endpoint($"https://s3-fips.us-east-1.{context.PartitionResult?.dnsSuffix}")
                    {
                        AuthSchemes = AuthSchemes1,
                    };
                case 107:
                    return new Endpoint($"https://s3-fips.{context.Parameters.Region}.{context.PartitionResult?.dnsSuffix}")
                    {
                        AuthSchemes = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", "s3", $"{context.Parameters.Region}", null, true) },
                    };
                case 108:
                    return new Endpoint($"https://s3.dualstack.us-east-1.{context.PartitionResult?.dnsSuffix}")
                    {
                        AuthSchemes = AuthSchemes1,
                    };
                case 109:
                    return new Endpoint($"https://s3.dualstack.{context.Parameters.Region}.{context.PartitionResult?.dnsSuffix}")
                    {
                        AuthSchemes = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", "s3", $"{context.Parameters.Region}", null, true) },
                    };
                case 110:
                    return new Endpoint($"{context.Url?.scheme}://{context.Url?.authority}{context.Url?.path}")
                    {
                        AuthSchemes = AuthSchemes1,
                    };
                case 111:
                    return new Endpoint($"{context.Url?.scheme}://{context.Url?.authority}{context.Url?.path}")
                    {
                        AuthSchemes = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", "s3", $"{context.Parameters.Region}", null, true) },
                    };
                case 112:
                    return new Endpoint($"https://s3.{context.PartitionResult?.dnsSuffix}")
                    {
                        AuthSchemes = AuthSchemes1,
                    };
                case 113:
                    return new Endpoint($"https://s3.{context.PartitionResult?.dnsSuffix}")
                    {
                        AuthSchemes = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", "s3", $"{context.Parameters.Region}", null, true) },
                    };
                case 114:
                    return new Endpoint($"https://s3.{context.Parameters.Region}.{context.PartitionResult?.dnsSuffix}")
                    {
                        AuthSchemes = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", "s3", $"{context.Parameters.Region}", null, true) },
                    };
                case 115:
                    throw new AmazonClientException("A region must be set when sending requests to S3.");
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
                    return BooleanEquals(context.Parameters.Accelerate, true);
                case 2:
                    return BooleanEquals(context.Parameters.UseFIPS, true);
                case 3:
                    return BooleanEquals(context.Parameters.UseDualStack, true);
                case 4:
                    return IsSet(context.Parameters.Endpoint);
                case 5:
                    return IsSet(context.Parameters.Bucket);
                case 6:
                    return StringEquals((Substring((string)context.Parameters.Bucket, 0, 6, true) ?? ""), "--x-s3");
                case 7:
                    return StringEquals((Substring((string)context.Parameters.Bucket, 0, 7, true) ?? ""), "--xa-s3");
                case 8:
                    return (context.PartitionResult = Partition((string)context.Parameters.Region)) != null;
                case 9:
                    return (context.AccessPointSuffix = Substring((string)context.Parameters.Bucket, 0, 7, true)) != null;
                case 10:
                    return StringEquals(context.AccessPointSuffix, "--op-s3");
                case 11:
                    return (context.RegionPrefix = Substring((string)context.Parameters.Bucket, 8, 12, true)) != null;
                case 12:
                    return (context.OutpostIdSsa2 = Substring((string)context.Parameters.Bucket, 32, 49, true)) != null;
                case 13:
                    return (context.HardwareType = Substring((string)context.Parameters.Bucket, 49, 50, true)) != null;
                case 14:
                    return BooleanEquals(context.Parameters.ForcePathStyle, true);
                case 15:
                    return StringEquals(context.PartitionResult?.name, "aws-cn");
                case 16:
                    return (context.S3eDs = (context.Parameters.UseDualStack == true ? ".dualstack" : "")) != null;
                case 17:
                    return IsValidHostLabel((string)context.OutpostIdSsa2, false);
                case 18:
                    return (context.S3eFips = (context.Parameters.UseFIPS == true ? "-fips" : "")) != null;
                case 19:
                    return (context.S3eAuth = ((context.Parameters.DisableS3ExpressSessionAuth ?? false) == true ? "sigv4" : "sigv4-s3express")) != null;
                case 20:
                    return IsVirtualHostableS3Bucket((string)context.Parameters.Bucket, false);
                case 21:
                    return (context.Url = ParseURL((string)context.Parameters.Endpoint)) != null;
                case 22:
                    return BooleanEquals((context.Parameters.UseS3ExpressControlEndpoint ?? false), true);
                case 23:
                    return IsVirtualHostableS3Bucket((string)context.Parameters.Bucket, true);
                case 24:
                    return StringEquals(context.Url?.scheme, "http");
                case 25:
                    return IsValidHostLabel((string)context.Parameters.Region, false);
                case 26:
                    return (context.BucketArn = ParseArn((string)context.Parameters.Bucket)) != null;
                case 27:
                    return (context.S3expressAvailabilityZoneId = ListItemOrNull(Split((string)context.Parameters.Bucket, "--", 0), -2)) != null;
                case 28:
                    return StringEquals((Substring((string)context.Parameters.Bucket, 0, 4, false) ?? ""), "arn:");
                case 29:
                    return StringEquals((Substring((string)context.Parameters.Bucket, 16, 18, true) ?? ""), "--");
                case 30:
                    return BooleanEquals(context.Url?.isIp, true);
                case 31:
                    return StringEquals((Substring((string)context.Parameters.Bucket, 21, 23, true) ?? ""), "--");
                case 32:
                    return StringEquals((Substring((string)context.Parameters.Bucket, 27, 29, true) ?? ""), "--");
                case 33:
                    return StringEquals(context.RegionPrefix, "beta");
                case 34:
                    return (context.UriEncodedBucket = UriEncode((string)context.Parameters.Bucket)) != null;
                case 35:
                    return IsValidHostLabel((string)context.Parameters.Region, true);
                case 36:
                    return BooleanEquals((context.Parameters.UseObjectLambdaEndpoint ?? false), true);
                case 37:
                    return (context.ArnType = ListItemOrNull(context.BucketArn?.resourceId, 0)) != null;
                case 38:
                    return StringEquals(context.ArnType, "");
                case 39:
                    return StringEquals(context.ArnType, "accesspoint");
                case 40:
                    return (context.AccessPointNameSsa1 = ListItemOrNull(context.BucketArn?.resourceId, 1)) != null;
                case 41:
                    return StringEquals(context.AccessPointNameSsa1, "");
                case 42:
                    return StringEquals(context.BucketArn?.region, "");
                case 43:
                    return StringEquals((Substring((string)context.Parameters.Bucket, 14, 16, true) ?? ""), "--");
                case 44:
                    return StringEquals(context.HardwareType, "e");
                case 45:
                    return StringEquals(context.HardwareType, "o");
                case 46:
                    return StringEquals(context.Parameters.Region, "aws-global");
                case 47:
                    return StringEquals((Substring((string)context.Parameters.Bucket, 19, 21, true) ?? ""), "--");
                case 48:
                    return StringEquals(context.BucketArn?.service, "s3-object-lambda");
                case 49:
                    return BooleanEquals((context.Parameters.DisableAccessPoints ?? false), true);
                case 50:
                    return StringEquals(context.BucketArn?.service, "s3-outposts");
                case 51:
                    return (context.BucketPartition = Partition((string)context.BucketArn?.region)) != null;
                case 52:
                    return IsValidHostLabel((string)context.AccessPointNameSsa1, true);
                case 53:
                    return StringEquals((Substring((string)context.Parameters.Bucket, 26, 28, true) ?? ""), "--");
                case 54:
                    return StringEquals((Substring((string)context.Parameters.Bucket, 15, 17, true) ?? ""), "--");
                case 55:
                    return ListItemOrNull(context.BucketArn?.resourceId, 4) != null;
                case 56:
                    return StringEquals((Substring((string)context.Parameters.Bucket, 20, 22, true) ?? ""), "--");
                case 57:
                    return BooleanEquals(context.Parameters.UseGlobalEndpoint, true);
                case 58:
                    return StringEquals(context.Parameters.Region, "us-east-1");
                case 59:
                    return (context.OutpostIdSsa1 = ListItemOrNull(context.BucketArn?.resourceId, 1)) != null;
                case 60:
                    return BooleanEquals((context.Parameters.UseArnRegion ?? true), true);
                case 61:
                    return IsValidHostLabel((string)context.OutpostIdSsa1, false);
                case 62:
                    return (context.OutpostType = ListItemOrNull(context.BucketArn?.resourceId, 2)) != null;
                case 63:
                    return StringEquals(context.Parameters.Region, context.BucketArn?.region);
                case 64:
                    return StringEquals(context.BucketPartition?.name, context.PartitionResult?.name);
                case 65:
                    return BooleanEquals(context.Parameters.DisableMultiRegionAccessPoints, true);
                case 66:
                    return IsValidHostLabel((string)context.BucketArn?.region, true);
                case 67:
                    return StringEquals(context.BucketArn?.partition, context.PartitionResult?.name);
                case 68:
                    return StringEquals(context.BucketArn?.accountId, "");
                case 69:
                    return StringEquals(context.BucketArn?.service, "s3");
                case 70:
                    return IsValidHostLabel((string)context.BucketArn?.accountId, false);
                case 71:
                    return (context.AccessPointNameSsa2 = ListItemOrNull(context.BucketArn?.resourceId, 3)) != null;
                case 72:
                    return IsValidHostLabel((string)context.AccessPointNameSsa1, false);
                case 73:
                    return StringEquals(context.OutpostType, "accesspoint");
                case 74:
                    return IsValidHostLabel((string)context.AccessPointNameSsa2, false);
                default:
                    throw new AmazonClientException($"Unknown BDD condition index {conditionIndex}");
            }
        }
    }
}
