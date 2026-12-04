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
using System.Text;
using System.Xml;
using Amazon.Runtime;
using Amazon.Runtime.Internal;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;

using Amazon.S3.Model;
#pragma warning disable CS0612,CS0618

namespace Amazon.S3.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// ListBuckets Request Marshaller
    /// </summary>
    public partial class ListBucketsRequestMarshaller : IMarshaller<IRequest, ListBucketsRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((ListBucketsRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(ListBucketsRequest publicRequest)
        {
            var request = new DefaultRequest(publicRequest, "Amazon.S3");
            PreMarshallCustomization(request, publicRequest);
            request.HttpMethod = "GET";

            request.AddSubResource("x-id", "ListBuckets");
            request.ResourcePath = "/";

            if (publicRequest.IsSetBucketRegion())
            {
                request.Parameters.Add("bucket-region", StringUtils.FromString(publicRequest.BucketRegion));
            }

            if (publicRequest.IsSetContinuationToken())
            {
                request.Parameters.Add("continuation-token", StringUtils.FromString(publicRequest.ContinuationToken));
            }

            if (publicRequest.IsSetMaxBuckets())
            {
                request.Parameters.Add("max-buckets", StringUtils.FromInt(publicRequest.MaxBuckets.Value));
            }

            if (publicRequest.IsSetPrefix())
            {
                request.Parameters.Add("prefix", StringUtils.FromString(publicRequest.Prefix));
            }


            PostMarshallCustomization(request, publicRequest);
            request.UseQueryString = true;

            return request;
        }

        private static readonly ListBucketsRequestMarshaller _instance = new();

        internal static ListBucketsRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static ListBucketsRequestMarshaller Instance => _instance;

        partial void PostMarshallCustomization(DefaultRequest defaultRequest, ListBucketsRequest publicRequest);
        partial void PreMarshallCustomization(DefaultRequest defaultRequest, ListBucketsRequest publicRequest);
    }
}
