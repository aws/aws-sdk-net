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
    /// AssociateDisk Request Marshaller
    /// </summary>
    public partial class AssociateDiskRequestMarshaller : IMarshaller<IRequest, AssociateDiskRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((AssociateDiskRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AssociateDiskRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.BackupExternal");
            request.Headers["Content-Type"] = "application/json";
            request.Headers[Amazon.Util.HeaderKeys.XAmzApiVersion] = "2026-01-01";
            request.HttpMethod = "POST";

            if (!publicRequest.IsSetApplianceArn())
            {
                throw new AmazonBackupExternalException("Request object does not have required field ApplianceArn set");
            }
            request.AddPathResource("{ApplianceArn}", StringUtils.FromString(publicRequest.ApplianceArn));

            if (!publicRequest.IsSetNodeArn())
            {
                throw new AmazonBackupExternalException("Request object does not have required field NodeArn set");
            }
            request.AddPathResource("{NodeArn}", StringUtils.FromString(publicRequest.NodeArn));

            request.ResourcePath = "/appliances/appliance/{ApplianceArn}/node/{NodeArn}/associate-disk";
#if !NETFRAMEWORK
            request.ContentStream = new PooledContentStream();
            using var writer = new Utf8JsonWriter(((PooledContentStream)request.ContentStream).BufferWriter);
#else
            using var memoryStream = new MemoryStream();
            using var writer = new Utf8JsonWriter(memoryStream);
#endif
            writer.WriteStartObject();
            var context = new JsonMarshallerContext(request, writer);
            if (publicRequest.IsSetDiskIdentifier())
            {
                context.Writer.WritePropertyName("DiskIdentifier");
                context.Writer.WriteStringValue(publicRequest.DiskIdentifier);
            }
            if (publicRequest.IsSetDiskType())
            {
                context.Writer.WritePropertyName("DiskType");
                context.Writer.WriteStringValue(publicRequest.DiskType);
            }

            writer.WriteEndObject();
            writer.Flush();
#if NETFRAMEWORK
            request.Content = memoryStream.ToArray();
#endif

            return request;
        }

        private static readonly AssociateDiskRequestMarshaller _instance = new();

        internal static AssociateDiskRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static AssociateDiskRequestMarshaller Instance => _instance;
    }
}
