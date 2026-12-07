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
    /// Response Unmarshaller for GetObjectAttributes operation.
    /// </summary>
    public partial class GetObjectAttributesResponseUnmarshaller : S3ReponseUnmarshaller
    {
        /// <summary>
        /// Unmarshaller the response from the service to the response class.
        /// </summary>
        public override AmazonWebServiceResponse Unmarshall(XmlUnmarshallerContext context)
        {
            GetObjectAttributesResponse unmarshalledObject = new GetObjectAttributesResponse();
            UnmarshallResult(context, unmarshalledObject);
            if (context.ResponseData.IsHeaderPresent("x-amz-delete-marker"))
            {
                unmarshalledObject.DeleteMarker = bool.Parse(context.ResponseData.GetHeaderValue("x-amz-delete-marker"));
            }
            if (context.ResponseData.IsHeaderPresent("Last-Modified"))
            {
                unmarshalledObject.LastModified = DateTime.Parse(context.ResponseData.GetHeaderValue("Last-Modified"), CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal);
            }
            if (context.ResponseData.IsHeaderPresent("x-amz-request-charged"))
            {
                unmarshalledObject.RequestCharged = context.ResponseData.GetHeaderValue("x-amz-request-charged");
            }
            if (context.ResponseData.IsHeaderPresent("x-amz-version-id"))
            {
                unmarshalledObject.VersionId = context.ResponseData.GetHeaderValue("x-amz-version-id");
            }

            PostUnmarshallCustomization(context, unmarshalledObject);
            return unmarshalledObject;
        }

        private static void UnmarshallResult(XmlUnmarshallerContext context, GetObjectAttributesResponse unmarshalledObject)
        {
            int originalDepth = context.CurrentDepth;
            int targetDepth = originalDepth + 1;
            if (context.IsStartOfDocument)
            {
                targetDepth += 1;
            }
            if (context.IsEmptyResponse)
            {
                return;
            }
            while (context.Read())
            {
                if (context.IsStartElement || context.IsAttribute)
                {
                    if (context.TestExpression("Checksum", targetDepth))
                    {
                        var unmarshaller = ChecksumUnmarshaller.Instance;
                        unmarshalledObject.Checksum = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("ETag", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.ETag = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("ObjectParts", targetDepth))
                    {
                        var unmarshaller = GetObjectAttributesPartsUnmarshaller.Instance;
                        unmarshalledObject.ObjectParts = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("ObjectSize", targetDepth))
                    {
                        var unmarshaller = NullableLongUnmarshaller.Instance;
                        unmarshalledObject.ObjectSize = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("StorageClass", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.StorageClass = unmarshaller.Unmarshall(context);
                        continue;
                    }
                }
                else if (context.IsEndElement && context.CurrentDepth < originalDepth)
                {
                    return;
                }
            }
            return;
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
                        if (errorResponse.Code != null && errorResponse.Code.Equals("NoSuchKey"))
                        {
                            return NoSuchKeyExceptionUnmarshaller.Instance.Unmarshall(contextCopy, errorResponse);
                        }
                    }
                }
            }
            return base.ConstructS3Exception(context, errorResponse, innerException, statusCode);
        }

        partial void PostUnmarshallCustomization(XmlUnmarshallerContext context, GetObjectAttributesResponse unmarshalledObject);
        private static GetObjectAttributesResponseUnmarshaller _instance = new GetObjectAttributesResponseUnmarshaller();

        internal static GetObjectAttributesResponseUnmarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static GetObjectAttributesResponseUnmarshaller Instance => _instance;
    }
}
