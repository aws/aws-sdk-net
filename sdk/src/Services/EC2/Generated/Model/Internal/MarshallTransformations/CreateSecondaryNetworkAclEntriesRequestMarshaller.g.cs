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
using System.Globalization;
using System.IO;
using Amazon.Runtime;
using Amazon.Runtime.Internal;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;

using Amazon.EC2.Model;
#pragma warning disable CS0612,CS0618

namespace Amazon.EC2.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// CreateSecondaryNetworkAclEntries Request Marshaller
    /// </summary>
    public partial class CreateSecondaryNetworkAclEntriesRequestMarshaller : IMarshaller<IRequest, CreateSecondaryNetworkAclEntriesRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((CreateSecondaryNetworkAclEntriesRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(CreateSecondaryNetworkAclEntriesRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.EC2");
            request.HttpMethod = "POST";
            request.Parameters.Add("Action", "CreateSecondaryNetworkAclEntries");
            request.Parameters.Add("Version", "2016-11-15");

            if (publicRequest.IsSetDryRun())
            {
                request.Parameters.Add("DryRun", StringUtils.FromBool(publicRequest.DryRun.Value));
            }
            if (publicRequest.IsSetEntries())
            {
                if (publicRequest.Entries.Count == 0)
                {
                    request.Parameters.Add("Entry", "");
                }
                else
                {
                    int index0 = 1;
                    foreach (var item0 in publicRequest.Entries)
                    {
                        if (item0.IsSetAction())
                        {
                            request.Parameters.Add("Entry" + "." + index0 + ".Action", StringUtils.FromString(item0.Action));
                        }
                        if (item0.IsSetDirection())
                        {
                            request.Parameters.Add("Entry" + "." + index0 + ".Direction", StringUtils.FromString(item0.Direction));
                        }
                        if (item0.IsSetIcmpTypeCode())
                        {
                            if (item0.IcmpTypeCode.IsSetCode())
                            {
                                request.Parameters.Add("Entry" + "." + index0 + ".IcmpTypeCode" + ".Code", StringUtils.FromInt(item0.IcmpTypeCode.Code.Value));
                            }
                            if (item0.IcmpTypeCode.IsSetType())
                            {
                                request.Parameters.Add("Entry" + "." + index0 + ".IcmpTypeCode" + ".Type", StringUtils.FromInt(item0.IcmpTypeCode.Type.Value));
                            }
                        }
                        if (item0.IsSetIpv4CidrBlock())
                        {
                            request.Parameters.Add("Entry" + "." + index0 + ".Ipv4CidrBlock", StringUtils.FromString(item0.Ipv4CidrBlock));
                        }
                        if (item0.IsSetIpv6CidrBlock())
                        {
                            request.Parameters.Add("Entry" + "." + index0 + ".Ipv6CidrBlock", StringUtils.FromString(item0.Ipv6CidrBlock));
                        }
                        if (item0.IsSetPortRange())
                        {
                            if (item0.PortRange.IsSetFrom())
                            {
                                request.Parameters.Add("Entry" + "." + index0 + ".PortRange" + ".From", StringUtils.FromInt(item0.PortRange.From.Value));
                            }
                            if (item0.PortRange.IsSetTo())
                            {
                                request.Parameters.Add("Entry" + "." + index0 + ".PortRange" + ".To", StringUtils.FromInt(item0.PortRange.To.Value));
                            }
                        }
                        if (item0.IsSetProtocol())
                        {
                            request.Parameters.Add("Entry" + "." + index0 + ".Protocol", StringUtils.FromInt(item0.Protocol.Value));
                        }
                        if (item0.IsSetRuleNumber())
                        {
                            request.Parameters.Add("Entry" + "." + index0 + ".RuleNumber", StringUtils.FromInt(item0.RuleNumber.Value));
                        }
                        index0++;
                    }
                }
            }
            if (publicRequest.IsSetSecondaryNetworkAclId())
            {
                request.Parameters.Add("SecondaryNetworkAclId", StringUtils.FromString(publicRequest.SecondaryNetworkAclId));
            }

#if !NETFRAMEWORK
            request.ContentStream = Amazon.Util.AWSSDKUtils.WriteParametersToPooledStream(request);
#else
            request.Content = Amazon.Util.AWSSDKUtils.GetRequestPayloadBytes(request);
#endif

            return request;
        }

        private static readonly CreateSecondaryNetworkAclEntriesRequestMarshaller _instance = new();

        internal static CreateSecondaryNetworkAclEntriesRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static CreateSecondaryNetworkAclEntriesRequestMarshaller Instance => _instance;
    }
}
