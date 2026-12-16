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

using Amazon.DataZone.Model;
using System.Globalization;
#if !NETFRAMEWORK
using ThirdParty.RuntimeBackports;
#endif
#pragma warning disable CS0612,CS0618

namespace Amazon.DataZone.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// ListSubscriptions Request Marshaller
    /// </summary>
    public partial class ListSubscriptionsRequestMarshaller : IMarshaller<IRequest, ListSubscriptionsRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((ListSubscriptionsRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(ListSubscriptionsRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.DataZone");
            request.Headers[Amazon.Util.HeaderKeys.XAmzApiVersion] = "2018-05-10";
            request.HttpMethod = "GET";

            if (publicRequest.IsSetApproverProjectId())
            {
                request.Parameters.Add("approverProjectId", StringUtils.FromString(publicRequest.ApproverProjectId));
            }

            if (publicRequest.IsSetMaxResults())
            {
                request.Parameters.Add("maxResults", StringUtils.FromInt(publicRequest.MaxResults.Value));
            }

            if (publicRequest.IsSetNextToken())
            {
                request.Parameters.Add("nextToken", StringUtils.FromString(publicRequest.NextToken));
            }

            if (publicRequest.IsSetOwningGroupId())
            {
                request.Parameters.Add("owningGroupId", StringUtils.FromString(publicRequest.OwningGroupId));
            }

            if (publicRequest.IsSetOwningIamPrincipalArn())
            {
                request.Parameters.Add("owningIamPrincipalArn", StringUtils.FromString(publicRequest.OwningIamPrincipalArn));
            }

            if (publicRequest.IsSetOwningProjectId())
            {
                request.Parameters.Add("owningProjectId", StringUtils.FromString(publicRequest.OwningProjectId));
            }

            if (publicRequest.IsSetOwningUserId())
            {
                request.Parameters.Add("owningUserId", StringUtils.FromString(publicRequest.OwningUserId));
            }

            if (publicRequest.IsSetRequesterId())
            {
                request.Parameters.Add("requesterId", StringUtils.FromString(publicRequest.RequesterId));
            }

            if (publicRequest.IsSetSortBy())
            {
                request.Parameters.Add("sortBy", StringUtils.FromString(publicRequest.SortBy));
            }

            if (publicRequest.IsSetSortOrder())
            {
                request.Parameters.Add("sortOrder", StringUtils.FromString(publicRequest.SortOrder));
            }

            if (publicRequest.IsSetStatus())
            {
                request.Parameters.Add("status", StringUtils.FromString(publicRequest.Status));
            }

            if (publicRequest.IsSetSubscribedListingId())
            {
                request.Parameters.Add("subscribedListingId", StringUtils.FromString(publicRequest.SubscribedListingId));
            }

            if (publicRequest.IsSetSubscriptionRequestIdentifier())
            {
                request.Parameters.Add("subscriptionRequestIdentifier", StringUtils.FromString(publicRequest.SubscriptionRequestIdentifier));
            }

            if (!publicRequest.IsSetDomainIdentifier())
            {
                throw new AmazonDataZoneException("Request object does not have required field DomainIdentifier set");
            }
            request.AddPathResource("{domainIdentifier}", StringUtils.FromString(publicRequest.DomainIdentifier));

            request.ResourcePath = "/v2/domains/{domainIdentifier}/subscriptions";

            request.UseQueryString = true;

            return request;
        }

        private static readonly ListSubscriptionsRequestMarshaller _instance = new();

        internal static ListSubscriptionsRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static ListSubscriptionsRequestMarshaller Instance => _instance;
    }
}
