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
using System.Text;
using Amazon.Runtime.Internal;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;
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
        /// The values of the input members the operation's traits read (the host prefix labels and the checksum algorithm),
        /// or null when it reads none.
        /// </summary>
        internal static ITraitMemberValues TraitMemberValues(OperationSchema operation, AmazonWebServiceRequest request)
        {
            if ((operation.HostPrefix?.Labels.Length ?? 0) == 0 && operation.HttpChecksum?.RequestAlgorithmMember == null)
            {
                return null;
            }
            return request as ITraitMemberValues
                ?? throw new AmazonClientException($"{request.GetType().Name} does not expose the input member values its operation needs.");
        }

        // The host prefix with its labels filled in; each label is validated first, in member order.
        internal static void ApplyHostPrefix(OperationSchema operation, IRequest httpRequest, ITraitMemberValues values)
        {
            var hostPrefix = operation.HostPrefix;
            if (hostPrefix == null)
            {
                return;
            }

            if (hostPrefix.Labels.Length == 0)
            {
                httpRequest.HostPrefix = hostPrefix.Literals[0];
                return;
            }

            foreach (var index in hostPrefix.LabelsInMemberOrder)
            {
                if (!HostPrefixUtils.IsValidLabelValue(values.GetTraitMemberValue(index)))
                {
                    throw operation.Service.CreateServiceException(new ErrorResponse { Message = $"{operation.Input.Member(index).Name} can only contain alphanumeric characters and dashes and must be between 1 and 63 characters long." });
                }
            }

            var prefix = new StringBuilder(32);
            for (var i = 0; i < hostPrefix.Labels.Length; i++)
            {
                prefix.Append(hostPrefix.Literals[i]).Append(values.GetTraitMemberValue(hostPrefix.Labels[i]));
            }
            httpRequest.HostPrefix = prefix.Append(hostPrefix.Literals[hostPrefix.Labels.Length]).ToString();
        }

        // The checksum the operation asks for: the algorithm in its input member, else the default one when a checksum is
        // required, else MD5 for httpChecksumRequired. <paramref name="values"/> gives the algorithm member's value.
        internal static void ApplyChecksum(OperationSchema operation, IRequest httpRequest, ITraitMemberValues values)
        {
            var checksum = operation.HttpChecksum;
            if (checksum?.RequestAlgorithmMember is MemberSchema algorithm)
            {
                ChecksumUtils.SetChecksumData(httpRequest, values.GetTraitMemberValue(algorithm.Index), fallbackToMD5: false, checksum.RequestChecksumRequired, algorithm.Http.Header ?? string.Empty);
            }
            else if (checksum?.RequestChecksumRequired == true)
            {
                ChecksumUtils.SetChecksumData(httpRequest, checksumAlgorithm: null, fallbackToMD5: false, isRequestChecksumRequired: true);
            }
            else if (operation.HttpChecksumRequired)
            {
                ChecksumUtils.SetChecksumData(httpRequest);
            }
        }

        /// <summary>
        /// Reads an error response into the exception for its error code: the matching error schema of
        /// <paramref name="operation"/>, else the service's base exception.
        /// </summary>
        internal abstract AmazonServiceException UnmarshallException(OperationSchema operation, UnmarshallerContext context, Exception innerException, HttpStatusCode statusCode);
    }
}
