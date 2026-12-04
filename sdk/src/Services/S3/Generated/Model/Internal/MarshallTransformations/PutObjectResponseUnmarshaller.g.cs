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
using System.Xml.Serialization;
using System.Text;
using System.IO;
using System.Net;
using Amazon.Runtime;
using Amazon.Runtime.Internal;

using Amazon.S3.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;
using System.Globalization;
using Amazon.Util;
#pragma warning disable CS0612,CS0618

namespace Amazon.S3.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// Response Unmarshaller for PutObject operation.
    /// </summary>
    public partial class PutObjectResponseUnmarshaller : S3ReponseUnmarshaller
    {
        /// <summary>
        /// Unmarshaller the response from the service to the response class.
        /// </summary>
        public override AmazonWebServiceResponse Unmarshall(XmlUnmarshallerContext context)
        {
            PutObjectResponse unmarshalledObject = new PutObjectResponse();
            if (context.ResponseData.IsHeaderPresent("x-amz-server-side-encryption-bucket-key-enabled"))
            {
                unmarshalledObject.BucketKeyEnabled = bool.Parse(context.ResponseData.GetHeaderValue("x-amz-server-side-encryption-bucket-key-enabled"));
            }
            if (context.ResponseData.IsHeaderPresent("x-amz-checksum-crc32"))
            {
                unmarshalledObject.ChecksumCRC32 = context.ResponseData.GetHeaderValue("x-amz-checksum-crc32");
            }
            if (context.ResponseData.IsHeaderPresent("x-amz-checksum-crc32c"))
            {
                unmarshalledObject.ChecksumCRC32C = context.ResponseData.GetHeaderValue("x-amz-checksum-crc32c");
            }
            if (context.ResponseData.IsHeaderPresent("x-amz-checksum-crc64nvme"))
            {
                unmarshalledObject.ChecksumCRC64NVME = context.ResponseData.GetHeaderValue("x-amz-checksum-crc64nvme");
            }
            if (context.ResponseData.IsHeaderPresent("x-amz-checksum-md5"))
            {
                unmarshalledObject.ChecksumMD5 = context.ResponseData.GetHeaderValue("x-amz-checksum-md5");
            }
            if (context.ResponseData.IsHeaderPresent("x-amz-checksum-sha1"))
            {
                unmarshalledObject.ChecksumSHA1 = context.ResponseData.GetHeaderValue("x-amz-checksum-sha1");
            }
            if (context.ResponseData.IsHeaderPresent("x-amz-checksum-sha256"))
            {
                unmarshalledObject.ChecksumSHA256 = context.ResponseData.GetHeaderValue("x-amz-checksum-sha256");
            }
            if (context.ResponseData.IsHeaderPresent("x-amz-checksum-sha512"))
            {
                unmarshalledObject.ChecksumSHA512 = context.ResponseData.GetHeaderValue("x-amz-checksum-sha512");
            }
            if (context.ResponseData.IsHeaderPresent("x-amz-checksum-type"))
            {
                unmarshalledObject.ChecksumType = context.ResponseData.GetHeaderValue("x-amz-checksum-type");
            }
            if (context.ResponseData.IsHeaderPresent("x-amz-checksum-xxhash128"))
            {
                unmarshalledObject.ChecksumXXHASH128 = context.ResponseData.GetHeaderValue("x-amz-checksum-xxhash128");
            }
            if (context.ResponseData.IsHeaderPresent("x-amz-checksum-xxhash3"))
            {
                unmarshalledObject.ChecksumXXHASH3 = context.ResponseData.GetHeaderValue("x-amz-checksum-xxhash3");
            }
            if (context.ResponseData.IsHeaderPresent("x-amz-checksum-xxhash64"))
            {
                unmarshalledObject.ChecksumXXHASH64 = context.ResponseData.GetHeaderValue("x-amz-checksum-xxhash64");
            }
            if (context.ResponseData.IsHeaderPresent("ETag"))
            {
                unmarshalledObject.ETag = context.ResponseData.GetHeaderValue("ETag");
            }
            if (context.ResponseData.IsHeaderPresent("x-amz-expiration"))
                unmarshalledObject.Expiration = new Expiration(context.ResponseData.GetHeaderValue("x-amz-expiration"));
            if (context.ResponseData.IsHeaderPresent("x-amz-request-charged"))
            {
                unmarshalledObject.RequestCharged = context.ResponseData.GetHeaderValue("x-amz-request-charged");
            }
            if (context.ResponseData.IsHeaderPresent("x-amz-server-side-encryption-customer-algorithm"))
            {
                unmarshalledObject.ServerSideEncryptionCustomerMethod = context.ResponseData.GetHeaderValue("x-amz-server-side-encryption-customer-algorithm");
            }
            if (context.ResponseData.IsHeaderPresent("x-amz-server-side-encryption-customer-key-MD5"))
            {
                unmarshalledObject.ServerSideEncryptionCustomerProvidedKeyMD5 = context.ResponseData.GetHeaderValue("x-amz-server-side-encryption-customer-key-MD5");
            }
            if (context.ResponseData.IsHeaderPresent("x-amz-server-side-encryption-context"))
            {
                unmarshalledObject.ServerSideEncryptionKeyManagementServiceEncryptionContext = context.ResponseData.GetHeaderValue("x-amz-server-side-encryption-context");
            }
            if (context.ResponseData.IsHeaderPresent("x-amz-server-side-encryption-aws-kms-key-id"))
            {
                unmarshalledObject.ServerSideEncryptionKeyManagementServiceKeyId = context.ResponseData.GetHeaderValue("x-amz-server-side-encryption-aws-kms-key-id");
            }
            if (context.ResponseData.IsHeaderPresent("x-amz-server-side-encryption"))
            {
                unmarshalledObject.ServerSideEncryptionMethod = context.ResponseData.GetHeaderValue("x-amz-server-side-encryption");
            }
            if (context.ResponseData.IsHeaderPresent("x-amz-object-size"))
            {
                unmarshalledObject.Size = long.Parse(context.ResponseData.GetHeaderValue("x-amz-object-size"), CultureInfo.InvariantCulture);
            }
            if (context.ResponseData.IsHeaderPresent("x-amz-version-id"))
            {
                unmarshalledObject.VersionId = context.ResponseData.GetHeaderValue("x-amz-version-id");
            }

            PostUnmarshallCustomization(context, unmarshalledObject);
            return unmarshalledObject;
        }

        /// <summary>
        /// Unmarshall error response to exception.
        /// </summary>
        public override AmazonServiceException UnmarshallException(XmlUnmarshallerContext context, Exception innerException, HttpStatusCode statusCode)
        {
            S3ErrorResponse errorResponse = S3ErrorResponseUnmarshaller.Instance.Unmarshall(context);
            errorResponse.InnerException = innerException;
            errorResponse.StatusCode = statusCode;

            var responseBodyBytes = context.GetResponseBodyBytes();

            if (responseBodyBytes.Length > 0)
            {
                using (var streamCopy = new MemoryStream(responseBodyBytes))
                {
                    using (var contextCopy = new XmlUnmarshallerContext(streamCopy, false, context.ResponseData))
                    {
                        if (errorResponse.Code != null && errorResponse.Code.Equals("EncryptionTypeMismatch"))
                        {
                            return EncryptionTypeMismatchExceptionUnmarshaller.Instance.Unmarshall(contextCopy, errorResponse);
                        }
                        if (errorResponse.Code != null && errorResponse.Code.Equals("InvalidRequest"))
                        {
                            return InvalidRequestExceptionUnmarshaller.Instance.Unmarshall(contextCopy, errorResponse);
                        }
                        if (errorResponse.Code != null && errorResponse.Code.Equals("InvalidWriteOffset"))
                        {
                            return InvalidWriteOffsetExceptionUnmarshaller.Instance.Unmarshall(contextCopy, errorResponse);
                        }
                        if (errorResponse.Code != null && errorResponse.Code.Equals("TooManyParts"))
                        {
                            return TooManyPartsExceptionUnmarshaller.Instance.Unmarshall(contextCopy, errorResponse);
                        }
                    }
                }
            }
            return base.ConstructS3Exception(context, errorResponse, innerException, statusCode);
        }

        partial void PostUnmarshallCustomization(XmlUnmarshallerContext context, PutObjectResponse unmarshalledObject);
        private static PutObjectResponseUnmarshaller _instance = new PutObjectResponseUnmarshaller();

        internal static PutObjectResponseUnmarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static PutObjectResponseUnmarshaller Instance => _instance;
    }
}
