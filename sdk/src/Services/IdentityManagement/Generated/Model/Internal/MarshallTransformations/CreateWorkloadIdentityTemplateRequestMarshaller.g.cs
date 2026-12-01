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

using Amazon.IdentityManagement.Model;
#pragma warning disable CS0612,CS0618

namespace Amazon.IdentityManagement.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// CreateWorkloadIdentityTemplate Request Marshaller
    /// </summary>
    public partial class CreateWorkloadIdentityTemplateRequestMarshaller : IMarshaller<IRequest, CreateWorkloadIdentityTemplateRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((CreateWorkloadIdentityTemplateRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(CreateWorkloadIdentityTemplateRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.IdentityManagement");
            request.HttpMethod = "POST";
            request.Parameters.Add("Action", "CreateWorkloadIdentityTemplate");
            request.Parameters.Add("Version", "2010-05-08");

            if (publicRequest.IsSetAttestationPolicy())
            {
                request.Parameters.Add("AttestationPolicy", StringUtils.FromString(publicRequest.AttestationPolicy));
            }
            if (publicRequest.IsSetDescription())
            {
                request.Parameters.Add("Description", StringUtils.FromString(publicRequest.Description));
            }
            if (publicRequest.IsSetName())
            {
                request.Parameters.Add("Name", StringUtils.FromString(publicRequest.Name));
            }
            if (publicRequest.IsSetPathPattern())
            {
                request.Parameters.Add("PathPattern", StringUtils.FromString(publicRequest.PathPattern));
            }
            if (publicRequest.IsSetPathPrefix())
            {
                request.Parameters.Add("PathPrefix", StringUtils.FromString(publicRequest.PathPrefix));
            }
            if (publicRequest.IsSetResourceScope())
            {
                request.Parameters.Add("ResourceScope", StringUtils.FromString(publicRequest.ResourceScope));
            }
            if (publicRequest.IsSetTags())
            {
                if (publicRequest.Tags.Count == 0)
                {
                    request.Parameters.Add("Tags", "");
                }
                else
                {
                    int index0 = 1;
                    foreach (var item0 in publicRequest.Tags)
                    {
                        if (item0.IsSetKey())
                        {
                            request.Parameters.Add("Tags" + ".member" + "." + index0 + ".Key", StringUtils.FromString(item0.Key));
                        }
                        if (item0.IsSetValue())
                        {
                            request.Parameters.Add("Tags" + ".member" + "." + index0 + ".Value", StringUtils.FromString(item0.Value));
                        }
                        index0++;
                    }
                }
            }
            if (publicRequest.IsSetTemplateDefinition())
            {
                if (publicRequest.TemplateDefinition.IsSetReplacementValues())
                {
                    int index1 = 1;
                    foreach (var kvp1 in publicRequest.TemplateDefinition.ReplacementValues)
                    {
                        request.Parameters.Add("TemplateDefinition" + ".ReplacementValues" + ".entry" + "." + index1 + ".key", StringUtils.FromString(kvp1.Key));
                        if (kvp1.Value.IsSetValues())
                        {
                            if (kvp1.Value.Values.Count == 0)
                            {
                                request.Parameters.Add("TemplateDefinition" + ".ReplacementValues" + ".entry" + "." + index1 + ".value" + ".Values", "");
                            }
                            else
                            {
                                int index2 = 1;
                                foreach (var item2 in kvp1.Value.Values)
                                {
                                    request.Parameters.Add("TemplateDefinition" + ".ReplacementValues" + ".entry" + "." + index1 + ".value" + ".Values" + ".member" + "." + index2, StringUtils.FromString(item2));
                                    index2++;
                                }
                            }
                        }
                        index1++;
                    }
                }
                if (publicRequest.TemplateDefinition.IsSetTemplateDefinitionArn())
                {
                    request.Parameters.Add("TemplateDefinition" + ".TemplateDefinitionArn", StringUtils.FromString(publicRequest.TemplateDefinition.TemplateDefinitionArn));
                }
            }
            if (publicRequest.IsSetWorkloadIdentityProviderArn())
            {
                request.Parameters.Add("WorkloadIdentityProviderArn", StringUtils.FromString(publicRequest.WorkloadIdentityProviderArn));
            }

#if !NETFRAMEWORK
            request.ContentStream = Amazon.Util.AWSSDKUtils.WriteParametersToPooledStream(request);
#else
            request.Content = Amazon.Util.AWSSDKUtils.GetRequestPayloadBytes(request);
#endif

            return request;
        }

        private static readonly CreateWorkloadIdentityTemplateRequestMarshaller _instance = new();

        internal static CreateWorkloadIdentityTemplateRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static CreateWorkloadIdentityTemplateRequestMarshaller Instance => _instance;
    }
}
