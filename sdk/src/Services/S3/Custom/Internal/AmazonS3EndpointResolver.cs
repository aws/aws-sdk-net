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

using System;
using Amazon.Runtime;
using Amazon.Runtime.Endpoints;
using Amazon.Runtime.Internal;
using Amazon.S3.Endpoints;
using Amazon.S3.Model;
using Amazon.Util;

namespace Amazon.S3.Internal
{
    public partial class AmazonS3EndpointResolver
    {
        private partial void BeforeInjectHostPrefix(IExecutionContext executionContext, EndpointParameters parameters)
        {
            // Special handling of SigV2 for S3
            if (parameters["Bucket"] != null)
            {
                // SigV2 support, CanonicalResourcePrefix required for proper signing
                executionContext.RequestContext.Request.CanonicalResourcePrefix = "/" + parameters["Bucket"];
            }
            // If the marshalled request has the SSE header and it is set to KMS, force SigV4 for this request.
            // Current operations that may set this header: CopyObject, CopyPart, InitiateMultipart, PutObject
            string sseHeaderValue;
            if (executionContext.RequestContext.Request.Headers.TryGetValue(HeaderKeys.XAmzServerSideEncryptionHeader, out sseHeaderValue) &&
                (string.Equals(sseHeaderValue, ServerSideEncryptionMethod.AWSKMS.Value, StringComparison.Ordinal) || string.Equals(sseHeaderValue, ServerSideEncryptionMethod.AWSKMSDSSE.Value, StringComparison.Ordinal)))
            {
                executionContext.RequestContext.Request.SignatureVersion = SignatureVersion.SigV4;
            }
        }

        // Requests with no generated marshaller, so no per-operation block: the presigned URL/POST requests and the
        // deprecated GetACL/PutACL.
        private partial bool TryMapNonGeneratedRequest(IRequestContext requestContext, S3EndpointParameters result)
        {
            if (requestContext.Request.RequestName == "GetPreSignedUrlRequest")
            {
                var request = (GetPreSignedUrlRequest)requestContext.Request.OriginalRequest;
                result.Bucket = request.BucketName;
                return true;
            }
            if (requestContext.Request.RequestName == "CreatePresignedPostRequest")
            {
                var request = (CreatePresignedPostRequest)requestContext.Request.OriginalRequest;
                result.Bucket = request.BucketName;
                return true;
            }
            if (requestContext.RequestName == "GetACLRequest")
            {
                result.UseS3ExpressControlEndpoint = true;
                var request = (GetACLRequest)requestContext.OriginalRequest;
                result.Bucket = request.BucketName;
                return true;
            }
            if (requestContext.RequestName == "PutACLRequest")
            {
                result.UseS3ExpressControlEndpoint = true;
                var request = (PutACLRequest)requestContext.OriginalRequest;
                result.Bucket = request.BucketName;
                return true;
            }
            return false;
        }
    }
}
