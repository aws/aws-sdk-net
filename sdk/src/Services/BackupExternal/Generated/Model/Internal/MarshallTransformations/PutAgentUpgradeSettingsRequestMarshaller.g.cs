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
    /// PutAgentUpgradeSettings Request Marshaller
    /// </summary>
    public partial class PutAgentUpgradeSettingsRequestMarshaller : IMarshaller<IRequest, PutAgentUpgradeSettingsRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((PutAgentUpgradeSettingsRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(PutAgentUpgradeSettingsRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.BackupExternal");
            request.Headers["Content-Type"] = "application/json";
            request.Headers[Amazon.Util.HeaderKeys.XAmzApiVersion] = "2026-01-01";
            request.HttpMethod = "PUT";

            if (!publicRequest.IsSetApplianceArn())
            {
                throw new AmazonBackupExternalException("Request object does not have required field ApplianceArn set");
            }
            request.AddPathResource("{ApplianceArn}", StringUtils.FromString(publicRequest.ApplianceArn));

            request.ResourcePath = "/appliances/appliance/{ApplianceArn}/agent-upgrade-settings";
#if !NETFRAMEWORK
            request.ContentStream = new PooledContentStream();
            using var writer = new Utf8JsonWriter(((PooledContentStream)request.ContentStream).BufferWriter);
#else
            using var memoryStream = new MemoryStream();
            using var writer = new Utf8JsonWriter(memoryStream);
#endif
            writer.WriteStartObject();
            var context = new JsonMarshallerContext(request, writer);
            if (publicRequest.IsSetEnableAutoUpgrade())
            {
                context.Writer.WritePropertyName("EnableAutoUpgrade");
                context.Writer.WriteBooleanValue(publicRequest.EnableAutoUpgrade.Value);
            }
            if (publicRequest.IsSetEndHourUtc())
            {
                context.Writer.WritePropertyName("EndHourUtc");
                context.Writer.WriteNumberValue(publicRequest.EndHourUtc.Value);
            }
            if (publicRequest.IsSetStartHourUtc())
            {
                context.Writer.WritePropertyName("StartHourUtc");
                context.Writer.WriteNumberValue(publicRequest.StartHourUtc.Value);
            }

            writer.WriteEndObject();
            writer.Flush();
#if NETFRAMEWORK
            request.Content = memoryStream.ToArray();
#endif

            return request;
        }

        private static readonly PutAgentUpgradeSettingsRequestMarshaller _instance = new();

        internal static PutAgentUpgradeSettingsRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static PutAgentUpgradeSettingsRequestMarshaller Instance => _instance;
    }
}
