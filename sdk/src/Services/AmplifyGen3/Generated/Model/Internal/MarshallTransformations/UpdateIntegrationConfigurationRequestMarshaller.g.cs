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

using Amazon.AmplifyGen3.Model;
using System.Globalization;
#if !NETFRAMEWORK
using ThirdParty.RuntimeBackports;
#endif
#pragma warning disable CS0612,CS0618

namespace Amazon.AmplifyGen3.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// UpdateIntegrationConfiguration Request Marshaller
    /// </summary>
    public partial class UpdateIntegrationConfigurationRequestMarshaller : IMarshaller<IRequest, UpdateIntegrationConfigurationRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((UpdateIntegrationConfigurationRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(UpdateIntegrationConfigurationRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.AmplifyGen3");
            request.Headers["Content-Type"] = "application/json";
            request.Headers[Amazon.Util.HeaderKeys.XAmzApiVersion] = "2025-09-18";
            request.HttpMethod = "PATCH";

            if (!publicRequest.IsSetIntegrationName())
            {
                throw new AmazonAmplifyGen3Exception("Request object does not have required field IntegrationName set");
            }
            request.AddPathResource("{IntegrationName}", StringUtils.FromString(publicRequest.IntegrationName));

            request.ResourcePath = "/integration-configurations/{IntegrationName}";
#if !NETFRAMEWORK
            request.ContentStream = new PooledContentStream();
            using var writer = new Utf8JsonWriter(((PooledContentStream)request.ContentStream).BufferWriter);
#else
            using var memoryStream = new MemoryStream();
            using var writer = new Utf8JsonWriter(memoryStream);
#endif
            writer.WriteStartObject();
            var context = new JsonMarshallerContext(request, writer);
            if (publicRequest.IsSetEnvironmentVariables())
            {
                context.Writer.WritePropertyName("EnvironmentVariables");
                context.Writer.WriteStartArray();
                foreach (var publicRequestEnvironmentVariablesListValue in publicRequest.EnvironmentVariables)
                {
                    context.Writer.WriteStartObject();

                    var marshaller = IntegrationEnvironmentVariableInputMarshaller.Instance;
                    marshaller.Marshall(publicRequestEnvironmentVariablesListValue, context);

                    context.Writer.WriteEndObject();
                }
                context.Writer.WriteEndArray();
            }
            if (publicRequest.IsSetIntegrationTypeId())
            {
                context.Writer.WritePropertyName("IntegrationTypeId");
                context.Writer.WriteStringValue(publicRequest.IntegrationTypeId);
            }
            if (publicRequest.IsSetRemoveEnvironmentVariableKeys())
            {
                context.Writer.WritePropertyName("RemoveEnvironmentVariableKeys");
                context.Writer.WriteStartArray();
                foreach (var publicRequestRemoveEnvironmentVariableKeysListValue in publicRequest.RemoveEnvironmentVariableKeys)
                {
                    context.Writer.WriteStringValue(publicRequestRemoveEnvironmentVariableKeysListValue);
                }
                context.Writer.WriteEndArray();
            }
            if (publicRequest.IsSetResourceConfiguration())
            {
                context.Writer.WritePropertyName("ResourceConfiguration");
                context.Writer.WriteStartObject();

                var marshaller = ResourceConfigurationMarshaller.Instance;
                marshaller.Marshall(publicRequest.ResourceConfiguration, context);

                context.Writer.WriteEndObject();
            }

            writer.WriteEndObject();
            writer.Flush();
#if NETFRAMEWORK
            request.Content = memoryStream.ToArray();
#endif

            return request;
        }

        private static readonly UpdateIntegrationConfigurationRequestMarshaller _instance = new();

        internal static UpdateIntegrationConfigurationRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static UpdateIntegrationConfigurationRequestMarshaller Instance => _instance;
    }
}
