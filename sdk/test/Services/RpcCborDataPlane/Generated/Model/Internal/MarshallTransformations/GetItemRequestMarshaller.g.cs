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

using Amazon.RpcCborDataPlane.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;
using Amazon.Extensions.CborProtocol;
using Amazon.Extensions.CborProtocol.Internal;
using Amazon.Extensions.CborProtocol.Internal.Transform;

#pragma warning disable CS0612,CS0618

namespace Amazon.RpcCborDataPlane.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// GetItem Request Marshaller
    /// </summary>
    public partial class GetItemRequestMarshaller : IMarshaller<IRequest, GetItemRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((GetItemRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(GetItemRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.RpcCborDataPlane");
            request.Headers["smithy-protocol"] = "rpc-v2-cbor";
            request.Headers["Content-Type"] = "application/cbor";
            request.Headers["Accept"] = "application/cbor";
            request.Headers[Amazon.Util.HeaderKeys.XAmzApiVersion] = "1999-12-31";
            request.HttpMethod = "POST";

            request.ResourcePath = "service/SmithyRpcV2CborDataPlane/operation/GetItem";
            var writer = CborWriterPool.Rent();
            try
            {
                writer.WriteStartMap(null);
                var context = new CborMarshallerContext(request, writer);
                if (publicRequest.IsSetAttributesToGet())
                {
                    context.Writer.WriteTextString("AttributesToGet");
                    context.Writer.WriteStartArray(publicRequest.AttributesToGet.Count);
                    foreach (var publicRequestAttributesToGetListValue in publicRequest.AttributesToGet)
                    {
                        context.Writer.WriteTextString(publicRequestAttributesToGetListValue);
                    }
                    context.Writer.WriteEndArray();
                }
                if (publicRequest.IsSetConsistentRead())
                {
                    context.Writer.WriteTextString("ConsistentRead");
                    context.Writer.WriteBoolean(publicRequest.ConsistentRead.Value);
                }
                if (publicRequest.IsSetExpressionAttributeNames())
                {
                    context.Writer.WriteTextString("ExpressionAttributeNames");
                    context.Writer.WriteStartMap(null);
                    foreach (var publicRequestExpressionAttributeNamesKvp in publicRequest.ExpressionAttributeNames)
                    {
                        context.Writer.WriteTextString(publicRequestExpressionAttributeNamesKvp.Key);
                        var publicRequestExpressionAttributeNamesValue = publicRequestExpressionAttributeNamesKvp.Value;
                        context.Writer.WriteTextString(publicRequestExpressionAttributeNamesValue);
                    }
                    context.Writer.WriteEndMap();
                }
                if (publicRequest.IsSetKey())
                {
                    context.Writer.WriteTextString("Key");
                    context.Writer.WriteStartMap(null);
                    foreach (var publicRequestKeyKvp in publicRequest.Key)
                    {
                        context.Writer.WriteTextString(publicRequestKeyKvp.Key);
                        var publicRequestKeyValue = publicRequestKeyKvp.Value;
                        context.Writer.WriteStartMap(null);

                        var marshaller = AttributeValueMarshaller.Instance;
                        marshaller.Marshall(publicRequestKeyValue, context);

                        context.Writer.WriteEndMap();
                    }
                    context.Writer.WriteEndMap();
                }
                if (publicRequest.IsSetProjectionExpression())
                {
                    context.Writer.WriteTextString("ProjectionExpression");
                    context.Writer.WriteTextString(publicRequest.ProjectionExpression);
                }
                if (publicRequest.IsSetReturnConsumedCapacity())
                {
                    context.Writer.WriteTextString("ReturnConsumedCapacity");
                    context.Writer.WriteTextString(publicRequest.ReturnConsumedCapacity);
                }
                if (publicRequest.IsSetTableName())
                {
                    context.Writer.WriteTextString("TableName");
                    context.Writer.WriteTextString(publicRequest.TableName);
                }
                writer.WriteEndMap();
#if !NETFRAMEWORK
                var encodedLength = writer.BytesWritten;
                request.ContentStream = new PooledContentStream(encodedLength);
                var bufferWriter = ((PooledContentStream)request.ContentStream).BufferWriter;
                var span = bufferWriter.GetSpan(encodedLength);
                var bytesWritten = writer.Encode(span);
                bufferWriter.Advance(bytesWritten);
#else
                request.Content = writer.Encode();
#endif
            }
            finally
            {
                CborWriterPool.Return(writer);
            }

            return request;
        }

        private static readonly GetItemRequestMarshaller _instance = new();

        internal static GetItemRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static GetItemRequestMarshaller Instance => _instance;
    }
}
