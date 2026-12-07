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
using System.IO;
using Amazon.Runtime;
using Amazon.Runtime.Internal;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;
using System.Text.Json;
using System.Buffers;

using Amazon.BackupExternal.Model;
using System.Globalization;
#if !NETFRAMEWORK
using ThirdParty.RuntimeBackports;
#endif
#pragma warning disable CS0612,CS0618

namespace Amazon.BackupExternal.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// ListResourceProviders Request Marshaller
    /// </summary>
    public partial class ListResourceProvidersRequestMarshaller : IMarshaller<IRequest, ListResourceProvidersRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((ListResourceProvidersRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(ListResourceProvidersRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.BackupExternal");
            request.Headers[Amazon.Util.HeaderKeys.XAmzApiVersion] = "2026-01-01";
            request.HttpMethod = "GET";

            if (publicRequest.IsSetApplianceArn())
            {
                request.Parameters.Add("applianceArn", StringUtils.FromString(publicRequest.ApplianceArn));
            }

            if (publicRequest.IsSetMaxResults())
            {
                request.Parameters.Add("maxResults", StringUtils.FromInt(publicRequest.MaxResults.Value));
            }

            if (publicRequest.IsSetNextToken())
            {
                request.Parameters.Add("nextToken", StringUtils.FromString(publicRequest.NextToken));
            }

            if (publicRequest.IsSetResourceProviderType())
            {
                request.Parameters.Add("resourceProviderType", StringUtils.FromString(publicRequest.ResourceProviderType));
            }

            request.ResourcePath = "/resources/providers";

            request.UseQueryString = true;

            return request;
        }

        private static readonly ListResourceProvidersRequestMarshaller _instance = new();

        internal static ListResourceProvidersRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static ListResourceProvidersRequestMarshaller Instance => _instance;
    }
}
