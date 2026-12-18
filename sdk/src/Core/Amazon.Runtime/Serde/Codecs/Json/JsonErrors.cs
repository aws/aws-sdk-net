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
using System.IO;
using System.Net;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;
using Amazon.Runtime.Serde.Internal;
using Amazon.Util;

namespace Amazon.Runtime.Serde.Codecs.Json
{
    /// <summary>
    /// Turns a JSON error response into the exception of its error schema, for the awsJson protocols. The code is found
    /// as <see cref="JsonErrorResponseUnmarshaller"/> finds it: <c>__type</c>, else the <c>x-amzn-ErrorType</c> header,
    /// else <c>code</c>.
    /// </summary>
    internal static class JsonErrors
    {
        /// <summary>
        /// The code and message come from <see cref="JsonErrorResponseUnmarshaller"/>, and the error schema is found by that
        /// code. An awsQueryCompatible service then takes the exception's code and type from the <c>x-amzn-query-error</c>
        /// header. The exception's members are read from a copy of the body, only for an error that has members. An empty
        /// body, or an array or string, leaves them unset.
        /// </summary>
        public static AmazonServiceException Unmarshall(
            OperationSchema operation,
            JsonUnmarshallerContext json,
            Exception innerException,
            HttpStatusCode statusCode,
            JsonCodec codec)
        {
            var reader = JsonShapeReader.OpenReader(json.Stream, json.JsonMaxDepth);
            var errorResponse = JsonErrorResponseUnmarshaller.GetInstance().Unmarshall(json, ref reader);
            errorResponse.InnerException = innerException;
            errorResponse.StatusCode = statusCode;

            var error = operation.FindError(errorResponse.Code);
            if (operation.Service.AwsQueryCompatible)
                AwsQueryCompatibleErrorHandler.ApplyQueryErrorHeader(errorResponse, json.ResponseData);

            AmazonServiceException exception;
            if (error != null)
            {
                exception = error.CreateException(errorResponse);
                if (error.MemberCount > 0)
                {
                    using (var body = new MemoryStream(json.GetResponseBodyBytes()))
                    {
                        codec.CreateReader(body, json.JsonMaxDepth).ReadInto((ISerializableStruct)exception);
                    }
                }
            }
            else
            {
                exception = operation.Service.CreateServiceException(errorResponse);
            }

            exception.RequestId = json.ResponseData.GetHeaderValue(HeaderKeys.RequestIdHeader);
            return exception;
        }
    }
}
