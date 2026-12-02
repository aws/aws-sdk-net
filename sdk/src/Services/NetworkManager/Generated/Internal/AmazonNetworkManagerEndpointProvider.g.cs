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
using Amazon.NetworkManager.Endpoints;

namespace Amazon.NetworkManager.Internal
{
    /// <summary>
    /// AWS Network Manager endpoint provider.
    /// <para />
    /// Resolves endpoint for given set of <see cref="NetworkManagerEndpointParameters"/>.
    /// Can throw <see cref="AmazonClientException"/> if endpoint resolution is unsuccessful.
    /// </summary>
    public class AmazonNetworkManagerEndpointProvider : IEndpointProvider
    {
        /// <summary>
        /// Resolve endpoint for NetworkManagerEndpointParameters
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
                ["Region"] = parameters["Region"],
                ["UseDualStack"] = parameters["UseDualStack"],
                ["UseFIPS"] = parameters["UseFIPS"],
                ["Endpoint"] = parameters["Endpoint"],
                ["NetworkAgentRegional"] = parameters["NetworkAgentRegional"],
                ["OperationType"] = parameters["OperationType"],
                ["ResourceARN"] = parameters["ResourceARN"],
            };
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
                    if (IsSet(refs["NetworkAgentRegional"]) && Equals(refs["NetworkAgentRegional"], true))
                    {
                        if (IsValidHostLabel((string)refs["Region"], false))
                        {
                            if (Equals(refs["UseDualStack"], true) && Equals(refs["UseFIPS"], true))
                            {
                                if (Equals(true, GetAttr(refs["PartitionResult"], "supportsFIPS")))
                                {
                                    if (Equals(true, GetAttr(refs["PartitionResult"], "supportsDualStack")))
                                    {
                                        return new Endpoint(Interpolate(@"https://networkmanager-fips.{Region}.{PartitionResult#dualStackDnsSuffix}", refs), InterpolateJson(@"{
                                                                                            ""authSchemes"": [
                                                                                                {
                                                                                                    ""name"": ""sigv4"",
                                                                                                    ""signingName"": ""networkmanager"",
                                                                                                    ""signingRegion"": ""{Region}""
                                                                                                }
                                                                                            ]
                                                                                        }", refs), InterpolateJson(@"", refs));
                                    }
                                    throw new AmazonClientException("DualStack is enabled but this partition does not support DualStack");
                                }
                                throw new AmazonClientException("FIPS is enabled but this partition does not support FIPS");
                            }
                            if (Equals(refs["UseDualStack"], false) && Equals(refs["UseFIPS"], true))
                            {
                                if (Equals(true, GetAttr(refs["PartitionResult"], "supportsFIPS")))
                                {
                                    return new Endpoint(Interpolate(@"https://networkmanager-fips.{Region}.{PartitionResult#dnsSuffix}", refs), InterpolateJson(@"{
                                                                                    ""authSchemes"": [
                                                                                        {
                                                                                            ""name"": ""sigv4"",
                                                                                            ""signingName"": ""networkmanager"",
                                                                                            ""signingRegion"": ""{Region}""
                                                                                        }
                                                                                    ]
                                                                                }", refs), InterpolateJson(@"", refs));
                                }
                                throw new AmazonClientException("FIPS is enabled but this partition does not support FIPS");
                            }
                            if (Equals(refs["UseDualStack"], true) && Equals(refs["UseFIPS"], false))
                            {
                                if (Equals(true, GetAttr(refs["PartitionResult"], "supportsDualStack")))
                                {
                                    return new Endpoint(Interpolate(@"https://networkmanager.{Region}.{PartitionResult#dualStackDnsSuffix}", refs), InterpolateJson(@"{
                                                                                    ""authSchemes"": [
                                                                                        {
                                                                                            ""name"": ""sigv4"",
                                                                                            ""signingName"": ""networkmanager"",
                                                                                            ""signingRegion"": ""{Region}""
                                                                                        }
                                                                                    ]
                                                                                }", refs), InterpolateJson(@"", refs));
                                }
                                throw new AmazonClientException("DualStack is enabled but this partition does not support DualStack");
                            }
                            return new Endpoint(Interpolate(@"https://networkmanager.{Region}.{PartitionResult#dnsSuffix}", refs), InterpolateJson(@"{
                                                                    ""authSchemes"": [
                                                                        {
                                                                            ""name"": ""sigv4"",
                                                                            ""signingName"": ""networkmanager"",
                                                                            ""signingRegion"": ""{Region}""
                                                                        }
                                                                    ]
                                                                }", refs), InterpolateJson(@"", refs));
                        }
                        throw new AmazonClientException(Interpolate(@"Invalid Configuration: Region {Region} is not a valid host label", refs));
                    }
                    if (IsSet(refs["OperationType"]) && Equals(refs["OperationType"], "TAGGING") && IsSet(refs["ResourceARN"]) && (refs["arn"] = ParseArn((string)refs["ResourceARN"])) != null && Equals(GetAttr(refs["arn"], "service"), "networkmanager") && (refs["resourceType"] = GetAttr(refs["arn"], "resourceId[0]")) != null && Equals(refs["resourceType"], "network-scope"))
                    {
                        if (IsValidHostLabel((string)refs["Region"], false))
                        {
                            if (Equals(refs["UseDualStack"], true) && Equals(refs["UseFIPS"], true))
                            {
                                if (Equals(true, GetAttr(refs["PartitionResult"], "supportsFIPS")))
                                {
                                    if (Equals(true, GetAttr(refs["PartitionResult"], "supportsDualStack")))
                                    {
                                        return new Endpoint(Interpolate(@"https://networkmanager-fips.{Region}.{PartitionResult#dualStackDnsSuffix}", refs), InterpolateJson(@"{
                                                                                            ""authSchemes"": [
                                                                                                {
                                                                                                    ""name"": ""sigv4"",
                                                                                                    ""signingName"": ""networkmanager"",
                                                                                                    ""signingRegion"": ""{Region}""
                                                                                                }
                                                                                            ]
                                                                                        }", refs), InterpolateJson(@"", refs));
                                    }
                                    throw new AmazonClientException("DualStack is enabled but this partition does not support DualStack");
                                }
                                throw new AmazonClientException("FIPS is enabled but this partition does not support FIPS");
                            }
                            if (Equals(refs["UseDualStack"], false) && Equals(refs["UseFIPS"], true))
                            {
                                if (Equals(true, GetAttr(refs["PartitionResult"], "supportsFIPS")))
                                {
                                    return new Endpoint(Interpolate(@"https://networkmanager-fips.{Region}.{PartitionResult#dnsSuffix}", refs), InterpolateJson(@"{
                                                                                    ""authSchemes"": [
                                                                                        {
                                                                                            ""name"": ""sigv4"",
                                                                                            ""signingName"": ""networkmanager"",
                                                                                            ""signingRegion"": ""{Region}""
                                                                                        }
                                                                                    ]
                                                                                }", refs), InterpolateJson(@"", refs));
                                }
                                throw new AmazonClientException("FIPS is enabled but this partition does not support FIPS");
                            }
                            if (Equals(refs["UseDualStack"], true) && Equals(refs["UseFIPS"], false))
                            {
                                if (Equals(true, GetAttr(refs["PartitionResult"], "supportsDualStack")))
                                {
                                    return new Endpoint(Interpolate(@"https://networkmanager.{Region}.{PartitionResult#dualStackDnsSuffix}", refs), InterpolateJson(@"{
                                                                                    ""authSchemes"": [
                                                                                        {
                                                                                            ""name"": ""sigv4"",
                                                                                            ""signingName"": ""networkmanager"",
                                                                                            ""signingRegion"": ""{Region}""
                                                                                        }
                                                                                    ]
                                                                                }", refs), InterpolateJson(@"", refs));
                                }
                                throw new AmazonClientException("DualStack is enabled but this partition does not support DualStack");
                            }
                            return new Endpoint(Interpolate(@"https://networkmanager.{Region}.{PartitionResult#dnsSuffix}", refs), InterpolateJson(@"{
                                                                    ""authSchemes"": [
                                                                        {
                                                                            ""name"": ""sigv4"",
                                                                            ""signingName"": ""networkmanager"",
                                                                            ""signingRegion"": ""{Region}""
                                                                        }
                                                                    ]
                                                                }", refs), InterpolateJson(@"", refs));
                        }
                        throw new AmazonClientException(Interpolate(@"Invalid Configuration: Region {Region} is not a valid host label", refs));
                    }
                    if (!Equals(GetAttr(refs["PartitionResult"], "name"), "aws-us-gov") && !Equals(GetAttr(refs["PartitionResult"], "name"), "aws"))
                    {
                        if (Equals(refs["UseDualStack"], true) && Equals(refs["UseFIPS"], true))
                        {
                            if (Equals(true, GetAttr(refs["PartitionResult"], "supportsFIPS")))
                            {
                                if (Equals(true, GetAttr(refs["PartitionResult"], "supportsDualStack")))
                                {
                                    return new Endpoint(Interpolate(@"https://networkmanager-fips.{PartitionResult#implicitGlobalRegion}.{PartitionResult#dualStackDnsSuffix}", refs), InterpolateJson(@"{
                                                                                    ""authSchemes"": [
                                                                                        {
                                                                                            ""name"": ""sigv4"",
                                                                                            ""signingRegion"": ""{PartitionResult#implicitGlobalRegion}""
                                                                                        }
                                                                                    ]
                                                                                }", refs), InterpolateJson(@"", refs));
                                }
                                throw new AmazonClientException("DualStack is enabled but this partition does not support DualStack");
                            }
                            throw new AmazonClientException("FIPS is enabled but this partition does not support FIPS");
                        }
                        if (Equals(refs["UseDualStack"], false) && Equals(refs["UseFIPS"], true))
                        {
                            if (Equals(true, GetAttr(refs["PartitionResult"], "supportsFIPS")))
                            {
                                return new Endpoint(Interpolate(@"https://networkmanager-fips.{PartitionResult#implicitGlobalRegion}.{PartitionResult#dnsSuffix}", refs), InterpolateJson(@"{
                                                                            ""authSchemes"": [
                                                                                {
                                                                                    ""name"": ""sigv4"",
                                                                                    ""signingRegion"": ""{PartitionResult#implicitGlobalRegion}""
                                                                                }
                                                                            ]
                                                                        }", refs), InterpolateJson(@"", refs));
                            }
                            throw new AmazonClientException("FIPS is enabled but this partition does not support FIPS");
                        }
                        if (Equals(refs["UseDualStack"], true) && Equals(refs["UseFIPS"], false))
                        {
                            if (Equals(true, GetAttr(refs["PartitionResult"], "supportsDualStack")))
                            {
                                return new Endpoint(Interpolate(@"https://networkmanager.{PartitionResult#implicitGlobalRegion}.{PartitionResult#dualStackDnsSuffix}", refs), InterpolateJson(@"{
                                                                            ""authSchemes"": [
                                                                                {
                                                                                    ""name"": ""sigv4"",
                                                                                    ""signingRegion"": ""{PartitionResult#implicitGlobalRegion}""
                                                                                }
                                                                            ]
                                                                        }", refs), InterpolateJson(@"", refs));
                            }
                            throw new AmazonClientException("DualStack is enabled but this partition does not support DualStack");
                        }
                        return new Endpoint(Interpolate(@"https://networkmanager.{PartitionResult#implicitGlobalRegion}.{PartitionResult#dnsSuffix}", refs), InterpolateJson(@"{
                                                            ""authSchemes"": [
                                                                {
                                                                    ""name"": ""sigv4"",
                                                                    ""signingRegion"": ""{PartitionResult#implicitGlobalRegion}""
                                                                }
                                                            ]
                                                        }", refs), InterpolateJson(@"", refs));
                    }
                    if (Equals(GetAttr(refs["PartitionResult"], "name"), "aws-us-gov"))
                    {
                        if (Equals(refs["UseDualStack"], true) && Equals(refs["UseFIPS"], true))
                        {
                            if (Equals(true, GetAttr(refs["PartitionResult"], "supportsFIPS")))
                            {
                                if (Equals(true, GetAttr(refs["PartitionResult"], "supportsDualStack")))
                                {
                                    return new Endpoint(Interpolate(@"https://networkmanager.us-gov-west-1.{PartitionResult#dualStackDnsSuffix}", refs), InterpolateJson(@"{
                                                                                    ""authSchemes"": [
                                                                                        {
                                                                                            ""name"": ""sigv4"",
                                                                                            ""signingName"": ""networkmanager"",
                                                                                            ""signingRegion"": ""us-gov-west-1""
                                                                                        }
                                                                                    ]
                                                                                }", refs), InterpolateJson(@"", refs));
                                }
                                throw new AmazonClientException("DualStack is enabled but this partition does not support DualStack");
                            }
                            throw new AmazonClientException("FIPS is enabled but this partition does not support FIPS");
                        }
                        if (Equals(refs["UseDualStack"], true) && Equals(refs["UseFIPS"], false))
                        {
                            if (Equals(true, GetAttr(refs["PartitionResult"], "supportsDualStack")))
                            {
                                return new Endpoint(Interpolate(@"https://networkmanager.us-gov-west-1.{PartitionResult#dualStackDnsSuffix}", refs), InterpolateJson(@"{
                                                                            ""authSchemes"": [
                                                                                {
                                                                                    ""name"": ""sigv4"",
                                                                                    ""signingName"": ""networkmanager"",
                                                                                    ""signingRegion"": ""us-gov-west-1""
                                                                                }
                                                                            ]
                                                                        }", refs), InterpolateJson(@"", refs));
                            }
                            throw new AmazonClientException("DualStack is enabled but this partition does not support DualStack");
                        }
                        if (Equals(refs["UseDualStack"], false) && Equals(refs["UseFIPS"], true))
                        {
                            if (Equals(true, GetAttr(refs["PartitionResult"], "supportsFIPS")))
                            {
                                return new Endpoint(Interpolate(@"https://networkmanager.us-gov-west-1.{PartitionResult#dnsSuffix}", refs), InterpolateJson(@"{
                                                                            ""authSchemes"": [
                                                                                {
                                                                                    ""name"": ""sigv4"",
                                                                                    ""signingName"": ""networkmanager"",
                                                                                    ""signingRegion"": ""us-gov-west-1""
                                                                                }
                                                                            ]
                                                                        }", refs), InterpolateJson(@"", refs));
                            }
                            throw new AmazonClientException("FIPS is enabled but this partition does not support FIPS");
                        }
                        return new Endpoint(Interpolate(@"https://networkmanager.us-gov-west-1.{PartitionResult#dnsSuffix}", refs), InterpolateJson(@"{
                                                            ""authSchemes"": [
                                                                {
                                                                    ""name"": ""sigv4"",
                                                                    ""signingName"": ""networkmanager"",
                                                                    ""signingRegion"": ""us-gov-west-1""
                                                                }
                                                            ]
                                                        }", refs), InterpolateJson(@"", refs));
                    }
                    if (Equals(GetAttr(refs["PartitionResult"], "name"), "aws"))
                    {
                        if (Equals(refs["UseDualStack"], true) && Equals(refs["UseFIPS"], true))
                        {
                            if (Equals(true, GetAttr(refs["PartitionResult"], "supportsFIPS")))
                            {
                                if (Equals(true, GetAttr(refs["PartitionResult"], "supportsDualStack")))
                                {
                                    return new Endpoint(Interpolate(@"https://networkmanager-fips.us-west-2.{PartitionResult#dualStackDnsSuffix}", refs), InterpolateJson(@"{
                                                                                    ""authSchemes"": [
                                                                                        {
                                                                                            ""name"": ""sigv4"",
                                                                                            ""signingName"": ""networkmanager"",
                                                                                            ""signingRegion"": ""us-west-2""
                                                                                        }
                                                                                    ]
                                                                                }", refs), InterpolateJson(@"", refs));
                                }
                                throw new AmazonClientException("DualStack is enabled but this partition does not support DualStack");
                            }
                            throw new AmazonClientException("FIPS is enabled but this partition does not support FIPS");
                        }
                        if (Equals(refs["UseDualStack"], true) && Equals(refs["UseFIPS"], false))
                        {
                            if (Equals(true, GetAttr(refs["PartitionResult"], "supportsDualStack")))
                            {
                                return new Endpoint(Interpolate(@"https://networkmanager.us-west-2.{PartitionResult#dualStackDnsSuffix}", refs), InterpolateJson(@"{
                                                                            ""authSchemes"": [
                                                                                {
                                                                                    ""name"": ""sigv4"",
                                                                                    ""signingName"": ""networkmanager"",
                                                                                    ""signingRegion"": ""us-west-2""
                                                                                }
                                                                            ]
                                                                        }", refs), InterpolateJson(@"", refs));
                            }
                            throw new AmazonClientException("DualStack is enabled but this partition does not support DualStack");
                        }
                        if (Equals(refs["UseDualStack"], false) && Equals(refs["UseFIPS"], true))
                        {
                            if (Equals(true, GetAttr(refs["PartitionResult"], "supportsFIPS")))
                            {
                                return new Endpoint(Interpolate(@"https://networkmanager-fips.us-west-2.{PartitionResult#dnsSuffix}", refs), InterpolateJson(@"{
                                                                            ""authSchemes"": [
                                                                                {
                                                                                    ""name"": ""sigv4"",
                                                                                    ""signingName"": ""networkmanager"",
                                                                                    ""signingRegion"": ""us-west-2""
                                                                                }
                                                                            ]
                                                                        }", refs), InterpolateJson(@"", refs));
                            }
                            throw new AmazonClientException("FIPS is enabled but this partition does not support FIPS");
                        }
                        return new Endpoint(Interpolate(@"https://networkmanager.us-west-2.{PartitionResult#dnsSuffix}", refs), InterpolateJson(@"{
                                                            ""authSchemes"": [
                                                                {
                                                                    ""name"": ""sigv4"",
                                                                    ""signingName"": ""networkmanager"",
                                                                    ""signingRegion"": ""us-west-2""
                                                                }
                                                            ]
                                                        }", refs), InterpolateJson(@"", refs));
                    }
                }
            }
            throw new AmazonClientException("Invalid Configuration: Missing Region");
        }
    }
}
