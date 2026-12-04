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
    /// DeleteObjectAnnotation Request Marshaller
    /// </summary>
    public partial class DeleteObjectAnnotationRequestMarshaller : IMarshaller<IRequest, DeleteObjectAnnotationRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((DeleteObjectAnnotationRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(DeleteObjectAnnotationRequest publicRequest)
        {
            var request = new DefaultRequest(publicRequest, "Amazon.S3");
            PreMarshallCustomization(request, publicRequest);
            request.HttpMethod = "DELETE";

            if (publicRequest.IsSetExpectedBucketOwner())
            {
                request.Headers["x-amz-expected-bucket-owner"] = publicRequest.ExpectedBucketOwner;
            }

            if (publicRequest.IsSetObjectIfMatch())
            {
                request.Headers["x-amz-object-if-match"] = publicRequest.ObjectIfMatch;
            }

            if (publicRequest.IsSetRequestPayer())
            {
                request.Headers["x-amz-request-payer"] = publicRequest.RequestPayer;
            }

            if (string.IsNullOrEmpty(publicRequest.BucketName))
            {
                throw new System.ArgumentException("BucketName is a required property and must be set before making this call.", "DeleteObjectAnnotationRequest.BucketName");
            }
            if (string.IsNullOrEmpty(publicRequest.Key))
            {
                throw new System.ArgumentException("Key is a required property and must be set before making this call.", "DeleteObjectAnnotationRequest.Key");
            }
            request.AddPathResource("{Key+}", StringUtils.FromString(publicRequest.Key));

            request.AddSubResource("annotation");
            request.ResourcePath = "/{Key+}";

            if (string.IsNullOrEmpty(publicRequest.AnnotationName))
            {
                throw new AmazonS3Exception("Request object does not have required field AnnotationName set");
            }

            if (publicRequest.IsSetAnnotationName())
            {
                request.Parameters.Add("annotationName", StringUtils.FromString(publicRequest.AnnotationName));
            }

            if (publicRequest.IsSetVersionId())
            {
                request.Parameters.Add("versionId", StringUtils.FromString(publicRequest.VersionId));
            }


            PostMarshallCustomization(request, publicRequest);
            request.UseQueryString = true;

            return request;
        }

        private static readonly DeleteObjectAnnotationRequestMarshaller _instance = new();

        internal static DeleteObjectAnnotationRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static DeleteObjectAnnotationRequestMarshaller Instance => _instance;

        partial void PostMarshallCustomization(DefaultRequest defaultRequest, DeleteObjectAnnotationRequest publicRequest);
        partial void PreMarshallCustomization(DefaultRequest defaultRequest, DeleteObjectAnnotationRequest publicRequest);
    }
}
