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
    /// ListVersions Request Marshaller
    /// </summary>
    public partial class ListVersionsRequestMarshaller : IMarshaller<IRequest, ListVersionsRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((ListVersionsRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(ListVersionsRequest publicRequest)
        {
            var request = new DefaultRequest(publicRequest, "Amazon.S3");
            PreMarshallCustomization(request, publicRequest);
            request.HttpMethod = "GET";

            if (publicRequest.IsSetExpectedBucketOwner())
            {
                request.Headers["x-amz-expected-bucket-owner"] = publicRequest.ExpectedBucketOwner;
            }

            if (publicRequest.IsSetOptionalObjectAttributes())
            {
                request.Headers["x-amz-optional-object-attributes"] = StringUtils.FromList(publicRequest.OptionalObjectAttributes);
            }

            if (publicRequest.IsSetRequestPayer())
            {
                request.Headers["x-amz-request-payer"] = publicRequest.RequestPayer;
            }

            if (string.IsNullOrEmpty(publicRequest.BucketName))
            {
                throw new System.ArgumentException("BucketName is a required property and must be set before making this call.", "ListVersionsRequest.BucketName");
            }
            request.AddSubResource("versions");
            request.ResourcePath = "/";

            if (publicRequest.IsSetDelimiter())
            {
                request.Parameters.Add("delimiter", StringUtils.FromString(publicRequest.Delimiter));
            }

            if (publicRequest.IsSetEncoding())
            {
                request.Parameters.Add("encoding-type", StringUtils.FromString(publicRequest.Encoding));
            }

            if (publicRequest.IsSetKeyMarker())
            {
                request.Parameters.Add("key-marker", StringUtils.FromString(publicRequest.KeyMarker));
            }

            if (publicRequest.IsSetMaxKeys())
            {
                request.Parameters.Add("max-keys", StringUtils.FromInt(publicRequest.MaxKeys.Value));
            }

            if (publicRequest.IsSetPrefix())
            {
                request.Parameters.Add("prefix", StringUtils.FromString(publicRequest.Prefix));
            }

            if (publicRequest.IsSetVersionIdMarker())
            {
                request.Parameters.Add("version-id-marker", StringUtils.FromString(publicRequest.VersionIdMarker));
            }


            PostMarshallCustomization(request, publicRequest);
            request.UseQueryString = true;

            return request;
        }

        private static readonly ListVersionsRequestMarshaller _instance = new();

        internal static ListVersionsRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static ListVersionsRequestMarshaller Instance => _instance;

        partial void PostMarshallCustomization(DefaultRequest defaultRequest, ListVersionsRequest publicRequest);
        partial void PreMarshallCustomization(DefaultRequest defaultRequest, ListVersionsRequest publicRequest);
    }
}
