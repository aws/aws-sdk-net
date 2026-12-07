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
using Amazon.S3Tables.Endpoints;

namespace Amazon.S3Tables.Internal
{
    /// <summary>
    /// Amazon S3 Tables endpoint provider.
    /// <para />
    /// Resolves endpoint for given set of <see cref="S3TablesEndpointParameters"/>.
    /// Can throw <see cref="AmazonClientException"/> if endpoint resolution is unsuccessful.
    /// </summary>
    public class AmazonS3TablesEndpointProvider : IEndpointProvider
    {
        /// <summary>
        /// Resolve endpoint for S3TablesEndpointParameters
        /// </summary>
        public Endpoint ResolveEndpoint(EndpointParameters parameters)
        {
            if (parameters == null)
            {
                throw new ArgumentNullException("parameters");
            }
            if (parameters["UseDualStack"] == null)
            {
                throw new AmazonClientException("UseDualStack parameter must be set for endpoint resolution");
            }
            if (parameters["UseFIPS"] == null)
            {
                throw new AmazonClientException("UseFIPS parameter must be set for endpoint resolution");
            }

            var refs = new Dictionary<string, object>()
            {
                ["UseDualStack"] = parameters["UseDualStack"],
                ["UseFIPS"] = parameters["UseFIPS"],
                ["Endpoint"] = parameters["Endpoint"],
                ["Region"] = parameters["Region"],
                ["IsPutRowsEndpoint"] = parameters["IsPutRowsEndpoint"],
                ["TableResourceArn"] = parameters["TableResourceArn"],
            };
            if (IsSet(refs["Endpoint"]) && IsSet(refs["IsPutRowsEndpoint"]) && Equals(refs["IsPutRowsEndpoint"], true) && (refs["ParsedEndpoint"] = ParseURL((string)refs["Endpoint"])) != null && (refs["OverrideAuthorityPrefix"] = Substring((string)GetAttr(refs["ParsedEndpoint"], "authority"), 0, 8, false)) != null && Equals(refs["OverrideAuthorityPrefix"], "putrows."))
            {
                if (IsSet(refs["TableResourceArn"]) && (refs["ParsedTableResourceArn"] = ParseArn((string)refs["TableResourceArn"])) != null && Equals(GetAttr(refs["ParsedTableResourceArn"], "service"), "s3tables") && (refs["TableResourceAccountId"] = GetAttr(refs["ParsedTableResourceArn"], "accountId")) != null && IsValidHostLabel((string)refs["TableResourceAccountId"], false))
                {
                    return new Endpoint(Interpolate(@"{ParsedEndpoint#scheme}://{TableResourceAccountId}.{ParsedEndpoint#authority}{ParsedEndpoint#path}", refs), InterpolateJson(@"", refs), InterpolateJson(@"", refs));
                }
                throw new AmazonClientException("The S3 Tables PutRows data-plane endpoint requires an s3tables ARN with a valid account ID");
            }
            if (!IsSet(refs["Endpoint"]) && IsSet(refs["IsPutRowsEndpoint"]) && Equals(refs["IsPutRowsEndpoint"], true) && IsSet(refs["Region"]) && (refs["PartitionResult"] = Partition((string)refs["Region"])) != null)
            {
                if (IsSet(refs["TableResourceArn"]) && (refs["ParsedTableResourceArn"] = ParseArn((string)refs["TableResourceArn"])) != null && Equals(GetAttr(refs["ParsedTableResourceArn"], "service"), "s3tables") && (refs["TableResourceAccountId"] = GetAttr(refs["ParsedTableResourceArn"], "accountId")) != null && IsValidHostLabel((string)refs["TableResourceAccountId"], false))
                {
                    if (!Equals(GetAttr(refs["ParsedTableResourceArn"], "partition"), GetAttr(refs["PartitionResult"], "name")))
                    {
                        throw new AmazonClientException(Interpolate(@"The addressed ARN is in partition {ParsedTableResourceArn#partition} but the client resolves to {PartitionResult#name}", refs));
                    }
                    if (!Equals(GetAttr(refs["ParsedTableResourceArn"], "region"), Interpolate(@"{Region}", refs)))
                    {
                        throw new AmazonClientException(Interpolate(@"The addressed ARN is in region {ParsedTableResourceArn#region} but the client is configured for {Region}", refs));
                    }
                    if (Equals(refs["UseFIPS"], true))
                    {
                        return new Endpoint(Interpolate(@"https://{TableResourceAccountId}.putrows.s3tables-data-fips.{Region}.{PartitionResult#dualStackDnsSuffix}", refs), InterpolateJson(@"{
                                                    ""authSchemes"": [
                                                        {
                                                            ""name"": ""sigv4"",
                                                            ""signingName"": ""s3tables"",
                                                            ""signingRegion"": ""{Region}""
                                                        }
                                                    ]
                                                }", refs), InterpolateJson(@"", refs));
                    }
                    return new Endpoint(Interpolate(@"https://{TableResourceAccountId}.putrows.s3tables-data.{Region}.{PartitionResult#dualStackDnsSuffix}", refs), InterpolateJson(@"{
                                                    ""authSchemes"": [
                                                        {
                                                            ""name"": ""sigv4"",
                                                            ""signingName"": ""s3tables"",
                                                            ""signingRegion"": ""{Region}""
                                                        }
                                                    ]
                                                }", refs), InterpolateJson(@"", refs));
                }
                throw new AmazonClientException("The S3 Tables PutRows data-plane endpoint requires an s3tables ARN with a valid account ID");
            }
            if (IsSet(refs["Endpoint"]))
            {
                if (Equals(refs["UseFIPS"], true))
                {
                    throw new AmazonClientException("Invalid Configuration: FIPS and custom endpoint are not supported");
                }
                if (Equals(refs["UseDualStack"], true))
                {
                    throw new AmazonClientException("Invalid Configuration: Dualstack and custom endpoint are not supported");
                }
                return new Endpoint((string)refs["Endpoint"], InterpolateJson(@"", refs), InterpolateJson(@"", refs));
            }
            if (IsSet(refs["Region"]))
            {
                if ((refs["PartitionResult"] = Partition((string)refs["Region"])) != null)
                {
                    if (Equals(refs["UseFIPS"], true) && Equals(refs["UseDualStack"], true))
                    {
                        if (Equals(true, GetAttr(refs["PartitionResult"], "supportsFIPS")) && Equals(true, GetAttr(refs["PartitionResult"], "supportsDualStack")))
                        {
                            return new Endpoint(Interpolate(@"https://s3tables-fips.{Region}.{PartitionResult#dualStackDnsSuffix}", refs), InterpolateJson(@"", refs), InterpolateJson(@"", refs));
                        }
                        throw new AmazonClientException("FIPS and DualStack are enabled, but this partition does not support one or both");
                    }
                    if (Equals(refs["UseFIPS"], true) && Equals(refs["UseDualStack"], false))
                    {
                        if (Equals(GetAttr(refs["PartitionResult"], "supportsFIPS"), true))
                        {
                            return new Endpoint(Interpolate(@"https://s3tables-fips.{Region}.{PartitionResult#dnsSuffix}", refs), InterpolateJson(@"", refs), InterpolateJson(@"", refs));
                        }
                        throw new AmazonClientException("FIPS is enabled but this partition does not support FIPS");
                    }
                    if (Equals(refs["UseFIPS"], false) && Equals(refs["UseDualStack"], true))
                    {
                        if (Equals(true, GetAttr(refs["PartitionResult"], "supportsDualStack")))
                        {
                            return new Endpoint(Interpolate(@"https://s3tables.{Region}.{PartitionResult#dualStackDnsSuffix}", refs), InterpolateJson(@"", refs), InterpolateJson(@"", refs));
                        }
                        throw new AmazonClientException("DualStack is enabled but this partition does not support DualStack");
                    }
                    return new Endpoint(Interpolate(@"https://s3tables.{Region}.{PartitionResult#dnsSuffix}", refs), InterpolateJson(@"", refs), InterpolateJson(@"", refs));
                }
            }
            throw new AmazonClientException("Invalid Configuration: Missing Region");
        }
    }
}
