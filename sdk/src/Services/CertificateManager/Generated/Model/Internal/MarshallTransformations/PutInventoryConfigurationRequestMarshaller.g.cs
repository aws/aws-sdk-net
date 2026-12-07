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

using Amazon.CertificateManager.Model;
using System.Globalization;
#if !NETFRAMEWORK
using ThirdParty.RuntimeBackports;
#endif
#pragma warning disable CS0612,CS0618

namespace Amazon.CertificateManager.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// PutInventoryConfiguration Request Marshaller
    /// </summary>
    public partial class PutInventoryConfigurationRequestMarshaller : IMarshaller<IRequest, PutInventoryConfigurationRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((PutInventoryConfigurationRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(PutInventoryConfigurationRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.CertificateManager");
            string target = "CertificateManager.PutInventoryConfiguration";
            request.Headers["X-Amz-Target"] = target;
            request.Headers["Content-Type"] = "application/x-amz-json-1.1";
            request.Headers[Amazon.Util.HeaderKeys.XAmzApiVersion] = "2015-12-08";
            request.HttpMethod = "POST";

            request.ResourcePath = "/";
#if !NETFRAMEWORK
            request.ContentStream = new PooledContentStream();
            using var writer = new Utf8JsonWriter(((PooledContentStream)request.ContentStream).BufferWriter);
#else
            using var memoryStream = new MemoryStream();
            using var writer = new Utf8JsonWriter(memoryStream);
#endif
            writer.WriteStartObject();
            var context = new JsonMarshallerContext(request, writer);
            if (publicRequest.IsSetAccountScope())
            {
                context.Writer.WritePropertyName("AccountScope");
                context.Writer.WriteStartObject();

                var marshaller = AccountScopeMarshaller.Instance;
                marshaller.Marshall(publicRequest.AccountScope, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetDataRetentionDays())
            {
                context.Writer.WritePropertyName("DataRetentionDays");
                context.Writer.WriteNumberValue(publicRequest.DataRetentionDays.Value);
            }
            if (publicRequest.IsSetExpiryNotification())
            {
                context.Writer.WritePropertyName("ExpiryNotification");
                context.Writer.WriteStartObject();

                var marshaller = InventoryExpiryNotificationMarshaller.Instance;
                marshaller.Marshall(publicRequest.ExpiryNotification, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetInventoryTier())
            {
                context.Writer.WritePropertyName("InventoryTier");
                context.Writer.WriteStringValue(publicRequest.InventoryTier);
            }
            if (publicRequest.IsSetLifecycleManagement())
            {
                context.Writer.WritePropertyName("LifecycleManagement");
                context.Writer.WriteStartObject();

                var marshaller = LifecycleManagementMarshaller.Instance;
                marshaller.Marshall(publicRequest.LifecycleManagement, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetRegionalScope())
            {
                context.Writer.WritePropertyName("RegionalScope");
                context.Writer.WriteStartObject();

                var marshaller = RegionalScopeMarshaller.Instance;
                marshaller.Marshall(publicRequest.RegionalScope, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetStatus())
            {
                context.Writer.WritePropertyName("Status");
                context.Writer.WriteStringValue(publicRequest.Status);
            }

            writer.WriteEndObject();
            writer.Flush();
#if NETFRAMEWORK
            request.Content = memoryStream.ToArray();
#endif

            return request;
        }

        private static readonly PutInventoryConfigurationRequestMarshaller _instance = new();

        internal static PutInventoryConfigurationRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static PutInventoryConfigurationRequestMarshaller Instance => _instance;
    }
}
