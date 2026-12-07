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

using Amazon.AppMonetization.Model;
using System.Globalization;
#if !NETFRAMEWORK
using ThirdParty.RuntimeBackports;
#endif
#pragma warning disable CS0612,CS0618

namespace Amazon.AppMonetization.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// GetMetricUsage Request Marshaller
    /// </summary>
    public partial class GetMetricUsageRequestMarshaller : IMarshaller<IRequest, GetMetricUsageRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((GetMetricUsageRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(GetMetricUsageRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.AppMonetization");
            request.Headers[Amazon.Util.HeaderKeys.XAmzApiVersion] = "2022-07-26";
            request.HttpMethod = "GET";

            if (publicRequest.EndedAt == null)
            {
                throw new AmazonAppMonetizationException("Request object does not have required field EndedAt set");
            }

            if (publicRequest.IsSetEndedAt())
            {
                request.Parameters.Add("endedAt", StringUtils.FromDateTimeToISO8601WithOptionalMs(publicRequest.EndedAt));
            }

            if (publicRequest.IsSetMaxResults())
            {
                request.Parameters.Add("maxResults", StringUtils.FromInt(publicRequest.MaxResults.Value));
            }

            if (publicRequest.IsSetNextToken())
            {
                request.Parameters.Add("nextToken", StringUtils.FromString(publicRequest.NextToken));
            }

            if (string.IsNullOrEmpty(publicRequest.Scope))
            {
                throw new AmazonAppMonetizationException("Request object does not have required field Scope set");
            }

            if (publicRequest.IsSetScope())
            {
                request.Parameters.Add("scope", StringUtils.FromString(publicRequest.Scope));
            }

            if (publicRequest.StartedAt == null)
            {
                throw new AmazonAppMonetizationException("Request object does not have required field StartedAt set");
            }

            if (publicRequest.IsSetStartedAt())
            {
                request.Parameters.Add("startedAt", StringUtils.FromDateTimeToISO8601WithOptionalMs(publicRequest.StartedAt));
            }

            if (!publicRequest.IsSetAppId())
            {
                throw new AmazonAppMonetizationException("Request object does not have required field AppId set");
            }
            request.AddPathResource("{appId}", StringUtils.FromString(publicRequest.AppId));

            if (!publicRequest.IsSetUserId())
            {
                throw new AmazonAppMonetizationException("Request object does not have required field UserId set");
            }
            request.AddPathResource("{userId}", StringUtils.FromString(publicRequest.UserId));

            request.ResourcePath = "/apps/{appId}/users/{userId}/usage";

            request.UseQueryString = true;

            return request;
        }

        private static readonly GetMetricUsageRequestMarshaller _instance = new();

        internal static GetMetricUsageRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static GetMetricUsageRequestMarshaller Instance => _instance;
    }
}
