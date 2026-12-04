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
    /// ListParts Request Marshaller
    /// </summary>
    public partial class ListPartsRequestMarshaller : IMarshaller<IRequest, ListPartsRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((ListPartsRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(ListPartsRequest publicRequest)
        {
            var request = new DefaultRequest(publicRequest, "Amazon.S3");
            PreMarshallCustomization(request, publicRequest);
            request.HttpMethod = "GET";

            if (publicRequest.IsSetExpectedBucketOwner())
            {
                request.Headers["x-amz-expected-bucket-owner"] = publicRequest.ExpectedBucketOwner;
            }

            if (publicRequest.IsSetRequestPayer())
            {
                request.Headers["x-amz-request-payer"] = publicRequest.RequestPayer;
            }

            if (publicRequest.IsSetSSECustomerAlgorithm())
            {
                request.Headers["x-amz-server-side-encryption-customer-algorithm"] = publicRequest.SSECustomerAlgorithm;
            }

            if (publicRequest.IsSetSSECustomerKey())
            {
                request.Headers["x-amz-server-side-encryption-customer-key"] = publicRequest.SSECustomerKey;
            }

            if (publicRequest.IsSetSSECustomerKeyMD5())
            {
                request.Headers["x-amz-server-side-encryption-customer-key-MD5"] = publicRequest.SSECustomerKeyMD5;
            }

            if (string.IsNullOrEmpty(publicRequest.BucketName))
            {
                throw new System.ArgumentException("BucketName is a required property and must be set before making this call.", "ListPartsRequest.BucketName");
            }
            if (string.IsNullOrEmpty(publicRequest.Key))
            {
                throw new System.ArgumentException("Key is a required property and must be set before making this call.", "ListPartsRequest.Key");
            }
            request.AddPathResource("{Key+}", StringUtils.FromString(publicRequest.Key));

            request.AddSubResource("x-id", "ListParts");
            request.ResourcePath = "/{Key+}";

            if (publicRequest.IsSetMaxParts())
            {
                request.Parameters.Add("max-parts", StringUtils.FromInt(publicRequest.MaxParts.Value));
            }

            if (publicRequest.IsSetPartNumberMarker())
            {
                request.Parameters.Add("part-number-marker", StringUtils.FromString(publicRequest.PartNumberMarker));
            }

            if (string.IsNullOrEmpty(publicRequest.UploadId))
            {
                throw new AmazonS3Exception("Request object does not have required field UploadId set");
            }

            if (publicRequest.IsSetUploadId())
            {
                request.Parameters.Add("uploadId", StringUtils.FromString(publicRequest.UploadId));
            }


            PostMarshallCustomization(request, publicRequest);
            request.UseQueryString = true;

            return request;
        }

        private static readonly ListPartsRequestMarshaller _instance = new();

        internal static ListPartsRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static ListPartsRequestMarshaller Instance => _instance;

        partial void PostMarshallCustomization(DefaultRequest defaultRequest, ListPartsRequest publicRequest);
        partial void PreMarshallCustomization(DefaultRequest defaultRequest, ListPartsRequest publicRequest);
    }
}
