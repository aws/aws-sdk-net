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
using System.IO;
using Amazon.Runtime;
using Amazon.Runtime.Internal;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;
using System.Text.Json;
using System.Buffers;

using Amazon.S3Tables.Model;
using System.Globalization;
#if !NETFRAMEWORK
using ThirdParty.RuntimeBackports;
#endif
#pragma warning disable CS0612,CS0618

namespace Amazon.S3Tables.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// PutRows Request Marshaller
    /// </summary>
    public partial class PutRowsRequestMarshaller : IMarshaller<IRequest, PutRowsRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((PutRowsRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(PutRowsRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.S3Tables");
            request.Headers["Content-Type"] = "application/json";
            request.Headers[Amazon.Util.HeaderKeys.XAmzApiVersion] = "2018-05-10";
            request.HttpMethod = "POST";

            if (publicRequest.IsSetChannelId())
            {
                request.Parameters.Add("channelId", StringUtils.FromString(publicRequest.ChannelId));
            }

            if (string.IsNullOrEmpty(publicRequest.TableARN))
            {
                throw new AmazonS3TablesException("Request object does not have required field TableARN set");
            }

            if (publicRequest.IsSetTableARN())
            {
                request.Parameters.Add("tableArn", StringUtils.FromString(publicRequest.TableARN));
            }

            if (publicRequest.IsSetChecksumAlgorithm())
            {
                request.Headers["x-amz-sdk-checksum-algorithm"] = publicRequest.ChecksumAlgorithm;
            }

            if (publicRequest.IsSetPayloadFormat())
            {
                request.Headers["x-amz-payload-format"] = publicRequest.PayloadFormat;
            }

            request.ResourcePath = "/tables/rows";
            request.ContentStream = publicRequest.Payload ?? new MemoryStream();
            if (request.ContentStream.CanSeek)
            {
                request.ContentStream.Seek(0, SeekOrigin.Begin);
            }
            request.Headers[Amazon.Util.HeaderKeys.ContentLengthHeader] = request.ContentStream.Length.ToString(CultureInfo.InvariantCulture);
            request.Headers[Amazon.Util.HeaderKeys.ContentTypeHeader] = "application/octet-stream";

            ChecksumUtils.SetChecksumData(
                request,
                publicRequest.ChecksumAlgorithm,
                fallbackToMD5: false,
                isRequestChecksumRequired: true,
                headerName: "x-amz-sdk-checksum-algorithm"
            );
            request.DisablePayloadSigning = true;

            request.UseQueryString = true;

            return request;
        }

        private static readonly PutRowsRequestMarshaller _instance = new();

        internal static PutRowsRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static PutRowsRequestMarshaller Instance => _instance;
    }
}
