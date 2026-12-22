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

using Amazon.DSQL.Model;
using System.Globalization;
#if !NETFRAMEWORK
using ThirdParty.RuntimeBackports;
#endif
#pragma warning disable CS0612,CS0618

namespace Amazon.DSQL.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// CreateCluster Request Marshaller
    /// </summary>
    public partial class CreateClusterRequestMarshaller : IMarshaller<IRequest, CreateClusterRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((CreateClusterRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(CreateClusterRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.DSQL");
            request.Headers["Content-Type"] = "application/json";
            request.Headers[Amazon.Util.HeaderKeys.XAmzApiVersion] = "2018-05-10";
            request.HttpMethod = "POST";

            request.ResourcePath = "/cluster";
#if !NETFRAMEWORK
            request.ContentStream = new PooledContentStream();
            using var writer = new Utf8JsonWriter(((PooledContentStream)request.ContentStream).BufferWriter);
#else
            using var memoryStream = new MemoryStream();
            using var writer = new Utf8JsonWriter(memoryStream);
#endif
            writer.WriteStartObject();
            var context = new JsonMarshallerContext(request, writer);
            if (publicRequest.IsSetBypassPolicyLockoutSafetyCheck())
            {
                context.Writer.WritePropertyName("bypassPolicyLockoutSafetyCheck");
                context.Writer.WriteBooleanValue(publicRequest.BypassPolicyLockoutSafetyCheck.Value);
            }
            if (publicRequest.IsSetClientToken())
            {
                context.Writer.WritePropertyName("clientToken");
                context.Writer.WriteStringValue(publicRequest.ClientToken);
            }
            else
            {
                context.Writer.WritePropertyName("clientToken");
                context.Writer.WriteStringValue(Guid.NewGuid().ToString());
            }
            if (publicRequest.IsSetDeletionProtectionEnabled())
            {
                context.Writer.WritePropertyName("deletionProtectionEnabled");
                context.Writer.WriteBooleanValue(publicRequest.DeletionProtectionEnabled.Value);
            }
            if (publicRequest.IsSetEarlyAccess())
            {
                context.Writer.WritePropertyName("earlyAccess");
                context.Writer.WriteStartArray();
                foreach (var publicRequestEarlyAccessListValue in publicRequest.EarlyAccess)
                {
                    context.Writer.WriteStringValue(publicRequestEarlyAccessListValue);
                }
                context.Writer.WriteEndArray();
            }
            if (publicRequest.IsSetEphemeral())
            {
                context.Writer.WritePropertyName("ephemeral");
                context.Writer.WriteStringValue(publicRequest.Ephemeral);
            }
            if (publicRequest.IsSetKmsEncryptionKey())
            {
                context.Writer.WritePropertyName("kmsEncryptionKey");
                context.Writer.WriteStringValue(publicRequest.KmsEncryptionKey);
            }
            if (publicRequest.IsSetMetricGroups())
            {
                context.Writer.WritePropertyName("metricGroups");
                context.Writer.WriteStartArray();
                foreach (var publicRequestMetricGroupsListValue in publicRequest.MetricGroups)
                {
                    context.Writer.WriteStartObject();

                    var marshaller = MetricGroupRequestMarshaller.Instance;
                    marshaller.Marshall(publicRequestMetricGroupsListValue, context);

                    context.Writer.WriteEndObject();
                }
                context.Writer.WriteEndArray();
            }
            if (publicRequest.IsSetMultiRegionProperties())
            {
                context.Writer.WritePropertyName("multiRegionProperties");
                context.Writer.WriteStartObject();

                var marshaller = MultiRegionPropertiesMarshaller.Instance;
                marshaller.Marshall(publicRequest.MultiRegionProperties, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetPolicy())
            {
                context.Writer.WritePropertyName("policy");
                context.Writer.WriteStringValue(publicRequest.Policy);
            }
            if (publicRequest.IsSetRecoveryPeriodInDays())
            {
                context.Writer.WritePropertyName("recoveryPeriodInDays");
                context.Writer.WriteNumberValue(publicRequest.RecoveryPeriodInDays.Value);
            }
            if (publicRequest.IsSetSource())
            {
                context.Writer.WritePropertyName("source");
                context.Writer.WriteStartObject();

                var marshaller = ClusterSourceMarshaller.Instance;
                marshaller.Marshall(publicRequest.Source, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetTags())
            {
                context.Writer.WritePropertyName("tags");
                context.Writer.WriteStartObject();
                foreach (var publicRequestTagsKvp in publicRequest.Tags)
                {
                    context.Writer.WritePropertyName(publicRequestTagsKvp.Key);
                    var publicRequestTagsValue = publicRequestTagsKvp.Value;
                    context.Writer.WriteStringValue(publicRequestTagsValue);
                }
                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetVersions())
            {
                context.Writer.WritePropertyName("versions");
                context.Writer.WriteStartArray();
                foreach (var publicRequestVersionsListValue in publicRequest.Versions)
                {
                    context.Writer.WriteStartObject();

                    var marshaller = CreateClusterVersionEntryMarshaller.Instance;
                    marshaller.Marshall(publicRequestVersionsListValue, context);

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

        private static readonly CreateClusterRequestMarshaller _instance = new();

        internal static CreateClusterRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static CreateClusterRequestMarshaller Instance => _instance;
    }
}
