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
using System.Net;
using Amazon.Runtime.Internal;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Serde.Internal;
using Amazon.Util;

namespace Amazon.Runtime.Serde.Protocols
{
    /// <summary>
    /// A wire protocol driven by the operation schema: it builds the HTTP request for an operation and reads the
    /// response and the errors. One instance per protocol serves every service. Set it on
    /// <see cref="ClientConfig.Protocol"/> to choose the protocol a client uses. The SDK provides every
    /// implementation; the members that take an <see cref="OperationSchema"/> are internal.
    /// </summary>
    public abstract class ClientProtocol
    {
        internal ClientProtocol()
        {
        }

        /// <summary>
        /// True when the request goes through a protocol: the invoke options have an operation schema and the client
        /// config has a protocol.
        /// </summary>
        internal static bool TryGet(IRequestContext requestContext, out ClientProtocol protocol, out OperationSchema operation)
        {
            operation = requestContext.Options?.OperationSchema;
            protocol = operation == null ? null : requestContext.ClientConfig.Protocol;
            return protocol != null;
        }

        /// <summary>The Smithy protocol trait id, for example <c>aws.protocols#awsJson1_0</c>.</summary>
        public abstract string Id { get; }

        /// <summary>Builds the HTTP request for <paramref name="request"/>.</summary>
        internal abstract IRequest Marshall(OperationSchema operation, AmazonWebServiceRequest request);

        /// <summary>Reads the success body into <paramref name="response"/>.</summary>
        internal abstract void Unmarshall(OperationSchema operation, UnmarshallerContext context, AmazonWebServiceResponse response);

        /// <summary>Creates the operation response, reads the body into it and fills in the response metadata.</summary>
        internal AmazonWebServiceResponse UnmarshallResponse(OperationSchema operation, UnmarshallerContext context)
        {
            var response = (AmazonWebServiceResponse)operation.Output.Create();
            Unmarshall(operation, context, response);
            response.ContentLength = context.ResponseData.ContentLength;
            response.HttpStatusCode = context.ResponseData.StatusCode;
            ReadResponseMetadata(context, response);
            return response;
        }

        /// <summary>
        /// Fills in the response metadata after the body is read. The default takes the request id from the
        /// <c>x-amzn-RequestId</c> header; a protocol that carries the id elsewhere overrides it.
        /// </summary>
        internal virtual void ReadResponseMetadata(UnmarshallerContext context, AmazonWebServiceResponse response)
        {
            response.ResponseMetadata = new ResponseMetadata();
            response.ResponseMetadata.RequestId = context.ResponseData.GetHeaderValue(HeaderKeys.RequestIdHeader);
        }

        /// <summary>
        /// Reads an error response into the exception for its error code: the matching error schema of
        /// <paramref name="operation"/>, else the service's base exception.
        /// </summary>
        internal abstract AmazonServiceException UnmarshallException(OperationSchema operation, UnmarshallerContext context, Exception innerException, HttpStatusCode statusCode);
    }
}
