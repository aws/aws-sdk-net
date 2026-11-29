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

using Amazon.BackupExternal.Model;
using System.Globalization;
#if !NETFRAMEWORK
using ThirdParty.RuntimeBackports;
#endif
#pragma warning disable CS0612,CS0618

namespace Amazon.BackupExternal.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// UpdateAppliance Request Marshaller
    /// </summary>
    public partial class UpdateApplianceRequestMarshaller : IMarshaller<IRequest, UpdateApplianceRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((UpdateApplianceRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(UpdateApplianceRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.BackupExternal");
            request.Headers["Content-Type"] = "application/json";
            request.Headers[Amazon.Util.HeaderKeys.XAmzApiVersion] = "2026-01-01";
            request.HttpMethod = "PATCH";

            if (!publicRequest.IsSetApplianceArn())
            {
                throw new AmazonBackupExternalException("Request object does not have required field ApplianceArn set");
            }
            request.AddPathResource("{ApplianceArn}", StringUtils.FromString(publicRequest.ApplianceArn));

            request.ResourcePath = "/appliances/appliance/{ApplianceArn}";
#if !NETFRAMEWORK
            request.ContentStream = new PooledContentStream();
            using var writer = new Utf8JsonWriter(((PooledContentStream)request.ContentStream).BufferWriter);
#else
            using var memoryStream = new MemoryStream();
            using var writer = new Utf8JsonWriter(memoryStream);
#endif
            writer.WriteStartObject();
            var context = new JsonMarshallerContext(request, writer);
            if (publicRequest.IsSetApplianceIamRoleArn())
            {
                context.Writer.WritePropertyName("ApplianceIamRoleArn");
                context.Writer.WriteStringValue(publicRequest.ApplianceIamRoleArn);
            }
            if (publicRequest.IsSetApplianceName())
            {
                context.Writer.WritePropertyName("ApplianceName");
                context.Writer.WriteStringValue(publicRequest.ApplianceName);
            }
            if (publicRequest.IsSetApplianceOperationMode())
            {
                context.Writer.WritePropertyName("ApplianceOperationMode");
                context.Writer.WriteStringValue(publicRequest.ApplianceOperationMode);
            }
            if (publicRequest.IsSetNetworkConfiguration())
            {
                context.Writer.WritePropertyName("NetworkConfiguration");
                context.Writer.WriteStartObject();

                var marshaller = ApplianceNetworkConfigurationForUpdateMarshaller.Instance;
                marshaller.Marshall(publicRequest.NetworkConfiguration, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetNodeFaultTolerance())
            {
                context.Writer.WritePropertyName("NodeFaultTolerance");
                context.Writer.WriteNumberValue(publicRequest.NodeFaultTolerance.Value);
            }

            writer.WriteEndObject();
            writer.Flush();
#if NETFRAMEWORK
            request.Content = memoryStream.ToArray();
#endif

            return request;
        }

        private static readonly UpdateApplianceRequestMarshaller _instance = new();

        internal static UpdateApplianceRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static UpdateApplianceRequestMarshaller Instance => _instance;
    }
}
