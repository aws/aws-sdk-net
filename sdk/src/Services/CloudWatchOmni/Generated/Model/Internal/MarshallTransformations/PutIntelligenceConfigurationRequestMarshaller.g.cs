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

using Amazon.CloudWatchOmni.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;
using Amazon.Extensions.CborProtocol;
using Amazon.Extensions.CborProtocol.Internal;
using Amazon.Extensions.CborProtocol.Internal.Transform;

#pragma warning disable CS0612,CS0618

namespace Amazon.CloudWatchOmni.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// PutIntelligenceConfiguration Request Marshaller
    /// </summary>
    public partial class PutIntelligenceConfigurationRequestMarshaller : IMarshaller<IRequest, PutIntelligenceConfigurationRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((PutIntelligenceConfigurationRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(PutIntelligenceConfigurationRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.CloudWatchOmni");
            request.Headers["smithy-protocol"] = "rpc-v2-cbor";
            request.Headers["Content-Type"] = "application/cbor";
            request.Headers["Accept"] = "application/cbor";
            request.Headers[Amazon.Util.HeaderKeys.XAmzApiVersion] = "2025-01-01";
            request.HttpMethod = "POST";

            request.ResourcePath = "service/CloudWatchOmniFrontend/operation/PutIntelligenceConfiguration";
            var writer = CborWriterPool.Rent();
            try
            {
                writer.WriteStartMap(null);
                var context = new CborMarshallerContext(request, writer);
                if (publicRequest.IsSetAutoInvestigations())
                {
                    context.Writer.WriteTextString("autoInvestigations");
                    context.Writer.WriteStartArray(publicRequest.AutoInvestigations.Count);
                    foreach (var publicRequestAutoInvestigationsListValue in publicRequest.AutoInvestigations)
                    {
                        context.Writer.WriteStartMap(null);

                        var marshaller = AutoInvestigationEntryMarshaller.Instance;
                        marshaller.Marshall(publicRequestAutoInvestigationsListValue, context);

                        context.Writer.WriteEndMap();
                    }
                    context.Writer.WriteEndArray();
                }
                if (publicRequest.IsSetClientToken())
                {
                    context.Writer.WriteTextString("clientToken");
                    context.Writer.WriteTextString(publicRequest.ClientToken);
                }
                else
                {
                    context.Writer.WriteTextString("clientToken");
                    context.Writer.WriteTextString(Guid.NewGuid().ToString());
                }
                if (publicRequest.IsSetIntelligenceEnabled())
                {
                    context.Writer.WriteTextString("intelligenceEnabled");
                    context.Writer.WriteBoolean(publicRequest.IntelligenceEnabled.Value);
                }
                if (publicRequest.IsSetKmsKeyArn())
                {
                    context.Writer.WriteTextString("kmsKeyArn");
                    context.Writer.WriteTextString(publicRequest.KmsKeyArn);
                }
                if (publicRequest.IsSetNotificationTargets())
                {
                    context.Writer.WriteTextString("notificationTargets");
                    context.Writer.WriteStartArray(publicRequest.NotificationTargets.Count);
                    foreach (var publicRequestNotificationTargetsListValue in publicRequest.NotificationTargets)
                    {
                        context.Writer.WriteStartMap(null);

                        var marshaller = IntelligenceNotificationTargetEntryMarshaller.Instance;
                        marshaller.Marshall(publicRequestNotificationTargetsListValue, context);

                        context.Writer.WriteEndMap();
                    }
                    context.Writer.WriteEndArray();
                }
                if (publicRequest.IsSetRemoveKmsKey())
                {
                    context.Writer.WriteTextString("removeKmsKey");
                    context.Writer.WriteBoolean(publicRequest.RemoveKmsKey.Value);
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

        private static readonly PutIntelligenceConfigurationRequestMarshaller _instance = new();

        internal static PutIntelligenceConfigurationRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static PutIntelligenceConfigurationRequestMarshaller Instance => _instance;
    }
}
