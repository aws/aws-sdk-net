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

using Amazon.AmplifyGen3.Model;
using System.Globalization;
#if !NETFRAMEWORK
using ThirdParty.RuntimeBackports;
#endif
#pragma warning disable CS0612,CS0618

namespace Amazon.AmplifyGen3.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// ListGitBranches Request Marshaller
    /// </summary>
    public partial class ListGitBranchesRequestMarshaller : IMarshaller<IRequest, ListGitBranchesRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((ListGitBranchesRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(ListGitBranchesRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.AmplifyGen3");
            request.Headers[Amazon.Util.HeaderKeys.XAmzApiVersion] = "2025-09-18";
            request.HttpMethod = "GET";

            if (publicRequest.IsSetMaxResults())
            {
                request.Parameters.Add("maxResults", StringUtils.FromInt(publicRequest.MaxResults.Value));
            }

            if (publicRequest.IsSetNextToken())
            {
                request.Parameters.Add("nextToken", StringUtils.FromString(publicRequest.NextToken));
            }

            if (string.IsNullOrEmpty(publicRequest.Owner))
            {
                throw new AmazonAmplifyGen3Exception("Request object does not have required field Owner set");
            }

            if (publicRequest.IsSetOwner())
            {
                request.Parameters.Add("owner", StringUtils.FromString(publicRequest.Owner));
            }

            if (string.IsNullOrEmpty(publicRequest.Provider))
            {
                throw new AmazonAmplifyGen3Exception("Request object does not have required field Provider set");
            }

            if (publicRequest.IsSetProvider())
            {
                request.Parameters.Add("provider", StringUtils.FromString(publicRequest.Provider));
            }

            if (publicRequest.IsSetRepositoryName())
            {
                request.Parameters.Add("repositoryName", StringUtils.FromString(publicRequest.RepositoryName));
            }

            if (string.IsNullOrEmpty(publicRequest.RepositoryPath))
            {
                throw new AmazonAmplifyGen3Exception("Request object does not have required field RepositoryPath set");
            }

            if (publicRequest.IsSetRepositoryPath())
            {
                request.Parameters.Add("repositoryPath", StringUtils.FromString(publicRequest.RepositoryPath));
            }

            request.ResourcePath = "/git-connections/git-branches";

            request.UseQueryString = true;

            return request;
        }

        private static readonly ListGitBranchesRequestMarshaller _instance = new();

        internal static ListGitBranchesRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static ListGitBranchesRequestMarshaller Instance => _instance;
    }
}
