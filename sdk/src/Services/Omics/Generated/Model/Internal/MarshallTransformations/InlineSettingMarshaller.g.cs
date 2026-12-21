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

using Amazon.Omics.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;

#pragma warning disable CS0612,CS0618

namespace Amazon.Omics.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// InlineSetting Marshaller
    /// </summary>
    public partial class InlineSettingMarshaller : IRequestMarshaller<InlineSetting, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(InlineSetting requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetEngineSettings())
            {
                context.Writer.WritePropertyName("engineSettings");
                Amazon.Runtime.Documents.Internal.Transform.DocumentMarshaller.Instance.Write(context.Writer, requestObject.EngineSettings);
            }

            if (requestObject.IsSetName())
            {
                context.Writer.WritePropertyName("name");
                context.Writer.WriteStringValue(requestObject.Name);
            }

            if (requestObject.IsSetOutputBucketOwnerId())
            {
                context.Writer.WritePropertyName("outputBucketOwnerId");
                context.Writer.WriteStringValue(requestObject.OutputBucketOwnerId);
            }

            if (requestObject.IsSetOutputUri())
            {
                context.Writer.WritePropertyName("outputUri");
                context.Writer.WriteStringValue(requestObject.OutputUri);
            }

            if (requestObject.IsSetParameters())
            {
                context.Writer.WritePropertyName("parameters");
                Amazon.Runtime.Documents.Internal.Transform.DocumentMarshaller.Instance.Write(context.Writer, requestObject.Parameters);
            }

            if (requestObject.IsSetParametersUri())
            {
                context.Writer.WritePropertyName("parametersUri");
                context.Writer.WriteStringValue(requestObject.ParametersUri);
            }

            if (requestObject.IsSetPriority())
            {
                context.Writer.WritePropertyName("priority");
                context.Writer.WriteNumberValue(requestObject.Priority.Value);
            }

            if (requestObject.IsSetRunSettingId())
            {
                context.Writer.WritePropertyName("runSettingId");
                context.Writer.WriteStringValue(requestObject.RunSettingId);
            }

            if (requestObject.IsSetRunTags())
            {
                context.Writer.WritePropertyName("runTags");
                context.Writer.WriteStartObject();
                foreach (var requestObjectRunTagsKvp in requestObject.RunTags)
                {
                    context.Writer.WritePropertyName(requestObjectRunTagsKvp.Key);
                    var requestObjectRunTagsValue = requestObjectRunTagsKvp.Value;
                    context.Writer.WriteStringValue(requestObjectRunTagsValue);
                }
                context.Writer.WriteEndObject();
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static InlineSettingMarshaller Instance = new InlineSettingMarshaller();
    }
}
