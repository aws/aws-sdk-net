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

using Amazon.Athena.Model;
using System.Globalization;
#if !NETFRAMEWORK
using ThirdParty.RuntimeBackports;
#endif
#pragma warning disable CS0612,CS0618

namespace Amazon.Athena.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// PutCapacityAssignmentConfiguration Request Marshaller
    /// </summary>
    public partial class PutCapacityAssignmentConfigurationRequestMarshaller : IMarshaller<IRequest, PutCapacityAssignmentConfigurationRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((PutCapacityAssignmentConfigurationRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(PutCapacityAssignmentConfigurationRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.Athena");
            request.Headers["Content-Type"] = "application/json";
            request.Headers[Amazon.Util.HeaderKeys.XAmzApiVersion] = "2017-05-18";
            request.HttpMethod = "PUT";

            if (!publicRequest.IsSetCapacityReservationName())
            {
                throw new AmazonAthenaException("Request object does not have required field CapacityReservationName set");
            }
            request.AddPathResource("{CapacityReservationName}", StringUtils.FromString(publicRequest.CapacityReservationName));

            request.ResourcePath = "/capacity-reservations/{CapacityReservationName}/assignment-configuration";
#if !NETFRAMEWORK
            request.ContentStream = new PooledContentStream();
            using var writer = new Utf8JsonWriter(((PooledContentStream)request.ContentStream).BufferWriter);
#else
            using var memoryStream = new MemoryStream();
            using var writer = new Utf8JsonWriter(memoryStream);
#endif
            writer.WriteStartObject();
            var context = new JsonMarshallerContext(request, writer);
            if (publicRequest.IsSetCapacityAssignments())
            {
                context.Writer.WritePropertyName("CapacityAssignments");
                context.Writer.WriteStartArray();
                foreach (var publicRequestCapacityAssignmentsListValue in publicRequest.CapacityAssignments)
                {
                    context.Writer.WriteStartObject();

                    var marshaller = CapacityAssignmentMarshaller.Instance;
                    marshaller.Marshall(publicRequestCapacityAssignmentsListValue, context);

                    context.Writer.WriteEndObject();
                }
                context.Writer.WriteEndArray();
            }

            writer.WriteEndObject();
            writer.Flush();
#if NETFRAMEWORK
            request.Content = memoryStream.ToArray();
#endif

            return request;
        }

        private static readonly PutCapacityAssignmentConfigurationRequestMarshaller _instance = new();

        internal static PutCapacityAssignmentConfigurationRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static PutCapacityAssignmentConfigurationRequestMarshaller Instance => _instance;
    }
}
