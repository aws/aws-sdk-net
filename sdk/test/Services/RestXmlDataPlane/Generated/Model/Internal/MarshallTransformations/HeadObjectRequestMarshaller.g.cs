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

using Amazon.RestXmlDataPlane.Model;
#pragma warning disable CS0612,CS0618

namespace Amazon.RestXmlDataPlane.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// HeadObject Request Marshaller
    /// </summary>
    public partial class HeadObjectRequestMarshaller : IMarshaller<IRequest, HeadObjectRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((HeadObjectRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(HeadObjectRequest publicRequest)
        {
            var request = new DefaultRequest(publicRequest, "Amazon.RestXmlDataPlane");
            PreMarshallCustomization(request, publicRequest);
            request.HttpMethod = "HEAD";

            if (publicRequest.IsSetChecksumMode())
            {
                request.Headers["x-amz-checksum-mode"] = publicRequest.ChecksumMode;
            }

            if (publicRequest.IsSetExpectedBucketOwner())
            {
                request.Headers["x-amz-expected-bucket-owner"] = publicRequest.ExpectedBucketOwner;
            }

            if (publicRequest.IsSetIfMatch())
            {
                request.Headers["If-Match"] = publicRequest.IfMatch;
            }

            if (publicRequest.IsSetIfModifiedSince())
            {
                request.Headers["If-Modified-Since"] = StringUtils.FromDateTimeToRFC822(publicRequest.IfModifiedSince);
            }

            if (publicRequest.IsSetIfNoneMatch())
            {
                request.Headers["If-None-Match"] = publicRequest.IfNoneMatch;
            }

            if (publicRequest.IsSetIfUnmodifiedSince())
            {
                request.Headers["If-Unmodified-Since"] = StringUtils.FromDateTimeToRFC822(publicRequest.IfUnmodifiedSince);
            }

            if (publicRequest.IsSetRange())
            {
                request.Headers["Range"] = publicRequest.Range;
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

            if (!publicRequest.IsSetBucket())
            {
                throw new AmazonRestXmlDataPlaneException("Request object does not have required field Bucket set");
            }
            request.AddPathResource("{Bucket}", StringUtils.FromString(publicRequest.Bucket));

            if (!publicRequest.IsSetKey())
            {
                throw new AmazonRestXmlDataPlaneException("Request object does not have required field Key set");
            }
            request.AddPathResource("{Key+}", StringUtils.FromString(publicRequest.Key.TrimStart('/')));

            request.ResourcePath = "/{Bucket}/{Key+}";

            if (publicRequest.IsSetPartNumber())
            {
                request.Parameters.Add("partNumber", StringUtils.FromInt(publicRequest.PartNumber.Value));
            }

            if (publicRequest.IsSetResponseCacheControl())
            {
                request.Parameters.Add("response-cache-control", StringUtils.FromString(publicRequest.ResponseCacheControl));
            }

            if (publicRequest.IsSetResponseContentDisposition())
            {
                request.Parameters.Add("response-content-disposition", StringUtils.FromString(publicRequest.ResponseContentDisposition));
            }

            if (publicRequest.IsSetResponseContentEncoding())
            {
                request.Parameters.Add("response-content-encoding", StringUtils.FromString(publicRequest.ResponseContentEncoding));
            }

            if (publicRequest.IsSetResponseContentLanguage())
            {
                request.Parameters.Add("response-content-language", StringUtils.FromString(publicRequest.ResponseContentLanguage));
            }

            if (publicRequest.IsSetResponseContentType())
            {
                request.Parameters.Add("response-content-type", StringUtils.FromString(publicRequest.ResponseContentType));
            }

            if (publicRequest.IsSetResponseExpires())
            {
                request.Parameters.Add("response-expires", StringUtils.FromDateTimeToISO8601WithOptionalMs(publicRequest.ResponseExpires));
            }

            if (publicRequest.IsSetVersionId())
            {
                request.Parameters.Add("versionId", StringUtils.FromString(publicRequest.VersionId));
            }


            PostMarshallCustomization(request, publicRequest);
            request.UseQueryString = true;

            return request;
        }

        private static readonly HeadObjectRequestMarshaller _instance = new();

        internal static HeadObjectRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static HeadObjectRequestMarshaller Instance => _instance;

        partial void PostMarshallCustomization(DefaultRequest defaultRequest, HeadObjectRequest publicRequest);
        partial void PreMarshallCustomization(DefaultRequest defaultRequest, HeadObjectRequest publicRequest);
    }
}
